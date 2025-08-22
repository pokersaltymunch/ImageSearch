using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ImageSearch.Models;

namespace ImageSearch.Services
{
    /// <summary>
    /// Manages in-memory collection of image metadata with caching and pagination
    /// </summary>
    public class MetadataCollectionManager
    {
        private readonly List<ImageMetadata> _allMetadata = new List<ImageMetadata>();
        private readonly List<ImageMetadata> _filteredMetadata = new List<ImageMetadata>();
        private readonly object _lock = new object();
        
        private readonly MetadataService _metadataService;
        private readonly FilterService _filterService;
        
        // Pagination
        private int _currentPage = 1;
        private int _pageSize = 50;
        
        // Background processing
        private Task? _processingTask;
        private CancellationTokenSource? _cancellationTokenSource;
        
        public event EventHandler<MetadataProcessingProgressEventArgs>? ProcessingProgress;
        public event EventHandler<MetadataProcessingCompletedEventArgs>? ProcessingCompleted;
        public event EventHandler<MetadataCollectionChangedEventArgs>? CollectionChanged;
        
        public MetadataCollectionManager(MetadataService metadataService, FilterService filterService)
        {
            _metadataService = metadataService ?? throw new ArgumentNullException(nameof(metadataService));
            _filterService = filterService ?? throw new ArgumentNullException(nameof(filterService));
        }
        
        /// <summary>
        /// Gets all metadata in the collection
        /// </summary>
        public IReadOnlyList<ImageMetadata> GetAllMetadata()
        {
            lock (_lock)
            {
                return _allMetadata.AsReadOnly();
            }
        }
        
        /// <summary>
        /// Gets filtered metadata for current page
        /// </summary>
        public IReadOnlyList<ImageMetadata> GetFilteredMetadata()
        {
            lock (_lock)
            {
                return _filteredMetadata.AsReadOnly();
            }
        }
        
        /// <summary>
        /// Gets metadata for current page
        /// </summary>
        public IReadOnlyList<ImageMetadata> GetCurrentPage()
        {
            lock (_lock)
            {
                var startIndex = (_currentPage - 1) * _pageSize;
                var endIndex = Math.Min(startIndex + _pageSize, _filteredMetadata.Count);
                
                if (startIndex >= _filteredMetadata.Count)
                    return Array.Empty<ImageMetadata>();
                
                return _filteredMetadata.Skip(startIndex).Take(endIndex).ToList().AsReadOnly();
            }
        }
        
        /// <summary>
        /// Gets total count of filtered metadata
        /// </summary>
        public int GetFilteredCount()
        {
            lock (_lock)
            {
                return _filteredMetadata.Count;
            }
        }
        
        /// <summary>
        /// Gets total count of all metadata
        /// </summary>
        public int GetTotalCount()
        {
            lock (_lock)
            {
                return _allMetadata.Count;
            }
        }
        
        /// <summary>
        /// Gets current page number
        /// </summary>
        public int GetCurrentPageNumber()
        {
            lock (_lock)
            {
                return _currentPage;
            }
        }
        
        /// <summary>
        /// Gets total pages based on filtered results
        /// </summary>
        public int GetTotalPages()
        {
            lock (_lock)
            {
                return (int)Math.Ceiling((double)_filteredMetadata.Count / _pageSize);
            }
        }
        
        /// <summary>
        /// Gets page size
        /// </summary>
        public int GetPageSize()
        {
            lock (_lock)
            {
                return _pageSize;
            }
        }
        
        /// <summary>
        /// Sets page size
        /// </summary>
        public void SetPageSize(int pageSize)
        {
            if (pageSize <= 0)
                throw new ArgumentException("Page size must be greater than 0", nameof(pageSize));
            
            lock (_lock)
            {
                _pageSize = pageSize;
                _currentPage = 1; // Reset to first page when changing page size
            }
        }
        
