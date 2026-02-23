using MIS.Common.Constants;
using System;

namespace MIS.Common.Exceptions
{
    public abstract class BaseException : Exception
    {
        public string ErrorCode { get; set; }
        public int StatusCode { get; set; }

        public BaseException(string message, int statusCode = 500, string errorCode = null)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode ?? ErrorCodes.INTERNAL_SERVER_ERROR;
        }

        protected BaseException(string message, string errorCode, int statusCode)
            : base(message)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
        }

        protected BaseException(string message, string errorCode, int statusCode, Exception innerException)
            : base(message, innerException)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
        }
    }
}