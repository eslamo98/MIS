using System;

namespace MIS.Domain.Common
{
    public static class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string User = "User";
        public const string Viewer = "Viewer";
    }

    // ================= ACTION TYPES =================
    public static class ActionTypes
    {
        public const string Create = "CREATE";
        public const string Read = "READ";
        public const string Update = "UPDATE";
        public const string Delete = "DELETE";
        public const string Print = "PRINT";
        public const string Export = "EXPORT";
        public const string Manage = "MANAGE";
        public const string Approve = "APPROVE";
        public const string Assign = "ASSIGN";
    }

    // ================= MODULES =================
    public static class Modules
    {
        public const string Users = "USER";
        public const string Reports = "REPORT";
        public const string Roles = "ROLES";
        public const string Dashboard = "DASHBOARD";
        public const string Settings = "SETTING";
        public const string Orders = "ORDER";
        public const string Module = "MODULE";
    }

    /// <summary>
    /// Permission code constants
    /// Convention: {Module}.{Action}
    /// Example: USER.CREATE
    /// </summary>
    public static class Permissions
    {
        // ================= USERS =================
        public static class Users
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Users}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Users}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Users}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Users}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Users}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Users}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Users}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Users}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Users}";
        }

        // ================= ROLES =================
        public static class RolesModule
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Roles}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Roles}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Roles}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Roles}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Roles}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Roles}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Roles}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Roles}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Roles}";
        }

        // ================= MODULES =================
        public static class ModulesPermission
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Module}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Module}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Module}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Module}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Module}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Module}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Module}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Module}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Module}";
        }

        // ================= ORDERS =================
        public static class Orders
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Orders}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Orders}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Orders}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Orders}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Orders}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Orders}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Orders}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Orders}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Orders}";
        }

        // ================= REPORTS =================
        public static class Reports
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Reports}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Reports}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Reports}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Reports}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Reports}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Reports}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Reports}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Reports}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Reports}";
        }

        // ================= DASHBOARD =================
        public static class Dashboard
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Dashboard}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Dashboard}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Dashboard}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Dashboard}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Dashboard}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Dashboard}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Dashboard}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Dashboard}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Dashboard}";
        }

        // ================= SETTINGS =================
        public static class Settings
        {
            public const string Create = $"{ActionTypes.Create}.{Modules.Settings}";
            public const string Read = $"{ActionTypes.Read}.{Modules.Settings}";
            public const string Update = $"{ActionTypes.Update}.{Modules.Settings}";
            public const string Delete = $"{ActionTypes.Delete}.{Modules.Settings}";
            public const string Print = $"{ActionTypes.Print}.{Modules.Settings}";
            public const string Export = $"{ActionTypes.Export}.{Modules.Settings}";
            public const string Manage = $"{ActionTypes.Manage}.{Modules.Settings}";
            public const string Approve = $"{ActionTypes.Approve}.{Modules.Settings}";
            public const string Assign = $"{ActionTypes.Assign}.{Modules.Settings}";
        }
    }
}