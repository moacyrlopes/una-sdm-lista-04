using System.Text.Json.Serialization;

public class AdviceResponse
{
    [JsonPropertyName("slip")]
    public Slip Slip { get; set; }
}

public class Slip
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("advice")]
    public string Advice { get; set; }
}