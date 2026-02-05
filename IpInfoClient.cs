using Newtonsoft.Json;

namespace IpCountryAnalyzer;

public class IpInfoClient
{
    private readonly HttpClient _httpClient;
    private readonly string? _token;
    private readonly Dictionary<string, IpData?> _cache = new(StringComparer.OrdinalIgnoreCase);

    public IpInfoClient(string? token = null)
    {
        _token = token;

        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("IpCountryAnalyzer/1.0");
    }

    public async Task<IpData?> GetIpDataAsync(string ip, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ip))
            return null;

        ip = ip.Trim();

        if (_cache.TryGetValue(ip, out var cached))
            return cached;

        var url = BuildUrl(ip, _token);

        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _cache[ip] = null;
                return null;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var data = JsonConvert.DeserializeObject<IpData>(json);

            _cache[ip] = data;
            return data;
        }
        catch
        {
            _cache[ip] = null;
            return null;
        }
    }

    private static string BuildUrl(string ip, string? token)
    {
        var baseUrl = $"https://ipinfo.io/{Uri.EscapeDataString(ip)}/json";

        if (string.IsNullOrWhiteSpace(token))
            return baseUrl;

        return $"{baseUrl}?token={Uri.EscapeDataString(token)}";
    }
}
