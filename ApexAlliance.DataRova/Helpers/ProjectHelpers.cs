using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.DataRova.Helpers
{
    public static class ProjectHelpers
    {
        public static List<DataRovaProjectDbModel> GetAndPrepareProjectsForInsert(string token)
        {
            var projectsToInsert = new List<DataRovaProjectDbModel>();
            var response = GetProjects(token);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                var errorMessage = "Error while getting DataRova Projects. StatusCode: "
                                    + response.StatusCode.ToString() + ".";
                if (!string.IsNullOrEmpty(response.ErrorMessage))
                {
                    errorMessage += " ErrorMessage: " + response.ErrorMessage + ".";
                }
                throw new Exception(errorMessage);
            }

            var projectsResponse = JsonConvert.DeserializeObject<DataRovaProjectsResponse>(response.Content);
            if (projectsResponse != null && projectsResponse.status == "OK" && projectsResponse.data != null && projectsResponse.data.Count() > 0)
            {
                projectsToInsert.AddRange(projectsResponse.data.Select(item => new DataRovaProjectDbModel()
                {
                    project_id = item.project_id,
                    name = item.name,
                    primary_asin = item.primary_asin,
                    updated_at = item.updated_at
                }));
            }

            return projectsToInsert;
        }

        private static IRestResponse GetProjects(string token)
        {
            var client = new RestClient("https://api2.datarova.com/projects");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", token);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("search", "");
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
