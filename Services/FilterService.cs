using System;
using System.Collections.Generic;
using System.Linq;
using ImageSearch.Models;

namespace ImageSearch.Services
{
    /// <summary>
    /// Service for filtering and searching image metadata
    /// </summary>
    public class FilterService
    {
        private readonly Dictionary<string, List<ImageMetadata>> _modelCache = new Dictionary<string, List<ImageMetadata>>();
        private readonly Dictionary<string, List<ImageMetadata>> _samplerCache = new Dictionary<string, List<ImageMetadata>>();
        private readonly object _cacheLock = new object();
        
        /// <summary>
        /// Apply filters to a collection of image metadata
        /// </summary>
        /// <param name="metadata">Collection of image metadata to filter</param>
        /// <param name="criteria">Search criteria</param>
        /// <returns>Filtered collection</returns>
        public List<ImageMetadata> ApplyFilters(List<ImageMetadata> metadata, SearchCriteria criteria)
        {
            if (metadata == null || metadata.Count == 0)
                return new List<ImageMetadata>();
            
            if (criteria == null)
                return metadata;
            
            var filtered = metadata.AsEnumerable();
            
            // Text search
            if (!string.IsNullOrEmpty(criteria.SearchText))
            {
                filtered = filtered.Where(m => m.SearchableText.Contains(criteria.SearchText, StringComparison.OrdinalIgnoreCase));
            }
            
            // Date range filter
            if (criteria.StartDate.HasValue)
            {
                filtered = filtered.Where(m => m.DateTaken.HasValue && m.DateTaken.Value >= criteria.StartDate.Value);
            }
            
            if (criteria.EndDate.HasValue)
            {
                filtered = filtered.Where(m => m.DateTaken.HasValue && m.DateTaken.Value <= criteria.EndDate.Value);
            }
            
            // Model filter
            if (!string.IsNullOrEmpty(criteria.ModelName))
            {
                filtered = filtered.Where(m => !string.IsNullOrEmpty(m.ModelName) && 
                                             m.ModelName.Equals(criteria.ModelName, StringComparison.OrdinalIgnoreCase));
            }
            
            // Sampler filter
            if (!string.IsNullOrEmpty(criteria.Sampler))
            {
                filtered = filtered.Where(m => !string.IsNullOrEmpty(m.Sampler) && 
                                             m.Sampler.Equals(criteria.Sampler, StringComparison.OrdinalIgnoreCase));
            }
            
            // Seed range filter
            if (criteria.MinSeed.HasValue)
            {
                filtered = filtered.Where(m => m.Seed.HasValue && m.Seed.Value >= criteria.MinSeed.Value);
            }
            
            if (criteria.MaxSeed.HasValue)
            {
                filtered = filtered.Where(m => m.Seed.HasValue && m.Seed.Value <= criteria.MaxSeed.Value);
            }
            
            // Steps filter
            if (criteria.MinSteps.HasValue)
            {
                filtered = filtered.Where(m => m.Steps.HasValue && m.Steps.Value >= criteria.MinSteps.Value);
            }
            
            if (criteria.MaxSteps.HasValue)
            {
                filtered = filtered.Where(m => m.Steps.HasValue && m.Steps.Value <= criteria.MaxSteps.Value);
            }
            
            // CFG Scale filter
            if (criteria.MinCFGScale.HasValue)
            {
                filtered = filtered.Where(m => m.CFGScale.HasValue && m.CFGScale.Value >= criteria.MinCFGScale.Value);
            }
            
            if (criteria.MaxCFGScale.HasValue)
            {
                filtered = filtered.Where(m => m.CFGScale.HasValue && m.CFGScale.Value <= criteria.MaxCFGScale.Value);
            }
            
            // File size filter
            if (criteria.MinFileSize.HasValue)
            {
                filtered = filtered.Where(m => m.FileSize >= criteria.MinFileSize.Value);
            }
            
            if (criteria.MaxFileSize.HasValue)
            {
                filtered = filtered.Where(m => m.FileSize <= criteria.MaxFileSize.Value);
            }
            
            // Resolution filter
            if (criteria.MinWidth.HasValue || criteria.MinHeight.HasValue)
            {
                filtered = filtered.Where(m => m.Width.HasValue && m.Height.HasValue &&
                                             (!criteria.MinWidth.HasValue || m.Width.Value >= criteria.MinWidth.Value) &&
                                             (!criteria.MinHeight.HasValue || m.Height.Value >= criteria.MinHeight.Value));
            }
            
            if (criteria.MaxWidth.HasValue || criteria.MaxHeight.HasValue)
            {
                filtered = filtered.Where(m => m.Width.HasValue && m.Height.HasValue &&
                                             (!criteria.MaxWidth.HasValue || m.Width.Value <= criteria.MaxWidth.Value) &&
                                             (!criteria.MaxHeight.HasValue || m.Height.Value <= criteria.MaxHeight.Value));
            }
            
            // Has ComfyUI metadata filter
            if (criteria.HasComfyUIMetadata.HasValue)
            {
                filtered = filtered.Where(m => m.HasComfyUIMetadata == criteria.HasComfyUIMetadata.Value);
            }
            
            // Has EXIF data filter
            if (criteria.HasExifData.HasValue)
            {
                filtered = filtered.Where(m => m.HasExifData == criteria.HasExifData.Value);
            }
            
            // Has custom metadata filter
            if (criteria.HasCustomMetadata.HasValue)
            {
                filtered = filtered.Where(m => m.HasCustomMetadata == criteria.HasCustomMetadata.Value);
            }
            
            // LoRA filter
            if (criteria.HasLoRA.HasValue)
            {
                if (criteria.HasLoRA.Value)
                {
                    filtered = filtered.Where(m => m.LoRAs.Count > 0);
                }
                else
                {
                    filtered = filtered.Where(m => m.LoRAs.Count == 0);
                }
            }
            
            // Specific LoRA filter
            if (!string.IsNullOrEmpty(criteria.LoRAName))
            {
                filtered = filtered.Where(m => m.LoRAs.Any(l => l.Contains(criteria.LoRAName, StringComparison.OrdinalIgnoreCase)));
            }
            
            // File type filter
            if (criteria.FileTypes != null && criteria.FileTypes.Count > 0)
            {
                filtered = filtered.Where(m => criteria.FileTypes.Contains(System.IO.Path.GetExtension(m.FilePath).ToLowerInvariant()));
            }
            
            // Sort results
            filtered = SortResults(filtered, criteria.SortBy, criteria.SortAscending);
            
            return filtered.ToList();
        }
        
