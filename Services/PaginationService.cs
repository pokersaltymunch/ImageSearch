using System;
using System.Collections.Generic;
using System.Linq;
using ImageSearch.Models;
using ImageSearch.Utils;

namespace ImageSearch.Services
{
    /// <summary>
    /// Pagination service for handling large collections of image metadata
    /// </summary>
    public class PaginationService : IDisposable
    {
        private readonly List<ImageMetadata> _allItems;
        private readonly int _pageSize;
        private int _currentPage = 0;
        private int _totalPages = 0;
        private bool _isDisposed = false;
        
        /// <summary>
        /// Event for page changes
        /// </summary>
        public event EventHandler<PageChangedEventArgs>? PageChanged;
        
        /// <summary>
        /// Event for loading more data
        /// </summary>
        public event EventHandler<LoadMoreEventArgs>? LoadMoreRequested;
        
        /// <summary>
        /// Get current page index (0-based)
        /// </summary>
        public int CurrentPage => _currentPage;
        
        /// <summary>
        /// Get total number of pages
        /// </summary>
        public int TotalPages => _totalPages;
        
        /// <summary>
        /// Get page size
        /// </summary>
        public int PageSize => _pageSize;
        
        /// <summary>
        /// Get total number of items
        /// </summary>
        public int TotalItems => _allItems.Count;
        
        /// <summary>
        /// Get current page items
        /// </summary>
        public IReadOnlyList<ImageMetadata> CurrentPageItems => GetPageItems(_currentPage);
        
        /// <summary>
        /// Get whether there are more pages
        /// </summary>
        public bool HasMorePages => _currentPage < _totalPages - 1;
        
        /// <summary>
        /// Get whether there are previous pages
        /// </summary>
        public bool HasPreviousPages => _currentPage > 0;
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="allItems">Complete list of items</param>
        /// <param name="pageSize">Number of items per page</param>
        public PaginationService(List<ImageMetadata> allItems, int pageSize = 100)
        {
            _allItems = allItems ?? throw new ArgumentNullException(nameof(allItems));
            _pageSize = pageSize > 0 ? pageSize : 100;
            
            CalculateTotalPages();
            
            Logger.LogInfo($"PaginationService initialized with {allItems.Count} items, page size: {pageSize}", "PaginationService");
        }
        
        /// <summary>
        /// Calculate total pages
        /// </summary>
        private void CalculateTotalPages()
        {
            _totalPages = (int)Math.Ceiling((double)_allItems.Count / _pageSize);
            Logger.LogInfo($"Total pages calculated: {_totalPages}", "PaginationService");
        }
        
        /// <summary>
        /// Go to first page
        /// </summary>
        public void GoToFirstPage()
        {
            if (_currentPage != 0)
            {
                _currentPage = 0;
                OnPageChanged();
            }
        }
        
        /// <summary>
        /// Go to previous page
        /// </summary>
        public void GoToPreviousPage()
        {
            if (HasPreviousPages)
            {
                _currentPage--;
                OnPageChanged();
            }
        }
        
        /// <summary>
        /// Go to next page
        /// </summary>
        public void GoToNextPage()
        {
            if (HasMorePages)
            {
                _currentPage++;
                OnPageChanged();
            }
        }
        
        /// <summary>
        /// Go to last page
        /// </summary>
        public void GoToLastPage()
        {
            if (_currentPage != _totalPages - 1)
            {
                _currentPage = _totalPages - 1;
                OnPageChanged();
            }
        }
        
        /// <summary>
        /// Go to specific page
        /// </summary>
        /// <param name="pageIndex">Page index (0-based)</param>
        public void GoToPage(int pageIndex)
        {
            if (pageIndex >= 0 && pageIndex < _totalPages && pageIndex != _currentPage)
            {
                _currentPage = pageIndex;
                OnPageChanged();
            }
        }
        
        /// <summary>
        /// Get items for a specific page
        /// </summary>
        /// <param name="pageIndex">Page index (0-based)</param>
        /// <returns>List of items for the page</returns>
        public List<ImageMetadata> GetPageItems(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _totalPages)
            {
                return new List<ImageMetadata>();
            }
            
            var startIndex = pageIndex * _pageSize;
            var endIndex = Math.Min(startIndex + _pageSize, _allItems.Count);
            
