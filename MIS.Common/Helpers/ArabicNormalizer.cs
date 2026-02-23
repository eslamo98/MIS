using System;
using System.Text;
using System.Text.RegularExpressions;

namespace MIS.Common.Helpers
{
    public static class ArabicNormalizer
    {
        /// <summary>
        /// Normalizes Arabic text for consistent searching and storage
        /// </summary>
        public static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            // Normalize Arabic characters
            text = NormalizeArabicCharacters(text);

            // Remove diacritics (Tashkeel)
            text = RemoveDiacritics(text);

            // Normalize whitespace
            text = NormalizeWhitespace(text);

            return text.Trim();
        }

        /// <summary>
        /// Normalizes different forms of Arabic characters to a standard form
        /// </summary>
        private static string NormalizeArabicCharacters(string text)
        {
            // Normalize Alef variations
            text = text.Replace('أ', 'ا')
                      .Replace('إ', 'ا')
                      .Replace('آ', 'ا')
                      .Replace('ٱ', 'ا');

            // Normalize Teh Marbuta
            text = text.Replace('ة', 'ه');

            // Normalize Yeh variations
            text = text.Replace('ى', 'ي')
                      .Replace('ئ', 'ي');

            // Normalize Waw with Hamza
            text = text.Replace('ؤ', 'و');

            return text;
        }

        /// <summary>
        /// Removes Arabic diacritics (Tashkeel)
        /// </summary>
        public static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            // Arabic diacritics Unicode ranges
            var arabicDiacritics = new char[]
            {
                '\u064B', // Fathatan
                '\u064C', // Dammatan
                '\u064D', // Kasratan
                '\u064E', // Fatha
                '\u064F', // Damma
                '\u0650', // Kasra
                '\u0651', // Shadda
                '\u0652', // Sukun
                '\u0653', // Maddah
                '\u0654', // Hamza above
                '\u0655', // Hamza below
                '\u0656', // Subscript Alef
                '\u0657', // Inverted Damma
                '\u0658', // Mark Noon Ghunna
                '\u0670'  // Superscript Alef
            };

            foreach (var diacritic in arabicDiacritics)
            {
                text = text.Replace(diacritic.ToString(), string.Empty);
            }

            return text;
        }

        /// <summary>
        /// Normalizes whitespace characters
        /// </summary>
        private static string NormalizeWhitespace(string text)
        {
            // Replace multiple spaces with single space
            text = Regex.Replace(text, @"\s+", " ");

            // Replace Arabic space with normal space
            text = text.Replace('\u200c', ' '); // Zero-width non-joiner
            text = text.Replace('\u200d', ' '); // Zero-width joiner

            return text;
        }

        /// <summary>
        /// Prepares text for full-text search
        /// </summary>
        public static string PrepareForSearch(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            text = Normalize(text);
            text = text.ToLowerInvariant();

            return text;
        }

        /// <summary>
        /// Checks if text contains Arabic characters
        /// </summary>
        public static bool ContainsArabic(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return Regex.IsMatch(text, @"[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF]");
        }

        /// <summary>
        /// Converts Arabic numbers to English numbers
        /// </summary>
        public static string ArabicToEnglishNumbers(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var arabicNumbers = new char[] { '٠', '١', '٢', '٣', '٤', '٥', '٦', '٧', '٨', '٩' };
            var englishNumbers = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

            for (int i = 0; i < arabicNumbers.Length; i++)
            {
                text = text.Replace(arabicNumbers[i], englishNumbers[i]);
            }

            // Also handle Persian/Farsi numbers
            text = text.Replace('۰', '0')
                      .Replace('۱', '1')
                      .Replace('۲', '2')
                      .Replace('۳', '3')
                      .Replace('۴', '4')
                      .Replace('۵', '5')
                      .Replace('۶', '6')
                      .Replace('۷', '7')
                      .Replace('۸', '8')
                      .Replace('۹', '9');

            return text;
        }

        /// <summary>
        /// Converts English numbers to Arabic numbers
        /// </summary>
        public static string EnglishToArabicNumbers(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var englishNumbers = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            var arabicNumbers = new char[] { '٠', '١', '٢', '٣', '٤', '٥', '٦', '٧', '٨', '٩' };

            for (int i = 0; i < englishNumbers.Length; i++)
            {
                text = text.Replace(englishNumbers[i], arabicNumbers[i]);
            }

            return text;
        }

        /// <summary>
        /// Reverses Arabic text for proper RTL display in some contexts
        /// </summary>
        public static string ReverseArabicText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var words = text.Split(' ');
            Array.Reverse(words);
            return string.Join(" ", words);
        }

        /// <summary>
        /// Validates if string is valid Arabic text
        /// </summary>
        public static bool IsValidArabicText(string text, bool allowNumbers = true, bool allowSpaces = true)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            var pattern = @"^[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF";

            if (allowNumbers)
                pattern += @"0-9٠-٩";

            if (allowSpaces)
                pattern += @"\s";

            pattern += "]+$";

            return Regex.IsMatch(text, pattern);
        }
    }
}