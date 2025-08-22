using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ImageSearch.Models;
using ImageSearch.Utils;

namespace ImageSearch.Services
{
    /// <summary>
    /// Performance manager for background processing and optimization
    /// </summary>
    public class PerformanceManager : IDisposable
    {
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private readonly ConcurrentDictionary<string, Task> _activeTasks = new ConcurrentDictionary<string, Task>();
        private readonly ConcurrentDictionary<string, Stopwatch> _taskTimers = new ConcurrentDictionary<string, Stopwatch>();
        private readonly SemaphoreSlim _processingSemaphore = new SemaphoreSlim(4); // Limit concurrent processing
        private readonly object _lock = new object();
        private bool _isDisposed = false;
        
        /// <summary>
        /// Event for progress updates
        /// </summary>
        public event EventHandler<ProgressEventArgs>? ProgressUpdated;
        
        /// <summary>
        /// Event for task completion
        /// </summary>
        public event EventHandler<TaskCompletedEventArgs>? TaskCompleted;
        
        /// <summary>
        /// Event for errors
        /// </summary>
        public event EventHandler<TaskErrorEventArgs>? TaskError;
        
        /// <summary>
        /// Maximum concurrent tasks
        /// </summary>
        public int MaxConcurrentTasks { get; set; } = 4;
        
        /// <summary>
        /// Get active task count
        /// </summary>
        public int ActiveTaskCount => _activeTasks.Count;
        
        /// <summary>
        /// Get all active task IDs
        /// </summary>
        public IEnumerable<string> ActiveTaskIds => _activeTasks.Keys;
        
        /// <summary>
        /// Constructor
        /// </summary>
        public PerformanceManager()
        {
            Logger.LogInfo("PerformanceManager initialized", "PerformanceManager");
        }
        
        /// <summary>
        /// Process files in batches with background tasks
        /// </summary>
        public async Task ProcessFilesAsync(
            IEnumerable<string> filePaths,
            Func<string, Task<ImageMetadata>> processor,
            string taskId = null,
            int batchSize = 10,
            CancellationToken cancellationToken = default)
        {
            taskId = taskId ?? Guid.NewGuid().ToString();
            
            try
            {
                Logger.LogInfo($"Starting batch processing for {filePaths.Count()} files", "PerformanceManager");
                
                var stopwatch = Stopwatch.StartNew();
                _taskTimers[taskId] = stopwatch;
                
                var filesList = filePaths.ToList();
                var totalFiles = filesList.Count;
                var processedCount = 0;
                var successCount = 0;
                var errorCount = 0;
                
                // Process in batches
                for (int i = 0; i < totalFiles; i += batchSize)
                {
                    var batch = filesList.Skip(i).Take(batchSize).ToList();
                    
                    await ProcessBatchAsync(batch, processor, taskId, cancellationToken)
                        .ContinueWith(batchTask =>
                        {
                            if (batchTask.IsCompletedSuccessfully)
                            {
                                var result = batchTask.Result;
                                successCount += result.SuccessCount;
                                errorCount += result.ErrorCount;
                                processedCount += batch.Count;
                                
                                ReportProgress(taskId, processedCount, totalFiles, successCount, errorCount);
                            }
                            else if (batchTask.IsFaulted)
                            {
                                errorCount += batch.Count;
                                processedCount += batch.Count;
                                
                                ReportError(taskId, batchTask.Exception, $"Batch processing failed: {batchTask.Exception?.Message}");
                                ReportProgress(taskId, processedCount, totalFiles, successCount, errorCount);
                            }
                        });
                    
                    // Small delay between batches to prevent overwhelming the system
                    await Task.Delay(50, cancellationToken);
                }
                
                stopwatch.Stop();
                Logger.LogInfo($"Batch processing completed in {stopwatch.ElapsedMilliseconds}ms. Success: {successCount}, Errors: {errorCount}", "PerformanceManager");
                
                ReportTaskCompletion(taskId, successCount, errorCount, stopwatch.Elapsed);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "PerformanceManager");
                ReportError(taskId, ex, "Batch processing failed");
            }
            finally
            {
                _taskTimers.TryRemove(taskId, out _);
            }
        }
        
