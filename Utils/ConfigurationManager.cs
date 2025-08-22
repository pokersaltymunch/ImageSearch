using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ImageSearch.Utils;

namespace ImageSearch.Utils
{
    /// <summary>
    /// Configuration manager for application settings and preferences
    /// </summary>
    public class ConfigurationManager : IDisposable
    {
        private readonly string _configFilePath;
        private readonly JsonSerializerOptions _jsonOptions;
        private AppConfiguration _configuration;
        private bool _isDisposed = false;
        
        /// <summary>
        /// Event for configuration changes
        /// </summary>
        public event EventHandler<ConfigurationChangedEventArgs>? ConfigurationChanged;
        
        /// <summary>
        /// Get current configuration
        /// </summary>
        public AppConfiguration Configuration => _configuration;
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="configFilePath">Path to configuration file</param>
        public ConfigurationManager(string configFilePath = null)
        {
            _configFilePath = configFilePath ?? GetDefaultConfigFilePath();
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
            
            LoadConfiguration();
            
            Logger.LogInfo("ConfigurationManager initialized", "ConfigurationManager");
        }
        
        /// <summary>
        /// Get default configuration file path
        /// </summary>
        private string GetDefaultConfigFilePath()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var appPath = Path.Combine(appDataPath, "ImageSearch");
            
            if (!Directory.Exists(appPath))
            {
                Directory.CreateDirectory(appPath);
            }
            
            return Path.Combine(appPath, "config.json");
        }
        
        /// <summary>
        /// Load configuration from file
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    var json = File.ReadAllText(_configFilePath);
                    _configuration = JsonSerializer.Deserialize<AppConfiguration>(json, _jsonOptions);
                    
