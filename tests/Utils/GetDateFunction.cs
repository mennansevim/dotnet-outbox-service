using System;
using System.Data.SQLite;

namespace OutboxService.Tests.Utils
{
    [SQLiteFunction(Name = "GETUTCDATE", Arguments = 0, FuncType = FunctionType.Scalar)]
    public class GetUtcDateFunction : SQLiteFunction
    {
        public override object Invoke(object[] args)
        {
            var dateText = DateTime.UtcNow.ToString("yyyyMMddhhmmss");
            return long.Parse(dateText);
        }
    }
}