        /// <summary>
        /// Goes to specific page
        /// </summary>
        public bool GoToPage(int pageNumber)
        {
            if (pageNumber <= 0)
                return false;
            
            lock (_lock)
            {
                var totalPages = GetTotalPages();
                if (pageNumber > totalPages)
                    return false;
                
                _currentPage = pageNumber;
                return true;
            }
        }
        
        /// <summary>
        /// Goes to next page
        /// </summary>
        public bool GoToNextPage()
        {
            lock (_lock)
            {
                var totalPages = GetTotalPages();
                if (_currentPage >= totalPages)
                    return false;
                
                _currentPage++;
                return true;
            }
        }
        
        /// <summary>
        /// Goes to previous page
        /// </summary>
        public bool GoToPreviousPage()
        {
            lock (_lock)
            {
                if (_currentPage <= 1)
                    return false;
                
                _currentPage--;
                return true;
            }
        }
        
        /// <summary>
        /// Goes to first page
        /// </summary>
        public void GoToFirstPage()
        {
            lock (_lock)
            {
                _currentPage = 1;
            }
        }
        
        /// <summary>
        /// Goes to last page
        /// </summary>
        public void GoToLastPage()
        {
            lock (_lock)
            {
                _currentPage = GetTotalPages();
            }
        }
        
        /// <summary>
        /// Processes files and extracts metadata
        /// </summary>
        public async Task ProcessFilesAsync(IEnumerable<string> filePaths, bool includeThumbnails = true, IProgress<MetadataProcessingProgress>? progress = null)
        {
            // Cancel any existing processing
            CancelProcessing();
            
            _cancellationTokenSource = new CancellationTokenSource();
            
            _processingTask = Task.Run(async () =>
            {
                var processedCount = 0;
                var totalCount = filePaths.Count();
                var errors = 0;
                var startTime = DateTime.Now;
                
                var newMetadata = new List<ImageMetadata>();
                
                foreach (var filePath in filePaths)
                {
                    if (_cancellationTokenSource.Token.IsCancellationRequested)
                        break;
                    
                    try
                    {
                        // Extract metadata
                        var metadata = _metadataService.ExtractMetadata(filePath);
                        
                        // Load thumbnail if requested
                        if (includeThumbnails)
                        {
                            _metadataService.LoadThumbnail(metadata);
                        }
                        
                        newMetadata.Add(metadata);
                        processedCount++;
                        
                        // Report progress
                        var progressPercentage = (double)processedCount / totalCount * 100;
                        var elapsed = DateTime.Now - startTime;
                        var remaining = TimeSpan.FromSeconds(elapsed.TotalSeconds / processedCount * (totalCount - processedCount));
                        
                        var progressArgs = new MetadataProcessingProgress(
                            processedCount,
                            totalCount,
                            progressPercentage,
                            errors,
                            metadata.FileName,
                            elapsed,
                            remaining);
                        
                        ProcessingProgress?.Invoke(this, new MetadataProcessingProgressEventArgs(progressArgs));
                        progress?.Report(progressArgs);
                    }
                    catch (Exception ex)
                    {
                        errors++;
                        Logger.LogError($"Error processing file {filePath}: {ex.Message}");
                    }
                }
                
                // Update collection
                lock (_lock)
                {
                    _allMetadata.AddRange(newMetadata);
                    ApplyFiltersInternal(); // Reapply filters with new data
                }
                
                // Notify completion
                var completedArgs = new MetadataProcessingCompletedEventArgs(
                    processedCount,
                    totalCount,
                    errors,
                    DateTime.Now - startTime);
                
                ProcessingCompleted?.Invoke(this, completedArgs);
                progress?.Report(new MetadataProcessingProgress(processedCount, totalCount, 100, errors, "Completed", DateTime.Now - startTime, TimeSpan.Zero));
            }, _cancellationTokenSource.Token);
            
            await _processingTask;
        }
        
        /// <summary>
        /// Cancels current processing
        /// </summary>
        public void CancelProcessing()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
        
