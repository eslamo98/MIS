using MIS.Common.Models;

namespace MIS.Application.Common.Models
{
    /// <summary>
    /// Permission search and pagination parameters
    /// Inherits from BaseParameters to support pagination, sorting, and basic search
    /// Extends with permission-specific search fields
    /// </summary>
    public class PermissionParameters : BaseParameters
    {
        /// <summary>
        /// Filter by module name
        /// </summary>
        public string? Module { get; set; }


        /// <summary>
        /// Filter by module id
        /// </summary>
        public int? ModuleId { get; set; }

        /// <summary>
        /// Filter by permission code pattern
        /// </summary>
        public string? CodePattern { get; set; }

        /// <summary>
        /// Filter permissions with assigned roles count greater than this value
        /// </summary>
        public int? MinRoleCount { get; set; }

        /// <summary>
        /// Filter permissions with assigned users count greater than this value
        /// </summary>
        public int? MinUserCount { get; set; }

        /// <summary>
        /// Default constructor initializes with sensible defaults
        /// </summary>
        public PermissionParameters()
        {
            PageIndex = 1;
            PageSize = 10;
            SortBy = "Code";
            SortDescending = false;
        }
    }
}
