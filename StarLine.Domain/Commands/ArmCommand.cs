using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление режимом охраны: 1 — включить, 0 — выключить.
/// </summary>
public class ArmCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Arm;

    [JsonPropertyName("arm")]
    public SwitchState Arm { get; set; }
}
