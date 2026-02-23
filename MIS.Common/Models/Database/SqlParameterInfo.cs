using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MIS.Common.Models.Database
{
    public class SqlParameterInfo
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public SqlDbType? DbType { get; set; }
        public ParameterDirection Direction { get; set; } = ParameterDirection.Input;
        public int? Size { get; set; }
        public byte? Precision { get; set; }
        public byte? Scale { get; set; }

        public SqlParameterInfo() { }

        public SqlParameterInfo(string name, object value, SqlDbType? dbType = null)
        {
            Name = name;
            Value = value ?? DBNull.Value;
            DbType = dbType;
        }
    }
}
