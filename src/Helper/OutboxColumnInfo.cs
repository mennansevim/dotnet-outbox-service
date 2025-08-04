namespace OutboxService.Helper
{
    public static class OutboxColumnInfo
    {
        public static readonly object BrokerTypeIdLock = new object();  
        public static bool? IsBrokerTypeIdColumnExist = null;
        
        public static readonly object HeaderLock = new object();
        public static bool? IsHeaderColumnExist = null;

    }
}