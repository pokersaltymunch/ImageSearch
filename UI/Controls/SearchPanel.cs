using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ImageSearch.Models;
using ImageSearch.Services;

namespace ImageSearch.UI.Controls
{
    /// <summary>
    /// Search panel with text input and filter controls
    /// </summary>
    public partial class SearchPanel : UserControl
    {
        private readonly MetadataCollectionManager _metadataManager;
        private readonly FilterService _filterService;
        private SearchCriteria _currentCriteria = new SearchCriteria();
        private Timer _searchTimer = new Timer();
        private bool _isInitialized = false;
        
        public event EventHandler<SearchCriteriaChangedEventArgs>? CriteriaChanged;
        public event EventHandler? SearchRequested;
        
        public SearchCriteria CurrentCriteria => _currentCriteria.Clone();
        
        public SearchPanel(MetadataCollectionManager metadataManager, FilterService filterService)
        {
            _metadataManager = metadataManager ?? throw new ArgumentNullException(nameof(metadataManager));
            _filterService = filterService ?? throw new ArgumentNullException(nameof(filterService));
            
            InitializeComponent();
            InitializeTimer();
            SubscribeToEvents();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Setup main layout
            this.Dock = DockStyle.Fill;
            this.BackColor = SystemColors.Control;
            
            // Create main layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            
            // Row 0: Folder selection
            var folderPanel = CreateFolderSelectionPanel();
            mainLayout.Controls.Add(folderPanel, 0, 0);
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            
            // Row 1: Search controls
            var searchPanel = CreateSearchControlsPanel();
            mainLayout.Controls.Add(searchPanel, 0, 1);
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            
            // Row 2: Filter controls
            var filterPanel = CreateFilterControlsPanel();
            mainLayout.Controls.Add(filterPanel, 0, 2);
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            
            this.Controls.Add(mainLayout);
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        
        private Panel CreateFolderSelectionPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BackColor = SystemColors.Window
            };
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            
            // Folder path label
            var folderLabel = new Label
            {
                Text = "Folder:",
                TextAlign = ContentAlignment.MiddleLeft,
                Width = 60,
                Anchor = AnchorStyles.Left
            };
            
            // Folder path text box
            _folderPathTextBox = new TextBox
            {
                ReadOnly = true,
                Width = 200,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            
            // Browse button
            _browseButton = new Button
            {
                Text = "Browse...",
                Width = 80,
                Anchor = AnchorStyles.Right
            };
            
            layout.Controls.Add(folderLabel, 0, 0);
            layout.Controls.Add(_folderPathTextBox, 1, 0);
            layout.Controls.Add(_browseButton, 2, 0);
            
            panel.Controls.Add(layout);
            
            return panel;
        }
        
