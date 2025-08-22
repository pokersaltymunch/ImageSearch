using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using MetadataExtractor.Formats.Xmp;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ImageSearch.Models;

namespace ImageSearch.Services
{
    /// <summary>
    /// Service for extracting metadata from image files
    /// </summary>
    public class MetadataService
    {
        private readonly Dictionary<string, ImageMetadata> _metadataCache = new Dictionary<string, ImageMetadata>();
        
        /// <summary>
        /// Extract all metadata from an image file
        /// </summary>
        /// <param name="filePath">Path to the image file</param>
        /// <returns>ImageMetadata object with extracted data</returns>
        public ImageMetadata ExtractMetadata(string filePath)
        {
            // Check cache first
            if (_metadataCache.ContainsKey(filePath))
            {
                return _metadataCache[filePath];
            }
            
            var metadata = new ImageMetadata(filePath);
            
            try
            {
                // Extract basic file info
                ExtractBasicFileInfo(metadata);
                
                // Extract EXIF metadata
                ExtractExifMetadata(metadata);
                
                // Extract ComfyUI metadata
                ExtractComfyUIMetadata(metadata);
                
                // Extract custom JSON metadata
                ExtractCustomJsonMetadata(metadata);
                
                // Cache the result
                _metadataCache[filePath] = metadata;
                
                return metadata;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error extracting metadata from {filePath}: {ex.Message}");
                metadata.HasExifData = false;
                metadata.HasComfyUIMetadata = false;
                metadata.HasCustomMetadata = false;
                return metadata;
            }
        }
        
