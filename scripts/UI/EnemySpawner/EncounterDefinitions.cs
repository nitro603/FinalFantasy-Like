using System.Collections.Generic;
using System.Text.Json.Serialization;

public sealed class EncounterFile
{
    [JsonPropertyName("sections")]
    public List<EncounterDefinition> Sections { get; set; } = new();
}

public sealed class EncounterDefinition
{
    [JsonPropertyName("section")]
    public int Section { get; set; }

    [JsonPropertyName("enemies")]
    public List<EnemySpawnDefinition> Enemies { get; set; } = new();
}

public sealed class EnemySpawnDefinition
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("slot")]
    public int Slot { get; set; }
}