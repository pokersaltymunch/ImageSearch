using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ImageSearch.Services
{
    /// <summary>
    /// Service for discovering and validating image files in a folder
    /// </summary>
    public class FileDiscoveryService
    {
        private readonly Dictionary<string, string> _supportedExtensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", "JPEG Image" },
            { ".jpeg", "JPEG Image" },
            { ".png", "PNG Image" },
            { ".webp", "WebP Image" }
        };
        
        /// <summary>
        /// Discover all supported image files in a folder
        /// </summary>
        /// <param name="folderPath">Path to the folder to search</param>
        /// <param name="extensions">File extensions to search for</param>
        /// <param name="includeHidden">Whether to include hidden files</param>
        /// <returns>List of file paths</returns>
        public List<string> DiscoverFiles(string folderPath, string[] extensions, bool includeHidden = false)
        {
            var files = new List<string>();
            
            if (!Directory.Exists(folderPath))
            {
                return files;
            }
            
            try
            {
                // Get all files with supported extensions
                var searchPattern = GetSearchPattern(extensions);
                var allFiles = Directory.GetFiles(folderPath, searchPattern, SearchOption.AllDirectories);
                
                foreach (var filePath in allFiles)
                {
                    try
                    {
                        var fileInfo = new FileInfo(filePath);
                        
                        // Skip hidden files if not requested
                        if (!includeHidden && (fileInfo.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
                        {
                            continue;
                        }
                        
                        // Skip system files
                        if ((fileInfo.Attributes & FileAttributes.System) == FileAttributes.System)
                        {
                            continue;
                        }
                        
                        // Skip directories
                        if ((fileInfo.Attributes & FileAttributes.Directory) == FileAttributes.Directory)
                        {
                            continue;
                        }
                        
                        // Validate file extension
                        if (IsSupportedExtension(filePath, extensions))
                        {
                            files.Add(filePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning($"Error accessing file {filePath}: {ex.Message}");
                    }
                }
                
                // Sort files by name
                files.Sort(StringComparer.OrdinalIgnoreCase);
                
                return files;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error discovering files in {folderPath}: {ex.Message}");
                return files;
            }
        }
        
        /// <summary>
        /// Get search pattern for file extensions
        /// </summary>
        private string GetSearchPattern(string[] extensions)
        {
            if (extensions == null || extensions.Length == 0)
            {
                return "*.*";
            }
            
            var patterns = extensions.Select(ext => ext.StartsWith(".") ? $"*{ext}" : $"*.{ext}");
            return string.Join(";", patterns);
        }
        
        /// <summary>
        /// Check if a file has a supported extension
        /// </summary>
        private bool IsSupportedExtension(string filePath, string[] extensions)
        {
            if (extensions == null || extensions.Length == 0)
            {
                return true;
            }
            
            var fileExtension = Path.GetExtension(filePath);
            return extensions.Any(ext => 
                string.Equals(ext, fileExtension, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(ext, "." + fileExtension, StringComparison.OrdinalIgnoreCase));
        }
        
        /// <summary>
        /// Validate if a file is a valid image
        /// </summary>
        public bool IsValidImage(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }
            
            try
            {
                var fileInfo = new FileInfo(filePath);
                
                // Check file size (minimum 1 byte, maximum 100MB)
                if (fileInfo.Length < 1 || fileInfo.Length > 100 * 1024 * 1024)
                {
                    return false;
                }
                
                // Check extension
                var extension = Path.GetExtension(filePath).ToLowerInvariant();
                if (!_supportedExtensions.ContainsKey(extension))
                {
                    return false;
                }
                
                // Try to open the file to verify it's a valid image
                using (var stream = File.OpenRead(filePath))
                {
                    var buffer = new byte[4];
                    stream.Read(buffer, 0, 4);
                    
                    // Check file signatures (magic numbers)
                    return IsValidImageSignature(buffer, extension);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error validating image {filePath}: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Check if file signature matches the expected image format
        /// </summary>
        private bool IsValidImageSignature(byte[] header, string extension)
        {
            if (header.Length < 4)
            {
                return false;
            }
            
            switch (extension.ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg":
                    // JPEG signature: FF D8 FF
                    return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                    
                case ".png":
                    // PNG signature: 89 50 4E 47
                    return header[0] == 0x89 && header[1] == 0x50 && 
                           header[2] == 0x4E && header[3] == 0x47;
                    
                case ".webp":
                    // WebP signature: RIFF + size + WEBP
                    return header[0] == 0x52 && header[1] == 0x49 && 
                           header[2] == 0x46 && header[3] == 0x46;
                    
                default:
                    return false;
            }
        }
        
        /// <summary>
        /// Get file information for a specific file
        /// </summary>
        public FileInfo GetFileInfo(string filePath)
        {
            try
            {
                return new FileInfo(filePath);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting file info for {filePath}: {ex.Message}");
                return null;
            }
        }
        
        /// <summary>
        /// Get statistics about files in a folder
        /// </summary>
        public FolderStatistics GetFolderStatistics(string folderPath, string[] extensions)
        {
            var stats = new FolderStatistics();
            
            if (!Directory.Exists(folderPath))
            {
                return stats;
            }
            
            try
            {
                var files = DiscoverFiles(folderPath, extensions);
                
                stats.TotalFiles = files.Count;
                stats.TotalSize = files.Sum(f => new FileInfo(f).Length);
                stats.FileTypeCounts = new Dictionary<string, int>();
                
                foreach (var file in files)
                {
                    var extension = Path.GetExtension(file).ToLowerInvariant();
                    stats.FileTypeCounts[extension] = stats.FileTypeCounts.GetValueOrDefault(extension) + 1;
                }
                
                stats.LargestFile = files
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.Length)
                    .FirstOrDefault();
                
                stats.SmallestFile = files
                    .Select(f => new FileInfo(f))
                    .OrderBy(f => f.Length)
                    .FirstOrDefault();
                
                stats.MostRecentFile = files
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.LastWriteTime)
                    .FirstOrDefault();
                
                stats.OldestFile = files
                    .Select(f => new FileInfo(f))
                    .OrderBy(f => f.LastWriteTime)
                    .FirstOrDefault();
                
                return stats;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting folder statistics for {folderPath}: {ex.Message}");
                return stats;
            }
        }
        
        /// <summary>
        /// Watch a folder for file changes
        /// </summary>
        public FileSystemWatcher CreateFolderWatcher(string folderPath, string[] extensions)
        {
            var watcher = new FileSystemWatcher(folderPath);
            
            // Set filters
            watcher.Filter = GetSearchPattern(extensions);
            
            // Enable raising events
            watcher.EnableRaisingEvents = true;
            watcher.IncludeSubdirectories = true;
            
            // Add event handlers
            watcher.Created += OnFileCreated;
            watcher.Deleted += OnFileDeleted;
            watcher.Changed += OnFileChanged;
            watcher.Renamed += OnFileRenamed;
            
            return watcher;
        }
        
        /// <summary>
        /// Handle file created event
        /// </summary>
        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            Logger.LogInfo($"File created: {e.FullPath}");
        }
        
        /// <summary>
        /// Handle file deleted event
        /// </summary>
        private void OnFileDeleted(object sender, FileSystemEventArgs e)
        {
            Logger.LogInfo($"File deleted: {e.FullPath}");
        }
        
        /// <summary>
        /// Handle file changed event
        /// </summary>
        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            Logger.LogInfo($"File changed: {e.FullPath}");
        }
        
        /// <summary>
        /// Handle file renamed event
        /// </summary>
        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            Logger.LogInfo($"File renamed: {e.OldName} -> {e.FullPath}");
        }
    }
    
    /// <summary>
    /// Statistics about a folder and its files
    /// </summary>
    public class FolderStatistics
    {
        public int TotalFiles { get; set; }
        public long TotalSize { get; set; }
        public Dictionary<string, int> FileTypeCounts { get; set; } = new Dictionary<string, int>();
        public FileInfo? LargestFile { get; set; }
        public FileInfo? SmallestFile { get; set; }
        public FileInfo? MostRecentFile { get; set; }
        public FileInfo? OldestFile { get; set; }
        
        public double AverageFileSize => TotalFiles > 0 ? (double)TotalSize / TotalFiles : 0;
        public string TotalSizeFormatted => FormatFileSize(TotalSize);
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
}