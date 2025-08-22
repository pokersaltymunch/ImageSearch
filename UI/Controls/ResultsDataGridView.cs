using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using ImageSearch.Models;

namespace ImageSearch.UI.Controls
{
    /// <summary>
    /// DataGridView with thumbnail column and optimized performance for image metadata
    /// </summary>
    public class ResultsDataGridView : DataGridView
    {
        private readonly Dictionary<int, Image> _thumbnailCache = new Dictionary<int, Image>();
        private readonly object _cacheLock = new object();
        private bool _showThumbnails = true;
        private int _thumbnailColumnWidth = 100;
        private int _thumbnailHeight = 80;
        
        public event EventHandler<ImageSelectedEventArgs>? ImageSelected;
        public event EventHandler? DoubleClicked;
        
        public ResultsDataGridView()
        {
            InitializeDataGridView();
        }
        
        private void InitializeDataGridView()
        {
            // Basic settings
            this.Dock = DockStyle.Fill;
            this.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.BackgroundColor = SystemColors.Window;
            this.BorderStyle = BorderStyle.Fixed3D;
            this.MultiSelect = false;
            this.ReadOnly = true;
            this.AllowUserToAddRows = false;
            this.AllowUserToDeleteRows = false;
            this.AllowUserToOrderColumns = true;
            this.AllowUserToResizeColumns = true;
            this.AllowUserToResizeRows = false;
            this.RowHeadersVisible = false;
            this.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            this.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            this.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            this.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ControlDark;
            this.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.WindowText;
            this.ColumnHeadersDefaultCellStyle.Font = new Font(this.Font, FontStyle.Bold);
            this.EnableHeadersVisualStyles = false;
            
            // Enable double buffering for better performance
            this.DoubleBuffered = true;
            
            // Setup virtual mode for better performance with large datasets
            this.VirtualMode = true;
            this.CellValueNeeded += ResultsDataGridView_CellValueNeeded;
            this.CellPainting += ResultsDataGridView_CellPainting;
            this.RowTemplate.Height = _thumbnailHeight + 4;
        }
        
        /// <summary>
        /// Bind data to the DataGridView
        /// </summary>
        public void BindData(IReadOnlyList<ImageMetadata> metadata)
        {
            this.DataSource = null;
            this.Rows.Clear();
            
            if (metadata == null || metadata.Count == 0)
                return;
            
            // Create binding list
            var bindingList = new BindingList<ImageMetadata>(metadata.ToList());
            var source = new BindingSource(bindingList, null);
            
            this.DataSource = source;
            this.AutoGenerateColumns = false;
            
            // Create columns
            CreateColumns();
            
            // Clear thumbnail cache
            ClearThumbnailCache();
        }
        
