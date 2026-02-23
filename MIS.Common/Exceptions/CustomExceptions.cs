using MIS.Common.Constants;
using MIS.Common.Models;
using System;
using System.Collections.Generic;

namespace MIS.Common.Exceptions
{
    /// <summary>
    /// Base exception class for all custom exceptions
    /// </summary>


    /// <summary>
    /// Validation exception with multiple validation errors
    /// </summary>
    public class ValidationException : BaseException
    {
        public List<ValidationError> ValidationErrors { get; set; }

        public ValidationException(List<ValidationError> errors)
            : base("Validation failed", 400, ErrorCodes.VALIDATION_ERROR)
        {
            ValidationErrors = errors;
        }

        public ValidationException(string field, string message)
            : base("Validation failed", 400, ErrorCodes.VALIDATION_ERROR)
        {
            ValidationErrors = new List<ValidationError>
            {
                new ValidationError(field, message)
            };
        }
    }

    /// <summary>
    /// Not found exception (404)
    /// </summary>
    public class NotFoundException : BaseException
    {
        public NotFoundException(string message)
            : base(message, 404, ErrorCodes.NOT_FOUND)
        {
        }
    }

    /// <summary>
    /// Unauthorized exception (401)
    /// </summary>
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Unauthorized access")
            : base(message, 401, ErrorCodes.UNAUTHORIZED)
        {
        }
    }

    /// <summary>
    /// Forbidden exception (403)
    /// </summary>
    public class ForbiddenException : BaseException
    {
        public ForbiddenException(string message = "Access forbidden")
            : base(message, 403, ErrorCodes.FORBIDDEN)
        {
        }
    }

    /// <summary>
    /// Business logic exception (400)
    /// </summary>
    public class BusinessException : BaseException
    {
        public BusinessException(string message, string errorCode = null)
            : base(message, 400, errorCode ?? ErrorCodes.BUSINESS_ERROR)
        {
        }
    }

    /// <summary>
    /// Conflict exception (409) - for duplicate resources
    /// </summary>
    public class ConflictException : BaseException
    {
        public ConflictException(string message)
            : base(message, 409, ErrorCodes.CONFLICT)
        {
        }
    }

    /// <summary>
    /// Database exception (500)
    /// </summary>
    public class DatabaseException : BaseException
    {
        public string Query { get; set; }
        public object Parameters { get; set; }

        public DatabaseException(string message)
            : base(message, ErrorCodes.DATABASE_ERROR, 500)
        {
        }

        public DatabaseException(string message, Exception innerException)
            : base(message, ErrorCodes.DATABASE_ERROR, 500, innerException)
        {
        }

        public DatabaseException(string message, string query, object parameters = null)
            : base(message, ErrorCodes.DATABASE_ERROR, 500)
        {
            Query = query;
            Parameters = parameters;
        }

        public DatabaseException(string message, string query, Exception innerException, object parameters = null)
            : base(message, ErrorCodes.DATABASE_ERROR, 500, innerException)
        {
            Query = query;
            Parameters = parameters;
        }
    }


    // ========================================================================
    // AUTH-SPECIFIC EXCEPTIONS
    // ========================================================================

    /// <summary>
    /// Invalid credentials exception - thrown when username/password is wrong
    /// </summary>
    public class InvalidCredentialsException : UnauthorizedException
    {
        public InvalidCredentialsException()
            : base("Invalid username or password")
        {
            ErrorCode = ErrorCodes.INVALID_CREDENTIALS;
        }
    }

    /// <summary>
    /// Invalid token exception - thrown when JWT or refresh token is invalid/expired
    /// </summary>
    public class InvalidTokenException : UnauthorizedException
    {
        public InvalidTokenException(string message = "Invalid or expired token")
            : base(message)
        {
            ErrorCode = ErrorCodes.INVALID_TOKEN;
        }
    }

    /// <summary>
    /// User not found exception - thrown when user doesn't exist
    /// </summary>
    public class UserNotFoundException : NotFoundException
    {
        public UserNotFoundException(string identifier)
            : base($"User not found: {identifier}")
        {
            ErrorCode = ErrorCodes.USER_NOT_FOUND;
        }

        public UserNotFoundException(long userId)
            : base($"User with ID {userId} not found")
        {
            ErrorCode = ErrorCodes.USER_NOT_FOUND;
        }
    }

    /// <summary>
    /// User inactive exception - thrown when user account is deactivated
    /// </summary>
    public class UserInactiveException : UnauthorizedException
    {
        public UserInactiveException()
            : base("User account is inactive or has been disabled")
        {
            ErrorCode = ErrorCodes.USER_INACTIVE;
        }

        public UserInactiveException(string username)
            : base($"User account '{username}' is inactive or has been disabled")
        {
            ErrorCode = ErrorCodes.USER_INACTIVE;
        }
    }

    /// <summary>
    /// Duplicate user exception - thrown when trying to create user with existing username/email
    /// </summary>
    public class DuplicateUserException : ConflictException
    {
        public DuplicateUserException(string field)
            : base($"User with this {field} already exists")
        {
            ErrorCode = ErrorCodes.DUPLICATE_USER;
        }

        public DuplicateUserException(string field, string value)
            : base($"User with {field} '{value}' already exists")
        {
            ErrorCode = ErrorCodes.DUPLICATE_USER;
        }

        public DuplicateUserException(string message, bool onlyMessage)
            : base($"{message}")
        {
            ErrorCode = ErrorCodes.DUPLICATE_USER;
        }
    }

    /// <summary>
    /// Password mismatch exception - for change password scenarios
    /// </summary>
    public class PasswordMismatchException : UnauthorizedException
    {
        public PasswordMismatchException()
            : base("Current password is incorrect")
        {
            ErrorCode = ErrorCodes.PASSWORD_MISMATCH;
        }
    }

    /// <summary>
    /// Email not confirmed exception
    /// </summary>
    public class EmailNotConfirmedException : UnauthorizedException
    {
        public EmailNotConfirmedException()
            : base("Email address has not been confirmed. Please verify your email.")
        {
            ErrorCode = ErrorCodes.EMAIL_NOT_CONFIRMED;
        }
    }

    /// <summary>
    /// Account locked exception - for failed login attempts
    /// </summary>
    public class AccountLockedException : UnauthorizedException
    {
        public AccountLockedException(DateTime? unlockTime = null)
            : base(unlockTime.HasValue
                ? $"Account is locked. Try again after {unlockTime.Value:yyyy-MM-dd HH:mm:ss} UTC"
                : "Account is locked due to multiple failed login attempts")
        {
            ErrorCode = ErrorCodes.ACCOUNT_LOCKED;
        }
    }

    /// <summary>
    /// Weak password exception
    /// </summary>
    public class WeakPasswordException : ValidationException
    {
        public WeakPasswordException(string message)
            : base("Password", message)
        {
            ErrorCode = ErrorCodes.WEAK_PASSWORD;
        }
    }

    /// <summary>
    /// Token expired exception
    /// </summary>
    public class TokenExpiredException : UnauthorizedException
    {
        public TokenExpiredException(string tokenType = "Token")
            : base($"{tokenType} has expired")
        {
            ErrorCode = ErrorCodes.TOKEN_EXPIRED;
        }
    }

    /// <summary>
    /// Token revoked exception
    /// </summary>
    public class TokenRevokedException : UnauthorizedException
    {
        public TokenRevokedException()
            : base("Token has been revoked")
        {
            ErrorCode = ErrorCodes.TOKEN_REVOKED;
        }
    }
}