using System;
using System.Collections.Generic;
using System.Device.Location; // FIXED: correct namespace for GeoCoordinate
using System.IO;
using System.Net.Http;
using System.ServiceModel.Web;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web.Hosting;
using System.Globalization;
using classes;

namespace ProjectMiddleware
{
    public class Service1 : IService1
    {
        private readonly HttpClient client = new HttpClient();
        private static readonly string CacheBase = "http://localhost:8733/Design_Time_Addresses/Cache/Service1/rest";
        private const string ORS_API_KEY = "YOUR_OPENROUTESERVICE_API_KEY";

        private void AddCors(string methods)
        {
            var ctx = WebOperationContext.Current;
            if (ctx == null) return;
            ctx.OutgoingResponse.Headers.Add("Access-Control-Allow-Origin", "*");
            ctx.OutgoingResponse.Headers.Add("Access-Control-Allow-Methods", methods);
            ctx.OutgoingResponse.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Accept, Authorization");
        }

        public void RouteOptions()
        {
            AddCors("POST, OPTIONS");
        }

        public string GetData(int value)
        {
            AddCors("GET, POST, OPTIONS");
            return $"You entered: {value}";
        }

        public CompositeType GetDataUsingDataContract(CompositeType composite)
        {
            AddCors("GET, POST, OPTIONS");
            if (composite == null) throw new ArgumentNullException(nameof(composite));
            if (composite.BoolValue) composite.StringValue += "Suffix";
            return composite;
        }

        public async Task<List<GeneralStation>> GetStations()
        {
            AddCors("GET, POST, OPTIONS");
            var url = CacheBase + "/contracts";
            try
            {
                using (var r = await client.GetAsync(url))
                {
                    if (!r.IsSuccessStatusCode) return new List<GeneralStation>();
                    var b = await r.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<GeneralStation>>(b) ?? new List<GeneralStation>();
                }
            }
            catch
            {
                return new List<GeneralStation>();
            }
        }

