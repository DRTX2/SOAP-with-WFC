using System;
using System.Data.Common;
using MySql.Data.MySqlClient;

namespace WcfService1.Database
{
    public static class MySqlDataReaderExtensions
    {
        public static int GetInt32ByName(this DbDataReader reader, string columnName)
        {
            return reader.GetInt32(reader.GetOrdinal(columnName));
        }

        public static string GetStringByName(this DbDataReader reader, string columnName)
        {
            return reader.GetString(reader.GetOrdinal(columnName));
        }

        public static bool GetBooleanByName(this DbDataReader reader, string columnName)
        {
            return reader.GetBoolean(reader.GetOrdinal(columnName));
        }

        public static DateTime GetDateTimeByName(this DbDataReader reader, string columnName)
        {
            return reader.GetDateTime(reader.GetOrdinal(columnName));
        }
    }
}
