using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Запросить баланс SIM-карты
/// </summary>
public class GetbalanceCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Getbalance;

    [JsonPropertyName("getbalance")]
    public SimNumber Getbalance { get; set; }
}