                    Logger.LogInfo("Configuration loaded from file", "ConfigurationManager");
                }
                else
                {
                    _configuration = new AppConfiguration();
                    SaveConfiguration();
                    
                    Logger.LogInfo("Created default configuration", "ConfigurationManager");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "ConfigurationManager");
                _configuration = new AppConfiguration();
                
                // Show error to user
                MessageBox.Show(
                    "Failed to load configuration. Using default settings.",
                    "Configuration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// Save configuration to file
        /// </summary>
        public void SaveConfiguration()
        {
            try
            {
                var json = JsonSerializer.Serialize(_configuration, _jsonOptions);
                File.WriteAllText(_configFilePath, json);
                
                Logger.LogInfo("Configuration saved to file", "ConfigurationManager");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "ConfigurationManager");
                
                // Show error to user
                MessageBox.Show(
                    "Failed to save configuration.",
                    "Configuration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        
        /// <summary>
        /// Update configuration
        /// </summary>
        public void UpdateConfiguration(Action<AppConfiguration> updateAction)
        {
            updateAction?.Invoke(_configuration);
            SaveConfiguration();
            
            OnConfigurationChanged();
        }
        
        /// <summary>
        /// Reset to default configuration
        /// </summary>
        public void ResetToDefaults()
        {
            _configuration = new AppConfiguration();
            SaveConfiguration();
            
            OnConfigurationChanged();
            
            Logger.LogInfo("Configuration reset to defaults", "ConfigurationManager");
        }
        
        /// <summary>
        /// Export configuration
        /// </summary>
        public bool ExportConfiguration(string exportPath)
        {
            try
            {
                var json = JsonSerializer.Serialize(_configuration, _jsonOptions);
                File.WriteAllText(exportPath, json);
                
                Logger.LogInfo($"Configuration exported to: {exportPath}", "ConfigurationManager");
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "ConfigurationManager");
                return false;
            }
        }
        
        /// <summary>
        /// Import configuration
        /// </summary>
        public bool ImportConfiguration(string importPath)
        {
            try
            {
                if (!File.Exists(importPath))
                {
                    Logger.LogWarning($"Configuration file not found: {importPath}", "ConfigurationManager");
                    return false;
                }
                
                var json = File.ReadAllText(importPath);
                var importedConfig = JsonSerializer.Deserialize<AppConfiguration>(json, _jsonOptions);
                
                if (importedConfig != null)
                {
                    _configuration = importedConfig;
                    SaveConfiguration();
                    
                    OnConfigurationChanged();
                    
                    Logger.LogInfo($"Configuration imported from: {importPath}", "ConfigurationManager");
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "ConfigurationManager");
                return false;
            }
        }
        
        /// <summary>
        /// Get thumbnail settings
        /// </summary>
        public ThumbnailSettings GetThumbnailSettings()
        {
            return _configuration.Thumbnails;
        }
        
        /// <summary>
        /// Update thumbnail settings
        /// </summary>
        public void UpdateThumbnailSettings(Action<ThumbnailSettings> updateAction)
        {
            updateAction?.Invoke(_configuration.Thumbnails);
            SaveConfiguration();
            
            OnConfigurationChanged();
        }
        
        /// <summary>
        /// Get search settings
        /// </summary>
        public SearchSettings GetSearchSettings()
        {
            return _configuration.Search;
        }
        
        /// <summary>
        /// Update search settings
        /// </summary>
        public void UpdateSearchSettings(Action<SearchSettings> updateAction)
        {
            updateAction?.Invoke(_configuration.Search);
            SaveConfiguration();
            
            OnConfigurationChanged();
        }
        
        /// <summary>
        /// Get UI settings
        /// </summary>
        public UISettings GetUISettings()
        {
            return _configuration.UI;
        }
        
        /// <summary>
        /// Update UI settings
        /// </summary>
        public void UpdateUISettings(Action<UISettings> updateAction)
        {
            updateAction?.Invoke(_configuration.UI);
            SaveConfiguration();
            
            OnConfigurationChanged();
        }
        
        /// <summary>
        /// Get export settings
        /// </summary>
        public ExportSettings GetExportSettings()
        {
            return _configuration.Export;
        }
        
        /// <summary>
        /// Update export settings
        /// </summary>
        public void UpdateExportSettings(Action<ExportSettings> updateAction)
        {
            updateAction?.Invoke(_configuration.Export);
            SaveConfiguration();
            
            OnConfigurationChanged();
        }
        
        /// <summary>
        /// Raise configuration changed event
        /// </summary>
        private void OnConfigurationChanged()
        {
            ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs
            {
                Configuration = _configuration
            });
        }
        
        /// <summary>
        /// Dispose resources
        /// </summary>
        public void Dispose()
        {
            if (!_isDisposed)
            {
                SaveConfiguration();
                
                _isDisposed = true;
                
                Logger.LogInfo("ConfigurationManager disposed", "ConfigurationManager");
            }
            
            GC.SuppressFinalize(this);
        }
        
        ~ConfigurationManager()
        {
            Dispose();
        }
    }
    
    /// <summary>
    /// Application configuration
    /// </summary>
    public class AppConfiguration
    {
        public AppConfiguration()
        {
            Thumbnails = new ThumbnailSettings();
            Search = new SearchSettings();
            UI = new UISettings();
            Export = new ExportSettings();
            Logging = new LoggingSettings();
            RecentFolders = new List<string>();
            FilterPresets = new Dictionary<string, FilterPreset>();
        }
        
        public ThumbnailSettings Thumbnails { get; set; }
        public SearchSettings Search { get; set; }
        public UISettings UI { get; set; }
        public ExportSettings Export { get; set; }
        public LoggingSettings Logging { get; set; }
        public List<string> RecentFolders { get; set; }
        public Dictionary<string, FilterPreset> FilterPresets { get; set; }
    }
    
    /// <summary>
    /// Thumbnail settings
    /// </summary>
    public class ThumbnailSettings
    {
        public ThumbnailSettings()
        {
            Enabled = true;
            Width = 100;
            Height = 80;
            Quality = 90;
            MaxCacheSize = 100;
            ShowInGrid = true;
            ShowInDetails = true;
            BackgroundColor = Color.White;
        }
        
        public bool Enabled { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Quality { get; set; }
        public int MaxCacheSize { get; set; }
        public bool ShowInGrid { get; set; }
        public bool ShowInDetails { get; set; }
        public string BackgroundColor { get; set; }
    }
    
    /// <summary>
    /// Search settings
    /// </summary>
    public class SearchSettings
    {
        public SearchSettings()
        {
            RealTimeSearch = true;
            SearchDelay = 300;
            SearchInAllFields = true;
            SearchInPrompts = true;
            SearchInModels = true;
            SearchInSamplers = true;
            SearchInSeeds = true;
            SearchInFileNames = true;
            SearchInMetadata = true;
            CaseSensitive = false;
            UseWildcards = true;
            MaxResults = 1000;
        }
        
        public bool RealTimeSearch { get; set; }
        public int SearchDelay { get; set; }
        public bool SearchInAllFields { get; set; }
        public bool SearchInPrompts { get; set; }
        public bool SearchInModels { get; set; }
        public bool SearchInSamplers { get; set; }
        public bool SearchInSeeds { get; set; }
        public bool SearchInFileNames { get; set; }
        public bool SearchInMetadata { get; set; }
        public bool CaseSensitive { get; set; }
        public bool UseWildcards { get; set; }
        public int MaxResults { get; set; }
    }
    
    /// <summary>
    /// UI settings
    /// </summary>
    public class UISettings
    {
        public UISettings()
        {
            Theme = "Light";
            Language = "en-US";
            WindowState = "Normal";
            WindowSize = new Size(1200, 800);
            WindowLocation = new Point(100, 100);
            SplitterDistance = 300;
            ShowStatusBar = true;
            ShowToolBar = true;
            ShowMenuBar = true;
            ShowGridLines = true;
            ShowRowHeaders = false;
            AutoSizeColumnsMode = "Fill";
            Font = new Font("Segoe UI", 9F);
            GridFont = new Font("Segoe UI", 9F);
            DetailFont = new Font("Segoe UI", 9F);
        }
        
        public string Theme { get; set; }
        public string Language { get; set; }
        public string WindowState { get; set; }
        public Size WindowSize { get; set; }
        public Point WindowLocation { get; set; }
        public int SplitterDistance { get; set; }
        public bool ShowStatusBar { get; set; }
        public bool ShowToolBar { get; set; }
        public bool ShowMenuBar { get; set; }
        public bool ShowGridLines { get; set; }
        public bool ShowRowHeaders { get; set; }
        public string AutoSizeColumnsMode { get; set; }
        public Font Font { get; set; }
        public Font GridFont { get; set; }
        public Font DetailFont { get; set; }
    }
    
    /// <summary>
    /// Export settings
    /// </summary>
    public class ExportSettings
    {
        public ExportSettings()
        {
            DefaultFormat = "JSON";
            IncludeThumbnails = false;
            IncludeFullMetadata = true;
            IncludeComfyUI = true;
            IncludeEXIF = true;
            IncludeCustom = true;
            ExportPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            OverwriteExisting = false;
            OpenAfterExport = false;
        }
        
        public string DefaultFormat { get; set; }
        public bool IncludeThumbnails { get; set; }
        public bool IncludeFullMetadata { get; set; }
        public bool IncludeComfyUI { get; set; }
        public bool IncludeEXIF { get; set; }
        public bool IncludeCustom { get; set; }
        public string ExportPath { get; set; }
        public bool OverwriteExisting { get; set; }
        public bool OpenAfterExport { get; set; }
    }
    
    /// <summary>
    /// Logging settings
    /// </summary>
    public class LoggingSettings
    {
        public LoggingSettings()
        {
            Enabled = true;
            LogLevel = "Info";
            LogFilePath = null;
            MaxLogSize = 10;
            MaxLogFiles = 5;
            LogToConsole = false;
            LogToFile = true;
            LogToEventLog = false;
        }
        
        public bool Enabled { get; set; }
        public string LogLevel { get; set; }
        public string LogFilePath { get; set; }
        public int MaxLogSize { get; set; }
        public int MaxLogFiles { get; set; }
        public bool LogToConsole { get; set; }
        public bool LogToFile { get; set; }
        public bool LogToEventLog { get; set; }
    }
    
    /// <summary>
    /// Filter preset
    /// </summary>
    public class FilterPreset
    {
        public FilterPreset()
        {
            Name = "New Preset";
            Description = string.Empty;
            SearchText = string.Empty;
            DateFrom = null;
            DateTo = null;
            ModelName = string.Empty;
            Sampler = string.Empty;
            SeedFrom = null;
            SeedTo = null;
            IncludeComfyUI = false;
            IncludeEXIF = false;
            IncludeCustom = false;
        }
        
        public string Name { get; set; }
        public string Description { get; set; }
        public string SearchText { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string ModelName { get; set; }
        public string Sampler { get; set; }
        public int? SeedFrom { get; set; }
        public int? SeedTo { get; set; }
        public bool IncludeComfyUI { get; set; }
        public bool IncludeEXIF { get; set; }
        public bool IncludeCustom { get; set; }
    }
    
    /// <summary>
    /// Configuration changed event arguments
    /// </summary>
    public class ConfigurationChangedEventArgs : EventArgs
    {
        public AppConfiguration Configuration { get; set; }
    }
}