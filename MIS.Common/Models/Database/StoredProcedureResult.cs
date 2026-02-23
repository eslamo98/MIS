
namespace MIS.Common.Models.Database
{
    public class StoredProcedureResult<T>
    {
        public T Data { get; set; }
        public Dictionary<string, object> OutputParameters { get; set; }
        public object ReturnValue { get; set; }

        public StoredProcedureResult()
        {
            OutputParameters = new Dictionary<string, object>();
        }
    }
}
