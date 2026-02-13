using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.Errors
{
    public class ErrorLog
    {
        public string controller_name { get; set; }
        public string action_name { get; set; }
        public string message { get; set; }
        public string stack_trace { get; set; }
        public DateTime added_date { get; set; }

        public ApiErrorsDb Db { get; set; }

        public ErrorLog() { }

        public ErrorLog(ApiErrorsDb db)
        {
            Db = db;
        }

        public async Task InserAsync(ErrorLog log)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO error_log (
                `controller_name`,
                `action_name`,
                `message`,
                `stack_trace`
            ) VALUES ");

            sCommand.Append(string.Format("({0}, {1}, {2}, {3})", 
                log.controller_name != null ? "'" + log.controller_name + "'" : "NULL",
                log.action_name != null ? "'" + log.action_name + "'" : "NULL",
                log.message != null ? "'" + Regex.Replace(log.message.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                log.stack_trace != null ? "'" + Regex.Replace(log.stack_trace.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL"));
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task Insert(ErrorLog log)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO error_log (
                `controller_name`,
                `action_name`,
                `message`,
                `stack_trace`
            ) VALUES ");

            sCommand.Append(string.Format("({0}, {1}, {2}, {3})",
                log.controller_name != null ? "'" + log.controller_name + "'" : "NULL",
                log.action_name != null ? "'" + log.action_name + "'" : "NULL",
                log.message != null ? "'" + Regex.Replace(log.message.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                log.stack_trace != null ? "'" + Regex.Replace(log.stack_trace.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL"));
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
