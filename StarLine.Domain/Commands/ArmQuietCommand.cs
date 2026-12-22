using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление охраной бесшумно: 1 — включить, 0 — выключить.
/// </summary>
public class ArmQuietCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.ArmQuiet;

    [JsonPropertyName("arm_quiet")]
    public SwitchState ArmQuiet { get; set; }
}
