namespace MIS.Application.Common.Models
{
    /// <summary>
    /// Base parameters for paginated requests
    /// </summary>
    public class BaseParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 10;
        private int _pageIndex = 1;

        /// <summary>
        /// Page number (1-based indexing)
        /// </summary>
        public int PageIndex
        {
            get => _pageIndex;
            set => _pageIndex = value < 1 ? 1 : value;
        }

        /// <summary>
        /// Number of items per page
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
        }

        /// <summary>
        /// Calculates the number of items to skip
        /// </summary>
        public int Skip => (PageIndex - 1) * PageSize;

        /// <summary>
        /// Gets the number of items to take
        /// </summary>
        public int Take => PageSize;

        /// <summary>
        /// Search term for filtering
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Sort field name
        /// </summary>
        public string SortBy { get; set; }

        /// <summary>
        /// Sort direction (true = descending, false = ascending)
        /// </summary>
        public bool SortDescending { get; set; }
    }
}