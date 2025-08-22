using System;
using System.Collections.Generic;

namespace ImageSearch.Models
{
    /// <summary>
    /// Search criteria for filtering image metadata
    /// </summary>
    public class SearchCriteria
    {
        // Folder Path
        public string? FolderPath { get; set; }
        
        // Text Search
        public string? SearchText { get; set; }
        
        // Date Range
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        // Model and Sampler Filters
        public string? ModelName { get; set; }
        public string? Sampler { get; set; }
        
        // Seed Range
        public int? MinSeed { get; set; }
        public int? MaxSeed { get; set; }
        
        // Steps Range
        public int? MinSteps { get; set; }
        public int? MaxSteps { get; set; }
        
        // CFG Scale Range
        public float? MinCFGScale { get; set; }
        public float? MaxCFGScale { get; set; }
        
        // File Size Range
        public long? MinFileSize { get; set; }
        public long? MaxFileSize { get; set; }
        
        // Resolution Range
        public int? MinWidth { get; set; }
        public int? MaxWidth { get; set; }
        public int? MinHeight { get; set; }
        public int? MaxHeight { get; set; }
        
        // Metadata Presence Filters
        public bool? HasComfyUIMetadata { get; set; }
        public bool? HasExifData { get; set; }
        public bool? HasCustomMetadata { get; set; }
        
        // LoRA Filters
        public bool? HasLoRA { get; set; }
        public string? LoRAName { get; set; }
        
        // File Type Filters
        public List<string>? FileTypes { get; set; }
        
        // Sorting
        public string? SortBy { get; set; } = "filename";
        public bool SortAscending { get; set; } = true;
        
        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        
        // UI Options
        public bool IncludeThumbnails { get; set; } = true;
        public bool ShowHiddenFiles { get; set; } = true;
        public int MaxResults { get; set; } = 1000;
        
        // Helper Properties
        public bool HasDateRange => StartDate.HasValue || EndDate.HasValue;
        public bool HasSeedRange => MinSeed.HasValue || MaxSeed.HasValue;
        public bool HasStepsRange => MinSteps.HasValue || MaxSteps.HasValue;
        public bool HasCFGScaleRange => MinCFGScale.HasValue || MaxCFGScale.HasValue;
        public bool HasFileSizeRange => MinFileSize.HasValue || MaxFileSize.HasValue;
        public bool HasResolutionRange => MinWidth.HasValue || MaxWidth.HasValue || MinHeight.HasValue || MaxHeight.HasValue;
        public bool HasTextSearch => !string.IsNullOrEmpty(SearchText);
        public bool HasModelFilter => !string.IsNullOrEmpty(ModelName);
        public bool HasSamplerFilter => !string.IsNullOrEmpty(Sampler);
        public bool HasLoRAFilter => HasLoRA.HasValue || !string.IsNullOrEmpty(LoRAName);
        public bool HasFileTypeFilter => FileTypes != null && FileTypes.Count > 0;
        
        /// <summary>
        /// Create a copy of the search criteria
        /// </summary>
        public SearchCriteria Clone()
        {
            return new SearchCriteria
            {
                SearchText = SearchText,
                StartDate = StartDate,
                EndDate = EndDate,
                ModelName = ModelName,
                Sampler = Sampler,
                MinSeed = MinSeed,
                MaxSeed = MaxSeed,
                MinSteps = MinSteps,
                MaxSteps = MaxSteps,
                MinCFGScale = MinCFGScale,
                MaxCFGScale = MaxCFGScale,
                MinFileSize = MinFileSize,
                MaxFileSize = MaxFileSize,
                MinWidth = MinWidth,
                MaxWidth = MaxWidth,
                MinHeight = MinHeight,
                MaxHeight = MaxHeight,
                HasComfyUIMetadata = HasComfyUIMetadata,
                HasExifData = HasExifData,
                HasCustomMetadata = HasCustomMetadata,
                HasLoRA = HasLoRA,
                LoRAName = LoRAName,
                FileTypes = FileTypes != null ? new List<string>(FileTypes) : null,
                SortBy = SortBy,
                SortAscending = SortAscending,
                PageNumber = PageNumber,
                PageSize = PageSize,
                IncludeThumbnails = IncludeThumbnails,
                ShowHiddenFiles = ShowHiddenFiles,
                MaxResults = MaxResults
            };
        }
        