        /// <summary>
        /// Sort results based on specified criteria
        /// </summary>
        private IEnumerable<ImageMetadata> SortResults(IEnumerable<ImageMetadata> results, string sortBy, bool sortAscending)
        {
            if (string.IsNullOrEmpty(sortBy))
                return results;
            
            return sortBy.ToLowerInvariant() switch
            {
                "filename" => sortAscending 
                    ? results.OrderBy(m => m.FileName)
                    : results.OrderByDescending(m => m.FileName),
                    
                "date" => sortAscending
                    ? results.OrderBy(m => m.DateTaken ?? DateTime.MinValue)
                    : results.OrderByDescending(m => m.DateTaken ?? DateTime.MinValue),
                    
                "filesize" => sortAscending
                    ? results.OrderBy(m => m.FileSize)
                    : results.OrderByDescending(m => m.FileSize),
                    
                "model" => sortAscending
                    ? results.OrderBy(m => m.ModelName ?? string.Empty)
                    : results.OrderByDescending(m => m.ModelName ?? string.Empty),
                    
                "sampler" => sortAscending
                    ? results.OrderBy(m => m.Sampler ?? string.Empty)
                    : results.OrderByDescending(m => m.Sampler ?? string.Empty),
                    
                "seed" => sortAscending
                    ? results.OrderBy(m => m.Seed ?? int.MaxValue)
                    : results.OrderByDescending(m => m.Seed ?? int.MaxValue),
                    
                "steps" => sortAscending
                    ? results.OrderBy(m => m.Steps ?? int.MaxValue)
                    : results.OrderByDescending(m => m.Steps ?? int.MaxValue),
                    
                "cfgscale" => sortAscending
                    ? results.OrderBy(m => m.CFGScale ?? float.MaxValue)
                    : results.OrderByDescending(m => m.CFGScale ?? float.MaxValue),
                    
                "width" => sortAscending
                    ? results.OrderBy(m => m.Width ?? int.MaxValue)
                    : results.OrderByDescending(m => m.Width ?? int.MaxValue),
                    
                "height" => sortAscending
                    ? results.OrderBy(m => m.Height ?? int.MaxValue)
                    : results.OrderByDescending(m => m.Height ?? int.MaxValue),
                    
                "resolution" => sortAscending
                    ? results.OrderBy(m => m.Width * m.Height)
                    : results.OrderByDescending(m => m.Width * m.Height),
                    
                "prompt" => sortAscending
                    ? results.OrderBy(m => m.Prompt ?? string.Empty)
                    : results.OrderByDescending(m => m.Prompt ?? string.Empty),
                    
                "loras" => sortAscending
                    ? results.OrderBy(m => m.LoRAs.Count)
                    : results.OrderByDescending(m => m.LoRAs.Count),
                    
                _ => results
            };
        }
        
