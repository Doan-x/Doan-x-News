using System.Text.Json.Serialization;

namespace ReadNewsApp.Models;

public class Pagination<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; } = [];
    [JsonPropertyName("count")]
    public int Count { get; set; }
}