            return _allItems.Skip(startIndex).Take(endIndex - startIndex).ToList();
        }
        
        /// <summary>
        /// Get page info
        /// </summary>
        /// <returns>Page information</returns>
        public PageInfo GetPageInfo()
        {
            var startIndex = _currentPage * _pageSize + 1;
            var endIndex = Math.Min(startIndex + _pageSize, _allItems.Count);
            
            return new PageInfo
            {
                CurrentPage = _currentPage + 1, // 1-based for display
                TotalPages = _totalPages,
                StartIndex = startIndex,
                EndIndex = endIndex,
                TotalItems = _allItems.Count,
                PageSize = _pageSize
            };
        }
        
        /// <summary>
        /// Update the complete list of items and recalculate pagination
        /// </summary>
        /// <param name="newItems">New list of items</param>
        /// <param name="resetPage">Whether to reset to first page</param>
        public void UpdateItems(List<ImageMetadata> newItems, bool resetPage = true)
        {
            _allItems.Clear();
            _allItems.AddRange(newItems);
            
            CalculateTotalPages();
            
            if (resetPage)
            {
                GoToFirstPage();
            }
            else
            {
                // Ensure current page is still valid
                if (_currentPage >= _totalPages)
                {
                    GoToLastPage();
                }
                else
                {
                    OnPageChanged();
                }
            }
            
            Logger.LogInfo($"Items updated: {newItems.Count}, total pages: {_totalPages}", "PaginationService");
        }
        
        /// <summary>
        /// Add items to the collection
        /// </summary>
        /// <param name="items">Items to add</param>
        /// <param name="append">Whether to append to existing items</param>
        public void AddItems(IEnumerable<ImageMetadata> items, bool append = true)
        {
            var itemsList = items.ToList();
            var oldCount = _allItems.Count;
            
            if (append)
            {
                _allItems.AddRange(itemsList);
            }
            else
            {
                _allItems.Clear();
                _allItems.AddRange(itemsList);
            }
            
            var newTotalPages = (int)Math.Ceiling((double)_allItems.Count / _pageSize);
            
            if (newTotalPages != _totalPages)
            {
                _totalPages = newTotalPages;
                
                // If we're on the last page and new items were added, stay on last page
                if (append && _currentPage == _totalPages - 1 && oldCount < _allItems.Count)
                {
                    // Stay on last page
                }
                else if (_currentPage >= _totalPages)
                {
                    GoToLastPage();
                }
            }
            
            OnPageChanged();
            
            Logger.LogInfo($"Added {itemsList.Count} items, total: {_allItems.Count}, pages: {_totalPages}", "PaginationService");
        }
        
        /// <summary>
        /// Remove items from the collection
        /// </summary>
        /// <param name="predicate">Predicate to select items to remove</param>
        public void RemoveItems(Func<ImageMetadata, bool> predicate)
        {
            var removedCount = _allItems.RemoveAll(predicate);
            
            CalculateTotalPages();
            
            // If current page is no longer valid, go to last page
            if (_currentPage >= _totalPages)
            {
                GoToLastPage();
            }
            else
            {
                OnPageChanged();
            }
            
            Logger.LogInfo($"Removed {removedCount} items, remaining: {_allItems.Count}, pages: {_totalPages}", "PaginationService");
        }
        
        /// <summary>
        /// Clear all items
        /// </summary>
        public void ClearItems()
        {
            _allItems.Clear();
            _totalPages = 0;
            _currentPage = 0;
            
            OnPageChanged();
            
            Logger.LogInfo("All items cleared", "PaginationService");
        }
        
