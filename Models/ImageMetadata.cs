using System;
using System.Collections.Generic;
using System.Drawing;

namespace ImageSearch.Models
{
    /// <summary>
    /// Represents metadata extracted from AI-generated images
    /// </summary>
    public class ImageMetadata
    {
        // File Properties
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime FileDate { get; set; }
        
        // Standard EXIF Properties
        public DateTime? DateTaken { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public string CameraModel { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Software { get; set; } = string.Empty;
        public string? LensModel { get; set; }
        public double? FocalLength { get; set; }
        public double? Aperture { get; set; }
        public int? Iso { get; set; }
        public double? ExposureTime { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        
        // ComfyUI-Specific Properties
        public string Prompt { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public List<string> LoRAs { get; set; } = new List<string>();
        public Dictionary<string, object> NodeConfigurations { get; set; } = new Dictionary<string, object>();
        public string Sampler { get; set; } = string.Empty;
        public int? Seed { get; set; }
        public int? Steps { get; set; }
        public float? CFGScale { get; set; }
        public string? Denoise { get; set; }
        public string? VAE { get; set; }
        public Dictionary<string, object> Workflow { get; set; } = new Dictionary<string, object>();
        
        // Custom Properties
        public string CustomJson { get; set; } = string.Empty;
        public Dictionary<string, string> AdditionalMetadata { get; set; } = new Dictionary<string, string>();
        
        // UI Properties
        public Image? Thumbnail { get; set; }
        public bool HasComfyUIMetadata { get; set; }
        public bool HasExifData { get; set; }
        public bool HasCustomMetadata { get; set; }
        
        // Computed Properties
        public string FileSizeFormatted => FormatFileSize(FileSize);
        public string? Resolution => Width.HasValue && Height.HasValue ? $"{Width}x{Height}" : null;
        public string? DateTakenFormatted => DateTaken?.ToString("yyyy-MM-dd HH:mm:ss");
        public string? SeedFormatted => Seed.HasValue ? Seed.ToString() : null;
        
        // Search Properties
        public string SearchableText => $"{FileName} {Prompt} {ModelName} {CameraModel} {Software} {CustomJson}".ToLower();
        
        public ImageMetadata()
        {
        }
        
        public ImageMetadata(string filePath)
        {
            FilePath = filePath;
            FileName = System.IO.Path.GetFileName(filePath);
            FileDate = System.IO.File.GetLastWriteTime(filePath);
            FileSize = new System.IO FileInfo(filePath).Length;
        }
        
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
        
        public void AddLoRA(string loraName)
        {
            if (!string.IsNullOrEmpty(loraName) && !LoRAs.Contains(loraName))
            {
                LoRAs.Add(loraName);
            }
        }
        
        public void AddNodeConfiguration(string nodeName, object configuration)
        {
            if (!string.IsNullOrEmpty(nodeName))
            {
                NodeConfigurations[nodeName] = configuration;
            }
        }
        
        public void AddAdditionalMetadata(string key, string value)
        {
            if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
            {
                AdditionalMetadata[key] = value;
            }
        }
        
        public override string ToString()
        {
            return FileName;
        }
    }
}