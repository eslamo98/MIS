using System;
using System.Data;

namespace MIS.Common.Extensions
{
    public static class DataReaderExtensions
    {
        public static T GetValue<T>(this IDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? default : (T)reader.GetValue(ordinal);
        }

        public static T GetValueOrDefault<T>(this IDataReader reader, string columnName, T defaultValue = default)
        {
            try
            {
                var ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? defaultValue : (T)reader.GetValue(ordinal);
            }
            catch
            {
                return defaultValue;
            }
        }

        public static string GetString(this IDataReader reader, string columnName)
        {
            return GetValue<string>(reader, columnName);
        }

        public static int GetInt32(this IDataReader reader, string columnName)
        {
            return GetValue<int>(reader, columnName);
        }

        public static int? GetNullableInt32(this IDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
        }

        public static decimal GetDecimal(this IDataReader reader, string columnName)
        {
            return GetValue<decimal>(reader, columnName);
        }

        public static decimal? GetNullableDecimal(this IDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);
        }

        public static DateTime GetDateTime(this IDataReader reader, string columnName)
        {
            return GetValue<DateTime>(reader, columnName);
        }

        public static DateTime? GetNullableDateTime(this IDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
        }

        public static bool GetBoolean(this IDataReader reader, string columnName)
        {
            return GetValue<bool>(reader, columnName);
        }

        public static bool? GetNullableBoolean(this IDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetBoolean(ordinal);
        }

        public static Guid GetGuid(this IDataReader reader, string columnName)
        {
            return GetValue<Guid>(reader, columnName);
        }

        public static Guid? GetNullableGuid(this IDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetGuid(ordinal);
        }
    }
}