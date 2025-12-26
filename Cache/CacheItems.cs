using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Cache.Models;

namespace Cache
{
    internal static class HttpFetch
    {
        private static readonly HttpClient _client = new HttpClient();

        static HttpFetch()
        {
            if (!_client.DefaultRequestHeaders.Contains("User-Agent"))
                _client.DefaultRequestHeaders.Add("User-Agent", "BikeRoutingCache/1.0");
            _client.Timeout = TimeSpan.FromSeconds(10);
        }

        public static string GetString(string url)
        {
            try
            {
                var resp = _client.GetAsync(url).Result;

                if (!resp.IsSuccessStatusCode) return null;

                return resp.Content.ReadAsStringAsync().Result;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    public class ContractsResource
    {
        private const string ApiKey = "YOUR_JCDECAUX_API_KEY";

        public List<GeneralStation> Items { get; set; }

        public ContractsResource(string key)
        {
            var url = $"https://api.jcdecaux.com/vls/v1/contracts?apiKey={ApiKey}";

            var json = HttpFetch.GetString(url);

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    Items = JsonSerializer.Deserialize<List<GeneralStation>>(json) ?? new List<GeneralStation>();
                }
                catch { Items = new List<GeneralStation>(); }
            }
            else
            {
                Items = new List<GeneralStation>();
            }
        }
    }

    public class StationsResource
    {
        private const string ApiKey = "YOUR_JCDECAUX_API_KEY";
        public List<Station> Items { get; set; }

        public StationsResource(string contract)
        {
            if (string.IsNullOrWhiteSpace(contract))
            {
                Items = new List<Station>();
                return;
            }

            var url = $"https://api.jcdecaux.com/vls/v1/stations?contract={Uri.EscapeDataString(contract)}&apiKey={ApiKey}";

            var json = HttpFetch.GetString(url);

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    Items = JsonSerializer.Deserialize<List<Station>>(json) ?? new List<Station>();
                }
                catch { Items = new List<Station>(); }
            }
            else
            {
                Items = new List<Station>();
            }
        }
    }
}