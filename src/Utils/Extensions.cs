namespace OutboxService.Utils
{
    public static class Extensions
    {
        public static string CleanSquareBrackets(this string value)
        {
            return value.Replace("[","").Replace("]","");
        }
    }
}