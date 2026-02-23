using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MIS.Common.Constants;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace MIS.Common.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            ApiResponse<object> response;
            int statusCode;

            switch (exception)
            {
                case ValidationException validationEx:
                    response = ApiResponse.ValidationFailure(validationEx.ValidationErrors);
                    statusCode = validationEx.StatusCode;
                    break;

                case NotFoundException notFoundEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = notFoundEx.Message,
                        ErrorCode = notFoundEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = notFoundEx.StatusCode;
                    break;

                case UnauthorizedException unauthorizedEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = unauthorizedEx.Message,
                        ErrorCode = unauthorizedEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = unauthorizedEx.StatusCode;
                    break;

                case ForbiddenException forbiddenEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = forbiddenEx.Message,
                        ErrorCode = forbiddenEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = forbiddenEx.StatusCode;
                    break;

                case BusinessException businessEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = businessEx.Message,
                        ErrorCode = businessEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = businessEx.StatusCode;
                    break;

                case ConflictException conflictEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = conflictEx.Message,
                        ErrorCode = conflictEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = conflictEx.StatusCode;
                    break;

                case DatabaseException databaseEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = databaseEx.Message,
                        ErrorCode = databaseEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = databaseEx.StatusCode;
                    break;

                case BaseException baseEx:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = baseEx.Message,
                        ErrorCode = baseEx.ErrorCode,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = baseEx.StatusCode;
                    break;

                default:
                    response = new ApiResponse
                    {
                        IsSuccess = false,
                        Message = "An internal server error occurred",
                        ErrorCode = ErrorCodes.INTERNAL_SERVER_ERROR,
                        Timestamp = DateTime.UtcNow
                    };
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            context.Response.StatusCode = statusCode;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            var json = JsonSerializer.Serialize(response, options);
            await context.Response.WriteAsync(json);
        }
    }
}