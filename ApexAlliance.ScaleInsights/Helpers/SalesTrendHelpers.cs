using ApexAlliance.DBs;
using HtmlAgilityPack;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class SalesTrendHelpers
    {
        public static List<SalesTrend> PrepareSalesTrendsForInsert(ScaleInsightsDb db, ParseAndSaveScaleInsightsDataModelItem item, string cookieString, int storeId)
        {
            var salesTrendsToInsert = new List<SalesTrend>();
            new SalesTrend(db).DeleteDataForLastSevenDays(item.ASIN, storeId);
            var salesTrendLastDateString = new SalesTrendQuery(db).GetLastDateByAsin(item.ASIN, storeId);

            var salesTrendStartDate = DateTime.Parse(item.StartDate);
            if (salesTrendLastDateString != null)
            {
                salesTrendStartDate = DateTime.Parse(salesTrendLastDateString).AddDays(1);
            }
            var salesTrendEndDate = DateTime.Now.AddDays(-1);

            while (salesTrendStartDate <= salesTrendEndDate)
            {
                var dateToParse = salesTrendStartDate.ToString("yyyy-MM-dd");

                var salesTrendPageResponse = GetSalesTrendPage(cookieString, dateToParse, item.ASIN);
                if (salesTrendPageResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Sales Trend page for ASIN: " + item.ASIN
                                        + " and Date: " + dateToParse + ". StatusCode: "
                                        + salesTrendPageResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(salesTrendPageResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + salesTrendPageResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var refundsValue = ParseSalesTrendRefundsValue(salesTrendPageResponse);

                var salesTrendResponse = GetSalesTrendData(cookieString, item.ASIN, dateToParse);
                if (salesTrendResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Sales Trend data for ASIN: " + item.ASIN
                                        + " and Date: " + dateToParse + ". StatusCode: "
                                        + salesTrendResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(salesTrendResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + salesTrendResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var salesTrendData = ParseSalesTrendCSV(salesTrendResponse.Content, item.ASIN, dateToParse, refundsValue, storeId);
                salesTrendsToInsert.AddRange(salesTrendData);

                salesTrendStartDate = salesTrendStartDate.AddDays(1);
            }

            return salesTrendsToInsert;
        }

        private static IRestResponse GetSalesTrendPage(string cookieString, string date, string asin)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Sales/SalesTrend?&daysPerCycle=1&cycles=1&to=" + date + "&asinList=" + asin);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }

        private static int? ParseSalesTrendRefundsValue(IRestResponse response)
        {
            int? refundsValue = (int?)null;

            HtmlDocument htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(response.Content);

            var contentContainerSubpageSection = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'col content-container-subpage-section')]")?.FirstOrDefault();
            if (contentContainerSubpageSection != null)
            {
                var table = contentContainerSubpageSection.SelectNodes("//table[contains(@class, 'table table-bordered vmid table-sm')]")?.FirstOrDefault();
                if (table != null)
                {
                    var rows = table.Descendants("tr").ToList();
                    if (rows.Count() > 0)
                    {
                        var refundsRow = rows.FirstOrDefault(x => x.InnerText.Contains("Refunds"));
                        if (refundsRow != null)
                        {
                            var cells = refundsRow.Descendants("td").ToList();
                            if (cells.Count() > 0 && cells.Count() > 1)
                            {
                                var secondCell = cells[1];
                                var refundsValueString = secondCell.InnerText;
                                refundsValue = int.Parse(refundsValueString);
                            }
                        }
                    }
                }
            }

            return refundsValue;
        }

        private static IRestResponse GetSalesTrendData(string cookieString, string asin, string date)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Sales/SalesTrend?reverse=False&hideRefundBalance=False&asinList=" + asin
                + "&to=" + date + "&daysPerCycle=1&cycles=1&countryCode=US&handler=Csv");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }

        private static List<SalesTrend> ParseSalesTrendCSV(string data, string asin, string date, int? refundsValue, int? storeId)
        {
            List<SalesTrend> dataToInsert = new List<SalesTrend>();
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
                        
                        var itemToAdd = new SalesTrend();
                        itemToAdd.asin = asin;
                        itemToAdd.date = date;
                        itemToAdd.referral_fees = !string.IsNullOrEmpty(values[0]) ? decimal.Parse(values[0].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.fulfillment_fees = !string.IsNullOrEmpty(values[1]) ? decimal.Parse(values[1].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.cost_of_goods = !string.IsNullOrEmpty(values[2]) ? decimal.Parse(values[2].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.payout = !string.IsNullOrEmpty(values[3]) ? decimal.Parse(values[3].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.profits = !string.IsNullOrEmpty(values[4]) ? decimal.Parse(values[4].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.roi = !string.IsNullOrEmpty(values[5]) ? decimal.Parse(values[5].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.margin = !string.IsNullOrEmpty(values[6]) ? decimal.Parse(values[6].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.sales = !string.IsNullOrEmpty(values[9]) ? decimal.Parse(values[9].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.refund_cost = !string.IsNullOrEmpty(values[12]) ? decimal.Parse(values[12].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.ppc_cost = !string.IsNullOrEmpty(values[13]) ? decimal.Parse(values[13].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.promotion_value = !string.IsNullOrEmpty(values[14]) ? decimal.Parse(values[14].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.vat = !string.IsNullOrEmpty(values[15]) ? decimal.Parse(values[15].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.orders = !string.IsNullOrEmpty(values[16]) ? int.Parse(values[16].Replace("\"", "")) : (int?)null;
                        itemToAdd.units = !string.IsNullOrEmpty(values[17]) ? int.Parse(values[17].Replace("\"", "")) : (int?)null;
                        itemToAdd.organic_orders = !string.IsNullOrEmpty(values[18]) ? int.Parse(values[18].Replace("\"", "")) : (int?)null;
                        itemToAdd.organic_units = !string.IsNullOrEmpty(values[19]) ? int.Parse(values[19].Replace("\"", "")) : (int?)null;
                        itemToAdd.sessions = !string.IsNullOrEmpty(values[20]) ? int.Parse(values[20].Replace("\"", "")) : (int?)null;
                        itemToAdd.conversions = !string.IsNullOrEmpty(values[21]) ? decimal.Parse(values[21].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.unit_session = !string.IsNullOrEmpty(values[22]) ? decimal.Parse(values[22].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.ppc_sales_percent = !string.IsNullOrEmpty(values[23]) ? decimal.Parse(values[23].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.ppc_orders = !string.IsNullOrEmpty(values[24]) ? int.Parse(values[24].Replace("\"", "")) : (int?)null;
                        itemToAdd.ppc_units = !string.IsNullOrEmpty(values[25]) ? int.Parse(values[25].Replace("\"", "")) : (int?)null;
                        itemToAdd.ppc_sales = !string.IsNullOrEmpty(values[26]) ? decimal.Parse(values[26].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.ppc_impressions = !string.IsNullOrEmpty(values[27]) ? int.Parse(values[27].Replace("\"", "")) : (int?)null;
                        itemToAdd.ppc_clicks = !string.IsNullOrEmpty(values[28]) ? int.Parse(values[28].Replace("\"", "")) : (int?)null;
                        itemToAdd.cost_per_click = !string.IsNullOrEmpty(values[29]) ? decimal.Parse(values[29].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.ppc_conversions = !string.IsNullOrEmpty(values[30]) ? decimal.Parse(values[30].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.acos = !string.IsNullOrEmpty(values[31]) ? decimal.Parse(values[31].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.tacos = !string.IsNullOrEmpty(values[32]) ? decimal.Parse(values[32].Replace("%", "").Replace("\"", "")) : (decimal?)null;
                        itemToAdd.promotions = !string.IsNullOrEmpty(values[35]) ? int.Parse(values[35].Replace("\"", "")) : (int?)null;
                        itemToAdd.avg_sales_price = !string.IsNullOrEmpty(values[36]) ? decimal.Parse(values[36].Replace("\"", "")) : (decimal?)null;
                        itemToAdd.refunds = refundsValue;
                        itemToAdd.store_id = storeId;

                        if (itemToAdd.referral_fees > 0 && itemToAdd.fulfillment_fees > 0 && itemToAdd.payout > 0)
                        {
                            dataToInsert.Add(itemToAdd);
                        }                        
                    }

                    i++;
                }
            }
            return dataToInsert;
        }
    }
}