        /// <summary>
        /// Process a batch of files
        /// </summary>
        private async Task<BatchResult> ProcessBatchAsync(
            List<string> batch,
            Func<string, Task<ImageMetadata>> processor,
            string taskId,
            CancellationToken cancellationToken)
        {
            var result = new BatchResult { SuccessCount = 0, ErrorCount = 0 };
            var tasks = new List<Task<ImageMetadata>>();
            
            foreach (var filePath in batch)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                
                await _processingSemaphore.WaitAsync(cancellationToken);
                
                var task = ProcessFileWithSemaphoreAsync(filePath, processor, taskId, cancellationToken)
                    .ContinueWith(fileTask =>
                    {
                        _processingSemaphore.Release();
                        
                        if (fileTask.IsCompletedSuccessfully)
                        {
                            result.SuccessCount++;
                            return fileTask.Result;
                        }
                        else
                        {
                            result.ErrorCount++;
                            Logger.LogError(fileTask.Exception, $"Failed to process file: {filePath}", "PerformanceManager");
                            return null;
                        }
                    });
                
                tasks.Add(task);
            }
            
            await Task.WhenAll(tasks);
            return result;
        }
        
        /// <summary>
        /// Process a single file with semaphore control
        /// </summary>
        private async Task<ImageMetadata> ProcessFileWithSemaphoreAsync(
            string filePath,
            Func<string, Task<ImageMetadata>> processor,
            string taskId,
            CancellationToken cancellationToken)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                
                var metadata = await processor(filePath);
                
                stopwatch.Stop();
                
                Logger.LogDebug($"Processed {Path.GetFileName(filePath)} in {stopwatch.ElapsedMilliseconds}ms", "PerformanceManager");
                
                return metadata;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Failed to process file: {filePath}", "PerformanceManager");
                throw;
            }
        }
        
        /// <summary>
        /// Process metadata extraction with background task
        /// </summary>
        public async Task<List<ImageMetadata>> ExtractMetadataAsync(
            IEnumerable<string> filePaths,
            Func<string, Task<ImageMetadata>> extractor,
            string taskId = null,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            taskId = taskId ?? Guid.NewGuid().ToString();
            
            try
            {
                Logger.LogInfo($"Starting metadata extraction for {filePaths.Count()} files", "PerformanceManager");
                
                var stopwatch = Stopwatch.StartNew();
                _taskTimers[taskId] = stopwatch;
                
                var filesList = filePaths.ToList();
                var totalFiles = filesList.Count;
                var processedCount = 0;
                var results = new List<ImageMetadata>();
                var errors = new List<string>();
                
                var tasks = new List<Task<ImageMetadata>>();
                
                foreach (var filePath in filesList)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    
                    await _processingSemaphore.WaitAsync(cancellationToken);
                    
                    var task = ProcessFileWithSemaphoreAsync(filePath, extractor, taskId, cancellationToken)
                        .ContinueWith(fileTask =>
                        {
                            _processingSemaphore.Release();
                            
                            processedCount++;
                            
                            if (fileTask.IsCompletedSuccessfully && fileTask.Result != null)
                            {
                                results.Add(fileTask.Result);
                            }
                            else
                            {
                                errors.Add(Path.GetFileName(filePath));
                            }
                            
                            // Report progress
                            var report = new ProgressReport
                            {
                                TaskId = taskId,
                                Processed = processedCount,
                                Total = totalFiles,
                                SuccessCount = results.Count,
                                ErrorCount = errors.Count,
                                ElapsedTime = stopwatch.Elapsed
                            };
                            
                            progress?.Report(report);
                            ReportProgress(taskId, processedCount, totalFiles, results.Count, errors.Count);
                            
                            return fileTask.Result;
                        });
                    
                    tasks.Add(task);
                    
                    // Control concurrency
                    if (tasks.Count >= MaxConcurrentTasks)
                    {
                        await Task.WhenAny(tasks);
                        tasks = tasks.Where(t => !t.IsCompleted).ToList();
                    }
                }
                
                await Task.WhenAll(tasks);
                
                stopwatch.Stop();
                
                Logger.LogInfo($"Metadata extraction completed in {stopwatch.ElapsedMilliseconds}ms. Success: {results.Count}, Errors: {errors.Count}", "PerformanceManager");
                
                ReportTaskCompletion(taskId, results.Count, errors.Count, stopwatch.Elapsed);
                
                return results;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "PerformanceManager");
                ReportError(taskId, ex, "Metadata extraction failed");
                throw;
            }
            finally
            {
                _taskTimers.TryRemove(taskId, out _);
            }
        }
        
        /// <summary>
        /// Search with background task
        /// </summary>
        public async Task<List<ImageMetadata>> SearchAsync(
            List<ImageMetadata> allMetadata,
            Func<ImageMetadata, bool> predicate,
            string taskId = null,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            taskId = taskId ?? Guid.NewGuid().ToString();
            
            try
            {
                Logger.LogInfo($"Starting search with {allMetadata.Count} items", "PerformanceManager");
                
                var stopwatch = Stopwatch.StartNew();
                _taskTimers[taskId] = stopwatch;
                
                var results = new List<ImageMetadata>();
                var processedCount = 0;
                
                // Process in chunks for better performance
                const int chunkSize = 1000;
                var totalChunks = (int)Math.Ceiling((double)allMetadata.Count / chunkSize);
                
                for (int i = 0; i < totalChunks; i++)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    
                    var chunk = allMetadata.Skip(i * chunkSize).Take(chunkSize).ToList();
                    
                    var chunkResults = chunk.Where(metadata =>
                    {
                        try
                        {
                            return predicate(metadata);
                        }
                        catch (Exception ex)
                        {
                            Logger.LogWarning($"Error during search predicate: {ex.Message}", "PerformanceManager");
                            return false;
                        }
                    }).ToList();
                    
                    results.AddRange(chunkResults);
                    processedCount += chunk.Count;
                    
                    // Report progress
                    var report = new ProgressReport
                    {
                        TaskId = taskId,
                        Processed = processedCount,
                        Total = allMetadata.Count,
                        SuccessCount = results.Count,
                        ErrorCount = 0,
                        ElapsedTime = stopwatch.Elapsed
                    };
                    
                    progress?.Report(report);
                    ReportProgress(taskId, processedCount, allMetadata.Count, results.Count, 0);
                    
                    // Small delay to prevent UI freezing
                    await Task.Delay(1, cancellationToken);
                }
                
                stopwatch.Stop();
                
                Logger.LogInfo($"Search completed in {stopwatch.ElapsedMilliseconds}ms. Found {results.Count} items", "PerformanceManager");
                
                ReportTaskCompletion(taskId, results.Count, 0, stopwatch.Elapsed);
                
                return results;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "PerformanceManager");
                ReportError(taskId, ex, "Search failed");
                throw;
            }
            finally
            {
                _taskTimers.TryRemove(taskId, out _);
            }
        }
        
        /// <summary>
        /// Cancel all active tasks
        /// </summary>
        public void CancelAllTasks()
        {
            Logger.LogInfo("Cancelling all active tasks", "PerformanceManager");
            
            _cancellationTokenSource.Cancel();
            
            lock (_lock)
            {
                foreach (var task in _activeTasks.Values)
                {
                    if (!task.IsCompleted)
                    {
                        task.ContinueWith(t =>
                        {
                            Logger.LogInfo("Task cancelled", "PerformanceManager");
                        });
                    }
                }
                
                _activeTasks.Clear();
                _taskTimers.Clear();
            }
        }
        
        /// <summary>
        /// Cancel specific task
        /// </summary>
        public void CancelTask(string taskId)
        {
            Logger.LogInfo($"Cancelling task: {taskId}", "PerformanceManager");
            
            lock (_lock)
            {
                if (_activeTasks.TryRemove(taskId, out var task))
                {
                    if (!task.IsCompleted)
                    {
                        task.ContinueWith(t =>
                        {
                            Logger.LogInfo($"Task {taskId} cancelled", "PerformanceManager");
                        });
                    }
                }
                
                _taskTimers.TryRemove(taskId, out _);
            }
        }
        
        /// <summary>
        /// Get task statistics
        /// </summary>
        public TaskStatistics GetTaskStatistics(string taskId)
        {
            if (_taskTimers.TryGetValue(taskId, out var stopwatch))
            {
                return new TaskStatistics
                {
                    TaskId = taskId,
                    IsRunning = stopwatch.IsRunning,
                    ElapsedTime = stopwatch.Elapsed,
                    EstimatedTimeRemaining = EstimateTimeRemaining(taskId)
                };
            }
            
            return new TaskStatistics
            {
                TaskId = taskId,
                IsRunning = false,
                ElapsedTime = TimeSpan.Zero,
                EstimatedTimeRemaining = TimeSpan.Zero
            };
        }
        
        /// <summary>
        /// Estimate time remaining for a task
        /// </summary>
        private TimeSpan EstimateTimeRemaining(string taskId)
        {
            if (_taskTimers.TryGetValue(taskId, out var stopwatch))
            {
                // Simple estimation based on processing speed
                var elapsed = stopwatch.Elapsed;
                var processed = GetProcessedCount(taskId);
                
                if (processed > 0 && elapsed.TotalSeconds > 0)
                {
                    var itemsPerSecond = processed / elapsed.TotalSeconds;
                    var remainingItems = GetTotalCount(taskId) - processed;
                    
                    if (itemsPerSecond > 0)
                    {
                        return TimeSpan.FromSeconds(remainingItems / itemsPerSecond);
                    }
                }
            }
            
            return TimeSpan.Zero;
        }
        
        /// <summary>
        /// Get processed count for a task
        /// </summary>
        private int GetProcessedCount(string taskId)
        {
            // This would need to be tracked in the actual implementation
            return 0;
        }
        
        /// <summary>
        /// Get total count for a task
        /// </summary>
        private int GetTotalCount(string taskId)
        {
            // This would need to be tracked in the actual implementation
            return 0;
        }
        
        /// <summary>
        /// Report progress
        /// </summary>
        private void ReportProgress(string taskId, int processed, int total, int successCount, int errorCount)
        {
            var args = new ProgressEventArgs
            {
                TaskId = taskId,
                Processed = processed,
                Total = total,
                SuccessCount = successCount,
                ErrorCount = errorCount,
                Percentage = total > 0 ? (double)processed / total * 100 : 0
            };
            
            ProgressUpdated?.Invoke(this, args);
        }
        
        /// <summary>
        /// Report task completion
        /// </summary>
        private void ReportTaskCompletion(string taskId, int successCount, int errorCount, TimeSpan duration)
        {
            var args = new TaskCompletedEventArgs
            {
                TaskId = taskId,
                SuccessCount = successCount,
                ErrorCount = errorCount,
                Duration = duration
            };
            
            TaskCompleted?.Invoke(this, args);
        }
        
        /// <summary>
        /// Report error
        /// </summary>
        private void ReportError(string taskId, Exception? exception, string message)
        {
            var args = new TaskErrorEventArgs
            {
                TaskId = taskId,
                Exception = exception,
                Message = message
            };
            
            TaskError?.Invoke(this, args);
        }
        
        /// <summary>
        /// Dispose resources
        /// </summary>
        public void Dispose()
        {
            if (!_isDisposed)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _processingSemaphore.Dispose();
                
                lock (_lock)
                {
                    _activeTasks.Clear();
                    _taskTimers.Clear();
                }
                
                _isDisposed = true;
                
                Logger.LogInfo("PerformanceManager disposed", "PerformanceManager");
            }
            
            GC.SuppressFinalize(this);
        }
        
        ~PerformanceManager()
        {
            Dispose();
        }
        
        /// <summary>
        /// Batch processing result
        /// </summary>
        private class BatchResult
        {
            public int SuccessCount { get; set; }
            public int ErrorCount { get; set; }
        }
    }
    
    /// <summary>
    /// Progress event arguments
    /// </summary>
    public class ProgressEventArgs : EventArgs
    {
        public string TaskId { get; set; } = string.Empty;
        public int Processed { get; set; }
        public int Total { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public double Percentage { get; set; }
    }
    
    /// <summary>
    /// Task completion event arguments
    /// </summary>
    public class TaskCompletedEventArgs : EventArgs
    {
        public string TaskId { get; set; } = string.Empty;
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public TimeSpan Duration { get; set; }
    }
    
    /// <summary>
    /// Task error event arguments
    /// </summary>
    public class TaskErrorEventArgs : EventArgs
    {
        public string TaskId { get; set; } = string.Empty;
        public Exception? Exception { get; set; }
        public string Message { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// Progress report
    /// </summary>
    public class ProgressReport
    {
        public string TaskId { get; set; } = string.Empty;
        public int Processed { get; set; }
        public int Total { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public TimeSpan ElapsedTime { get; set; }
    }
    
    /// <summary>
    /// Task statistics
    /// </summary>
    public class TaskStatistics
    {
        public string TaskId { get; set; } = string.Empty;
        public bool IsRunning { get; set; }
        public TimeSpan ElapsedTime { get; set; }
        public TimeSpan EstimatedTimeRemaining { get; set; }
    }
}