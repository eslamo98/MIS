using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;

namespace MIS.Common.Services
{
    public interface IFlattenService
    {
        Dictionary<string, object> Flatten(object obj, string prefix = "", int maxDepth = 10);
        Dictionary<string, object> FlattenWithSeparator(object obj, string separator = "_", int maxDepth = 10);
        T Unflatten<T>(Dictionary<string, object> flattenedData) where T : new();
        string ToFlatJson(object obj);
        List<Dictionary<string, object>> FlattenList<T>(IEnumerable<T> list);
    }

    public class FlattenService : IFlattenService
    {
        /// <summary>
        /// Flattens a complex object into a dictionary with dot notation keys
        /// Example: obj.Address.City becomes "Address.City"
        /// </summary>
        public Dictionary<string, object> Flatten(object obj, string prefix = "", int maxDepth = 10)
        {
            return FlattenWithSeparator(obj, ".", prefix, maxDepth);
        }

        /// <summary>
        /// Flattens a complex object with custom separator
        /// </summary>
        public Dictionary<string, object> FlattenWithSeparator(object obj, string separator = "_", int maxDepth = 10)
        {
            return FlattenWithSeparator(obj, separator, "", maxDepth);
        }

        private Dictionary<string, object> FlattenWithSeparator(object obj, string separator, string prefix, int maxDepth, int currentDepth = 0)
        {
            var result = new Dictionary<string, object>();

            if (obj == null || currentDepth >= maxDepth)
                return result;

            var type = obj.GetType();

            // Handle primitive types
            if (IsPrimitiveType(type))
            {
                result[prefix] = obj;
                return result;
            }

            // Handle collections (but not strings)
            if (obj is IEnumerable enumerable && !(obj is string))
            {
                var index = 0;
                foreach (var item in enumerable)
                {
                    var itemPrefix = string.IsNullOrEmpty(prefix)
                        ? $"[{index}]"
                        : $"{prefix}{separator}[{index}]";

                    var flattened = FlattenWithSeparator(item, separator, itemPrefix, maxDepth, currentDepth + 1);
                    foreach (var kvp in flattened)
                    {
                        result[kvp.Key] = kvp.Value;
                    }
                    index++;
                }
                return result;
            }

            // Handle complex objects
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                if (!property.CanRead)
                    continue;

                var value = property.GetValue(obj);
                if (value == null)
                {
                    var key = string.IsNullOrEmpty(prefix)
                        ? property.Name
                        : $"{prefix}{separator}{property.Name}";
                    result[key] = null;
                    continue;
                }

                var propertyType = property.PropertyType;

                // Handle primitive types and strings
                if (IsPrimitiveType(propertyType))
                {
                    var key = string.IsNullOrEmpty(prefix)
                        ? property.Name
                        : $"{prefix}{separator}{property.Name}";
                    result[key] = value;
                }
                else
                {
                    // Recursively flatten complex properties
                    var propertyPrefix = string.IsNullOrEmpty(prefix)
                        ? property.Name
                        : $"{prefix}{separator}{property.Name}";

                    var flattened = FlattenWithSeparator(value, separator, propertyPrefix, maxDepth, currentDepth + 1);
                    foreach (var kvp in flattened)
                    {
                        result[kvp.Key] = kvp.Value;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Reconstructs an object from flattened dictionary
        /// </summary>
        public T Unflatten<T>(Dictionary<string, object> flattenedData) where T : new()
        {
            var result = new T();
            var type = typeof(T);

            foreach (var kvp in flattenedData)
            {
                SetNestedProperty(result, kvp.Key, kvp.Value);
            }

            return result;
        }

        /// <summary>
        /// Converts object to flat JSON string
        /// </summary>
        public string ToFlatJson(object obj)
        {
            var flattened = Flatten(obj);
            return JsonSerializer.Serialize(flattened);
        }

        /// <summary>
        /// Flattens a list of objects
        /// </summary>
        public List<Dictionary<string, object>> FlattenList<T>(IEnumerable<T> list)
        {
            return list.Select(item => Flatten(item)).ToList();
        }

        #region Private Helper Methods

        private bool IsPrimitiveType(Type type)
        {
            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime)
                || type == typeof(DateTimeOffset)
                || type == typeof(TimeSpan)
                || type == typeof(Guid)
                || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>)
                    && IsPrimitiveType(Nullable.GetUnderlyingType(type)));
        }

