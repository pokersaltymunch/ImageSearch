using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageSearch.Models;
using ImageSearch.Services;
using ImageSearch.Utils;

namespace ImageSearch.UI
{
    /// <summary>
    /// Controller class to manage the application logic and coordinate between UI and services
    /// </summary>
    public class ImageSearchController : IDisposable
    {
        private readonly FormMain _form;
        private readonly FileDiscoveryService _fileDiscoveryService;
        private readonly MetadataService _metadataService;
        private readonly FilterService _filterService;
        
        private List<ImageMetadata> _allMetadata = new List<ImageMetadata>();
        private List<ImageMetadata> _filteredMetadata = new List<ImageMetadata>();
        private string _currentFolderPath = string.Empty;
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private BackgroundWorker _backgroundWorker;
        
        public ImageSearchController(FormMain form)
        {
            _form = form ?? throw new ArgumentNullException(nameof(form));
            _fileDiscoveryService = new FileDiscoveryService();
            _metadataService = new MetadataService();
            _filterService = new FilterService();
            
            InitializeBackgroundWorker();
        }
        
        /// <summary>
        /// Initialize the background worker for async operations
        /// </summary>
        private void InitializeBackgroundWorker()
        {
            _backgroundWorker = new BackgroundWorker();
            _backgroundWorker.WorkerReportsProgress = true;
            _backgroundWorker.WorkerSupportsCancellation = true;
            
            _backgroundWorker.DoWork += BackgroundWorker_DoWork;
            _backgroundWorker.ProgressChanged += BackgroundWorker_ProgressChanged;
            _backgroundWorker.RunWorkerCompleted += BackgroundWorker_RunWorkerCompleted;
        }
        
