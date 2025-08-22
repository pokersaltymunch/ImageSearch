using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ImageSearch.Models;

namespace ImageSearch.UI.Controls
{
    /// <summary>
    /// Detail view with TabControl for organized metadata display
    /// </summary>
    public partial class DetailView : UserControl
    {
        private ImageMetadata? _currentMetadata;
        private bool _isInitialized = false;
        
        public event EventHandler? MetadataChanged;
        public event EventHandler? OpenFileRequested;
        public event EventHandler? ExportMetadataRequested;
        
        public DetailView()
        {
            InitializeComponent();
            InitializeTabControl();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Setup main layout
            this.Dock = DockStyle.Fill;
            this.BackColor = SystemColors.Window;
            
            // Create main layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            
            // Row 0: Header with image preview
            var headerPanel = CreateHeaderPanel();
            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            
            // Row 1: Tab control for metadata
            _metadataTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            
            mainLayout.Controls.Add(_metadataTabControl, 0, 1);
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            
            this.Controls.Add(mainLayout);
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        
        private Panel CreateHeaderPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = SystemColors.Control
            };
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };
            
            // Image preview
            _imagePreview = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 200,
                Height = 200,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray
            };
            
            // Metadata summary
            var summaryPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            
            var summaryLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6
            };
            
            // Summary labels
            _fileNameLabel = new Label
            {
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };
            
            _filePathLabel = new Label
            {
                AutoSize = true,
                ForeColor = Color.Blue
            };
            
            _fileSizeLabel = new Label
            {
                AutoSize = true
            };
            
            _dateLabel = new Label
            {
                AutoSize = true
            };
            
            _resolutionLabel = new Label
            {
                AutoSize = true
            };
            
            _modelLabel = new Label
            {
                AutoSize = true
            };
            
            summaryLayout.Controls.Add(new Label { Text = "File:", Anchor = AnchorStyles.Left }, 0, 0);
            summaryLayout.Controls.Add(_fileNameLabel, 1, 0);
            summaryLayout.Controls.Add(new Label { Text = "Path:", Anchor = AnchorStyles.Left }, 0, 1);
            summaryLayout.Controls.Add(_filePathLabel, 1, 1);
            summaryLayout.Controls.Add(new Label { Text = "Size:", Anchor = AnchorStyles.Left }, 0, 2);
            summaryLayout.Controls.Add(_fileSizeLabel, 1, 2);
            summaryLayout.Controls.Add(new Label { Text = "Date:", Anchor = AnchorStyles.Left }, 0, 3);
            summaryLayout.Controls.Add(_dateLabel, 1, 3);
            summaryLayout.Controls.Add(new Label { Text = "Resolution:", Anchor = AnchorStyles.Left }, 0, 4);
            summaryLayout.Controls.Add(_resolutionLabel, 1, 4);
            summaryLayout.Controls.Add(new Label { Text = "Model:", Anchor = AnchorStyles.Left }, 0, 5);
            summaryLayout.Controls.Add(_modelLabel, 1, 5);
            
            summaryPanel.Controls.Add(summaryLayout);
            
            // Action buttons
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10)
            };
            
            _openButton = new Button
            {
                Text = "Open File",
                Width = 100
            };
            
            _exportButton = new Button
            {
                Text = "Export",
                Width = 100
            };
            
            _closeButton = new Button
            {
                Text = "Close",
                Width = 80
            };
            
            buttonPanel.Controls.Add(_openButton);
            buttonPanel.Controls.Add(_exportButton);
            buttonPanel.Controls.Add(_closeButton);
            
            // Add to main layout
            layout.Controls.Add(_imagePreview, 0, 0);
            layout.SetColumnSpan(summaryPanel, 2);
            layout.Controls.Add(summaryPanel, 1, 0);
            layout.SetRowSpan(buttonPanel, 2);
            layout.Controls.Add(buttonPanel, 2, 0);
            layout.SetRowSpan(buttonPanel, 2);
            
            panel.Controls.Add(layout);
            
            // Subscribe to button events
            _openButton.Click += OpenButton_Click;
            _exportButton.Click += ExportButton_Click;
            _closeButton.Click += CloseButton_Click;
            
            return panel;
        }
        
        private void InitializeTabControl()
        {
            // Create tabs
            var generalTab = CreateGeneralTab();
            var comfyUITab = CreateComfyUITab();
            var exifTab = CreateExifTab();
            var customTab = CreateCustomTab();
            var workflowTab = CreateWorkflowTab();
            
            _metadataTabControl.TabPages.Add(generalTab);
            _metadataTabControl.TabPages.Add(comfyUITab);
            _metadataTabControl.TabPages.Add(exifTab);
            _metadataTabControl.TabPages.Add(customTab);
            _metadataTabControl.TabPages.Add(workflowTab);
        }
        
        private TabPage CreateGeneralTab()
        {
            var tabPage = new TabPage("General");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            
            var propertyGrid = new PropertyGrid
            {
                Dock = DockStyle.Fill,
                View = PropertyViewType.Alphabetical,
                BackColor = SystemColors.Window
            };
            
            layout.Controls.Add(propertyGrid, 0, 0);
            tabPage.Controls.Add(layout);
            
            _generalPropertyGrid = propertyGrid;
            
            return tabPage;
        }
        
        private TabPage CreateComfyUITab()
        {
            var tabPage = new TabPage("ComfyUI");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            
            // Prompt section
            var promptPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var promptLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            
            var promptLabel = new Label
            {
                Text = "Prompt:",
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };
            
            _promptTextBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Height = 100
            };
            
            promptLayout.Controls.Add(promptLabel, 0, 0);
            promptLayout.Controls.Add(_promptTextBox, 0, 1);
            promptPanel.Controls.Add(promptLayout);
            
            // Settings section
            var settingsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var settingsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6
            };
            
            settingsLayout.Controls.Add(new Label { Text = "Sampler:", Anchor = AnchorStyles.Left }, 0, 0);
            _samplerLabel = new Label { AutoSize = true };
            settingsLayout.Controls.Add(_samplerLabel, 1, 0);
            
            settingsLayout.Controls.Add(new Label { Text = "Seed:", Anchor = AnchorStyles.Left }, 0, 1);
            _seedLabel = new Label { AutoSize = true };
            settingsLayout.Controls.Add(_seedLabel, 1, 1);
            
            settingsLayout.Controls.Add(new Label { Text = "Steps:", Anchor = AnchorStyles.Left }, 0, 2);
            _stepsLabel = new Label { AutoSize = true };
            settingsLayout.Controls.Add(_stepsLabel, 1, 2);
            
            settingsLayout.Controls.Add(new Label { Text = "CFG Scale:", Anchor = AnchorStyles.Left }, 0, 3);
            _cfgScaleLabel = new Label { AutoSize = true };
            settingsLayout.Controls.Add(_cfgScaleLabel, 1, 3);
            
            settingsLayout.Controls.Add(new Label { Text = "Denoise:", Anchor = AnchorStyles.Left }, 0, 4);
            _denoiseLabel = new Label { AutoSize = true };
            settingsLayout.Controls.Add(_denoiseLabel, 1, 4);
            
            settingsLayout.Controls.Add(new Label { Text = "VAE:", Anchor = AnchorStyles.Left }, 0, 5);
            _vaeLabel = new Label { AutoSize = true };
            settingsLayout.Controls.Add(_vaeLabel, 1, 5);
            
            settingsPanel.Controls.Add(settingsLayout);
            
            // LoRA section
            var loraPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var loraLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            
            var loraLabel = new Label
            {
                Text = "LoRAs:",
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };
            
            _loraListBox = new ListBox
            {
                Height = 80
            };
            
            loraLayout.Controls.Add(loraLabel, 0, 0);
            loraLayout.Controls.Add(_loraListBox, 0, 1);
            loraPanel.Controls.Add(loraLayout);
            
            layout.Controls.Add(promptPanel, 0, 0);
            layout.Controls.Add(settingsPanel, 0, 1);
            layout.SetRowSpan(loraPanel, 2);
            layout.Controls.Add(loraPanel, 1, 0);
            
            tabPage.Controls.Add(layout);
            
            return tabPage;
        }
        
        private TabPage CreateExifTab()
        {
            var tabPage = new TabPage("EXIF");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            
            var propertyGrid = new PropertyGrid
            {
                Dock = DockStyle.Fill,
                View = PropertyViewType.Alphabetical,
                BackColor = SystemColors.Window
            };
            
            layout.Controls.Add(propertyGrid, 0, 0);
            tabPage.Controls.Add(layout);
            
            _exifPropertyGrid = propertyGrid;
            
            return tabPage;
        }
        
        private TabPage CreateCustomTab()
        {
            var tabPage = new TabPage("Custom");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            
            // JSON section
            var jsonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var jsonLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            
            var jsonLabel = new Label
            {
                Text = "Custom JSON:",
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };
            
            _jsonTextBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Height = 150
            };
            
            jsonLayout.Controls.Add(jsonLabel, 0, 0);
            jsonLayout.Controls.Add(_jsonTextBox, 0, 1);
            jsonPanel.Controls.Add(jsonLayout);
            
            // Additional metadata section
            var additionalPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var additionalLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            
            var additionalLabel = new Label
            {
                Text = "Additional Metadata:",
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };
            
            _additionalPropertyGrid = new PropertyGrid
            {
                Dock = DockStyle.Fill,
                View = PropertyViewType.Alphabetical,
                BackColor = SystemColors.Window
            };
            
            additionalLayout.Controls.Add(additionalLabel, 0, 0);
            additionalLayout.Controls.Add(_additionalPropertyGrid, 1, 0);
            additionalPanel.Controls.Add(additionalLayout);
            
            layout.Controls.Add(jsonPanel, 0, 0);
            layout.Controls.Add(additionalPanel, 0, 1);
            tabPage.Controls.Add(layout);
            
            return tabPage;
        }
        
        private TabPage CreateWorkflowTab()
        {
            var tabPage = new TabPage("Workflow");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                Padding = new Padding(10)
            };
            
            var propertyGrid = new PropertyGrid
            {
                Dock = DockStyle.Fill,
                View = PropertyViewType.Alphabetical,
                BackColor = SystemColors.Window
            };
            
            layout.Controls.Add(propertyGrid, 0, 0);
            tabPage.Controls.Add(layout);
            
            _workflowPropertyGrid = propertyGrid;
            
            return tabPage;
        }
        
        /// <summary>
        /// Set the metadata to display
        /// </summary>
        public void SetMetadata(ImageMetadata metadata)
        {
            _currentMetadata = metadata;
            
            if (metadata == null)
            {
                ClearDisplay();
                return;
            }
            
            UpdateHeaderDisplay(metadata);
            UpdateGeneralTab(metadata);
            UpdateComfyUITab(metadata);
            UpdateExifTab(metadata);
            UpdateCustomTab(metadata);
            UpdateWorkflowTab(metadata);
            
            MetadataChanged?.Invoke(this, EventArgs.Empty);
        }
        
        /// <summary>
        /// Clear the display
        /// </summary>
        private void ClearDisplay()
        {
            _imagePreview.Image = null;
            _fileNameLabel.Text = string.Empty;
            _filePathLabel.Text = string.Empty;
            _fileSizeLabel.Text = string.Empty;
            _dateLabel.Text = string.Empty;
            _resolutionLabel.Text = string.Empty;
            _modelLabel.Text = string.Empty;
            
            _promptTextBox.Text = string.Empty;
            _samplerLabel.Text = string.Empty;
            _seedLabel.Text = string.Empty;
            _stepsLabel.Text = string.Empty;
            _cfgScaleLabel.Text = string.Empty;
            _denoiseLabel.Text = string.Empty;
            _vaeLabel.Text = string.Empty;
            _loraListBox.Items.Clear();
            
            _jsonTextBox.Text = string.Empty;
            
            if (_generalPropertyGrid != null)
                _generalPropertyGrid.SelectedObject = null;
            if (_exifPropertyGrid != null)
                _exifPropertyGrid.SelectedObject = null;
            if (_additionalPropertyGrid != null)
                _additionalPropertyGrid.SelectedObject = null;
            if (_workflowPropertyGrid != null)
                _workflowPropertyGrid.SelectedObject = null;
        }
        
        /// <summary>
        /// Update header display
        /// </summary>
        private void UpdateHeaderDisplay(ImageMetadata metadata)
        {
            _fileNameLabel.Text = metadata.FileName;
            _filePathLabel.Text = metadata.FilePath;
            _fileSizeLabel.Text = metadata.FileSizeFormatted;
            _dateLabel.Text = metadata.DateTakenFormatted ?? "Unknown";
            _resolutionLabel.Text = metadata.Resolution ?? "Unknown";
            _modelLabel.Text = metadata.ModelName ?? "Unknown";
            
            // Load image preview
            if (metadata.Thumbnail != null)
            {
                _imagePreview.Image = metadata.Thumbnail;
            }
            else
            {
                _imagePreview.Image = null;
            }
        }
        
        /// <summary>
        /// Update general tab
        /// </summary>
        private void UpdateGeneralTab(ImageMetadata metadata)
        {
            if (_generalPropertyGrid != null)
            {
                var displayObject = new
                {
                    metadata.FileName,
                    metadata.FilePath,
                    metadata.FileSize,
                    metadata.FileSizeFormatted,
                    metadata.FileDate,
                    metadata.DateTaken,
                    metadata.DateTakenFormatted,
                    metadata.Width,
                    metadata.Height,
                    metadata.Resolution,
                    metadata.Software,
                    metadata.HasComfyUIMetadata,
                    metadata.HasExifData,
                    metadata.HasCustomMetadata
                };
                
                _generalPropertyGrid.SelectedObject = displayObject;
            }
        }
        
        /// <summary>
        /// Update ComfyUI tab
        /// </summary>
        private void UpdateComfyUITab(ImageMetadata metadata)
        {
            _promptTextBox.Text = metadata.Prompt ?? string.Empty;
            _samplerLabel.Text = metadata.Sampler ?? "Unknown";
            _seedLabel.Text = metadata.SeedFormatted ?? "Unknown";
            _stepsLabel.Text = metadata.Steps?.ToString() ?? "Unknown";
            _cfgScaleLabel.Text = metadata.CFGScale?.ToString() ?? "Unknown";
            _denoiseLabel.Text = metadata.Denoise ?? "Unknown";
            _vaeLabel.Text = metadata.VAE ?? "Unknown";
            
            _loraListBox.Items.Clear();
            foreach (var lora in metadata.LoRAs)
            {
                _loraListBox.Items.Add(lora);
            }
        }
        
        /// <summary>
        /// Update EXIF tab
        /// </summary>
        private void UpdateExifTab(ImageMetadata metadata)
        {
            if (_exifPropertyGrid != null)
            {
                var displayObject = new
                {
                    metadata.CameraModel,
                    metadata.Make,
                    metadata.LensModel,
                    metadata.FocalLength,
                    metadata.Aperture,
                    metadata.Iso,
                    metadata.ExposureTime,
                    metadata.Latitude,
                    metadata.Longitude
                };
                
                _exifPropertyGrid.SelectedObject = displayObject;
            }
        }
        
        /// <summary>
        /// Update custom tab
        /// </summary>
        private void UpdateCustomTab(ImageMetadata metadata)
        {
            _jsonTextBox.Text = metadata.CustomJson ?? string.Empty;
            
            if (_additionalPropertyGrid != null)
            {
                _additionalPropertyGrid.SelectedObject = metadata.AdditionalMetadata;
            }
        }
        
        /// <summary>
        /// Update workflow tab
        /// </summary>
        private void UpdateWorkflowTab(ImageMetadata metadata)
        {
            if (_workflowPropertyGrid != null)
            {
                _workflowPropertyGrid.SelectedObject = metadata.Workflow;
            }
        }
        
        /// <summary>
        /// Handle open button click
        /// </summary>
        private void OpenButton_Click(object sender, EventArgs e)
        {
            if (_currentMetadata != null)
            {
                OpenFileRequested?.Invoke(this, new ImageSelectedEventArgs(_currentMetadata));
            }
        }
        
        /// <summary>
        /// Handle export button click
        /// </summary>
        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (_currentMetadata != null)
            {
                ExportMetadataRequested?.Invoke(this, new ImageSelectedEventArgs(_currentMetadata));
            }
        }
        
        /// <summary>
        /// Handle close button click
        /// </summary>
        private void CloseButton_Click(object sender, EventArgs e)
        {
            SetMetadata(null);
        }
        
        /// <summary>
        /// Export metadata to file
        /// </summary>
        public void ExportMetadata(string filePath)
        {
            if (_currentMetadata == null)
                return;
            
            try
            {
                var exportData = new
                {
                    File = new
                    {
                        _currentMetadata.FileName,
                        _currentMetadata.FilePath,
                        _currentMetadata.FileSize,
                        _currentMetadata.FileSizeFormatted,
                        _currentMetadata.FileDate,
                        _currentMetadata.DateTaken,
                        _currentMetadata.DateTakenFormatted,
                        _currentMetadata.Width,
                        _currentMetadata.Height,
                        _currentMetadata.Resolution
                    },
                    EXIF = new
                    {
                        _currentMetadata.CameraModel,
                        _currentMetadata.Make,
                        _currentMetadata.LensModel,
                        _currentMetadata.FocalLength,
                        _currentMetadata.Aperture,
                        _currentMetadata.Iso,
                        _currentMetadata.ExposureTime,
                        _currentMetadata.Latitude,
                        _currentMetadata.Longitude
                    },
                    ComfyUI = new
                    {
                        _currentMetadata.Prompt,
                        _currentMetadata.ModelName,
                        _currentMetadata.Sampler,
                        _currentMetadata.Seed,
                        _currentMetadata.SeedFormatted,
                        _currentMetadata.Steps,
                        _currentMetadata.CFGScale,
                        _currentMetadata.Denoise,
                        _currentMetadata.VAE,
                        LoRAs = _currentMetadata.LoRAs.ToArray(),
                        Workflow = _currentMetadata.Workflow
                    },
                    Custom = new
                    {
                        _currentMetadata.CustomJson,
                        AdditionalMetadata = _currentMetadata.AdditionalMetadata
                    }
                };
                
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(exportData, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting metadata: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        // UI Controls
        private PictureBox _imagePreview;
        private Label _fileNameLabel;
        private Label _filePathLabel;
        private Label _fileSizeLabel;
        private Label _dateLabel;
        private Label _resolutionLabel;
        private Label _modelLabel;
        private Button _openButton;
        private Button _exportButton;
        private Button _closeButton;
        private TabControl _metadataTabControl;
        private PropertyGrid _generalPropertyGrid;
        private PropertyGrid _exifPropertyGrid;
        private PropertyGrid _additionalPropertyGrid;
        private PropertyGrid _workflowPropertyGrid;
        private TextBox _promptTextBox;
        private Label _samplerLabel;
        private Label _seedLabel;
        private Label _stepsLabel;
        private Label _cfgScaleLabel;
        private Label _denoiseLabel;
        private Label _vaeLabel;
        private ListBox _loraListBox;
        private TextBox _jsonTextBox;
    }
}