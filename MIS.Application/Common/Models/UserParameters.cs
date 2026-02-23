using MIS.Common.Models;

namespace MIS.Application.Common.Models
{
    /// <summary>
    /// User search and pagination parameters
    /// Inherits from BaseParameters to support pagination, sorting, and basic search
    /// Extends with user-specific search fields
    /// </summary>
    public class UserParameters : BaseParameters
    {
        /// <summary>
        /// Filter by user's active status
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Filter by user status (UnderApprove, Approved, Freezed)
        /// </summary>
        public int? StatusId { get; set; }

        /// <summary>
        /// Filter users created after this date
        /// </summary>
        public DateTime? CreatedFromDate { get; set; }

        /// <summary>
        /// Filter users created before this date
        /// </summary>
        public DateTime? CreatedToDate { get; set; }

        /// <summary>
        /// Filter users with last login after this date
        /// </summary>
        public DateTime? LastLoginFromDate { get; set; }

        /// <summary>
        /// Filter users with last login before this date
        /// </summary>
        public DateTime? LastLoginToDate { get; set; }

        /// <summary>
        /// Filter by specific role name
        /// </summary>
        public string? RoleName { get; set; }

        /// <summary>
        /// Default constructor initializes with sensible defaults
        /// </summary>
        public UserParameters()
        {
            PageIndex = 1;
            PageSize = 10;
            SortBy = "UserName";
            SortDescending = false;
            IsActive = null; // All users by default
        }
    }
}