        /// <summary>
        /// Open folder dialog and process selected folder
        /// </summary>
        public void OpenFolder()
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select a folder containing AI-generated images";
                folderDialog.ShowNewFolderButton = false;
                folderDialog.SelectedPath = _currentFolderPath;
                
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    _currentFolderPath = folderDialog.SelectedPath;
                    ProcessFolder();
                }
            }
        }
        
        /// <summary>
        /// Process the selected folder for image metadata extraction
        /// </summary>
        public void ProcessFolder()
        {
            if (string.IsNullOrEmpty(_currentFolderPath))
            {
                MessageBox.Show("Please select a folder first.", "No Folder Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!Directory.Exists(_currentFolderPath))
            {
                MessageBox.Show("The selected folder does not exist.", "Invalid Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            // Cancel any existing operation
            if (_backgroundWorker.IsBusy)
            {
                _backgroundWorker.CancelAsync();
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource = new CancellationTokenSource();
            }
            
            // Update UI
            _form.SetEnabled(false);
            _form.UpdateStatus("Processing folder...");
            _form.UpdateProgress("Starting...");
            
            // Start background processing
            _backgroundWorker.RunWorkerAsync(_currentFolderPath);
        }
        
        /// <summary>
        /// Background worker DoWork event handler
        /// </summary>
        private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var folderPath = e.Argument as string;
            if (string.IsNullOrEmpty(folderPath))
                return;
            
            try
            {
                // Discover image files
                var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var files = _fileDiscoveryService.DiscoverFiles(folderPath, supportedExtensions, _form.GetSearchCriteria().ShowHiddenFiles);
                
                if (files.Count == 0)
                {
                    _form.Invoke(new Action(() => _form.UpdateStatus("No image files found in the selected folder.")));
                    return;
                }
                
                _form.Invoke(new Action(() => _form.UpdateStatus($"Found {files.Count} image files. Extracting metadata...")));
                
                // Extract metadata for each file
                _allMetadata.Clear();
                var processedCount = 0;
                
                foreach (var filePath in files)
                {
                    if (_cancellationTokenSource.IsCancellationRequested)
                    {
                        e.Cancel = true;
                        return;
                    }
                    
                    try
                    {
                        var metadata = _metadataService.ExtractMetadata(filePath);
                        
                        // Load thumbnail if requested
                        if (_form.GetSearchCriteria().IncludeThumbnails)
                        {
                            _metadataService.LoadThumbnail(metadata);
                        }
                        
                        _allMetadata.Add(metadata);
                        processedCount++;
                        
                        // Report progress
                        var progress = (int)((double)processedCount / files.Count * 100);
                        _backgroundWorker.ReportProgress(progress, $"Processing {Path.GetFileName(filePath)}");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"Error processing file {filePath}: {ex.Message}");
                    }
                }
                
                // Apply filters
                ApplyFilters();
                
                e.Result = _filteredMetadata;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error processing folder: {ex.Message}");
                _form.Invoke(new Action(() => _form.UpdateStatus($"Error: {ex.Message}")));
            }
        }
        
        /// <summary>
        /// Background worker ProgressChanged event handler
        /// </summary>
        private void BackgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _form.UpdateProgress(e.UserState as string ?? $"Processing: {e.ProgressPercentage}%");
            _form.SetProgress(e.ProgressPercentage, 100);
        }
        
        /// <summary>
        /// Background worker RunWorkerCompleted event handler
        /// </summary>
        private void BackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _form.SetEnabled(true);
            
            if (e.Cancelled)
            {
                _form.UpdateStatus("Operation cancelled by user.");
                return;
            }
            
            if (e.Error != null)
            {
                _form.UpdateStatus($"Error: {e.Error.Message}");
                MessageBox.Show($"An error occurred: {e.Error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            var results = e.Result as List<ImageMetadata>;
            if (results != null)
            {
                _form.PopulateResults(results);
                _form.PopulateFilters(_filterService.GetAllModels(_allMetadata), _filterService.GetAllSamplers(_allMetadata));
                
                // Show statistics
                var stats = _filterService.GetStatistics(_allMetadata);
                _form.UpdateStatus($"Found {stats.TotalImages} images ({stats.HasComfyUI} with ComfyUI metadata, {stats.HasEXIF} with EXIF data)");
            }
        }
        
        /// <summary>
        /// Refresh the current data
        /// </summary>
        public void RefreshData()
        {
            if (!string.IsNullOrEmpty(_currentFolderPath))
            {
                ProcessFolder();
            }
            else
            {
                MessageBox.Show("Please select a folder first.", "No Folder Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        /// <summary>
        /// Export the current results
        /// </summary>
        public void ExportData()
        {
            if (_filteredMetadata.Count == 0)
            {
                MessageBox.Show("No data to export.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV files (*.csv)|*.csv|JSON files (*.json)|*.json|All files (*.*)|*.*";
                saveDialog.Title = "Export Metadata";
                saveDialog.FileName = $"ImageMetadata_{DateTime.Now:yyyyMMdd_HHmmss}";
                
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var filePath = saveDialog.FileName;
                        
                        if (filePath.EndsWith(".csv"))
                        {
                            ExportToCsv(filePath);
                        }
                        else if (filePath.EndsWith(".json"))
                        {
                            ExportToJson(filePath);
                        }
                        else
                        {
                            ExportToCsv(filePath);
                        }
                        
                        MessageBox.Show($"Data exported successfully to {Path.GetFileName(filePath)}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"Error exporting data: {ex.Message}");
                        MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        
        /// <summary>
        /// Export metadata to CSV format
        /// </summary>
        private void ExportToCsv(string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                // Write header
                writer.WriteLine("FileName,FilePath,FileSize,DateTaken,Width,Height,CameraModel,Make,Software,Prompt,ModelName,Seed,Steps,CFGScale,Sampler,LoRAs,HasComfyUI,HasEXIF,HasCustom");
                
                // Write data
                foreach (var metadata in _filteredMetadata)
                {
                    var csvLine = $"{EscapeCsvField(metadata.FileName)}," +
                                 $"{EscapeCsvField(metadata.FilePath)}," +
                                 $"{metadata.FileSize}," +
                                 $"{metadata.DateTakenFormatted ?? ""}," +
                                 $"{metadata.Width ?? 0}," +
                                 $"{metadata.Height ?? 0}," +
                                 $"{EscapeCsvField(metadata.CameraModel)}," +
                                 $"{EscapeCsvField(metadata.Make)}," +
                                 $"{EscapeCsvField(metadata.Software)}," +
                                 $"{EscapeCsvField(metadata.Prompt)}," +
                                 $"{EscapeCsvField(metadata.ModelName)}," +
                                 $"{metadata.Seed ?? 0}," +
                                 $"{metadata.Steps ?? 0}," +
                                 $"{metadata.CFGScale ?? 0}," +
                                 $"{EscapeCsvField(metadata.Sampler)}," +
                                 $"{string.Join("|", metadata.LoRAs)}," +
                                 $"{metadata.HasComfyUIMetadata}," +
                                 $"{metadata.HasExifData}," +
                                 $"{metadata.HasCustomMetadata}";
                    
                    writer.WriteLine(csvLine);
                }
            }
        }
        
        /// <summary>
        /// Export metadata to JSON format
        /// </summary>
        private void ExportToJson(string filePath)
        {
            var exportData = new
            {
                ExportDate = DateTime.Now,
                TotalImages = _filteredMetadata.Count,
                Images = _filteredMetadata.Select(m => new
                {
                    m.FileName,
                    m.FilePath,
                    m.FileSize,
                    m.DateTaken,
                    m.Width,
                    m.Height,
                    m.CameraModel,
                    m.Make,
                    m.Software,
                    m.Prompt,
                    m.ModelName,
                    m.LoRAs,
                    m.NodeConfigurations,
                    m.Sampler,
                    m.Seed,
                    m.Steps,
                    m.CFGScale,
                    m.CustomJson,
                    m.AdditionalMetadata
                }).ToList()
            };
            
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(exportData, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
        
        /// <summary>
        /// Escape CSV field values
        /// </summary>
        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";
            
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            
            return field;
        }
        
        /// <summary>
        /// Handle search text changes with debouncing
        /// </summary>
        public void SearchTextChanged(string searchText)
        {
            // Debounce the search
            Task.Delay(300).ContinueWith(_ =>
            {
                if (!string.IsNullOrEmpty(searchText))
                {
                    ApplyFilters();
                }
            });
        }
        
        /// <summary>
        /// Apply current filters to the metadata
        /// </summary>
        private void ApplyFilters()
        {
            try
            {
                var criteria = _form.GetSearchCriteria();
                _filteredMetadata = _filterService.ApplyFilters(_allMetadata, criteria);
                
                _form.Invoke(new Action(() => _form.PopulateResults(_filteredMetadata)));
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error applying filters: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Show detail view for selected metadata
        /// </summary>
        public void ShowDetail(ImageMetadata metadata)
        {
            if (metadata == null)
                return;
            
            _form.ShowDetailPanel(true);
            UpdateDetailPanel(metadata);
        }
        
        /// <summary>
        /// Update the detail panel with metadata information
        /// </summary>
        public void UpdateDetailPanel(ImageMetadata metadata)
        {
            if (metadata == null)
                return;
            
            // Update general tab
            UpdateGeneralTab(metadata);
            
            // Update ComfyUI tab
            UpdateComfyUITab(metadata);
            
            // Update custom tab
            UpdateCustomTab(metadata);
        }
        
        /// <summary>
        /// Update the general tab with basic metadata
        /// </summary>
        private void UpdateGeneralTab(ImageMetadata metadata)
        {
            // This would populate the general tab with basic file and EXIF information
            // For now, we'll just update the tab text with the file name
            var generalTab = _form.tabControl1.TabPages["tabGeneral"];
            generalTab.Text = $"General - {metadata.FileName}";
        }
        
        /// <summary>
        /// Update the ComfyUI tab with workflow information
        /// </summary>
        private void UpdateComfyUITab(ImageMetadata metadata)
        {
            var comfyUITab = _form.tabControl1.TabPages["tabComfyUI"];
            comfyUITab.Text = $"ComfyUI - {metadata.ModelName ?? "Unknown"}";
            
            // This would populate the ComfyUI tab with workflow details
            // For now, we'll just update the tab text
        }
        
        /// <summary>
        /// Update the custom tab with additional metadata
        /// </summary>
        private void UpdateCustomTab(ImageMetadata metadata)
        {
            var customTab = _form.tabControl1.TabPages["tabCustom"];
            customTab.Text = $"Custom - {metadata.AdditionalMetadata.Count} items";
            
            // This would populate the custom tab with additional metadata
            // For now, we'll just update the tab text
        }
        
        /// <summary>
        /// Clean up resources
        /// </summary>
        public void Dispose()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _backgroundWorker?.Dispose();
            _metadataService?.ClearCache();
        }
    }
}