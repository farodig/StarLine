using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Снятие с охраны бесшумно.
/// </summary>
public class ArmStopQuietCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.ArmStopQuiet;

    [JsonPropertyName("arm_stop_quiet")]
    public CommandAction ArmStopQuiet { get; set; } = CommandAction.Execute;
}