        /// <summary>
        /// Applies search criteria to filter metadata
        /// </summary>
        public void ApplyFilters(SearchCriteria criteria)
        {
            lock (_lock)
            {
                // Reset to first page when filters change
                _currentPage = 1;
                
                ApplyFiltersInternal();
            }
            
            CollectionChanged?.Invoke(this, new MetadataCollectionChangedEventArgs(CollectionChangeType.FilterChanged));
        }
        
        private void ApplyFiltersInternal()
        {
            if (_allMetadata.Count == 0)
            {
                _filteredMetadata.Clear();
                return;
            }
            
            // Apply filters using FilterService
            _filteredMetadata.Clear();
            _filteredMetadata.AddRange(_filterService.ApplyFilters(_allMetadata, new SearchCriteria()));
        }
        
        /// <summary>
        /// Clears all metadata
        /// </summary>
        public void Clear()
        {
            lock (_lock)
            {
                // Dispose thumbnails
                foreach (var metadata in _allMetadata)
                {
                    metadata.Thumbnail?.Dispose();
                }
                
                _allMetadata.Clear();
                _filteredMetadata.Clear();
                _currentPage = 1;
            }
            
            CollectionChanged?.Invoke(this, new MetadataCollectionChangedEventArgs(CollectionChangeType.Cleared));
        }
        
        /// <summary>
        /// Removes specific metadata from collection
        /// </summary>
        public bool RemoveMetadata(string filePath)
        {
            lock (_lock)
            {
                var metadata = _allMetadata.FirstOrDefault(m => m.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase));
                if (metadata == null)
                    return false;
                
                // Dispose thumbnail
                metadata.Thumbnail?.Dispose();
                
                _allMetadata.Remove(metadata);
                ApplyFiltersInternal();
                
                CollectionChanged?.Invoke(this, new MetadataCollectionChangedEventArgs(CollectionChangeType.ItemRemoved));
                return true;
            }
        }
        
