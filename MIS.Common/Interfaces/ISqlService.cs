using System.Data;
using Microsoft.Data.SqlClient;
using MIS.Common.Models.Database;

namespace MIS.Common.Interfaces
{
    public interface ISqlService
    {
        // Execute methods
        Task<int> ExecuteNonQueryAsync(string query, params SqlParameterInfo[] parameters);
        Task<int> ExecuteNonQueryAsync(string query, CommandType commandType, params SqlParameterInfo[] parameters);
        Task<object> ExecuteScalarAsync(string query, params SqlParameterInfo[] parameters);
        Task<T> ExecuteScalarAsync<T>(string query, params SqlParameterInfo[] parameters);
        Task<DataTable> ExecuteDataTableAsync(string query, params SqlParameterInfo[] parameters);
        Task<DataSet> ExecuteDataSetAsync(string query, params SqlParameterInfo[] parameters);
        Task<List<T>> ExecuteReaderAsync<T>(string query, Func<IDataReader, T> map, params SqlParameterInfo[] parameters);

        // Stored procedure methods
        Task<int> ExecuteStoredProcedureAsync(string procedureName, params SqlParameterInfo[] parameters);
        Task<StoredProcedureResult<List<T>>> ExecuteStoredProcedureWithOutputAsync<T>(
            string procedureName,
            Func<IDataReader, T> map,
            params SqlParameterInfo[] parameters);
        Task<T> ExecuteStoredProcedureScalarAsync<T>(string procedureName, params SqlParameterInfo[] parameters);

        // Bulk operations
        Task BulkInsertAsync(DataTable dataTable, string tableName);
        Task BulkInsertAsync<T>(List<T> items, string tableName, Dictionary<string, string> columnMappings);

        // Transaction support
        Task<T> ExecuteInTransactionAsync<T>(Func<SqlConnection, SqlTransaction, Task<T>> action);
        Task ExecuteInTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action);

        // Parameter helpers
        SqlParameterInfo CreateInputParameter(string name, object value, SqlDbType? dbType = null);
        SqlParameterInfo CreateOutputParameter(string name, SqlDbType dbType, int? size = null);
        SqlParameterInfo CreateReturnParameter(string name = "@ReturnValue");

        // Connection management
        Task<bool> TestConnectionAsync();

        Task<List<T>> ExecuteReaderAutoMapAsync<T>(string query, params SqlParameterInfo[] parameters) where T : new();
        Task<T> ExecuteReaderSingleAutoMapAsync<T>(string query, params SqlParameterInfo[] parameters) where T : new();
        Task<List<Dictionary<string, object>>> ExecuteReaderToDictionaryAsync(string query, params SqlParameterInfo[] parameters);
    }
}