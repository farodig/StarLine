using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Постановка на охрану бесшумно.
/// </summary>
public class ArmStartQuietCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.ArmStartQuiet;

    [JsonPropertyName("arm_start_quiet")]
    public CommandAction ArmStartQuiet { get; set; } = CommandAction.Execute;
}
