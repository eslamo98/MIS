using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MIS.Common.Exceptions;
using MIS.Common.Interfaces;
using MIS.Common.Models.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MIS.Common.Services
{
    public class SqlService : ISqlService
    {
        private readonly string _connectionString;
        private readonly ILogger<SqlService> _logger;
        private readonly int _commandTimeout;
        private readonly IDataReaderMapperService _mapperService;

        public SqlService(string connectionString, int timeout, ILogger<SqlService> logger, IDataReaderMapperService mapperService)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException("Connection string is required please");
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapperService = mapperService ?? throw new ArgumentNullException(nameof(mapperService));

            // Parse command timeout with fallback
            _commandTimeout = timeout;
        }

        #region Execute Methods

        public async Task<int> ExecuteNonQueryAsync(string query, params SqlParameterInfo[] parameters)
        {
            return await ExecuteNonQueryAsync(query, CommandType.Text, parameters);
        }

        public async Task<int> ExecuteNonQueryAsync(string query, CommandType commandType, params SqlParameterInfo[] parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, commandType, connection, parameters);

                await connection.OpenAsync();
                var result = await command.ExecuteNonQueryAsync();

                _logger.LogInformation("ExecuteNonQuery completed. Rows affected: {RowsAffected}", result);
                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing query: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing query: {Query}", query);
                throw new DatabaseException("Unexpected error during database operation", query, ex, parameters);
            }
        }

        public async Task<object> ExecuteScalarAsync(string query, params SqlParameterInfo[] parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();

                return result == DBNull.Value ? null : result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing scalar query: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        public async Task<T> ExecuteScalarAsync<T>(string query, params SqlParameterInfo[] parameters)
        {
            var result = await ExecuteScalarAsync(query, parameters);

            if (result == null)
                return default;

            try
            {
                return (T)Convert.ChangeType(result, typeof(T));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error converting scalar result to type {Type}", typeof(T).Name);
                throw;
            }
        }

        public async Task<DataTable> ExecuteDataTableAsync(string query, params SqlParameterInfo[] parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);
                using var adapter = new SqlDataAdapter(command);

                var dataTable = new DataTable();
                await Task.Run(() => adapter.Fill(dataTable));

                _logger.LogInformation("DataTable filled with {RowCount} rows", dataTable.Rows.Count);
                return dataTable;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing query to DataTable: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        public async Task<DataSet> ExecuteDataSetAsync(string query, params SqlParameterInfo[] parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);
                using var adapter = new SqlDataAdapter(command);

                var dataSet = new DataSet();
                await Task.Run(() => adapter.Fill(dataSet));

                _logger.LogInformation("DataSet filled with {TableCount} tables", dataSet.Tables.Count);
                return dataSet;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing query to DataSet: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        public async Task<List<T>> ExecuteReaderAsync<T>(string query, Func<IDataReader, T> map, params SqlParameterInfo[] parameters)
        {
            var results = new List<T>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    results.Add(map(reader));
                }

                _logger.LogInformation("ExecuteReader returned {Count} items", results.Count);
                return results;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing reader query: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        #endregion

        #region Stored Procedure Methods

        public async Task<int> ExecuteStoredProcedureAsync(string procedureName, params SqlParameterInfo[] parameters)
        {
            return await ExecuteNonQueryAsync(procedureName, CommandType.StoredProcedure, parameters);
        }

        public async Task<StoredProcedureResult<List<T>>> ExecuteStoredProcedureWithOutputAsync<T>(
            string procedureName,
            Func<IDataReader, T> map,
            params SqlParameterInfo[] parameters)
        {
            var result = new StoredProcedureResult<List<T>>
            {
                Data = new List<T>()
            };

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(procedureName, CommandType.StoredProcedure, connection, parameters);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    result.Data.Add(map(reader));
                }

                reader.Close();

                // Get output parameters
                foreach (SqlParameter param in command.Parameters)
                {
                    if (param.Direction == ParameterDirection.Output ||
                        param.Direction == ParameterDirection.InputOutput)
                    {
                        result.OutputParameters[param.ParameterName] = param.Value;
                    }
                    else if (param.Direction == ParameterDirection.ReturnValue)
                    {
                        result.ReturnValue = param.Value;
                    }
                }

                _logger.LogInformation("Stored procedure {ProcedureName} executed. Returned {Count} items",
                    procedureName, result.Data.Count);

                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing stored procedure: {ProcedureName}", procedureName);
                throw new DatabaseException($"Failed to execute stored procedure: {procedureName}",
                    procedureName, ex, parameters);
            }
        }

        public async Task<T> ExecuteStoredProcedureScalarAsync<T>(string procedureName, params SqlParameterInfo[] parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(procedureName, CommandType.StoredProcedure, connection, parameters);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();

                return result == null || result == DBNull.Value ? default : (T)Convert.ChangeType(result, typeof(T));
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing stored procedure scalar: {ProcedureName}", procedureName);
                throw new DatabaseException($"Failed to execute stored procedure: {procedureName}",
                    procedureName, ex, parameters);
            }
        }

        #endregion

        #region Bulk Operations

        public async Task BulkInsertAsync(DataTable dataTable, string tableName)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var bulkCopy = new SqlBulkCopy(connection)
                {
                    DestinationTableName = tableName,
                    BatchSize = 1000,
                    BulkCopyTimeout = _commandTimeout
                };

                await connection.OpenAsync();
                await bulkCopy.WriteToServerAsync(dataTable);

                _logger.LogInformation("Bulk insert completed. {RowCount} rows inserted into {TableName}",
                    dataTable.Rows.Count, tableName);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error during bulk insert to table: {TableName}", tableName);
                throw new DatabaseException($"Bulk insert failed for table: {tableName}", tableName, ex);
            }
        }

        public async Task BulkInsertAsync<T>(List<T> items, string tableName, Dictionary<string, string> columnMappings)
        {
            var dataTable = ConvertToDataTable(items, columnMappings);
            await BulkInsertAsync(dataTable, tableName);
        }

        #endregion

        #region Transaction Support

        public async Task<T> ExecuteInTransactionAsync<T>(Func<SqlConnection, SqlTransaction, Task<T>> action)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = connection.BeginTransaction();

            try
            {
                var result = await action(connection, transaction);
                transaction.Commit();

                _logger.LogInformation("Transaction committed successfully");
                return result;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Transaction rolled back due to error");
                throw;
            }
        }

        public async Task ExecuteInTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action)
        {
            await ExecuteInTransactionAsync(async (conn, trans) =>
            {
                await action(conn, trans);
                return true;
            });
        }

        #endregion

        #region Parameter Helpers

        public SqlParameterInfo CreateInputParameter(string name, object value, SqlDbType? dbType = null)
        {
            return new SqlParameterInfo
            {
                Name = EnsureParameterPrefix(name),
                Value = value ?? DBNull.Value,
                DbType = dbType,
                Direction = ParameterDirection.Input
            };
        }

        public SqlParameterInfo CreateOutputParameter(string name, SqlDbType dbType, int? size = null)
        {
            return new SqlParameterInfo
            {
                Name = EnsureParameterPrefix(name),
                Value = DBNull.Value,
                DbType = dbType,
                Direction = ParameterDirection.Output,
                Size = size
            };
        }

        public SqlParameterInfo CreateReturnParameter(string name = "@ReturnValue")
        {
            return new SqlParameterInfo
            {
                Name = EnsureParameterPrefix(name),
                Value = DBNull.Value,
                DbType = SqlDbType.Int,
                Direction = ParameterDirection.ReturnValue
            };
        }

        #endregion

        #region Auto-Mapping Methods

        /// <summary>
        /// Executes query and auto-maps results to list of objects based on property names
        /// </summary>
        public async Task<List<T>> ExecuteReaderAutoMapAsync<T>(string query, params SqlParameterInfo[] parameters) where T : new()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var results = _mapperService.MapList<T>(reader);

                _logger.LogInformation("ExecuteReaderAutoMap returned {Count} items of type {Type}",
                    results.Count, typeof(T).Name);

                return results;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing auto-map query: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        /// <summary>
        /// Executes query and auto-maps single result
        /// </summary>
        public async Task<T> ExecuteReaderSingleAutoMapAsync<T>(string query, params SqlParameterInfo[] parameters) where T : new()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return _mapperService.Map<T>(reader);
                }

                return default;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing single auto-map query: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        /// <summary>
        /// Executes query and returns list of dictionaries
        /// </summary>
        public async Task<List<Dictionary<string, object>>> ExecuteReaderToDictionaryAsync(string query, params SqlParameterInfo[] parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = CreateCommand(query, CommandType.Text, connection, parameters);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var results = _mapperService.MapToDictionaryList(reader);

                _logger.LogInformation("ExecuteReaderToDictionary returned {Count} rows", results.Count);

                return results;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error executing dictionary query: {Query}", query);
                throw new DatabaseException("Database operation failed", query, ex, parameters);
            }
        }

        #endregion

        #region Connection Management

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                _logger.LogInformation("Database connection test successful");
                return true;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database connection test failed");
                return false;
            }
        }

        #endregion

        #region Private Helper Methods

        private SqlCommand CreateCommand(
            string query,
            CommandType commandType,
            SqlConnection connection,
            params SqlParameterInfo[] parameters)
        {
            var command = new SqlCommand(query, connection)
            {
                CommandType = commandType,
                CommandTimeout = _commandTimeout
            };

            if (parameters != null && parameters.Length > 0)
            {
                foreach (var paramInfo in parameters)
                {
                    var sqlParam = new SqlParameter(paramInfo.Name, paramInfo.Value ?? DBNull.Value)
                    {
                        Direction = paramInfo.Direction
                    };

                    if (paramInfo.DbType.HasValue)
                        sqlParam.SqlDbType = paramInfo.DbType.Value;

                    if (paramInfo.Size.HasValue)
                        sqlParam.Size = paramInfo.Size.Value;

                    if (paramInfo.Precision.HasValue)
                        sqlParam.Precision = paramInfo.Precision.Value;

                    if (paramInfo.Scale.HasValue)
                        sqlParam.Scale = paramInfo.Scale.Value;

                    command.Parameters.Add(sqlParam);
                }
            }

            return command;
        }

        private string EnsureParameterPrefix(string name)
        {
            return name.StartsWith("@") ? name : $"@{name}";
        }

        private DataTable ConvertToDataTable<T>(List<T> items, Dictionary<string, string> columnMappings)
        {
            var dataTable = new DataTable();
            var properties = typeof(T).GetProperties();

            // Create columns
            foreach (var mapping in columnMappings)
            {
                var property = properties.FirstOrDefault(p => p.Name == mapping.Key);
                if (property != null)
                {
                    var columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    dataTable.Columns.Add(mapping.Value, columnType);
                }
            }

            // Add rows
            foreach (var item in items)
            {
                var row = dataTable.NewRow();
                foreach (var mapping in columnMappings)
                {
                    var property = properties.FirstOrDefault(p => p.Name == mapping.Key);
                    if (property != null)
                    {
                        var value = property.GetValue(item);
                        row[mapping.Value] = value ?? DBNull.Value;
                    }
                }
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        #endregion
    }
}
#region Usage Examples
/*
 * Examples
 * 
 * ==========================================================================
 * Example 1: Simple Query with Parameters
 * ==========================================================================
 * public class ProductRepository
{
    private readonly ISqlService _sqlService;

    public ProductRepository(ISqlService sqlService)
    {
        _sqlService = sqlService;
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId, decimal minPrice)
    {
        var query = @"
            SELECT ProductId, ProductName, Price, Stock, CategoryId
            FROM Products
            WHERE CategoryId = @CategoryId AND Price >= @MinPrice AND IsActive = 1";

        var parameters = new[]
        {
            _sqlService.CreateInputParameter("CategoryId", categoryId, SqlDbType.Int),
            _sqlService.CreateInputParameter("MinPrice", minPrice, SqlDbType.Decimal)
        };

        return await _sqlService.ExecuteReaderAsync(query, MapProduct, parameters);
    }

    private Product MapProduct(IDataReader reader)
    {
        return new Product
        {
            Id = reader.GetInt32("ProductId"),
            Name = reader.GetString("ProductName"),
            Price = reader.GetDecimal("Price"),
            Stock = reader.GetInt32("Stock"),
            CategoryId = reader.GetInt32("CategoryId")
        };
    }
}

* ==========================================================================
 * Example 2: Stored Procedure with Output Parameters
 * =========================================================================
 * public async Task<(int newOrderId, decimal totalAmount)> CreateOrderAsync(Order order)
{
    var parameters = new[]
    {
        _sqlService.CreateInputParameter("CustomerId", order.CustomerId, SqlDbType.Int),
        _sqlService.CreateInputParameter("OrderDate", order.OrderDate, SqlDbType.DateTime),
        _sqlService.CreateOutputParameter("NewOrderId", SqlDbType.Int),
        _sqlService.CreateOutputParameter("TotalAmount", SqlDbType.Decimal)
    };

    await _sqlService.ExecuteStoredProcedureAsync("sp_CreateOrder", parameters);

    var result = await _sqlService.ExecuteStoredProcedureWithOutputAsync<OrderItem>(
        "sp_CreateOrder",
        MapOrderItem,
        parameters
    );

    var newOrderId = Convert.ToInt32(result.OutputParameters["@NewOrderId"]);
    var totalAmount = Convert.ToDecimal(result.OutputParameters["@TotalAmount"]);

    return (newOrderId, totalAmount);
}

* ==========================================================================
* Example 3: Execute Scalar
* ==========================================================================
* 
* public async Task<int> GetProductCountAsync()
{
    var query = "SELECT COUNT(*) FROM Products WHERE IsActive = 1";
    return await _sqlService.ExecuteScalarAsync<int>(query);
}

public async Task<decimal> GetAveragePriceAsync(int categoryId)
{
    var query = "SELECT AVG(Price) FROM Products WHERE CategoryId = @CategoryId";
    var parameters = new[] 
    { 
        _sqlService.CreateInputParameter("CategoryId", categoryId) 
    };
    
    return await _sqlService.ExecuteScalarAsync<decimal>(query, parameters);
}

* ==========================================================================
* Example 4: Bulk Insert
* ==========================================================================
* public async Task ImportProductsAsync(List<ProductImportDto> products)
{
    var columnMappings = new Dictionary<string, string>
    {
        { "Name", "ProductName" },
        { "Price", "Price" },
        { "Stock", "Stock" },
        { "CategoryId", "CategoryId" }
    };

    await _sqlService.BulkInsertAsync(products, "Products", columnMappings);
}

* ==========================================================================
* Example 5: Transaction
* ==========================================================================
* public async Task TransferInventoryAsync(int fromWarehouseId, int toWarehouseId, int productId, int quantity)
{
    await _sqlService.ExecuteInTransactionAsync(async (connection, transaction) =>
    {
        // Deduct from source warehouse
        var deductCommand = new SqlCommand(
            "UPDATE Inventory SET Quantity = Quantity - @Quantity WHERE WarehouseId = @WarehouseId AND ProductId = @ProductId",
            connection,
            transaction);
        
        deductCommand.Parameters.AddWithValue("@Quantity", quantity);
        deductCommand.Parameters.AddWithValue("@WarehouseId", fromWarehouseId);
        deductCommand.Parameters.AddWithValue("@ProductId", productId);
        
        await deductCommand.ExecuteNonQueryAsync();

        // Add to destination warehouse
        var addCommand = new SqlCommand(
            "UPDATE Inventory SET Quantity = Quantity + @Quantity WHERE WarehouseId = @WarehouseId AND ProductId = @ProductId",
            connection,
            transaction);
        
        addCommand.Parameters.AddWithValue("@Quantity", quantity);
        addCommand.Parameters.AddWithValue("@WarehouseId", toWarehouseId);
        addCommand.Parameters.AddWithValue("@ProductId", productId);
        
        await addCommand.ExecuteNonQueryAsync();
    });
}

* ==========================================================================
* Example 6: Complex Stored Procedure with Multiple Result Sets
* ==========================================================================
* public async Task<OrderSummary> GetOrderSummaryAsync(int orderId)
{
    var parameters = new[]
    {
        _sqlService.CreateInputParameter("OrderId", orderId),
        _sqlService.CreateReturnParameter()
    };

    var result = await _sqlService.ExecuteStoredProcedureWithOutputAsync<OrderItem>(
        "sp_GetOrderSummary",
        MapOrderItem,
        parameters
    );

    var returnValue = Convert.ToInt32(result.ReturnValue);
    
    if (returnValue != 0)
        throw new NotFoundException("Order", orderId);

    return new OrderSummary
    {
        OrderId = orderId,
        Items = result.Data
    };
}

* ==========================================================================
* Example 7: DataTable Usage
* ==========================================================================
* public async Task<DataTable> GetSalesReportAsync(DateTime startDate, DateTime endDate)
{
    var query = @"
        SELECT 
            p.ProductName,
            SUM(oi.Quantity) as TotalQuantity,
            SUM(oi.Quantity * oi.UnitPrice) as TotalRevenue
        FROM Orders o
        INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId
        INNER JOIN Products p ON oi.ProductId = p.ProductId
        WHERE o.OrderDate BETWEEN @StartDate AND @EndDate
        GROUP BY p.ProductName
        ORDER BY TotalRevenue DESC";

    var parameters = new[]
    {
        _sqlService.CreateInputParameter("StartDate", startDate),
        _sqlService.CreateInputParameter("EndDate", endDate)
    };

    return await _sqlService.ExecuteDataTableAsync(query, parameters);
}

================================================================
Example 8: Auto-Mapping Simple Query
================================================================

public class ProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class ProductRepository
{
    private readonly ISqlService _sqlService;

    public ProductRepository(ISqlService sqlService)
    {
        _sqlService = sqlService;
    }

    public async Task<List<ProductDto>> GetAllProductsAsync()
    {
        var query = "SELECT ProductId, ProductName, Price, Stock, CreatedDate FROM Products";
        
        // Auto-maps based on property names - no manual mapping needed!
        return await _sqlService.ExecuteReaderAutoMapAsync<ProductDto>(query);
    }

    public async Task<ProductDto> GetProductByIdAsync(int id)
    {
        var query = "SELECT ProductId, ProductName, Price, Stock, CreatedDate FROM Products WHERE ProductId = @Id";
        var parameters = new[] { _sqlService.CreateInputParameter("Id", id) };
        
        return await _sqlService.ExecuteReaderSingleAutoMapAsync<ProductDto>(query, parameters);
    }
}
 */

#endregion