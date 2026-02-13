using ApexAlliance.DBs;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class ChangeLogHelpers
    {
        public static List<ChangeLog> PrepareChangeLogsForInsert(ScaleInsightsDb db, string startDate, string cookieString, string user, int? storeId)
        {
            var changeLogsToInsert = new List<ChangeLog>();
            var changeLogLastDateString = new ChangeLogQuery(db).GetLastDateByUser(user);

            var changeLogStartDate = DateTime.Parse(startDate);
            if (changeLogLastDateString != null)
            {
                changeLogStartDate = DateTime.Parse(changeLogLastDateString).AddDays(1);
            }
            var changeLogEndDate = DateTime.Now.AddDays(-1);

            while (changeLogStartDate <= changeLogEndDate)
            {
                var dateToParse = changeLogStartDate.ToString("yyyy-MM-dd");

                var changeLogResponse = GetChangeLogs(cookieString, dateToParse, dateToParse);
                if (changeLogResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Change Logs for "
                                        + "Date: " + dateToParse + ". StatusCode: "
                                        + changeLogResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(changeLogResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + changeLogResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var changeLogData = ParseChangeLogCSV(changeLogResponse.Content, dateToParse, user, storeId);
                changeLogsToInsert.AddRange(changeLogData);

                changeLogStartDate = changeLogStartDate.AddDays(1);
            }

            return changeLogsToInsert;
        }

        public static IRestResponse GetChangeLogs(string cookieString, string from, string to)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Automation/ChangeLogs?from=" + from + "&to=" + to + "&handler=Csv");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }

        private static List<ChangeLog> ParseChangeLogCSV(string data, string date, string user, int? storeId)
        {
            List<ChangeLog> dataToInsert = new List<ChangeLog>();
            if (!string.IsNullOrEmpty(data))
            {
                var rows = data.Split("\r\n");
                int i = 0;
                foreach (var row in rows)
                {
                    if (i > 0 && !string.IsNullOrEmpty(row))
                    {
                        Regex CSVParser = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        var values = CSVParser.Split(row);
                        var item = new ChangeLog()
                        {
                            date = date,
                            asin = !string.IsNullOrEmpty(values[1]) ? values[1].Replace("\"", "") : null,
                            campaign = !string.IsNullOrEmpty(values[2]) ? values[2].Replace("\"", "") : null,
                            ad_group = !string.IsNullOrEmpty(values[3]) ? values[3].Replace("\"", "") : null,
                            keyword = !string.IsNullOrEmpty(values[4]) ? values[4].Replace("\"", "") : null,
                            action = !string.IsNullOrEmpty(values[5]) ? values[5].Replace("\"", "") : null,
                            rule = !string.IsNullOrEmpty(values[6]) ? values[6].Replace("\"", "") : null,
                            criteria = !string.IsNullOrEmpty(values[7]) ? values[7].Replace("\"", "") : null,
                            change = !string.IsNullOrEmpty(values[8]) ? values[8].Replace("\"", "") : null,
                            code = !string.IsNullOrEmpty(values[9]) ? values[9].Replace("\"", "") : null,
                            details = !string.IsNullOrEmpty(values[10]) ? values[10].Replace("\"", "") : null,
                            user = user,
                            store_id = storeId
                        };
                        dataToInsert.Add(item);
                    }

                    i++;
                }
            }
            return dataToInsert;
        }

        
    }
}