        /// <summary>
        /// Get unique values for filter dropdowns
        /// </summary>
        public FilterOptions GetFilterOptions(List<ImageMetadata> metadata)
        {
            var options = new FilterOptions();
            
            if (metadata == null || metadata.Count == 0)
                return options;
            
            // Get unique model names
            options.ModelNames = metadata
                .Where(m => !string.IsNullOrEmpty(m.ModelName))
                .Select(m => m.ModelName!)
                .Distinct()
                .OrderBy(m => m)
                .ToList();
            
            // Get unique sampler names
            options.SamplerNames = metadata
                .Where(m => !string.IsNullOrEmpty(m.Sampler))
                .Select(m => m.Sampler!)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            
            // Get unique LoRA names
            options.LoRAs = metadata
                .Where(m => m.LoRAs.Count > 0)
                .SelectMany(m => m.LoRAs)
                .Distinct()
                .OrderBy(l => l)
                .ToList();
            
            // Get date range
            var dates = metadata
                .Where(m => m.DateTaken.HasValue)
                .Select(m => m.DateTaken!.Value)
                .ToList();
            
            if (dates.Any())
            {
                options.MinDate = dates.Min();
                options.MaxDate = dates.Max();
            }
            
            // Get seed range
            var seeds = metadata
                .Where(m => m.Seed.HasValue)
                .Select(m => m.Seed!.Value)
                .ToList();
            
            if (seeds.Any())
            {
                options.MinSeed = seeds.Min();
                options.MaxSeed = seeds.Max();
            }
            
            // Get steps range
            var steps = metadata
                .Where(m => m.Steps.HasValue)
                .Select(m => m.Steps!.Value)
                .ToList();
            
            if (steps.Any())
            {
                options.MinSteps = steps.Min();
                options.MaxSteps = steps.Max();
            }
            
            // Get CFG scale range
            var cfgScales = metadata
                .Where(m => m.CFGScale.HasValue)
                .Select(m => m.CFGScale!.Value)
                .ToList();
            
            if (cfgScales.Any())
            {
                options.MinCFGScale = cfgScales.Min();
                options.MaxCFGScale = cfgScales.Max();
            }
            
            // Get file size range
            var fileSizes = metadata.Select(m => m.FileSize).ToList();
            options.MinFileSize = fileSizes.Min();
            options.MaxFileSize = fileSizes.Max();
            
            // Get resolution ranges
            var widths = metadata.Where(m => m.Width.HasValue).Select(m => m.Width!.Value).ToList();
            var heights = metadata.Where(m => m.Height.HasValue).Select(m => m.Height!.Value).ToList();
            
            if (widths.Any())
            {
                options.MinWidth = widths.Min();
                options.MaxWidth = widths.Max();
            }
            
            if (heights.Any())
            {
                options.MinHeight = heights.Min();
                options.MaxHeight = heights.Max();
            }
            
            // Get file types
            options.FileTypes = metadata
                .Select(m => System.IO.Path.GetExtension(m.FilePath).ToLowerInvariant())
                .Distinct()
                .OrderBy(f => f)
                .ToList();
            
            return options;
        }
        
