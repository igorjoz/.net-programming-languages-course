using System.Net.Http;
using System.Text.Json;

namespace ZtmCli;

public static class Api
{
    public static IEnumerable<string> Format(string json, int stopId, int limit = 10)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty(stopId.ToString(), out var stopData))
        {
            if (stopData.TryGetProperty("departures", out var deps) && deps.ValueKind == JsonValueKind.Array)
            {
                return deps.EnumerateArray()
                    .Select(e => FormatDeparture(e))
                    .OrderBy(s => s)
                    .Take(limit)
                    .ToList();
            }
            return Enumerable.Empty<string>();
        }
        
        var departures = root.TryGetProperty("departures", out var d) ? d : root;
        if (departures.ValueKind != JsonValueKind.Array) 
            throw new InvalidOperationException("Brak tablicy 'departures'.");

        return departures.EnumerateArray()
            .Where(e => e.TryGetProperty("stopId", out var s) && s.GetInt32() == stopId)
            .Select(e => FormatDeparture(e))
            .OrderBy(s => s)
            .Take(limit)
            .ToList();
    }

    private static string FormatDeparture(JsonElement e)
    {
        string? line = null;
        if (e.TryGetProperty("routeShortName", out var rsn)) line = rsn.GetString();
        else if (e.TryGetProperty("routeId", out var rid)) line = rid.GetInt32().ToString();
        else if (e.TryGetProperty("line", out var l)) line = l.GetString();
        line ??= "?";
        
        var dir = (e.TryGetProperty("headsign", out var h) ? h.GetString() : null) ??
                  (e.TryGetProperty("direction", out var d) ? d.GetString() : null) ?? "";
        
        var timeStr = (e.TryGetProperty("estimatedTime", out var et) ? et.GetString() : null) ??
                      (e.TryGetProperty("departureTime", out var dt) ? dt.GetString() : null) ?? 
                      DateTime.Now.ToString("o");
        
        var when = DateTime.Parse(timeStr).ToLocalTime();
        return $"{when:HH:mm}  {line,-6}  {dir}";
    }
}

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (!TryParse(args, out int stopId, out string? url, out int limit)) { PrintUsage(); return 1; }

        try
        {
            using var http = new HttpClient();
            var json = await http.GetStringAsync(url!);
            foreach (var line in Api.Format(json, stopId, limit)) Console.WriteLine(line);
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 2; }
    }

    static bool TryParse(string[] a, out int stop, out string? url, out int lim)
    { stop = 0; url = Environment.GetEnvironmentVariable("ZTM_URL"); lim = 10;
      for (int i=0;i<a.Length;i++){ switch(a[i]){
        case "--stop": case "-s": stop = int.Parse(a[++i]); break;
        case "--url":  case "-u": url = a[++i]; break;
        case "--limit":case "-n": lim = int.Parse(a[++i]); break;
      }} return stop>0 && !string.IsNullOrWhiteSpace(url); }

    static void PrintUsage() => Console.WriteLine("Użycie: ztmcli --stop <ID> --url <JSON endpoint CKAN> [--limit N]");
}
