using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ImageSearch.Models;

namespace ImageSearch.UI
{
    public partial class FormMain : Form
    {
        private readonly ImageSearchController _controller;
        
        public FormMain()
        {
            InitializeComponent();
            _controller = new ImageSearchController(this);
            
            // Set up form properties
            this.Text = "AI Image Metadata Search";
            this.MinimumSize = new System.Drawing.Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            
            // Initialize date pickers
            dtpDateFrom.Value = DateTime.Now.AddDays(-30);
            dtpDateTo.Value = DateTime.Now;
        }
        
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new MenuStrip();
            this.fileToolStripMenuItem = new ToolStripMenuItem();
            this.openFolderToolStripMenuItem = new ToolStripMenuItem();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.exitToolStripMenuItem = new ToolStripMenuItem();
            this.toolStrip1 = new ToolStrip();
            this.btnOpenFolder = new ToolStripButton();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.btnRefresh = new ToolStripButton();
            this.toolStripSeparator3 = new ToolStripSeparator();
            this.btnExport = new ToolStripButton();
            this.statusStrip1 = new StatusStrip();
            this.tsslStatus = new ToolStripStatusLabel();
            this.tsslProgress = new ToolStripStatusLabel();
            this.splitContainer1 = new SplitContainer();
            this.panelSearch = new Panel();
            this.label1 = new Label();
            this.txtSearch = new TextBox();
            this.label2 = new Label();
            this.dtpDateFrom = new DateTimePicker();
            this.label3 = new Label();
            this.dtpDateTo = new DateTimePicker();
            this.label4 = new Label();
            this.cmbModel = new ComboBox();
            this.label5 = new Label();
            this.cmbSampler = new ComboBox();
            this.groupBox1 = new GroupBox();
            this.chkIncludeThumbnails = new CheckBox();
            this.chkShowHiddenFiles = new CheckBox();
            this.label6 = new Label();
            this.numMaxResults = new NumericUpDown();
            this.btnProcess = new Button();
            this.panelResults = new Panel();
            this.dataGridView1 = new DataGridView();
            this.detailPanel = new Panel();
            this.tabControl1 = new TabControl();
            this.tabGeneral = new TabPage();
            this.tabComfyUI = new TabPage();
            this.tabCustom = new TabPage();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxResults)).BeginInit();
            this.panelResults.SuspendLayout();
            this.detailPanel.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabGeneral.SuspendLayout();
            this.tabComfyUI.SuspendLayout();
            this.tabCustom.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1544, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.openFolderToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openFolderToolStripMenuItem
            // 
            this.openFolderToolStripMenuItem.Name = "openFolderToolStripMenuItem";
            this.openFolderToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openFolderToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.openFolderToolStripMenuItem.Text = "Open Folder...";
            this.openFolderToolStripMenuItem.Click += new System.EventHandler(this.openFolderToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(167, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new ToolStripItem[] {
            this.btnOpenFolder,
            this.toolStripSeparator2,
            this.btnRefresh,
            this.toolStripSeparator3,
            this.btnExport});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1544, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.btnOpenFolder.Image = ImageSearch.Properties.Resources.folder_open;
            this.btnOpenFolder.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(88, 22);
            this.btnOpenFolder.Text = "Open Folder";
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnRefresh
            // 
            this.btnRefresh.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.btnRefresh.Image = ImageSearch.Properties.Resources.refresh;
            this.btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(73, 22);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // btnExport
            // 
            this.btnExport.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.btnExport.Image = ImageSearch.Properties.Resources.export;
            this.btnExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(61, 22);
            this.btnExport.Text = "Export";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new ToolStripItem[] {
            this.tsslStatus,
            this.tsslProgress});
            this.statusStrip1.Location = new System.Drawing.Point(0, 757);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1544, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsslStatus
            // 
            this.tsslStatus.Name = "tsslStatus";
            this.tsslStatus.Size = new System.Drawing.Size(0, 17);
            this.tsslStatus.Text = "Ready";
            // 
            // tsslProgress
            // 
            this.tsslProgress.Name = "tsslProgress";
            this.tsslProgress.Size = new System.Drawing.Size(0, 17);
            this.tsslProgress.Spring = true;
            this.tsslProgress.Text = "Ready";
            this.tsslProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 49);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainerMain);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.detailPanel);
            this.splitContainer1.Panel2Collapsed = true;
            this.splitContainer1.Size = new System.Drawing.Size(1544, 708);
            this.splitContainer1.SplitterDistance = 500;
            this.splitContainer1.TabIndex = 3;
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.panelSearch);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.panelResults);
            this.splitContainerMain.Size = new System.Drawing.Size(1544, 500);
            this.splitContainerMain.SplitterDistance = 250;
            this.splitContainerMain.TabIndex = 0;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.groupBox1);
            this.panelSearch.Controls.Add(this.btnProcess);
            this.panelSearch.Controls.Add(this.label6);
            this.panelSearch.Controls.Add(this.numMaxResults);
            this.panelSearch.Controls.Add(this.chkShowHiddenFiles);
            this.panelSearch.Controls.Add(this.chkIncludeThumbnails);
            this.panelSearch.Controls.Add(this.cmbSampler);
            this.panelSearch.Controls.Add(this.label5);
            this.panelSearch.Controls.Add(this.cmbModel);
            this.panelSearch.Controls.Add(this.label4);
            this.panelSearch.Controls.Add(this.dtpDateTo);
            this.panelSearch.Controls.Add(this.label3);
            this.panelSearch.Controls.Add(this.dtpDateFrom);
            this.panelSearch.Controls.Add(this.label2);
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.label1);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1544, 250);
            this.panelSearch.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(59, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 20);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(265, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Date From:";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(344, 12);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(100, 20);
            this.dtpDateFrom.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(450, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Date To:";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(517, 12);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(100, 20);
            this.dtpDateTo.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(623, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Model:";
            // 
            // cmbModel
            // 
            this.cmbModel.FormattingEnabled = true;
            this.cmbModel.Location = new System.Drawing.Point(670, 12);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(150, 21);
            this.cmbModel.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(826, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Sampler:";
            // 
            // cmbSampler
            // 
            this.cmbSampler.FormattingEnabled = true;
            this.cmbSampler.Location = new System.Drawing.Point(884, 12);
            this.cmbSampler.Name = "cmbSampler";
            this.cmbSampler.Size = new System.Drawing.Size(150, 21);
            this.cmbSampler.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkIncludeThumbnails);
            this.groupBox1.Controls.Add(this.chkShowHiddenFiles);
            this.groupBox1.Location = new System.Drawing.Point(12, 38);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1022, 80);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Options";
            // 
            // chkIncludeThumbnails
            // 
            this.chkIncludeThumbnails.AutoSize = true;
            this.chkIncludeThumbnails.Checked = true;
            this.chkIncludeThumbnails.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIncludeThumbnails.Location = new System.Drawing.Point(19, 19);
            this.chkIncludeThumbnails.Name = "chkIncludeThumbnails";
            this.chkIncludeThumbnails.Size = new System.Drawing.Size(126, 17);
            this.chkIncludeThumbnails.TabIndex = 0;
            this.chkIncludeThumbnails.Text = "Include Thumbnails";
            this.chkIncludeThumbnails.UseVisualStyleBackColor = true;
            // 
            // chkShowHiddenFiles
            // 
            this.chkShowHiddenFiles.AutoSize = true;
            this.chkShowHiddenFiles.Checked = true;
            this.chkShowHiddenFiles.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowHiddenFiles.Location = new System.Drawing.Point(19, 42);
            this.chkShowHiddenFiles.Name = "chkShowHiddenFiles";
            this.chkShowHiddenFiles.Size = new System.Drawing.Size(111, 17);
            this.chkShowHiddenFiles.TabIndex = 1;
            this.chkShowHiddenFiles.Text = "Show Hidden Files";
            this.chkShowHiddenFiles.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 124);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Max Results:";
            // 
            // numMaxResults
            // 
            this.numMaxResults.Location = new System.Drawing.Point(100, 121);
            this.numMaxResults.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numMaxResults.Name = "numMaxResults";
            this.numMaxResults.Size = new System.Drawing.Size(100, 20);
            this.numMaxResults.TabIndex = 12;
            this.numMaxResults.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // btnProcess
            // 
            this.btnProcess.Location = new System.Drawing.Point(12, 147);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(100, 23);
            this.btnProcess.TabIndex = 13;
            this.btnProcess.Text = "Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // panelResults
            // 
            this.panelResults.Controls.Add(this.dataGridView1);
            this.panelResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelResults.Location = new System.Drawing.Point(0, 0);
            this.panelResults.Name = "panelResults";
            this.panelResults.Size = new System.Drawing.Size(1544, 250);
            this.panelResults.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(1544, 250);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // detailPanel
            // 
            this.detailPanel.Controls.Add(this.tabControl1);
            this.detailPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailPanel.Location = new System.Drawing.Point(0, 0);
            this.detailPanel.Name = "detailPanel";
            this.detailPanel.Size = new System.Drawing.Size(1544, 208);
            this.detailPanel.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabGeneral);
            this.tabControl1.Controls.Add(this.tabComfyUI);
            this.tabControl1.Controls.Add(this.tabCustom);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1544, 208);
            this.tabControl1.TabIndex = 0;
            // 
            // tabGeneral
            // 
            this.tabGeneral.Location = new System.Drawing.Point(4, 22);
            this.tabGeneral.Name = "tabGeneral";
            this.tabGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tabGeneral.Size = new System.Drawing.Size(1536, 182);
            this.tabGeneral.TabIndex = 0;
            this.tabGeneral.Text = "General";
            this.tabGeneral.UseVisualStyleBackColor = true;
            // 
            // tabComfyUI
            // 
            this.tabComfyUI.Location = new System.Drawing.Point(4, 22);
            this.tabComfyUI.Name = "tabComfyUI";
            this.tabComfyUI.Padding = new System.Windows.Forms.Padding(3);
            this.tabComfyUI.Size = new System.Drawing.Size(1536, 182);
            this.tabComfyUI.TabIndex = 1;
            this.tabComfyUI.Text = "ComfyUI";
            this.tabComfyUI.UseVisualStyleBackColor = true;
            // 
            // tabCustom
            // 
            this.tabCustom.Location = new System.Drawing.Point(4, 22);
            this.tabCustom.Name = "tabCustom";
            this.tabCustom.Padding = new System.Windows.Forms.Padding(3);
            this.tabCustom.Size = new System.Drawing.Size(1536, 182);
            this.tabCustom.TabIndex = 2;
            this.tabCustom.Text = "Custom";
            this.tabCustom.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1544, 779);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1200, 800);
            this.Name = "FormMain";
            this.Text = "AI Image Metadata Search";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxResults)).EndInit();
            this.panelResults.ResumeLayout(false);
            this.detailPanel.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabGeneral.ResumeLayout(false);
            this.tabComfyUI.ResumeLayout(false);
            this.tabCustom.ResumeLayout(false);
            this.tabControl1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        
        #region Windows Form Designer generated code
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openFolderToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnOpenFolder;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.ToolStripStatusLabel tsslProgress;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbSampler;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkIncludeThumbnails;
        private System.Windows.Forms.CheckBox chkShowHiddenFiles;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numMaxResults;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Panel panelResults;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel detailPanel;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabGeneral;
        private System.Windows.Forms.TabPage tabComfyUI;
        private System.Windows.Forms.TabPage tabCustom;
        #endregion
        
        #region Event Handlers
        private void openFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _controller.OpenFolder();
        }
        
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            _controller.OpenFolder();
        }
        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _controller.RefreshData();
        }
        
        private void btnExport_Click(object sender, EventArgs e)
        {
            _controller.ExportData();
        }
        
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _controller.SearchTextChanged(txtSearch.Text);
        }
        
        private void btnProcess_Click(object sender, EventArgs e)
        {
            _controller.ProcessFolder();
        }
        
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _controller.ShowDetail(dataGridView1.Rows[e.RowIndex].Tag as ImageMetadata);
            }
        }
        
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                _controller.UpdateDetailPanel(dataGridView1.SelectedRows[0].Tag as ImageMetadata);
            }
        }
        #endregion
        
        #region Public Methods for Controller
        public void UpdateStatus(string message)
        {
            if (tsslStatus.InvokeRequired)
            {
                tsslStatus.Invoke(new Action<string>(UpdateStatus), message);
                return;
            }
            tsslStatus.Text = message;
        }
        
        public void UpdateProgress(string message)
        {
            if (tsslProgress.InvokeRequired)
            {
                tsslProgress.Invoke(new Action<string>(UpdateProgress), message);
                return;
            }
            tsslProgress.Text = message;
        }
        
        public void SetProgress(int value, int max)
        {
            if (tsslProgress.InvokeRequired)
            {
                tsslProgress.Invoke(new Action<int, int>(SetProgress), value, max);
                return;
            }
            
            if (max > 0)
            {
                tsslProgress.Text = $"Processing: {value}/{max} ({(value * 100 / max)}%)";
            }
            else
            {
                tsslProgress.Text = message;
            }
        }
        
        public void ShowDetailPanel(bool show)
        {
            if (splitContainer1.InvokeRequired)
            {
                splitContainer1.Invoke(new Action<bool>(ShowDetailPanel), show);
                return;
            }
            
            splitContainer1.Panel2Collapsed = !show;
            if (show)
            {
                splitContainer1.SplitterDistance = Math.Max(700, this.Height - 300);
            }
        }
        
        public void PopulateResults(List<ImageMetadata> results)
        {
            if (dataGridView1.InvokeRequired)
            {
                dataGridView1.Invoke(new Action<List<ImageMetadata>>(PopulateResults), results);
                return;
            }
            
            dataGridView1.Rows.Clear();
            
            foreach (var metadata in results)
            {
                var row = new DataGridViewRow();
                row.Tag = metadata;
                
                // Thumbnail column
                var thumbnailCell = new DataGridViewImageCell();
                if (metadata.Thumbnail != null)
                {
                    thumbnailCell.Value = metadata.Thumbnail;
                }
                row.Cells.Add(thumbnailCell);
                
                // File name column
                row.Cells.Add(new DataGridViewTextBoxCell { Value = metadata.FileName });
                
                // Date taken column
                row.Cells.Add(new DataGridViewTextBoxCell { Value = metadata.DateTakenFormatted });
                
                // Model column
                row.Cells.Add(new DataGridViewTextBoxCell { Value = metadata.ModelName });
                
                // Prompt column (truncated)
                var prompt = metadata.Prompt;
                if (prompt?.Length > 50)
                {
                    prompt = prompt.Substring(0, 47) + "...";
                }
                row.Cells.Add(new DataGridViewTextBoxCell { Value = prompt });
                
                // Seed column
                row.Cells.Add(new DataGridViewTextBoxCell { Value = metadata.SeedFormatted });
                
                dataGridView1.Rows.Add(row);
            }
            
            UpdateStatus($"Found {results.Count} images");
        }
        
        public void PopulateFilters(List<string> models, List<string> samplers)
        {
            if (cmbModel.InvokeRequired)
            {
                cmbModel.Invoke(new Action<List<string>, List<string>>(PopulateFilters), models, samplers);
                return;
            }
            
            cmbModel.Items.Clear();
            cmbModel.Items.AddRange(models.ToArray());
            
            cmbSampler.Items.Clear();
            cmbSampler.Items.AddRange(samplers.ToArray());
        }
        
        public void SetEnabled(bool enabled)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(SetEnabled), enabled);
                return;
            }
            
            txtSearch.Enabled = enabled;
            dtpDateFrom.Enabled = enabled;
            dtpDateTo.Enabled = enabled;
            cmbModel.Enabled = enabled;
            cmbSampler.Enabled = enabled;
            chkIncludeThumbnails.Enabled = enabled;
            chkShowHiddenFiles.Enabled = enabled;
            numMaxResults.Enabled = enabled;
            btnProcess.Enabled = enabled;
            btnRefresh.Enabled = enabled;
            btnExport.Enabled = enabled;
        }
        
        public SearchCriteria GetSearchCriteria()
        {
            return new SearchCriteria
            {
                SearchText = txtSearch.Text,
                DateFrom = dtpDateFrom.Value,
                DateTo = dtpDateTo.Value,
                SelectedModel = cmbModel.SelectedItem?.ToString(),
                SelectedSampler = cmbSampler.SelectedItem?.ToString(),
                IncludeThumbnails = chkIncludeThumbnails.Checked,
                ShowHiddenFiles = chkShowHiddenFiles.Checked,
                MaxResults = (int)numMaxResults.Value
            };
        }
        #endregion
    }
    
    public class SearchCriteria
    {
        public string SearchText { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string? SelectedModel { get; set; }
        public string? SelectedSampler { get; set; }
        public bool IncludeThumbnails { get; set; } = true;
        public bool ShowHiddenFiles { get; set; } = true;
        public int MaxResults { get; set; } = 1000;
    }
}