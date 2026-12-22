using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление доп. каналом: 1 — включить, 0 — выключить.
/// </summary>
public class OutCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Out;

    [JsonPropertyName("out")]
    public SwitchState Out { get; set; }
}
