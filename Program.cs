using System.Text;

namespace IpCountryAnalyzer;

internal class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        const string filePath = "IPs.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл IPs.txt не найден.");
            return;
        }

        var token = Environment.GetEnvironmentVariable("IPINFO_TOKEN");

        var ips = File.ReadAllLines(filePath)
            .Select(x => x.Trim())
            .Where(x => x.Length > 0)
            .ToList();

        var client = new IpInfoClient(token);

        var rows = new List<(string Ip, string Country, string? City)>();

        foreach (var ip in ips)
        {
            var data = await client.GetIpDataAsync(ip);

            var country = string.IsNullOrWhiteSpace(data?.Country)
                ? "UNKNOWN"
                : data.Country.Trim().ToUpperInvariant();

            var city = string.IsNullOrWhiteSpace(data?.City)
                ? null
                : data.City.Trim();

            rows.Add((ip, country, city));
        }

        var countryCounts = rows
            .GroupBy(x => x.Country)
            .Select(g => new { Country = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Country)
            .ToList();

        Console.WriteLine("Страны и количество IP:");
        foreach (var item in countryCounts)
            Console.WriteLine($"{item.Country} - {item.Count}");

        var topCountry = countryCounts.FirstOrDefault()?.Country;
        if (topCountry is null) return;

        var cities = rows
            .Where(x => x.Country == topCountry)
            .Select(x => x.City)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        Console.WriteLine();
        Console.WriteLine($"{topCountry}: {string.Join(", ", cities)}");
    }
}