        private void SetNestedProperty(object obj, string propertyPath, object value)
        {
            var parts = propertyPath.Split('.');
            var currentObj = obj;

            for (int i = 0; i < parts.Length - 1; i++)
            {
                var property = currentObj.GetType().GetProperty(parts[i]);
                if (property == null)
                    return;

                var propertyValue = property.GetValue(currentObj);
                if (propertyValue == null)
                {
                    propertyValue = Activator.CreateInstance(property.PropertyType);
                    property.SetValue(currentObj, propertyValue);
                }
                currentObj = propertyValue;
            }

            var finalProperty = currentObj.GetType().GetProperty(parts[^1]);
            if (finalProperty != null && finalProperty.CanWrite)
            {
                var convertedValue = Convert.ChangeType(value, finalProperty.PropertyType);
                finalProperty.SetValue(currentObj, convertedValue);
            }
        }

        #endregion
    }
}

#region Usage Examples
/*
 * public class OrderWithDetails
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public Customer Customer { get; set; }
    public Address ShippingAddress { get; set; }
    public List<OrderItem> Items { get; set; }
}

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class Address
{
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
}

public class OrderService
{
    private readonly IFlattenService _flattenService;

    public OrderService(IFlattenService flattenService)
    {
        _flattenService = flattenService;
    }

    public Dictionary<string, object> GetFlattenedOrder(OrderWithDetails order)
    {
        // Flattens nested object
        var flattened = _flattenService.Flatten(order);
        
        // Result will be:
        // {
        //   "OrderId": 1,
        //   "OrderDate": "2024-01-15",
        //   "Customer.CustomerId": 5,
        //   "Customer.Name": "John Doe",
        //   "Customer.Email": "john@example.com",
        //   "ShippingAddress.Street": "123 Main St",
        //   "ShippingAddress.City": "Cairo",
        //   "ShippingAddress.Country": "Egypt",
        //   "Items.[0].ProductId": 10,
        //   "Items.[0].Quantity": 2,
        //   ...
        // }
        
        return flattened;
    }

    public Dictionary<string, object> GetFlattenedWithUnderscore(OrderWithDetails order)
    {
        // Uses underscore separator
        var flattened = _flattenService.FlattenWithSeparator(order, "_");
        
        // Result:
        // {
        //   "Customer_Name": "John Doe",
        //   "ShippingAddress_City": "Cairo"
        // }
        
        return flattened;
    }
}







public class OrderWithCustomerDto
{
    public int OrderId { get; set; }
    public decimal TotalAmount { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
}

public async Task<List<OrderWithCustomerDto>> GetOrdersWithCustomersAsync()
{
    var query = @"
        SELECT 
            o.OrderId,
            o.TotalAmount,
            c.CustomerId AS Customer_Id,
            c.Name AS Customer_Name,
            c.Email AS Customer_Email
        FROM Orders o
        INNER JOIN Customers c ON o.CustomerId = c.CustomerId";
    
    // Column names match property names exactly
    return await _sqlService.ExecuteReaderAutoMapAsync<OrderWithCustomerDto>(query);
}


Example 5: Export Flattened Data to CSV

public class ExportService
{
    private readonly IFlattenService _flattenService;

    public ExportService(IFlattenService flattenService)
    {
        _flattenService = flattenService;
    }

    public string ExportToCsv<T>(List<T> items)
    {
        var flattened = _flattenService.FlattenList(items);
        
        if (!flattened.Any())
            return string.Empty;

        // Get all unique keys
        var allKeys = flattened.SelectMany(d => d.Keys).Distinct().ToList();

        // Create CSV
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", allKeys));

        foreach (var row in flattened)
        {
            var values = allKeys.Select(key => row.ContainsKey(key) ? row[key]?.ToString() ?? "" : "");
            csv.AppendLine(string.Join(",", values));
        }

        return csv.ToString();
    }
}
 */
#endregion
