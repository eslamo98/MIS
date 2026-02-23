namespace MIS.Common.Constants
{
    public static class ErrorCodes
    {
        // General errors
        public const string INTERNAL_SERVER_ERROR = "INTERNAL_SERVER_ERROR";
        public const string VALIDATION_ERROR = "VALIDATION_ERROR";
        public const string NOT_FOUND = "NOT_FOUND";
        public const string UNAUTHORIZED = "UNAUTHORIZED";
        public const string FORBIDDEN = "FORBIDDEN";
        public const string CONFLICT = "CONFLICT";
        public const string BAD_REQUEST = "BAD_REQUEST";
        public const string DATABASE_ERROR = "DATABASE_ERROR";
        public const string BUSINESS_ERROR = "BUSINESS_ERROR";

        // Authentication/Authorization
        public const string INVALID_CREDENTIALS = "INVALID_CREDENTIALS";
        public const string TOKEN_EXPIRED = "TOKEN_EXPIRED";
        public const string INVALID_TOKEN = "INVALID_TOKEN";
        public const string ACCOUNT_LOCKED = "ACCOUNT_LOCKED";
        public const string EMAIL_NOT_CONFIRMED = "EMAIL_NOT_CONFIRMED";
        public const string TOKEN_REVOKED = "TOKEN_REVOKED";

        // Business logic errors
        public const string DUPLICATE_ENTRY = "DUPLICATE_ENTRY";
        public const string INSUFFICIENT_STOCK = "INSUFFICIENT_STOCK";
        public const string INVALID_OPERATION = "INVALID_OPERATION";
        public const string RESOURCE_IN_USE = "RESOURCE_IN_USE";

        // File upload errors
        public const string FILE_TOO_LARGE = "FILE_TOO_LARGE";
        public const string INVALID_FILE_TYPE = "INVALID_FILE_TYPE";
        public const string FILE_UPLOAD_FAILED = "FILE_UPLOAD_FAILED";


        // User-related errors
        public const string USER_NOT_FOUND = "USER_NOT_FOUND";
        public const string USER_INACTIVE = "USER_INACTIVE";
        public const string DUPLICATE_USER = "DUPLICATE_USER";
   

        // Password errors
        public const string PASSWORD_MISMATCH = "PASSWORD_MISMATCH";
        public const string WEAK_PASSWORD = "WEAK_PASSWORD";
    }

    public static class UserMessages
    {
        public const string CreateSuccess = "User created successfully";
        public const string UpdateSuccess = "User updated successfully";
        public const string DeactivateSuccess = "User deactivated successfully";
        public const string DeleteSuccess = "User deleted successfully";
        public const string NotFound = "User not found";
        public const string AlreadyDeactivated = "User is already deactivated";
        public const string DuplicateUserName = "Username is already taken";
        public const string DuplicateEmail = "Email is already in use";
    }

    public static class FileConstants
    {
        // File size limits (in bytes)
        public const long MaxImageSize = 5 * 1024 * 1024; // 5MB
        public const long MaxDocumentSize = 10 * 1024 * 1024; // 10MB
        public const long MaxVideoSize = 100 * 1024 * 1024; // 100MB

        // Allowed file extensions
        public static readonly List<string> ImageExtensions = new()
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"
        };

        public static readonly List<string> DocumentExtensions = new()
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt"
        };

        public static readonly List<string> VideoExtensions = new()
        {
            ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv"
        };

        public static readonly List<string> AudioExtensions = new()
        {
            ".mp3", ".wav", ".ogg", ".flac"
        };

        // Upload folders
        public const string ProfileImagesFolder = "profiles";
        public const string ProductImagesFolder = "products";
        public const string DocumentsFolder = "documents";
        public const string TempFolder = "temp";
    }

    public static class CacheConstants
    {
        public const string UserPrefix = "user:";
        public const string RolePrefix = "role:";
        public const string PermissionPrefix = "perm:";
        public const string ModulePrefix = "mod:";

        public static string User(int id) => $"{UserPrefix}{id}";
        public static string UserPermissions(int id) => $"{UserPrefix}{id}:permissions";
        public static string UserRoles(int id) => $"{UserPrefix}{id}:roles";
        public static string RolePermissions(int id) => $"{RolePrefix}{id}:permissions";
        public static string ModulePermissions(int id) => $"{ModulePrefix}{id}:permissions";
        
        public const string AllModules = "mod:all";
        public const string AllPermissions = "perm:all";
    }
}