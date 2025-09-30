using System.Text.Json.Serialization;

public class ResultSum
{
    [JsonPropertyName("normal")]
    public int normal { get; set; }
    
    [JsonPropertyName("attention")]
    public int attention { get; set; }

    [JsonPropertyName("warn")]
    public int warn { get; set; }

    [JsonPropertyName("danger")]
    public int danger { get; set; }

    [JsonPropertyName("total")]
    public int total => this.normal + this.attention + this.warn + this.danger;
}
