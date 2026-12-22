using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление режимом Свободные руки: 1 — включить, 0 — выключить.
/// </summary>
public class HfreeCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Hfree;

    [JsonPropertyName("hfree")]
    public SwitchState Hfree { get; set; }
}
