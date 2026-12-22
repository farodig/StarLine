using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Снятие с охраны.
/// </summary>
public class ArmStopCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.ArmStop;

    [JsonPropertyName("arm_stop")]
    public CommandAction ArmStop { get; set; } = CommandAction.Execute;
}