        /// <summary>
        /// Reset all search criteria to default values
        /// </summary>
        public void Reset()
        {
            SearchText = null;
            StartDate = null;
            EndDate = null;
            ModelName = null;
            Sampler = null;
            MinSeed = null;
            MaxSeed = null;
            MinSteps = null;
            MaxSteps = null;
            MinCFGScale = null;
            MaxCFGScale = null;
            MinFileSize = null;
            MaxFileSize = null;
            MinWidth = null;
            MaxWidth = null;
            MinHeight = null;
            MaxHeight = null;
            HasComfyUIMetadata = null;
            HasExifData = null;
            HasCustomMetadata = null;
            HasLoRA = null;
            LoRAName = null;
            FileTypes = null;
            SortBy = "filename";
            SortAscending = true;
            PageNumber = 1;
            PageSize = 50;
        }
        
        /// <summary>
        /// Check if any filters are active
        /// </summary>
        public bool HasActiveFilters()
        {
            return HasTextSearch || HasDateRange || HasModelFilter || HasSamplerFilter ||
                   HasSeedRange || HasStepsRange || HasCFGScaleRange || HasFileSizeRange ||
                   HasResolutionRange || HasComfyUIMetadata.HasValue || HasExifData.HasValue ||
                   HasCustomMetadata.HasValue || HasLoRAFilter || HasFileTypeFilter;
        }
        
        /// <summary>
        /// Get a user-friendly description of the active filters
        /// </summary>
        public string GetFilterDescription()
        {
            var filters = new List<string>();
            
            if (HasTextSearch)
                filters.Add($"Search: {SearchText}");
            
            if (HasDateRange)
            {
                var dateFilter = "Date: ";
                if (StartDate.HasValue && EndDate.HasValue)
                    dateFilter += $"{StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}";
                else if (StartDate.HasValue)
                    dateFilter += $"From {StartDate:yyyy-MM-dd}";
                else if (EndDate.HasValue)
                    dateFilter += $"To {EndDate:yyyy-MM-dd}";
                filters.Add(dateFilter);
            }
            
            if (HasModelFilter)
                filters.Add($"Model: {ModelName}");
            
            if (HasSamplerFilter)
                filters.Add($"Sampler: {Sampler}");
            
            if (HasSeedRange)
            {
                var seedFilter = "Seed: ";
                if (MinSeed.HasValue && MaxSeed.HasValue)
                    seedFilter += $"{MinSeed} to {MaxSeed}";
                else if (MinSeed.HasValue)
                    seedFilter += $"From {MinSeed}";
                else if (MaxSeed.HasValue)
                    seedFilter += $"To {MaxSeed}";
                filters.Add(seedFilter);
            }
            
            if (HasStepsRange)
            {
                var stepsFilter = "Steps: ";
                if (MinSteps.HasValue && MaxSteps.HasValue)
                    stepsFilter += $"{MinSteps} to {MaxSteps}";
                else if (MinSteps.HasValue)
                    stepsFilter += $"From {MinSteps}";
                else if (MaxSteps.HasValue)
                    stepsFilter += $"To {MaxSteps}";
                filters.Add(stepsFilter);
            }
            
            if (HasCFGScaleRange)
            {
                var cfgFilter = "CFG Scale: ";
                if (MinCFGScale.HasValue && MaxCFGScale.HasValue)
                    cfgFilter += $"{MinCFGScale} to {MaxCFGScale}";
                else if (MinCFGScale.HasValue)
                    cfgFilter += $"From {MinCFGScale}";
                else if (MaxCFGScale.HasValue)
                    cfgFilter += $"To {MaxCFGScale}";
                filters.Add(cfgFilter);
            }
            
            if (HasFileSizeRange)
            {
                var sizeFilter = "File Size: ";
                if (MinFileSize.HasValue && MaxFileSize.HasValue)
                    sizeFilter += $"{FormatFileSize(MinFileSize)} to {FormatFileSize(MaxFileSize)}";
                else if (MinFileSize.HasValue)
                    sizeFilter += $"From {FormatFileSize(MinFileSize)}";
                else if (MaxFileSize.HasValue)
                    sizeFilter += $"To {FormatFileSize(MaxFileSize)}";
                filters.Add(sizeFilter);
            }
            
            if (HasComfyUIMetadata.HasValue)
                filters.Add($"ComfyUI: {(HasComfyUIMetadata.Value ? "Yes" : "No")}");
            
            if (HasLoRAFilter)
            {
                if (HasLoRA.HasValue)
                    filters.Add($"LoRA: {(HasLoRA.Value ? "Yes" : "No")}");
                if (!string.IsNullOrEmpty(LoRAName))
                    filters.Add($"LoRA Name: {LoRAName}");
            }
            
            return filters.Count > 0 ? string.Join(" • ", filters) : "No filters active";
        }
        
        private string FormatFileSize(long? bytes)
        {
            if (!bytes.HasValue)
                return string.Empty;
            
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double len = bytes.Value;
            
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            
            return $"{len:0.##} {sizes[order]}";
        }
    }
}