        /// <summary>
        /// Get statistics about the current filtered results
        /// </summary>
        public FilterStatistics GetFilterStatistics(List<ImageMetadata> metadata)
        {
            var stats = new FilterStatistics();
            
            if (metadata == null || metadata.Count == 0)
                return stats;
            
            stats.TotalCount = metadata.Count;
            stats.HasComfyUIMetadataCount = metadata.Count(m => m.HasComfyUIMetadata);
            stats.HasExifDataCount = metadata.Count(m => m.HasExifData);
            stats.HasCustomMetadataCount = metadata.Count(m => m.HasCustomMetadata);
            stats.HasLoRACount = metadata.Count(m => m.LoRAs.Count > 0);
            
            // Calculate total file size
            stats.TotalFileSize = metadata.Sum(m => m.FileSize);
            
            // Calculate average dimensions
            var validWidths = metadata.Where(m => m.Width.HasValue).Select(m => m.Width!.Value).ToList();
            var validHeights = metadata.Where(m => m.Height.HasValue).Select(m => m.Height!.Value).ToList();
            
            if (validWidths.Any())
                stats.AverageWidth = validWidths.Average();
            
            if (validHeights.Any())
                stats.AverageHeight = validHeights.Average();
            
            // Find most common models
            var modelCounts = metadata
                .Where(m => !string.IsNullOrEmpty(m.ModelName))
                .GroupBy(m => m.ModelName!)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .ToDictionary(g => g.Key, g => g.Count());
            
            stats.TopModels = modelCounts;
            
            // Find most common samplers
            var samplerCounts = metadata
                .Where(m => !string.IsNullOrEmpty(m.Sampler))
                .GroupBy(m => m.Sampler!)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .ToDictionary(g => g.Key, g => g.Count());
            
            stats.TopSamplers = samplerCounts;
            
            // Date range
            var dates = metadata.Where(m => m.DateTaken.HasValue).Select(m => m.DateTaken!.Value).ToList();
            if (dates.Any())
            {
                stats.DateRange = (dates.Min(), dates.Max());
            }
            
            return stats;
        }
        
        /// <summary>
        /// Clear filter caches
        /// </summary>
        public void ClearCache()
        {
            lock (_cacheLock)
            {
                _modelCache.Clear();
                _samplerCache.Clear();
            }
        }
        
        /// <summary>
        /// Get cached model names
        /// </summary>
        public List<string> GetCachedModelNames()
        {
            lock (_cacheLock)
            {
                return _modelCache.Keys.ToList();
            }
        }
        
        /// <summary>
        /// Get cached sampler names
        /// </summary>
        public List<string> GetCachedSamplerNames()
        {
            lock (_cacheLock)
            {
                return _samplerCache.Keys.ToList();
            }
        }
    }
    
    /// <summary>
    /// Options for filtering
    /// </summary>
    public class FilterOptions
    {
        public List<string> ModelNames { get; set; } = new List<string>();
        public List<string> SamplerNames { get; set; } = new List<string>();
        public List<string> LoRAs { get; set; } = new List<string>();
        public List<string> FileTypes { get; set; } = new List<string>();
        public DateTime? MinDate { get; set; }
        public DateTime? MaxDate { get; set; }
        public int? MinSeed { get; set; }
        public int? MaxSeed { get; set; }
        public int? MinSteps { get; set; }
        public int? MaxSteps { get; set; }
        public float? MinCFGScale { get; set; }
        public float? MaxCFGScale { get; set; }
        public long? MinFileSize { get; set; }
        public long? MaxFileSize { get; set; }
        public int? MinWidth { get; set; }
        public int? MaxWidth { get; set; }
        public int? MinHeight { get; set; }
        public int? MaxHeight { get; set; }
    }
    
    /// <summary>
    /// Statistics about filtered results
    /// </summary>
    public class FilterStatistics
    {
        public int TotalCount { get; set; }
        public int HasComfyUIMetadataCount { get; set; }
        public int HasExifDataCount { get; set; }
        public int HasCustomMetadataCount { get; set; }
        public int HasLoRACount { get; set; }
        public long TotalFileSize { get; set; }
        public double? AverageWidth { get; set; }
        public double? AverageHeight { get; set; }
        public Dictionary<string, int> TopModels { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> TopSamplers { get; set; } = new Dictionary<string, int>();
        public (DateTime Min, DateTime Max)? DateRange { get; set; }
        
        public double AverageFileSize => TotalCount > 0 ? (double)TotalFileSize / TotalCount : 0;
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
}