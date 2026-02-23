using MIS.Common.Helpers;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MIS.Common.Extensions
{
    public static class StringExtensions
    {
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        public static bool IsNullOrWhiteSpace(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        public static string ToTitleCase(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }

        public static string Truncate(this string str, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrWhiteSpace(str) || str.Length <= maxLength)
                return str;

            return str.Substring(0, maxLength) + suffix;
        }

        public static string RemoveSpecialCharacters(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            return Regex.Replace(str, @"[^a-zA-Z0-9\u0600-\u06FF\s]", "");
        }

        public static string ToSlug(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            str = str.ToLowerInvariant();
            str = Regex.Replace(str, @"\s+", "-");
            str = Regex.Replace(str, @"[^a-z0-9\-]", "");
            str = Regex.Replace(str, @"-+", "-");
            str = str.Trim('-');

            return str;
        }

        public static bool IsValidEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPhoneNumber(this string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var regex = new Regex(@"^[\d\s\-\+\(\)]+$");
            return regex.IsMatch(phoneNumber);
        }

        public static string NormalizeArabic(this string str)
        {
            return ArabicNormalizer.Normalize(str);
        }

        public static bool ContainsArabic(this string str)
        {
            return ArabicNormalizer.ContainsArabic(str);
        }

        public static string MaskEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return email;

            var parts = email.Split('@');
            var localPart = parts[0];
            var domain = parts[1];

            if (localPart.Length <= 2)
                return $"{localPart[0]}***@{domain}";

            return $"{localPart[0]}***{localPart[^1]}@{domain}";
        }

        public static string MaskPhoneNumber(this string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length < 4)
                return phoneNumber;

            var visibleDigits = 4;
            var masked = new string('*', phoneNumber.Length - visibleDigits);
            return masked + phoneNumber.Substring(phoneNumber.Length - visibleDigits);
        }
    }
}