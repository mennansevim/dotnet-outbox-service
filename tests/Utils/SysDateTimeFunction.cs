using System;
using System.Data.SQLite;

namespace OutboxService.Tests.Utils
{
    [SQLiteFunction(Name = "SYSUTCDATETIME", Arguments = 0, FuncType = FunctionType.Scalar)]
    public class SysUtcDateTimeFunction : SQLiteFunction
    {
        public override object Invoke(object[] args)
        {
            var dateText = DateTime.UtcNow.ToString("yyyyMMddhhmmss");
            return long.Parse(dateText);
        }
    }
}