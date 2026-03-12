using System.Text.Json.Serialization;

namespace PolyHoly.Polymarket;

public class Tag
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
}