        /// <summary>
        /// Extract basic file information
        /// </summary>
        private void ExtractBasicFileInfo(ImageMetadata metadata)
        {
            try
            {
                var fileInfo = new FileInfo(metadata.FilePath);
                metadata.FileSize = fileInfo.Length;
                metadata.FileDate = fileInfo.LastWriteTime;
                
                // Try to get image dimensions
                using (var image = Image.FromFile(metadata.FilePath))
                {
                    metadata.Width = image.Width;
                    metadata.Height = image.Height;
                    metadata.HasExifData = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting basic file info from {metadata.FilePath}: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract EXIF metadata from image
        /// </summary>
        private void ExtractExifMetadata(ImageMetadata metadata)
        {
            try
            {
                var directories = ImageMetadataReader.ReadMetadata(metadata.FilePath);
                
                foreach (var directory in directories)
                {
                    foreach (var tag in directory.Tags)
                    {
                        ProcessExifTag(metadata, directory, tag);
                    }
                }
                
                metadata.HasExifData = true;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting EXIF metadata from {metadata.FilePath}: {ex.Message}");
                metadata.HasExifData = false;
            }
        }
        
        /// <summary>
        /// Process individual EXIF tags
        /// </summary>
        private void ProcessExifTag(ImageMetadata metadata, Directory directory, Tag tag)
        {
            try
            {
                switch (directory.Name)
                {
                    case "Exif IFD0":
                        ProcessExifIfd0(metadata, tag);
                        break;
                    case "Exif SubIFD":
                        ProcessExifSubIfd(metadata, tag);
                        break;
                    case "JPEG":
                        ProcessJpegInfo(metadata, tag);
                        break;
                    case "Xmp":
                        ProcessXmpTag(metadata, tag);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error processing EXIF tag {tag.Name}: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Process EXIF IFD0 tags
        /// </summary>
        private void ProcessExifIfd0(ImageMetadata metadata, Tag tag)
        {
            switch (tag.Name)
            {
                case "Make":
                    metadata.Make = tag.Description;
                    break;
                case "Model":
                    metadata.CameraModel = tag.Description;
                    break;
                case "Software":
                    metadata.Software = tag.Description;
                    break;
                case "DateTime":
                    if (DateTime.TryParse(tag.Description, out var date))
                    {
                        metadata.DateTaken = date;
                    }
                    break;
                case "DateTimeOriginal":
                    if (DateTime.TryParse(tag.Description, out var originalDate))
                    {
                        metadata.DateTaken = originalDate;
                    }
                    break;
                case "FNumber":
                    if (double.TryParse(tag.Description.ToString(), out var fNumber))
                    {
                        metadata.Aperture = fNumber;
                    }
                    break;
                case "FocalLength":
                    if (double.TryParse(tag.Description.ToString(), out var focalLength))
                    {
                        metadata.FocalLength = focalLength;
                    }
                    break;
                case "ISOSpeedRatings":
                    if (int.TryParse(tag.Description.ToString(), out var iso))
                    {
                        metadata.Iso = iso;
                    }
                    break;
                case "ExposureTime":
                    if (double.TryParse(tag.Description.ToString(), out var exposureTime))
                    {
                        metadata.ExposureTime = exposureTime;
                    }
                    break;
                case "LensModel":
                    metadata.LensModel = tag.Description;
                    break;
            }
        }
        
        /// <summary>
        /// Process EXIF SubIFD tags
        /// </summary>
        private void ProcessExifSubIfd(ImageMetadata metadata, Tag tag)
        {
            switch (tag.Name)
            {
                case "GPSLatitude":
                    // Process GPS coordinates if available
                    break;
                case "GPSLongitude":
                    // Process GPS coordinates if available
                    break;
            }
        }
        
        /// <summary>
        /// Process JPEG information tags
        /// </summary>
        private void ProcessJpegInfo(ImageMetadata metadata, Tag tag)
        {
            switch (tag.Name)
            {
                case "Image Width":
                    if (int.TryParse(tag.Description.ToString(), out var width))
                    {
                        metadata.Width = width;
                    }
                    break;
                case "Image Height":
                    if (int.TryParse(tag.Description.ToString(), out var height))
                    {
                        metadata.Height = height;
                    }
                    break;
            }
        }
        
        /// <summary>
        /// Process XMP tags (may contain ComfyUI metadata)
        /// </summary>
        private void ProcessXmpTag(ImageMetadata metadata, Tag tag)
        {
            try
            {
                var xmpValue = tag.Description;
                
                // Check for ComfyUI metadata in XMP
                if (xmpValue.Contains("comfyui") || xmpValue.Contains("workflow"))
                {
                    ExtractComfyUIFromXmp(metadata, xmpValue);
                }
                
                // Store as custom metadata
                metadata.AdditionalMetadata[$"XMP_{tag.Name}"] = xmpValue;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error processing XMP tag {tag.Name}: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract ComfyUI metadata from image
        /// </summary>
        private void ExtractComfyUIMetadata(ImageMetadata metadata)
        {
            try
            {
                // Try multiple sources for ComfyUI metadata
                
                // 1. Check for JSON in image comments
                ExtractComfyUIFromComments(metadata);
                
                // 2. Check for XMP metadata
                ExtractComfyUIFromXmp(metadata);
                
                // 3. Check for sidecar JSON file
                ExtractComfyUIFromSidecar(metadata);
                
                metadata.HasComfyUIMetadata = !string.IsNullOrEmpty(metadata.Prompt) || 
                                            !string.IsNullOrEmpty(metadata.ModelName) ||
                                            metadata.Seed.HasValue;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting ComfyUI metadata from {metadata.FilePath}: {ex.Message}");
                metadata.HasComfyUIMetadata = false;
            }
        }
        
        /// <summary>
        /// Extract ComfyUI metadata from image comments
        /// </summary>
        private void ExtractComfyUIFromComments(ImageMetadata metadata)
        {
            try
            {
                using (var image = Image.FromFile(metadata.FilePath))
                {
                    var propertyItem = image.PropertyItems.FirstOrDefault(p => 
                        p.Id == 0x9286 || // Description
                        p.Id == 0x010F); // Manufacturer
                    
                    if (propertyItem != null)
                    {
                        var comment = System.Text.Encoding.UTF8.GetString(propertyItem.Value);
                        ExtractComfyUIFromJson(metadata, comment);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting ComfyUI from comments: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract ComfyUI metadata from XMP data
        /// </summary>
        private void ExtractComfyUIFromXmp(ImageMetadata metadata, string xmpData = null)
        {
            try
            {
                if (string.IsNullOrEmpty(xmpData))
                {
                    var directories = ImageMetadataReader.ReadMetadata(metadata.FilePath);
                    var xmpDirectory = directories.OfType<XmpDirectory>().FirstOrDefault();
                    xmpData = xmpDirectory?.GetXmpProperties();
                }
                
                if (!string.IsNullOrEmpty(xmpData))
                {
                    ExtractComfyUIFromJson(metadata, xmpData);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting ComfyUI from XMP: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract ComfyUI metadata from sidecar JSON file
        /// </summary>
        private void ExtractComfyUIFromSidecar(ImageMetadata metadata)
        {
            try
            {
                var jsonPath = Path.ChangeExtension(metadata.FilePath, ".json");
                
                if (File.Exists(jsonPath))
                {
                    var jsonContent = File.ReadAllText(jsonPath);
                    ExtractComfyUIFromJson(metadata, jsonContent);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting ComfyUI from sidecar: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract ComfyUI data from JSON string
        /// </summary>
        private void ExtractComfyUIFromJson(ImageMetadata metadata, string jsonContent)
        {
            try
            {
                var json = JObject.Parse(jsonContent);
                
                // Extract prompt
                if (json["prompt"] != null)
                {
                    metadata.Prompt = json["prompt"]?.ToString();
                }
                
                // Extract model information
                if (json["model"] != null)
                {
                    metadata.ModelName = json["model"]?.ToString();
                }
                
                // Extract seed
                if (json["seed"] != null)
                {
                    if (int.TryParse(json["seed"]?.ToString(), out var seed))
                    {
                        metadata.Seed = seed;
                    }
                }
                
                // Extract sampler
                if (json["sampler"] != null)
                {
                    metadata.Sampler = json["sampler"]?.ToString();
                }
                
                // Extract steps
                if (json["steps"] != null)
                {
                    if (int.TryParse(json["steps"]?.ToString(), out var steps))
                    {
                        metadata.Steps = steps;
                    }
                }
                
                // Extract CFG scale
                if (json["cfg_scale"] != null)
                {
                    if (float.TryParse(json["cfg_scale"]?.ToString(), out var cfgScale))
                    {
                        metadata.CFGScale = cfgScale;
                    }
                }
                
                // Extract LoRA information
                if (json["lora"] != null)
                {
                    var loraArray = json["lora"] as JArray;
                    if (loraArray != null)
                    {
                        foreach (var lora in loraArray)
                        {
                            metadata.AddLoRA(lora.ToString());
                        }
                    }
                    else
                    {
                        metadata.AddLoRA(json["lora"]?.ToString());
                    }
                }
                
                // Extract workflow information
                if (json["workflow"] != null)
                {
                    metadata.Workflow = json["workflow"]?.ToObject<Dictionary<string, object>>();
                }
                
                // Store raw JSON
                metadata.CustomJson = jsonContent;
                metadata.HasCustomMetadata = true;
            }
            catch (JsonException ex)
            {
                Logger.LogWarning($"Error parsing ComfyUI JSON: {ex.Message}");
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting ComfyUI from JSON: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract custom JSON metadata
        /// </summary>
        private void ExtractCustomJsonMetadata(ImageMetadata metadata)
        {
            try
            {
                // Try to find any JSON metadata embedded in the image
                var directories = ImageMetadataReader.ReadMetadata(metadata.FilePath);
                
                foreach (var directory in directories)
                {
                    if (directory.Name.Contains("Xmp") || directory.Name.Contains("Photoshop"))
                    {
                        foreach (var tag in directory.Tags)
                        {
                            if (tag.Description?.StartsWith("{") == true || tag.Description?.StartsWith("[") == true)
                            {
                                try
                                {
                                    var json = JObject.Parse(tag.Description);
                                    metadata.CustomJson = tag.Description;
                                    metadata.HasCustomMetadata = true;
                                    
                                    // Extract any additional custom metadata
                                    ExtractCustomMetadataFromJson(metadata, json);
                                }
                                catch (JsonException)
                                {
                                    // Not valid JSON, store as string
                                    metadata.AdditionalMetadata[$"Custom_{tag.Name}"] = tag.Description;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error extracting custom JSON metadata: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Extract custom metadata from JSON object
        /// </summary>
        private void ExtractCustomMetadataFromJson(ImageMetadata metadata, JObject json)
        {
            foreach (var property in json.Properties())
            {
                if (property.Value.Type == JTokenType.Object)
                {
                    // Handle nested objects
                    var nestedObj = property.Value as JObject;
                    foreach (var nestedProperty in nestedObj.Properties())
                    {
                        metadata.AdditionalMetadata[$"{property.Name}_{nestedProperty.Name}"] = nestedProperty.Value.ToString();
                    }
                }
                else
                {
                    metadata.AdditionalMetadata[property.Name] = property.Value.ToString();
                }
            }
        }
        
        /// <summary>
        /// Load thumbnail for an image
        /// </summary>
        /// <param name="metadata">Image metadata object</param>
        public void LoadThumbnail(ImageMetadata metadata)
        {
            try
            {
                using (var image = Image.FromFile(metadata.FilePath))
                {
                    // Create thumbnail (max 100x100)
                    var maxSize = 100;
                    var ratio = Math.Min((double)maxSize / image.Width, (double)maxSize / image.Height);
                    
                    var newWidth = (int)(image.Width * ratio);
                    var newHeight = (int)(image.Height * ratio);
                    
                    var thumbnail = new Bitmap(newWidth, newHeight);
                    using (var graphics = Graphics.FromImage(thumbnail))
                    {
                        graphics.DrawImage(image, 0, 0, newWidth, newHeight);
                    }
                    
                    metadata.Thumbnail = thumbnail;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Error loading thumbnail for {metadata.FileName}: {ex.Message}");
                // Create a placeholder thumbnail
                metadata.Thumbnail = CreatePlaceholderThumbnail();
            }
        }
        
        /// <summary>
        /// Create a placeholder thumbnail
        /// </summary>
        private Bitmap CreatePlaceholderThumbnail()
        {
            var thumbnail = new Bitmap(100, 100);
            using (var graphics = Graphics.FromImage(thumbnail))
            {
                graphics.Clear(Color.LightGray);
                using (var font = new Font("Arial", 8))
                {
                    graphics.DrawString("No Image", font, Brushes.Black, 10, 45);
                }
            }
            return thumbnail;
        }
        
        /// <summary>
        /// Clear the metadata cache
        /// </summary>
        public void ClearCache()
        {
            _metadataCache.Clear();
            
            // Dispose cached thumbnails
            foreach (var metadata in _metadataCache.Values)
            {
                metadata.Thumbnail?.Dispose();
            }
        }
        
        /// <summary>
        /// Get cache statistics
        /// </summary>
        public (int CachedCount, long TotalSize) GetCacheStats()
        {
            var cachedCount = _metadataCache.Count;
            var totalSize = _metadataCache.Values.Sum(m => m.FileSize);
            
            return (cachedCount, totalSize);
        }
    }
}