        public async Task<Station> ClosestStation(double latitude, double longitude, string contract)
        {
            AddCors("GET, POST, OPTIONS");
            if (WebOperationContext.Current.IncomingRequest.Method == "OPTIONS") return null;

            var myLocation = new GeoCoordinate(latitude, longitude);
            List<string> cergyList = new List<string> { "cergy", "courdimanche", "eragny-sur-Oise", "neuville-sur-oise", "pontoise", "saint-ouen-l'aumone", "vauréal" };
            List<string> lyonList = new List<string> { "caluire-et-cuire", "lyon", "vaulx-en-velin", "villeurbanne" };
            List<string> bruxellesList = new List<string> { "anderlecht", "berchem-sainte-agathe", "bruxelles", "etterbeek", "forest", "ganshoren", "ixelles", "jette", "koekelberg", "molenbeek-saint-jean", "saint-gilles", "saint-josse-ten-noode", "schaerbeek", "uccle", "woluwe-saint-lambert", "woluwe-saint-pierre" };

            if (cergyList.Contains(contract)) contract = "cergy-pontoise";
            if (lyonList.Contains(contract)) contract = "lyon";
            if (bruxellesList.Contains(contract)) contract = "bruxelles";

            var url = CacheBase + "/stations?contract=" + Uri.EscapeDataString(contract ?? string.Empty);
            try
            {
                using (var resp = await client.GetAsync(url))
                {
                    if (!resp.IsSuccessStatusCode) return null;
                    var body = await resp.Content.ReadAsStringAsync();
                    var stations = JsonSerializer.Deserialize<List<Station>>(body) ?? new List<Station>();
                    Station closest = null;
                    double min = double.MaxValue;
                    foreach (var s in stations)
                    {
                        if (s.available_bikes > 0 && string.Equals(s.status, "OPEN", StringComparison.OrdinalIgnoreCase))
                        {
                            var d = myLocation.GetDistanceTo(new GeoCoordinate(s.position.lat, s.position.lng));
                            if (d < min)
                            {
                                min = d;
                                closest = s;
                            }
                        }
                    }
                    return closest;
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<Station> ClosestPickup(double latitude, double longitude, string contract)
        {
            AddCors("GET, POST, OPTIONS");
            if (WebOperationContext.Current.IncomingRequest.Method == "OPTIONS") return null;

            List<string> cergyList = new List<string> { "cergy", "courdimanche", "eragny-sur-Oise", "neuville-sur-oise", "pontoise", "saint-ouen-l'aumone", "vauréal" };
            List<string> lyonList = new List<string> { "caluire-et-cuire", "lyon", "vaulx-en-velin", "villeurbanne" };
            List<string> bruxellesList = new List<string> { "anderlecht", "berchem-sainte-agathe", "bruxelles", "etterbeek", "forest", "ganshoren", "ixelles", "jette", "koekelberg", "molenbeek-saint-jean", "saint-gilles", "saint-josse-ten-noode", "schaerbeek", "uccle", "woluwe-saint-lambert", "woluwe-saint-pierre" };

            if (cergyList.Contains(contract)) contract = "cergy-pontoise";
            if (lyonList.Contains(contract)) contract = "lyon";
            if (bruxellesList.Contains(contract)) contract = "bruxelles";

            var myLocation = new GeoCoordinate(latitude, longitude);
            var url = CacheBase + "/stations?contract=" + Uri.EscapeDataString(contract ?? string.Empty);
            try
            {
                using (var resp = await client.GetAsync(url))
                {
                    if (!resp.IsSuccessStatusCode) return null;
                    var body = await resp.Content.ReadAsStringAsync();
                    var stations = JsonSerializer.Deserialize<List<Station>>(body) ?? new List<Station>();
                    Station closest = null;
                    double min = double.MaxValue;
                    foreach (var s in stations)
                    {
                        if (s.available_bikes > 0 && string.Equals(s.status, "OPEN", StringComparison.OrdinalIgnoreCase))
                        {
                            var d = myLocation.GetDistanceTo(new GeoCoordinate(s.position.lat, s.position.lng));
                            if (d < min)
                            {
                                min = d;
                                closest = s;
                            }
                        }
                    }
                    return closest;
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<Station> ClosestDropoff(double latitude, double longitude, string contract)
        {
            AddCors("GET, POST, OPTIONS");
            if (WebOperationContext.Current.IncomingRequest.Method == "OPTIONS") return null;

            List<string> cergyList = new List<string> { "cergy", "courdimanche", "eragny-sur-Oise", "neuville-sur-oise", "pontoise", "saint-ouen-l'aumone", "vauréal" };
            List<string> lyonList = new List<string> { "caluire-et-cuire", "lyon", "vaulx-en-velin", "villeurbanne" };
            List<string> bruxellesList = new List<string> { "anderlecht", "berchem-sainte-agathe", "bruxelles", "etterbeek", "forest", "ganshoren", "ixelles", "jette", "koekelberg", "molenbeek-saint-jean", "saint-gilles", "saint-josse-ten-noode", "schaerbeek", "uccle", "woluwe-saint-lambert", "woluwe-saint-pierre" };

            if (cergyList.Contains(contract)) contract = "cergy-pontoise";
            if (lyonList.Contains(contract)) contract = "lyon";
            if (bruxellesList.Contains(contract)) contract = "bruxelles";

            var myLocation = new GeoCoordinate(latitude, longitude);
            var url = CacheBase + "/stations?contract=" + Uri.EscapeDataString(contract ?? string.Empty);
            try
            {
                using (var resp = await client.GetAsync(url))
                {
                    if (!resp.IsSuccessStatusCode) return null;
                    var body = await resp.Content.ReadAsStringAsync();
                    var stations = JsonSerializer.Deserialize<List<Station>>(body) ?? new List<Station>();
                    Station closest = null;
                    double min = double.MaxValue;
                    foreach (var s in stations)
                    {
                        if (s.available_bike_stands > 0 && string.Equals(s.status, "OPEN", StringComparison.OrdinalIgnoreCase))
                        {
                            var d = myLocation.GetDistanceTo(new GeoCoordinate(s.position.lat, s.position.lng));
                            if (d < min)
                            {
                                min = d;
                                closest = s;
                            }
                        }
                    }
                    return closest;
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> GetRoute(RouteRequest request)
        {
            AddCors("POST, GET, OPTIONS");
            if (WebOperationContext.Current?.IncomingRequest.Method == "OPTIONS") return null;

            if (request == null) return "{}";

            var ci = CultureInfo.InvariantCulture;

            string startCoords = $"{request.FromLng.ToString(ci)},{request.FromLat.ToString(ci)}";
            string endCoords = $"{request.ToLng.ToString(ci)},{request.ToLat.ToString(ci)}";

            string profile = string.IsNullOrEmpty(request.Profile) ? "foot-walking" : request.Profile;

            string url = $"https://api.openrouteservice.org/v2/directions/{profile}?api_key={ORS_API_KEY}&start={startCoords}&end={endCoords}";

            try
            {
                if (!client.DefaultRequestHeaders.Contains("User-Agent"))
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "Middleware-App");
                }

                using (var response = await client.GetAsync(url))
                {
                    string responseBody = await response.Content.ReadAsStringAsync();

                    return responseBody;
                }
            }
            catch (Exception ex)
            {
                return $"{{\"error\": \"Server exception: {ex.Message}\"}}";
            }
        }

        // i dont use it anymore but could be useful later - since I spent time on doing that mapping might as well leave it here
        // public async Task<string> FindClosestContract(double latitude,double longitude)
        // { 
        //     AddCors("GET, POST, OPTIONS"); 
        //     var path=HostingEnvironment.MapPath("~/contracts_with_coords.json"); 
        //     if(string.IsNullOrWhiteSpace(path)||!File.Exists(path)) return null; 
        //     var json=File.ReadAllText(path); 
        //     await Task.Yield(); 
        //     var list=JsonSerializer.Deserialize<List<EnrichedContract>>(json)??new List<EnrichedContract>(); 
        //     var origin=new GeoCoordinate(latitude,longitude); 
        //     string best=null; 
        //     double min=double.MaxValue; 
        //     foreach(var c in list)
        //     { 
        //         var d=origin.GetDistanceTo(new GeoCoordinate(c.Latitude,c.Longitude)); 
        //         if(d<min)
        //         { 
        //             min=d; 
        //             best=c.Name; 
        //         } 
        //     } 
        //     return best; 
        // }
    }
}