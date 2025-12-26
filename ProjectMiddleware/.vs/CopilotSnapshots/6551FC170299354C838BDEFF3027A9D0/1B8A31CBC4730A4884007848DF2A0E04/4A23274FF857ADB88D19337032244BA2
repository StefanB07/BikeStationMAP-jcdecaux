using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

// --- DATA MODELS ---

// Represents a contract from the JCDecaux API
public class JcdContract
{
    public string name { get; set; }
    public List<string> cities { get; set; }
    public string country_code { get; set; }
}

// Represents a result from the Nominatim Geocoding API
public class NominatimResult
{
    public string lat { get; set; }
    public string lon { get; set; }
}

// The final, combined data structure we want to save
public class EnrichedContract
{
    public string Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}


public class Program
{
    private static readonly HttpClient client = new HttpClient();
    private const string JCDecauxApiKey = "YOUR_JCDECAUX_API_KEY"; // Your API key

    public static async Task Main(string[] args)
    {
        // IMPORTANT: Nominatim requires a descriptive User-Agent header.
        client.DefaultRequestHeaders.Add("User-Agent", "BikeRoutingProject/1.0 (your-email@example.com)");

        Console.WriteLine("Step 1: Fetching all contracts from JCDecaux...");
        var jcdContracts = await GetJcdContracts();

        Console.WriteLine($"Found {jcdContracts.Count} contracts. Starting geocoding process...");
        var enrichedContracts = new List<EnrichedContract>();

        // Step 2: Loop through each contract and get its coordinates
        foreach (var contract in jcdContracts)
        {
            // Heuristic: Use the first city if available, otherwise fall back to the contract name.
            string cityToSearch = contract.cities?.FirstOrDefault() ?? contract.name;

            Console.Write($"Geocoding '{cityToSearch}' in {contract.country_code}... ");

            var coords = await GetCoordinatesForCity(cityToSearch, contract.country_code);

            if (coords != null)
            {
                enrichedContracts.Add(new EnrichedContract
                {
                    Name = contract.name,
                    Latitude = coords.Value.lat,
                    Longitude = coords.Value.lon
                });
                Console.WriteLine($"Success -> Lat: {coords.Value.lat}, Lon: {coords.Value.lon}");
            }
            else
            {
                Console.WriteLine("Failed.");
            }

            // IMPORTANT: Respect Nominatim's rate limit of 1 request per second.
            await Task.Delay(1000);
        }

        // Step 3: Save the final list to a file for caching
        string outputJson = JsonSerializer.Serialize(enrichedContracts, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("contracts_with_coords.json", outputJson);

        Console.WriteLine("\n✅ Done! Enriched contract data saved to 'contracts_with_coords.json'.");
    }

    private static async Task<List<JcdContract>> GetJcdContracts()
    {
        var url = $"https://api.jcdecaux.com/vls/v1/contracts?apiKey={JCDecauxApiKey}";
        var response = await client.GetStringAsync(url);
        return JsonSerializer.Deserialize<List<JcdContract>>(response);
    }

    private static async Task<(double lat, double lon)?> GetCoordinatesForCity(string city, string countryCode)
    {
        try
        {
            var url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(city)},{countryCode}&format=json&limit=1";
            var response = await client.GetStringAsync(url);
            var results = JsonSerializer.Deserialize<List<NominatimResult>>(response);

            if (results != null && results.Any())
            {
                var firstResult = results.First();
                return (double.Parse(firstResult.lat), double.Parse(firstResult.lon));
            }
        }
        catch (Exception ex)
        {
            Console.Write($" (Error: {ex.Message}) ");
        }
        return null;
    }
}