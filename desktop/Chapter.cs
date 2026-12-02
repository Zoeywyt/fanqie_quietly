using System.Text.Json.Serialization;

namespace FanqieQuietly;

public sealed class Chapter
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = "番茄静读";

    [JsonPropertyName("url")]
    public string Url { get; set; } = "";

    [JsonPropertyName("paragraphs")]
    public List<string> Paragraphs { get; set; } = [];
}
