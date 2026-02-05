using Newtonsoft.Json;

namespace IpCountryAnalyzer;

public class IpData
{
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("bogon")]
    public bool? Bogon { get; set; }
}
