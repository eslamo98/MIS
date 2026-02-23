using MIS.Common.Models;

namespace MIS.Application.Common.Models
{
    /// <summary>
    /// Role search and pagination parameters
    /// Inherits from BaseParameters to support pagination, sorting, and basic search
    /// Extends with role-specific search fields
    /// </summary>
    public class RoleParameters : BaseParameters
    {
        /// <summary>
        /// Filter roles with assigned permissions count greater than this value
        /// </summary>
        public int? MinPermissionCount { get; set; }

        /// <summary>
        /// Filter roles with assigned users count greater than this value
        /// </summary>
        public int? MinUserCount { get; set; }

        /// <summary>
        /// Filter by specific permission code that role has
        /// </summary>
        public string? HasPermissionCode { get; set; }

        /// <summary>
        /// Default constructor initializes with sensible defaults
        /// </summary>
        public RoleParameters()
        {
            PageIndex = 1;
            PageSize = 10;
            SortBy = "Name";
            SortDescending = false;
        }
    }
}