        /// <summary>
        /// Create columns for the DataGridView
        /// </summary>
        private void CreateColumns()
        {
            this.Columns.Clear();
            
            // Thumbnail column
            var thumbnailColumn = new DataGridViewTextBoxColumn
            {
                Name = "Thumbnail",
                HeaderText = "Thumbnail",
                Width = _showThumbnails ? _thumbnailColumnWidth : 30,
                ReadOnly = true,
                Visible = _showThumbnails
            };
            this.Columns.Add(thumbnailColumn);
            
            // Filename column
            var filenameColumn = new DataGridViewTextBoxColumn
            {
                Name = "FileName",
                HeaderText = "Filename",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(filenameColumn);
            
            // Date column
            var dateColumn = new DataGridViewTextBoxColumn
            {
                Name = "DateTaken",
                HeaderText = "Date",
                Width = 120,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(dateColumn);
            
            // Model column
            var modelColumn = new DataGridViewTextBoxColumn
            {
                Name = "ModelName",
                HeaderText = "Model",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(modelColumn);
            
            // Sampler column
            var samplerColumn = new DataGridViewTextBoxColumn
            {
                Name = "Sampler",
                HeaderText = "Sampler",
                Width = 100,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(samplerColumn);
            
            // Seed column
            var seedColumn = new DataGridViewTextBoxColumn
            {
                Name = "Seed",
                HeaderText = "Seed",
                Width = 80,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(seedColumn);
            
            // Resolution column
            var resolutionColumn = new DataGridViewTextBoxColumn
            {
                Name = "Resolution",
                HeaderText = "Resolution",
                Width = 100,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(resolutionColumn);
            
            // File size column
            var fileSizeColumn = new DataGridViewTextBoxColumn
            {
                Name = "FileSize",
                HeaderText = "Size",
                Width = 80,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            this.Columns.Add(fileSizeColumn);
            
            // Has ComfyUI metadata column
            var comfyUIColumn = new DataGridViewCheckBoxColumn
            {
                Name = "HasComfyUIMetadata",
                HeaderText = "ComfyUI",
                Width = 60,
                ReadOnly = true,
                FalseValue = false,
                TrueValue = true,
                ValueType = typeof(bool)
            };
            this.Columns.Add(comfyUIColumn);
            
            // Has LoRA column
            var loraColumn = new DataGridViewTextBoxColumn
            {
                Name = "LoRAs",
                HeaderText = "LoRAs",
                Width = 100,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            this.Columns.Add(loraColumn);
            
            // Prompt column (truncated)
            var promptColumn = new DataGridViewTextBoxColumn
            {
                Name = "Prompt",
                HeaderText = "Prompt",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true,
                ToolTipText = "Full prompt text (hover to see)"
            };
            this.Columns.Add(promptColumn);
        }
        
        /// <summary>
        /// Get selected image metadata
        /// </summary>
        public ImageMetadata? GetSelectedImage()
        {
            if (this.SelectedRows.Count == 0)
                return null;
            
            var selectedRow = this.SelectedRows[0];
            return selectedRow.DataBoundItem as ImageMetadata;
        }
        
        /// <summary>
        /// Get all selected image metadata
        /// </summary>
        public List<ImageMetadata> GetSelectedImages()
        {
            var selectedImages = new List<ImageMetadata>();
            
            foreach (DataGridViewRow row in this.SelectedRows)
            {
                if (row.DataBoundItem is ImageMetadata metadata)
                {
                    selectedImages.Add(metadata);
                }
            }
            
            return selectedImages;
        }
        
        /// <summary>
        /// Select image by file path
        /// </summary>
        public bool SelectImageByFilePath(string filePath)
        {
            for (int i = 0; i this.Rows.Count; i++)
            {
                var row = this.Rows[i];
                if (row.DataBoundItem is ImageMetadata metadata && 
                    metadata.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                {
                    this.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    this.FirstDisplayedScrollingRowIndex = i;
                    return true;
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// Get thumbnail for a specific row
        /// </summary>
        public Image? GetThumbnail(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= this.Rows.Count)
                return null;
            
            lock (_cacheLock)
            {
                if (_thumbnailCache.TryGetValue(rowIndex, out var thumbnail))
                {
                    return thumbnail;
                }
                
                if (this.Rows[rowIndex].DataBoundItem is ImageMetadata metadata && metadata.Thumbnail != null)
                {
                    // Create a scaled copy of the thumbnail
                    var scaledThumbnail = ScaleImage(metadata.Thumbnail, _thumbnailColumnWidth - 10, _thumbnailHeight - 10);
                    _thumbnailCache[rowIndex] = scaledThumbnail;
                    return scaledThumbnail;
                }
                
                return null;
            }
        }
        
        /// <summary>
        /// Clear thumbnail cache
        /// </summary>
        public void ClearThumbnailCache()
        {
            lock (_cacheLock)
            {
                foreach (var thumbnail in _thumbnailCache.Values)
                {
                    thumbnail.Dispose();
                }
                _thumbnailCache.Clear();
            }
        }
        
        /// <summary>
        /// Set whether to show thumbnails
        /// </summary>
        public void ShowThumbnails(bool show)
        {
            _showThumbnails = show;
            
            var thumbnailColumn = this.Columns["Thumbnail"] as DataGridViewTextBoxColumn;
            if (thumbnailColumn != null)
            {
                thumbnailColumn.Visible = show;
                thumbnailColumn.Width = show ? _thumbnailColumnWidth : 30;
            }
            
            this.Invalidate();
        }
        
        /// <summary>
        /// Set thumbnail size
        /// </summary>
        public void SetThumbnailSize(int width, int height)
        {
            _thumbnailColumnWidth = width;
            _thumbnailHeight = height;
            
            this.RowTemplate.Height = _thumbnailHeight + 4;
            
            var thumbnailColumn = this.Columns["Thumbnail"] as DataGridViewTextBoxColumn;
            if (thumbnailColumn != null && _showThumbnails)
            {
                thumbnailColumn.Width = width;
            }
            
            // Refresh thumbnails
            RefreshThumbnails();
        }
        
        /// <summary>
        /// Refresh all thumbnails
        /// </summary>
        public void RefreshThumbnails()
        {
            ClearThumbnailCache();
            this.Invalidate();
        }
        
        /// <summary>
        /// Scale an image to fit within specified dimensions
        /// </summary>
        private Image ScaleImage(Image image, int maxWidth, int maxHeight)
        {
            var ratio = Math.Min((double)maxWidth / image.Width, (double)maxHeight / image.Height);
            var newWidth = (int)(image.Width * ratio);
            var newHeight = (int)(image.Height * ratio);
            
            var newImage = new Bitmap(newWidth, newHeight);
            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            
            return newImage;
        }
        
        /// <summary>
        /// Handle cell value needed for virtual mode
        /// </summary>
        private void ResultsDataGridView_CellValueNeeded(object sender, DataGridViewCellValueNeededEventArgs e)
        {
            if (e.RowIndex >= this.Rows.Count || this.Rows[e.RowIndex].DataBoundItem is not ImageMetadata metadata)
            {
                e.Value = null;
                return;
            }
            
            switch (this.Columns[e.ColumnIndex].Name)
            {
                case "FileName":
                    e.Value = metadata.FileName;
                    break;
                    
                case "DateTaken":
                    e.Value = metadata.DateTakenFormatted;
                    break;
                    
                case "ModelName":
                    e.Value = metadata.ModelName;
                    break;
                    
                case "Sampler":
                    e.Value = metadata.Sampler;
                    break;
                    
                case "Seed":
                    e.Value = metadata.SeedFormatted;
                    break;
                    
                case "Resolution":
                    e.Value = metadata.Resolution;
                    break;
                    
                case "FileSize":
                    e.Value = metadata.FileSizeFormatted;
                    break;
                    
                case "HasComfyUIMetadata":
                    e.Value = metadata.HasComfyUIMetadata;
                    break;
                    
                case "LoRAs":
                    e.Value = metadata.LoRAs.Count > 0 ? string.Join(", ", metadata.LoRAs.Take(3)) + 
                             (metadata.LoRAs.Count > 3 ? "..." : string.Empty) : string.Empty;
                    break;
                    
                case "Prompt":
                    e.Value = metadata.Prompt?.Truncate(100);
                    break;
                    
                default:
                    e.Value = null;
                    break;
            }
        }
        
        /// <summary>
        /// Handle cell painting for custom drawing
        /// </summary>
        private void ResultsDataGridView_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != this.Columns["Thumbnail"].Index)
            {
                return;
            }
            
            // Paint the cell background
            e.PaintBackground(e.ClipBounds, true);
            
            // Get thumbnail
            var thumbnail = GetThumbnail(e.RowIndex);
            if (thumbnail != null)
            {
                // Calculate thumbnail position to center it
                var x = e.CellBounds.X + (e.CellBounds.Width - thumbnail.Width) / 2;
                var y = e.CellBounds.Y + (e.CellBounds.Height - thumbnail.Height) / 2;
                
                e.Graphics.DrawImage(thumbnail, x, y, thumbnail.Width, thumbnail.Height);
            }
            else
            {
                // Draw placeholder
                using (var brush = new SolidBrush(Color.LightGray))
                {
                    e.Graphics.FillRectangle(brush, e.CellBounds);
                }
                
                using (var pen = new Pen(Color.Gray))
                {
                    e.Graphics.DrawRectangle(pen, e.CellBounds.X + 2, e.CellBounds.Y + 2, 
                                           e.CellBounds.Width - 4, e.CellBounds.Height - 4);
                }
                
                using (var font = new Font("Arial", 8))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var text = "No Image";
                    var textSize = e.Graphics.MeasureString(text, font);
                    var x = e.CellBounds.X + (e.CellBounds.Width - textSize.Width) / 2;
                    var y = e.CellBounds.Y + (e.CellBounds.Height - textSize.Height) / 2;
                    e.Graphics.DrawString(text, font, brush, x, y);
                }
            }
            
            e.Handled = true;
        }
        
        /// <summary>
        /// Handle row selection
        /// </summary>
        protected override void OnRowEnter(DataGridViewCellEventArgs e)
        {
            base.OnRowEnter(e);
            
            if (e.RowIndex >= 0 && this.Rows[e.RowIndex].DataBoundItem is ImageMetadata metadata)
            {
                ImageSelected?.Invoke(this, new ImageSelectedEventArgs(metadata));
            }
        }
        
        /// <summary>
        /// Handle double click
        /// </summary>
        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            
            if (this.SelectedRows.Count > 0 && this.SelectedRows[0].DataBoundItem is ImageMetadata metadata)
            {
                DoubleClicked?.Invoke(this, new ImageSelectedEventArgs(metadata));
            }
        }
        
        /// <summary>
        /// Handle disposal
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ClearThumbnailCache();
            }
            
            base.Dispose(disposing);
        }
    }
    
    /// <summary>
    /// Event arguments for image selection
    /// </summary>
    public class ImageSelectedEventArgs : EventArgs
    {
        public ImageMetadata Metadata { get; }
        
        public ImageSelectedEventArgs(ImageMetadata metadata)
        {
            Metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        }
    }
    
    /// <summary>
    /// Extension method for truncating strings
    /// </summary>
    public static class StringExtensions
    {
        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return value;
            
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }
    }
}