        /// <summary>
        /// Gets metadata by file path
        /// </summary>
        public ImageMetadata? GetMetadataByFilePath(string filePath)
        {
            lock (_lock)
            {
                return _allMetadata.FirstOrDefault(m => m.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase));
            }
        }
        
        /// <summary>
        /// Gets statistics about the collection
        /// </summary>
        public MetadataCollectionStatistics GetStatistics()
        {
            lock (_lock)
            {
                var stats = new MetadataCollectionStatistics();
                
                stats.TotalFiles = _allMetadata.Count;
                stats.FilteredFiles = _filteredMetadata.Count;
                stats.TotalFileSize = _allMetadata.Sum(m => m.FileSize);
                stats.AverageFileSize = stats.TotalFiles > 0 ? (double)stats.TotalFileSize / stats.TotalFiles : 0;
                
                stats.HasComfyUIMetadata = _allMetadata.Count(m => m.HasComfyUIMetadata);
                stats.HasExifData = _allMetadata.Count(m => m.HasExifData);
                stats.HasCustomMetadata = _allMetadata.Count(m => m.HasCustomMetadata);
                stats.HasLoRA = _allMetadata.Count(m => m.LoRAs.Count > 0);
                
                // Get unique models
                stats.UniqueModels = _allMetadata
                    .Where(m => !string.IsNullOrEmpty(m.ModelName))
                    .Select(m => m.ModelName!)
                    .Distinct()
                    .Count();
                
                // Get unique samplers
                stats.UniqueSamplers = _allMetadata
                    .Where(m => !string.IsNullOrEmpty(m.Sampler))
                    .Select(m => m.Sampler!)
                    .Distinct()
                    .Count();
                
                // Date range
                var dates = _allMetadata.Where(m => m.DateTaken.HasValue).Select(m => m.DateTaken!.Value).ToList();
                if (dates.Any())
                {
                    stats.DateRange = (dates.Min(), dates.Max());
                }
                
                // Resolution statistics
                var widths = _allMetadata.Where(m => m.Width.HasValue).Select(m => m.Width!.Value).ToList();
                var heights = _allMetadata.Where(m => m.Height.HasValue).Select(m => m.Height!.Value).ToList();
                
                if (widths.Any())
                {
                    stats.MinWidth = widths.Min();
                    stats.MaxWidth = widths.Max();
                    stats.AverageWidth = widths.Average();
                }
                
                if (heights.Any())
                {
                    stats.MinHeight = heights.Min();
                    stats.MaxHeight = heights.Max();
                    stats.AverageHeight = heights.Average();
                }
                
                return stats;
            }
        }
        
        /// <summary>
        /// Gets filter options based on current collection
        /// </summary>
        public FilterOptions GetFilterOptions()
        {
            lock (_lock)
            {
                return _filterService.GetFilterOptions(_allMetadata);
            }
        }
        
        /// <summary>
        /// Gets filter statistics for current filtered results
        /// </summary>
        public FilterStatistics GetFilterStatistics()
        {
            lock (_lock)
            {
                return _filterService.GetFilterStatistics(_filteredMetadata);
            }
        }
    }
    
    /// <summary>
    /// Statistics about metadata collection
    /// </summary>
    public class MetadataCollectionStatistics
    {
        public int TotalFiles { get; set; }
        public int FilteredFiles { get; set; }
        public long TotalFileSize { get; set; }
        public double AverageFileSize { get; set; }
        public int HasComfyUIMetadata { get; set; }
        public int HasExifData { get; set; }
        public int HasCustomMetadata { get; set; }
        public int HasLoRA { get; set; }
        public int UniqueModels { get; set; }
        public int UniqueSamplers { get; set; }
        public (DateTime Min, DateTime Max)? DateRange { get; set; }
        public int? MinWidth { get; set; }
        public int? MaxWidth { get; set; }
        public double? AverageWidth { get; set; }
        public int? MinHeight { get; set; }
        public int? MaxHeight { get; set; }
        public double? AverageHeight { get; set; }
        
        public string TotalFileSizeFormatted => FormatFileSize(TotalFileSize);
        public string AverageSizeFormatted => FormatFileSize((long)AverageFileSize);
        
        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double len = bytes;
            
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            
            return $"{len:0.##} {sizes[order]}";
        }
    }
    
    /// <summary>
    /// Progress information for metadata processing
    /// </summary>
    public record MetadataProcessingProgress(
        int ProcessedCount,
        int TotalCount,
        double Percentage,
        int ErrorCount,
        string CurrentFile,
        TimeSpan ElapsedTime,
        TimeSpan RemainingTime);
    
    /// <summary>
    /// Event arguments for metadata processing progress
    /// </summary>
    public class MetadataProcessingProgressEventArgs : EventArgs
    {
        public MetadataProcessingProgress Progress { get; }
        
        public MetadataProcessingProgressEventArgs(MetadataProcessingProgress progress)
        {
            Progress = progress;
        }
    }
    
    /// <summary>
    /// Event arguments for metadata processing completion
    /// </summary>
    public class MetadataProcessingCompletedEventArgs : EventArgs
    {
        public int ProcessedCount { get; }
        public int TotalCount { get; }
        public int ErrorCount { get; }
        public TimeSpan ElapsedTime { get; }
        
        public MetadataProcessingCompletedEventArgs(int processedCount, int totalCount, int errorCount, TimeSpan elapsedTime)
        {
            ProcessedCount = processedCount;
            TotalCount = totalCount;
            ErrorCount = errorCount;
            ElapsedTime = elapsedTime;
        }
    }
    
    /// <summary>
    /// Event arguments for metadata collection changes
    /// </summary>
    public class MetadataCollectionChangedEventArgs : EventArgs
    {
        public CollectionChangeType ChangeType { get; }
        
        public MetadataCollectionChangedEventArgs(CollectionChangeType changeType)
        {
            ChangeType = changeType;
        }
    }
    
    /// <summary>
    /// Types of collection changes
    /// </summary>
    public enum CollectionChangeType
    {
        ItemAdded,
        ItemRemoved,
        FilterChanged,
        Cleared
    }
}