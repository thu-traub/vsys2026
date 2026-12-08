using System.Text.Json.Serialization;

public class Person
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("age")]
    public long Age { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; } = "";
}