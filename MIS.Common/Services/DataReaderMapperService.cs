using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace MIS.Common.Services
{
    public interface IDataReaderMapperService
    {
        T Map<T>(IDataReader reader) where T : new();
        List<T> MapList<T>(IDataReader reader) where T : new();
        T MapWithPrefix<T>(IDataReader reader, string prefix = "") where T : new();
        Dictionary<string, object> MapToDictionary(IDataReader reader);
        List<Dictionary<string, object>> MapToDictionaryList(IDataReader reader);
        T MapDynamic<T>(IDataReader reader, Func<IDataReader, T> customMapper = null) where T : new();
    }

    public class DataReaderMapperService : IDataReaderMapperService
    {
        private readonly Dictionary<Type, PropertyInfo[]> _propertyCache;

        public DataReaderMapperService()
        {
            _propertyCache = new Dictionary<Type, PropertyInfo[]>();
        }

        /// <summary>
        /// Maps a single row from IDataReader to object based on property names
        /// Automatically matches column names to property names (case-insensitive)
        /// </summary>
        public T Map<T>(IDataReader reader) where T : new()
        {
            var obj = new T();
            var properties = GetProperties(typeof(T));
            var columnNames = GetColumnNames(reader);

            foreach (var property in properties)
            {
                if (!property.CanWrite)
                    continue;

                // Try exact match first
                var columnName = columnNames.FirstOrDefault(c =>
                    c.Equals(property.Name, StringComparison.OrdinalIgnoreCase));

                if (columnName == null)
                    continue;

                var ordinal = reader.GetOrdinal(columnName);

                if (reader.IsDBNull(ordinal))
                {
                    if (IsNullable(property.PropertyType))
                        property.SetValue(obj, null);
                    continue;
                }

                var value = reader.GetValue(ordinal);
                var convertedValue = ConvertValue(value, property.PropertyType);
                property.SetValue(obj, convertedValue);
            }

            return obj;
        }

        /// <summary>
        /// Maps all rows from IDataReader to a list of objects
        /// </summary>
        public List<T> MapList<T>(IDataReader reader) where T : new()
        {
            var list = new List<T>();

            while (reader.Read())
            {
                list.Add(Map<T>(reader));
            }

            return list;
        }

        /// <summary>
        /// Maps IDataReader with column name prefix
        /// Example: "Customer_Name" maps to Customer.Name
        /// </summary>
        public T MapWithPrefix<T>(IDataReader reader, string prefix = "") where T : new()
        {
            var obj = new T();
            var properties = GetProperties(typeof(T));
            var columnNames = GetColumnNames(reader);

            foreach (var property in properties)
            {
                if (!property.CanWrite)
                    continue;

                var prefixedName = string.IsNullOrEmpty(prefix)
                    ? property.Name
                    : $"{prefix}_{property.Name}";

                var columnName = columnNames.FirstOrDefault(c =>
                    c.Equals(prefixedName, StringComparison.OrdinalIgnoreCase));

                if (columnName == null)
                    continue;

                var ordinal = reader.GetOrdinal(columnName);

                if (reader.IsDBNull(ordinal))
                {
                    if (IsNullable(property.PropertyType))
                        property.SetValue(obj, null);
                    continue;
                }

                var value = reader.GetValue(ordinal);
                var convertedValue = ConvertValue(value, property.PropertyType);
                property.SetValue(obj, convertedValue);
            }

            return obj;
        }

        /// <summary>
        /// Maps current row to dictionary with column names as keys
        /// </summary>
        public Dictionary<string, object> MapToDictionary(IDataReader reader)
        {
            var dictionary = new Dictionary<string, object>();
            var columnNames = GetColumnNames(reader);

            foreach (var columnName in columnNames)
            {
                var ordinal = reader.GetOrdinal(columnName);
                var value = reader.IsDBNull(ordinal) ? null : reader.GetValue(ordinal);
                dictionary[columnName] = value;
            }

            return dictionary;
        }

        /// <summary>
        /// Maps all rows to list of dictionaries
        /// </summary>
        public List<Dictionary<string, object>> MapToDictionaryList(IDataReader reader)
        {
            var list = new List<Dictionary<string, object>>();

            while (reader.Read())
            {
                list.Add(MapToDictionary(reader));
            }

            return list;
        }

        /// <summary>
        /// Maps with optional custom mapper fallback
        /// </summary>
        public T MapDynamic<T>(IDataReader reader, Func<IDataReader, T> customMapper = null) where T : new()
        {
            if (customMapper != null)
                return customMapper(reader);

            return Map<T>(reader);
        }

        #region Private Helper Methods

        private PropertyInfo[] GetProperties(Type type)
        {
            if (!_propertyCache.TryGetValue(type, out var properties))
            {
                properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                _propertyCache[type] = properties;
            }

            return properties;
        }

        private List<string> GetColumnNames(IDataReader reader)
        {
            var columns = new List<string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                columns.Add(reader.GetName(i));
            }
            return columns;
        }

        private bool IsNullable(Type type)
        {
            return !type.IsValueType || Nullable.GetUnderlyingType(type) != null;
        }

        private object ConvertValue(object value, Type targetType)
        {
            if (value == null || value == DBNull.Value)
                return null;

            // Get underlying type if nullable
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            // Handle Guid
            if (underlyingType == typeof(Guid))
            {
                if (value is string strValue)
                    return Guid.Parse(strValue);
                if (value is byte[] bytesValue)
                    return new Guid(bytesValue);
                return value;
            }

            // Handle Enum
            if (underlyingType.IsEnum)
            {
                if (value is string enumString)
                    return Enum.Parse(underlyingType, enumString);
                return Enum.ToObject(underlyingType, value);
            }

            // Handle DateTime
            if (underlyingType == typeof(DateTime))
            {
                if (value is string dateString)
                    return DateTime.Parse(dateString);
                return Convert.ToDateTime(value);
            }

            // Handle bool
            if (underlyingType == typeof(bool))
            {
                if (value is string boolString)
                    return bool.Parse(boolString);
                if (value is int intValue)
                    return intValue != 0;
                return Convert.ToBoolean(value);
            }

            // Handle decimal/double/float precision
            if (underlyingType == typeof(decimal))
                return Convert.ToDecimal(value);

            if (underlyingType == typeof(double))
                return Convert.ToDouble(value);

            if (underlyingType == typeof(float))
                return Convert.ToSingle(value);

            // Default conversion
            try
            {
                return Convert.ChangeType(value, underlyingType);
            }
            catch
            {
                return value;
            }
        }

        #endregion
    }
}