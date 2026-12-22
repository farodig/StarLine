using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление двигателем: 1 — включить, 0 — выключить.
/// </summary>
public class IgnCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Ign;

    [JsonPropertyName("ign")]
    public SwitchState Ign { get; set; }
}