        private Panel CreateSearchControlsPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BackColor = SystemColors.Window
            };
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1
            };
            
            // Search text label
            var searchLabel = new Label
            {
                Text = "Search:",
                TextAlign = ContentAlignment.MiddleLeft,
                Width = 60,
                Anchor = AnchorStyles.Left
            };
            
            // Search text box
            _searchTextBox = new TextBox
            {
                Width = 200,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            
            // Search button
            _searchButton = new Button
            {
                Text = "Search",
                Width = 80,
                Anchor = AnchorStyles.Right
            };
            
            // Clear button
            _clearButton = new Button
            {
                Text = "Clear",
                Width = 80,
                Anchor = AnchorStyles.Right
            };
            
            layout.Controls.Add(searchLabel, 0, 0);
            layout.Controls.Add(_searchTextBox, 1, 0);
            layout.Controls.Add(_searchButton, 2, 0);
            layout.Controls.Add(_clearButton, 3, 0);
            
            panel.Controls.Add(layout);
            
            return panel;
        }
        
        private Panel CreateFilterControlsPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BackColor = SystemColors.Window
            };
            
            // Create tab control for different filter categories
            _filterTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            
            // Create tabs
            var basicTab = CreateBasicFiltersTab();
            var advancedTab = CreateAdvancedFiltersTab();
            var metadataTab = CreateMetadataFiltersTab();
            
            _filterTabControl.TabPages.Add(basicTab);
            _filterTabControl.TabPages.Add(advancedTab);
            _filterTabControl.TabPages.Add(metadataTab);
            
            panel.Controls.Add(_filterTabControl);
            
            return panel;
        }
        
        private TabPage CreateBasicFiltersTab()
        {
            var tabPage = new TabPage("Basic");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                Padding = new Padding(10)
            };
            
            // Model filter
            layout.Controls.Add(new Label { Text = "Model:", Anchor = AnchorStyles.Left }, 0, 0);
            _modelComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            layout.Controls.Add(_modelComboBox, 1, 0);
            
            // Sampler filter
            layout.Controls.Add(new Label { Text = "Sampler:", Anchor = AnchorStyles.Left }, 0, 1);
            _samplerComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            layout.Controls.Add(_samplerComboBox, 1, 1);
            
            // Date range
            layout.Controls.Add(new Label { Text = "Date Range:", Anchor = AnchorStyles.Left }, 0, 2);
            var datePanel = new Panel { Dock = DockStyle.Fill };
            var dateLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _startDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 120
            };
            _endDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 120
            };
            
            dateLayout.Controls.Add(_startDatePicker);
            dateLayout.Controls.Add(new Label { Text = " to " });
            dateLayout.Controls.Add(_endDatePicker);
            datePanel.Controls.Add(dateLayout);
            layout.Controls.Add(datePanel, 1, 2);
            
            // Seed range
            layout.Controls.Add(new Label { Text = "Seed Range:", Anchor = AnchorStyles.Left }, 0, 3);
            var seedPanel = new Panel { Dock = DockStyle.Fill };
            var seedLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _minSeedTextBox = new TextBox { Width = 60 };
            _maxSeedTextBox = new TextBox { Width = 60 };
            
            seedLayout.Controls.Add(_minSeedTextBox);
            seedLayout.Controls.Add(new Label { Text = " to " });
            seedLayout.Controls.Add(_maxSeedTextBox);
            seedPanel.Controls.Add(seedLayout);
            layout.Controls.Add(seedPanel, 1, 3);
            
            // Steps range
            layout.Controls.Add(new Label { Text = "Steps Range:", Anchor = AnchorStyles.Left }, 0, 4);
            var stepsPanel = new Panel { Dock = DockStyle.Fill };
            var stepsLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _minStepsTextBox = new TextBox { Width = 60 };
            _maxStepsTextBox = new TextBox { Width = 60 };
            
            stepsLayout.Controls.Add(_minStepsTextBox);
            stepsLayout.Controls.Add(new Label { Text = " to " });
            stepsLayout.Controls.Add(_maxStepsTextBox);
            stepsPanel.Controls.Add(stepsLayout);
            layout.Controls.Add(stepsPanel, 1, 4);
            
            // CFG Scale range
            layout.Controls.Add(new Label { Text = "CFG Scale:", Anchor = AnchorStyles.Left }, 0, 5);
            var cfgPanel = new Panel { Dock = DockStyle.Fill };
            var cfgLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _minCFGTextBox = new TextBox { Width = 60 };
            _maxCFGTextBox = new TextBox { Width = 60 };
            
            cfgLayout.Controls.Add(_minCFGTextBox);
            cfgLayout.Controls.Add(new Label { Text = " to " });
            cfgLayout.Controls.Add(_maxCFGTextBox);
            cfgPanel.Controls.Add(cfgLayout);
            layout.Controls.Add(cfgPanel, 1, 5);
            
            tabPage.Controls.Add(layout);
            
            return tabPage;
        }
        
        private TabPage CreateAdvancedFiltersTab()
        {
            var tabPage = new TabPage("Advanced");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(10)
            };
            
            // File size range
            layout.Controls.Add(new Label { Text = "File Size:", Anchor = AnchorStyles.Left }, 0, 0);
            var sizePanel = new Panel { Dock = DockStyle.Fill };
            var sizeLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _minSizeTextBox = new TextBox { Width = 80 };
            _maxSizeTextBox = new TextBox { Width = 80 };
            
            sizeLayout.Controls.Add(_minSizeTextBox);
            sizeLayout.Controls.Add(new Label { Text = " to " });
            sizeLayout.Controls.Add(_maxSizeTextBox);
            sizePanel.Controls.Add(sizeLayout);
            layout.Controls.Add(sizePanel, 1, 0);
            
            // Resolution range
            layout.Controls.Add(new Label { Text = "Resolution:", Anchor = AnchorStyles.Left }, 0, 1);
            var resolutionPanel = new Panel { Dock = DockStyle.Fill };
            var resolutionLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _minWidthTextBox = new TextBox { Width = 60 };
            _maxWidthTextBox = new TextBox { Width = 60 };
            _minHeightTextBox = new TextBox { Width = 60 };
            _maxHeightTextBox = new TextBox { Width = 60 };
            
            resolutionLayout.Controls.Add(_minWidthTextBox);
            resolutionLayout.Controls.Add(new Label { Text = "x" });
            resolutionLayout.Controls.Add(_minHeightTextBox);
            resolutionLayout.Controls.Add(new Label { Text = " to " });
            resolutionLayout.Controls.Add(_maxWidthTextBox);
            resolutionLayout.Controls.Add(new Label { Text = "x" });
            resolutionLayout.Controls.Add(_maxHeightTextBox);
            resolutionPanel.Controls.Add(resolutionLayout);
            layout.Controls.Add(resolutionPanel, 1, 1);
            
            // File types
            layout.Controls.Add(new Label { Text = "File Types:", Anchor = AnchorStyles.Left }, 0, 2);
            _fileTypesCheckListBox = new CheckListBox
            {
                Dock = DockStyle.Fill,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            layout.Controls.Add(_fileTypesCheckListBox, 1, 2);
            
            // Metadata presence
            layout.Controls.Add(new Label { Text = "Metadata:", Anchor = AnchorStyles.Left }, 0, 3);
            var metadataPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _hasComfyUICheckBox = new CheckBox { Text = "ComfyUI", AutoSize = true };
            _hasExifCheckBox = new CheckBox { Text = "EXIF", AutoSize = true };
            _hasCustomCheckBox = new CheckBox { Text = "Custom", AutoSize = true };
            _hasLoRACheckBox = new CheckBox { Text = "LoRA", AutoSize = true };
            
            metadataPanel.Controls.Add(_hasComfyUICheckBox);
            metadataPanel.Controls.Add(_hasExifCheckBox);
            metadataPanel.Controls.Add(_hasCustomCheckBox);
            metadataPanel.Controls.Add(_hasLoRACheckBox);
            layout.Controls.Add(metadataPanel, 1, 3);
            
            tabPage.Controls.Add(layout);
            
            return tabPage;
        }
        
        private TabPage CreateMetadataFiltersTab()
        {
            var tabPage = new TabPage("Metadata");
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(10)
            };
            
            // LoRA filter
            layout.Controls.Add(new Label { Text = "LoRA:", Anchor = AnchorStyles.Left }, 0, 0);
            var loraPanel = new Panel { Dock = DockStyle.Fill };
            var loraLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _hasLoRARadioButton = new RadioButton { Text = "Has LoRA", AutoSize = true, GroupName = "LoRA" };
            _noLoRARadioButton = new RadioButton { Text = "No LoRA", AutoSize = true, GroupName = "LoRA" };
            _loraNameTextBox = new TextBox { Width = 150 };
            
            loraLayout.Controls.Add(_hasLoRARadioButton);
            loraLayout.Controls.Add(_noLoRARadioButton);
            loraLayout.Controls.Add(new Label { Text = "Name:" });
            loraLayout.Controls.Add(_loraNameTextBox);
            loraPanel.Controls.Add(loraLayout);
            layout.Controls.Add(loraPanel, 1, 0);
            
            // Sorting options
            layout.Controls.Add(new Label { Text = "Sort By:", Anchor = AnchorStyles.Left }, 0, 1);
            var sortPanel = new Panel { Dock = DockStyle.Fill };
            var sortLayout = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _sortComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 120
            };
            _sortAscendingCheckBox = new CheckBox { Text = "Ascending", AutoSize = true };
            
            sortLayout.Items.AddRange(new object[] { "Filename", "Date", "FileSize", "Model", "Sampler", "Seed", "Steps", "CFGScale", "Width", "Height", "Resolution", "Prompt", "LoRAs" });
            sortLayout.Controls.Add(_sortComboBox);
            sortLayout.Controls.Add(_sortAscendingCheckBox);
            sortPanel.Controls.Add(sortLayout);
            layout.Controls.Add(sortPanel, 1, 1);
            
            // Options
            layout.Controls.Add(new Label { Text = "Options:", Anchor = AnchorStyles.Left }, 0, 2);
            var optionsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
            
            _includeThumbnailsCheckBox = new CheckBox { Text = "Include Thumbnails", AutoSize = true, Checked = true };
            _showHiddenFilesCheckBox = new CheckBox { Text = "Show Hidden Files", AutoSize = true, Checked = true };
            _maxResultsTextBox = new TextBox { Width = 60 };
            
            optionsPanel.Controls.Add(_includeThumbnailsCheckBox);
            optionsPanel.Controls.Add(_showHiddenFilesCheckBox);
            optionsPanel.Controls.Add(new Label { Text = "Max Results:" });
            optionsPanel.Controls.Add(_maxResultsTextBox);
            layout.Controls.Add(optionsPanel, 1, 2);
            
            tabPage.Controls.Add(layout);
            
            return tabPage;
        }
        
        private void InitializeTimer()
        {
            _searchTimer.Interval = 500; // 500ms delay
            _searchTimer.Tick += (sender, e) =>
            {
                _searchTimer.Stop();
                CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
            };
        }
        
        private void SubscribeToEvents()
        {
            // Browse button
            _browseButton.Click += BrowseButton_Click;
            
            // Search controls
            _searchTextBox.TextChanged += SearchTextBox_TextChanged;
            _searchButton.Click += SearchButton_Click;
            _clearButton.Click += ClearButton_Click;
            
            // Filter controls
            _modelComboBox.SelectedIndexChanged += ModelComboBox_SelectedIndexChanged;
            _samplerComboBox.SelectedIndexChanged += SamplerComboBox_SelectedIndexChanged;
            _startDatePicker.ValueChanged += DateRange_ValueChanged;
            _endDatePicker.ValueChanged += DateRange_ValueChanged;
            _minSeedTextBox.TextChanged += SeedRange_TextChanged;
            _maxSeedTextBox.TextChanged += SeedRange_TextChanged;
            _minStepsTextBox.TextChanged += StepsRange_TextChanged;
            _maxStepsTextBox.TextChanged += StepsRange_TextChanged;
            _minCFGTextBox.TextChanged += CFGRange_TextChanged;
            _maxCFGTextBox.TextChanged += CFGRange_TextChanged;
            
            // Advanced filters
            _minSizeTextBox.TextChanged += SizeRange_TextChanged;
            _maxSizeTextBox.TextChanged += SizeRange_TextChanged;
            _minWidthTextBox.TextChanged += ResolutionRange_TextChanged;
            _maxWidthTextBox.TextChanged += ResolutionRange_TextChanged;
            _minHeightTextBox.TextChanged += ResolutionRange_TextChanged;
            _maxHeightTextBox.TextChanged += ResolutionRange_TextChanged;
            _fileTypesCheckListBox.ItemCheck += FileTypes_ItemCheck;
            _hasComfyUICheckBox.CheckedChanged += MetadataPresence_CheckedChanged;
            _hasExifCheckBox.CheckedChanged += MetadataPresence_CheckedChanged;
            _hasCustomCheckBox.CheckedChanged += MetadataPresence_CheckedChanged;
            _hasLoRACheckBox.CheckedChanged += MetadataPresence_CheckedChanged;
            
            // Metadata filters
            _hasLoRARadioButton.CheckedChanged += LoRAFilter_CheckedChanged;
            _noLoRARadioButton.CheckedChanged += LoRAFilter_CheckedChanged;
            _loraNameTextBox.TextChanged += LoRAFilter_TextChanged;
            _sortComboBox.SelectedIndexChanged += SortOrder_SelectedIndexChanged;
            _sortAscendingCheckBox.CheckedChanged += SortOrder_CheckedChanged;
            
            // Options
            _includeThumbnailsCheckBox.CheckedChanged += Options_CheckedChanged;
            _showHiddenFilesCheckBox.CheckedChanged += Options_CheckedChanged;
            _maxResultsTextBox.TextChanged += Options_TextChanged;
        }
        
        private void BrowseButton_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select folder containing AI-generated images";
                folderDialog.ShowNewFolderButton = false;
                
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    _folderPathTextBox.Text = folderDialog.SelectedPath;
                    _currentCriteria.FolderPath = folderDialog.SelectedPath;
                    CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
                }
            }
        }
        
        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentCriteria.SearchText = _searchTextBox.Text;
            _searchTimer.Start();
        }
        
        private void SearchButton_Click(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }
        
        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearAllFilters();
        }
        
        private void ModelComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentCriteria.ModelName = _modelComboBox.SelectedItem?.ToString();
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void SamplerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentCriteria.Sampler = _samplerComboBox.SelectedItem?.ToString();
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void DateRange_ValueChanged(object sender, EventArgs e)
        {
            _currentCriteria.StartDate = _startDatePicker.Value;
            _currentCriteria.EndDate = _endDatePicker.Value;
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void SeedRange_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(_minSeedTextBox.Text, out int minSeed))
                _currentCriteria.MinSeed = minSeed;
            else
                _currentCriteria.MinSeed = null;
            
            if (int.TryParse(_maxSeedTextBox.Text, out int maxSeed))
                _currentCriteria.MaxSeed = maxSeed;
            else
                _currentCriteria.MaxSeed = null;
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void StepsRange_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(_minStepsTextBox.Text, out int minSteps))
                _currentCriteria.MinSteps = minSteps;
            else
                _currentCriteria.MinSteps = null;
            
            if (int.TryParse(_maxStepsTextBox.Text, out int maxSteps))
                _currentCriteria.MaxSteps = maxSteps;
            else
                _currentCriteria.MaxSteps = null;
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void CFGRange_TextChanged(object sender, EventArgs e)
        {
            if (float.TryParse(_minCFGTextBox.Text, out float minCFG))
                _currentCriteria.MinCFGScale = minCFG;
            else
                _currentCriteria.MinCFGScale = null;
            
            if (float.TryParse(_maxCFGTextBox.Text, out float maxCFG))
                _currentCriteria.MaxCFGScale = maxCFG;
            else
                _currentCriteria.MaxCFGScale = null;
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void SizeRange_TextChanged(object sender, EventArgs e)
        {
            if (long.TryParse(_minSizeTextBox.Text, out long minSize))
                _currentCriteria.MinFileSize = minSize;
            else
                _currentCriteria.MinFileSize = null;
            
            if (long.TryParse(_maxSizeTextBox.Text, out long maxSize))
                _currentCriteria.MaxFileSize = maxSize;
            else
                _currentCriteria.MaxFileSize = null;
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void ResolutionRange_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(_minWidthTextBox.Text, out int minWidth))
                _currentCriteria.MinWidth = minWidth;
            else
                _currentCriteria.MinWidth = null;
            
            if (int.TryParse(_maxWidthTextBox.Text, out int maxWidth))
                _currentCriteria.MaxWidth = maxWidth;
            else
                _currentCriteria.MaxWidth = null;
            
            if (int.TryParse(_minHeightTextBox.Text, out int minHeight))
                _currentCriteria.MinHeight = minHeight;
            else
                _currentCriteria.MinHeight = null;
            
            if (int.TryParse(_maxHeightTextBox.Text, out int maxHeight))
                _currentCriteria.MaxHeight = maxHeight;
            else
                _currentCriteria.MaxHeight = null;
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void FileTypes_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            UpdateFileTypesFilter();
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void MetadataPresence_CheckedChanged(object sender, EventArgs e)
        {
            _currentCriteria.HasComfyUIMetadata = _hasComfyUICheckBox.Checked;
            _currentCriteria.HasExifData = _hasExifCheckBox.Checked;
            _currentCriteria.HasCustomMetadata = _hasCustomCheckBox.Checked;
            _currentCriteria.HasLoRA = _hasLoRACheckBox.Checked;
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void LoRAFilter_CheckedChanged(object sender, EventArgs e)
        {
            _currentCriteria.HasLoRA = _hasLoRARadioButton.Checked ? true : (_noLoRARadioButton.Checked ? false : (bool?)null);
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void LoRAFilter_TextChanged(object sender, EventArgs e)
        {
            _currentCriteria.LoRAName = _loraNameTextBox.Text;
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void SortOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentCriteria.SortBy = _sortComboBox.SelectedItem?.ToString();
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void SortOrder_CheckedChanged(object sender, EventArgs e)
        {
            _currentCriteria.SortAscending = _sortAscendingCheckBox.Checked;
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void Options_CheckedChanged(object sender, EventArgs e)
        {
            _currentCriteria.IncludeThumbnails = _includeThumbnailsCheckBox.Checked;
            _currentCriteria.ShowHiddenFiles = _showHiddenFilesCheckBox.Checked;
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void Options_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(_maxResultsTextBox.Text, out int maxResults))
                _currentCriteria.MaxResults = maxResults;
            else
                _currentCriteria.MaxResults = 1000;
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        private void UpdateFileTypesFilter()
        {
            var selectedTypes = new List<string>();
            for (int i = 0; i < _fileTypesCheckListBox.Items.Count; i++)
            {
                if (_fileTypesCheckListBox.GetItemChecked(i))
                {
                    selectedTypes.Add(((string)_fileTypesCheckListBox.Items[i]).ToLowerInvariant());
                }
            }
            _currentCriteria.FileTypes = selectedTypes;
        }
        
        private void ClearAllFilters()
        {
            _currentCriteria.Reset();
            
            // Update UI
            _searchTextBox.Clear();
            _modelComboBox.SelectedIndex = -1;
            _samplerComboBox.SelectedIndex = -1;
            _startDatePicker.Value = DateTime.Now.AddDays(-7);
            _endDatePicker.Value = DateTime.Now;
            _minSeedTextBox.Clear();
            _maxSeedTextBox.Clear();
            _minStepsTextBox.Clear();
            _maxStepsTextBox.Clear();
            _minCFGTextBox.Clear();
            _maxCFGTextBox.Clear();
            _minSizeTextBox.Clear();
            _maxSizeTextBox.Clear();
            _minWidthTextBox.Clear();
            _maxWidthTextBox.Clear();
            _minHeightTextBox.Clear();
            _maxHeightTextBox.Clear();
            _hasComfyUICheckBox.Checked = false;
            _hasExifCheckBox.Checked = false;
            _hasCustomCheckBox.Checked = false;
            _hasLoRACheckBox.Checked = false;
            _hasLoRARadioButton.Checked = false;
            _noLoRARadioButton.Checked = false;
            _loraNameTextBox.Clear();
            _sortComboBox.SelectedIndex = 0;
            _sortAscendingCheckBox.Checked = true;
            _includeThumbnailsCheckBox.Checked = true;
            _showHiddenFilesCheckBox.Checked = true;
            _maxResultsTextBox.Text = "1000";
            
            // Update file types
            for (int i = 0; i < _fileTypesCheckListBox.Items.Count; i++)
            {
                _fileTypesCheckListBox.SetItemChecked(i, false);
            }
            
            CriteriaChanged?.Invoke(this, new SearchCriteriaChangedEventArgs(_currentCriteria));
        }
        
        public void InitializeFilters(FilterOptions options)
        {
            if (_isInitialized)
                return;
            
            // Populate model dropdown
            _modelComboBox.Items.AddRange(options.ModelNames.ToArray());
            
            // Populate sampler dropdown
            _samplerComboBox.Items.AddRange(options.SamplerNames.ToArray());
            
            // Populate file types
            _fileTypesCheckListBox.Items.AddRange(options.FileTypes.ToArray());
            
            // Set default date range (last 7 days)
            _startDatePicker.Value = DateTime.Now.AddDays(-7);
            _endDatePicker.Value = DateTime.Now;
            
            // Set default sort
            _sortComboBox.SelectedIndex = 0;
            
            _isInitialized = true;
        }
        
        public void UpdateCriteria(SearchCriteria criteria)
        {
            _currentCriteria = criteria.Clone();
            
            // Update UI to match criteria
            _searchTextBox.Text = _currentCriteria.SearchText ?? string.Empty;
            _modelComboBox.SelectedItem = _currentCriteria.ModelName;
            _samplerComboBox.SelectedItem = _currentCriteria.Sampler;
            
            if (_currentCriteria.StartDate.HasValue)
                _startDatePicker.Value = _currentCriteria.StartDate.Value;
            if (_currentCriteria.EndDate.HasValue)
                _endDatePicker.Value = _currentCriteria.EndDate.Value;
            
            _minSeedTextBox.Text = _currentCriteria.MinSeed?.ToString() ?? string.Empty;
            _maxSeedTextBox.Text = _currentCriteria.MaxSeed?.ToString() ?? string.Empty;
            _minStepsTextBox.Text = _currentCriteria.MinSteps?.ToString() ?? string.Empty;
            _maxStepsTextBox.Text = _currentCriteria.MaxSteps?.ToString() ?? string.Empty;
            _minCFGTextBox.Text = _currentCriteria.MinCFGScale?.ToString() ?? string.Empty;
            _maxCFGTextBox.Text = _currentCriteria.MaxCFGScale?.ToString() ?? string.Empty;
            
            _hasComfyUICheckBox.Checked = _currentCriteria.HasComfyUIMetadata ?? false;
            _hasExifCheckBox.Checked = _currentCriteria.HasExifData ?? false;
            _hasCustomCheckBox.Checked = _currentCriteria.HasCustomMetadata ?? false;
            _hasLoRACheckBox.Checked = _currentCriteria.HasLoRA ?? false;
            
            _hasLoRARadioButton.Checked = _currentCriteria.HasLoRA == true;
            _noLoRARadioButton.Checked = _currentCriteria.HasLoRA == false;
            _loraNameTextBox.Text = _currentCriteria.LoRAName ?? string.Empty;
            
            _sortComboBox.SelectedItem = _currentCriteria.SortBy;
            _sortAscendingCheckBox.Checked = _currentCriteria.SortAscending;
            
            _includeThumbnailsCheckBox.Checked = _currentCriteria.IncludeThumbnails;
            _showHiddenFilesCheckBox.Checked = _currentCriteria.ShowHiddenFiles;
            _maxResultsTextBox.Text = _currentCriteria.MaxResults.ToString();
            
            // Update file types
            for (int i = 0; i < _fileTypesCheckListBox.Items.Count; i++)
            {
                var fileType = ((string)_fileTypesCheckListBox.Items[i]).ToLowerInvariant();
                _fileTypesCheckListBox.SetItemChecked(i, _currentCriteria.FileTypes?.Contains(fileType) ?? false);
            }
        }
        
        // UI Controls
        private TextBox _folderPathTextBox;
        private Button _browseButton;
        private TextBox _searchTextBox;
        private Button _searchButton;
        private Button _clearButton;
        private TabControl _filterTabControl;
        private ComboBox _modelComboBox;
        private ComboBox _samplerComboBox;
        private DateTimePicker _startDatePicker;
        private DateTimePicker _endDatePicker;
        private TextBox _minSeedTextBox;
        private TextBox _maxSeedTextBox;
        private TextBox _minStepsTextBox;
        private TextBox _maxStepsTextBox;
        private TextBox _minCFGTextBox;
        private TextBox _maxCFGTextBox;
        private TextBox _minSizeTextBox;
        private TextBox _maxSizeTextBox;
        private TextBox _minWidthTextBox;
        private TextBox _maxWidthTextBox;
        private TextBox _minHeightTextBox;
        private TextBox _maxHeightTextBox;
        private CheckListBox _fileTypesCheckListBox;
        private CheckBox _hasComfyUICheckBox;
        private CheckBox _hasExifCheckBox;
        private CheckBox _hasCustomCheckBox;
        private CheckBox _hasLoRACheckBox;
        private RadioButton _hasLoRARadioButton;
        private RadioButton _noLoRARadioButton;
        private TextBox _loraNameTextBox;
        private ComboBox _sortComboBox;
        private CheckBox _sortAscendingCheckBox;
        private CheckBox _includeThumbnailsCheckBox;
        private CheckBox _showHiddenFilesCheckBox;
        private TextBox _maxResultsTextBox;
    }
    
    /// <summary>
    /// Event arguments for search criteria changes
    /// </summary>
    public class SearchCriteriaChangedEventArgs : EventArgs
    {
        public SearchCriteria Criteria { get; }
        
        public SearchCriteriaChangedEventArgs(SearchCriteria criteria)
        {
            Criteria = criteria ?? throw new ArgumentNullException(nameof(criteria));
        }
    }
}