        /// <summary>
        /// Get page numbers for display (with ellipsis for large page counts)
        /// </summary>
        /// <param name="maxPagesToShow">Maximum number of page numbers to display</param>
        /// <returns>List of page numbers for display</returns>
        public List<PageDisplayInfo> GetPageNumbersForDisplay(int maxPagesToShow = 7)
        {
            var pageNumbers = new List<PageDisplayInfo>();
            
            if (_totalPages <= maxPagesToShow)
            {
                // Show all pages
                for (int i = 0; i < _totalPages; i++)
                {
                    pageNumbers.Add(new PageDisplayInfo
                    {
                        PageIndex = i,
                        DisplayText = (i + 1).ToString(),
                        IsCurrentPage = i == _currentPage
                    });
                }
            }
            else
            {
                // Show first page
                pageNumbers.Add(new PageDisplayInfo
                {
                    PageIndex = 0,
                    DisplayText = "1",
                    IsCurrentPage = _currentPage == 0
                });
                
                // Calculate ellipsis
                var startPage = Math.Max(1, _currentPage - 2);
                var endPage = Math.Min(_totalPages - 2, _currentPage + 2);
                
                // Add ellipsis if needed
                if (startPage > 1)
                {
                    pageNumbers.Add(new PageDisplayInfo { DisplayText = "...", IsEllipsis = true });
                }
                
                // Show middle pages
                for (int i = startPage; i <= endPage; i++)
                {
                    pageNumbers.Add(new PageDisplayInfo
                    {
                        PageIndex = i,
                        DisplayText = (i + 1).ToString(),
                        IsCurrentPage = i == _currentPage
                    });
                }
                
                // Add ellipsis if needed
                if (endPage < _totalPages - 2)
                {
                    pageNumbers.Add(new PageDisplayInfo { DisplayText = "...", IsEllipsis = true });
                }
                
                // Show last page
                pageNumbers.Add(new PageDisplayInfo
                {
                    PageIndex = _totalPages - 1,
                    DisplayText = _totalPages.ToString(),
                    IsCurrentPage = _currentPage == _totalPages - 1
                });
            }
            
            return pageNumbers;
        }
        
        /// <summary>
        /// Change page size
        /// </summary>
        /// <param name="newPageSize">New page size</param>
        /// <param name="resetPage">Whether to reset to first page</param>
        public void ChangePageSize(int newPageSize, bool resetPage = true)
        {
            if (newPageSize <= 0)
                return;
            
            _pageSize = newPageSize;
            CalculateTotalPages();
            
            if (resetPage)
            {
                GoToFirstPage();
            }
            else
            {
                // Ensure current page is still valid
                if (_currentPage >= _totalPages)
                {
                    GoToLastPage();
                }
                else
                {
                    OnPageChanged();
                }
            }
            
            Logger.LogInfo($"Page size changed to: {newPageSize}, total pages: {_totalPages}", "PaginationService");
        }
        
        /// <summary>
        /// Trigger load more event
        /// </summary>
        public void LoadMore()
        {
            LoadMoreRequested?.Invoke(this, new LoadMoreEventArgs
            {
                CurrentPage = _currentPage,
                PageSize = _pageSize
            });
        }
        
        /// <summary>
        /// Raise page changed event
        /// </summary>
        private void OnPageChanged()
        {
            var args = new PageChangedEventArgs
            {
                CurrentPage = _currentPage,
                TotalPages = _totalPages,
                PageItems = GetPageItems(_currentPage),
                PageInfo = GetPageInfo()
            };
            
            PageChanged?.Invoke(this, args);
        }
        
        /// <summary>
        /// Dispose resources
        /// </summary>
        public void Dispose()
        {
            if (!_isDisposed)
            {
                _allItems.Clear();
                
                _isDisposed = true;
                
                Logger.LogInfo("PaginationService disposed", "PaginationService");
            }
            
            GC.SuppressFinalize(this);
        }
        
        ~PaginationService()
        {
            Dispose();
        }
    }
    
    /// <summary>
    /// Page changed event arguments
    /// </summary>
    public class PageChangedEventArgs : EventArgs
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public List<ImageMetadata> PageItems { get; set; } = new List<ImageMetadata>();
        public PageInfo PageInfo { get; set; } = new PageInfo();
    }
    
    /// <summary>
    /// Load more event arguments
    /// </summary>
    public class LoadMoreEventArgs : EventArgs
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
    
    /// <summary>
    /// Page information
    /// </summary>
    public class PageInfo
    {
        public int CurrentPage { get; set; } // 1-based
        public int TotalPages { get; set; }
        public int StartIndex { get; set; }
        public int EndIndex { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
        
        public string DisplayText => $"Showing {StartIndex}-{EndIndex} of {TotalItems} items ({CurrentPage} of {TotalPages})";
    }
    
    /// <summary>
    /// Page display information
    /// </summary>
    public class PageDisplayInfo
    {
        public int PageIndex { get; set; }
        public string DisplayText { get; set; } = string.Empty;
        public bool IsCurrentPage { get; set; }
        public bool IsEllipsis { get; set; }
    }
}