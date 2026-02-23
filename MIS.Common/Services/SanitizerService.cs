using Ganss.Xss;
using System;
using System.Text.RegularExpressions;

namespace MIS.Common.Services
{
    public interface ISanitizerService
    {
        string SanitizeHtml(string input);
        string SanitizeString(string input);
        string RemoveHtmlTags(string input);
        string SanitizeSql(string input);
        string SanitizeFileName(string fileName);
    }

    public class SanitizerService : ISanitizerService
    {
        private readonly HtmlSanitizer _htmlSanitizer;

        public SanitizerService()
        {
            _htmlSanitizer = new HtmlSanitizer();

            // Configure allowed tags and attributes
            _htmlSanitizer.AllowedTags.Clear();
            _htmlSanitizer.AllowedTags.Add("p");
            _htmlSanitizer.AllowedTags.Add("br");
            _htmlSanitizer.AllowedTags.Add("strong");
            _htmlSanitizer.AllowedTags.Add("em");
            _htmlSanitizer.AllowedTags.Add("u");
            _htmlSanitizer.AllowedTags.Add("ul");
            _htmlSanitizer.AllowedTags.Add("ol");
            _htmlSanitizer.AllowedTags.Add("li");
        }

        public string SanitizeHtml(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return _htmlSanitizer.Sanitize(input);
        }

        public string SanitizeString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Remove dangerous characters
            input = input.Replace("<", "&lt;")
                        .Replace(">", "&gt;")
                        .Replace("\"", "&quot;")
                        .Replace("'", "&#x27;")
                        .Replace("/", "&#x2F;");

            return input.Trim();
        }

        public string RemoveHtmlTags(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return Regex.Replace(input, "<.*?>", string.Empty);
        }

        public string SanitizeSql(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Basic SQL injection prevention (use parameterized queries instead!)
            return input.Replace("'", "''")
                       .Replace(";", "")
                       .Replace("--", "")
                       .Replace("/*", "")
                       .Replace("*/", "")
                       .Replace("xp_", "")
                       .Replace("sp_", "");
        }

        public string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return fileName;

            // Remove invalid file name characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));

            return sanitized.Trim();
        }
    }
}