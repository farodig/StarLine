using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Постановка на охрану.
/// </summary>
public class ArmStartCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.ArmStart;

    [JsonPropertyName("arm_start")]
    public CommandAction ArmStart { get; set; } = CommandAction.Execute;
}
