using System.Text.RegularExpressions;

namespace ApexAlliance.Shared.Helpers
{
    public static class DataHelpers
    {
        public static string GetString(string value)
        {
            return value != null ? "'" + Regex.Replace(value.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL";
        }

        public static string GetInt64(long? value)
        {
            return value != null ? value.ToString() : "NULL";
        }

        public static string GetInt32(int? value)
        {
            return value != null ? value.ToString() : "NULL";
        }

        public static string GetDecimal(decimal? value)
        {
            return value != null ? value.ToString() : "NULL";
        }

        public static string GetBool(bool? value)
        {
            if(value.HasValue)
            {
                if(value.Value)
                {
                    return "'1'";
                }
                else
                {
                    return "'0'";
                }
            }
            else
            {
                return "NULL";
            }
        }
    }
}
