using System.Text.Json.Serialization;

namespace MIS.Common.Models
{
    /// <summary>
    /// Standard API response wrapper
    /// </summary>
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<ValidationError> Errors { get; set; }
        public string ErrorCode { get; set; }
        public DateTime Timestamp { get; set; }

        public ApiResponse()
        {
            Timestamp = DateTime.UtcNow;
            Errors = new List<ValidationError>();
        }

        public ApiResponse(T data, string message = null)
        {
            IsSuccess = true;
            Data = data;
            Message = message ?? "Request completed successfully";
            Timestamp = DateTime.UtcNow;
            Errors = new List<ValidationError>();
        }

        public ApiResponse(string message, string errorCode = null)
        {
            IsSuccess = false;
            Message = message;
            ErrorCode = errorCode;
            Timestamp = DateTime.UtcNow;
            Errors = new List<ValidationError>();
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = null)
        {
            return new ApiResponse<T>(data, message);
        }

        public static ApiResponse<T> FailureResponse(string message, string errorCode = null)
        {
            return new ApiResponse<T>(message, errorCode);
        }

        public static ApiResponse<T> ValidationFailure(List<ValidationError> errors)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = "Validation failed",
                ErrorCode = "VALIDATION_ERROR",
                Errors = errors,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// API response without data
    /// </summary>
    public class ApiResponse : ApiResponse<object>
    {
        public ApiResponse() : base() { }

        public ApiResponse(string message, string errorCode = null) : base(message, errorCode) { }

        public static ApiResponse Success(string message = "Request completed successfully")
        {
            return new ApiResponse
            {
                IsSuccess = true,
                Message = message,
                Timestamp = DateTime.UtcNow
            };
        }

        public static ApiResponse Failure(string message, string errorCode = null)
        {
            return new ApiResponse(message, errorCode);
        }
    }
}