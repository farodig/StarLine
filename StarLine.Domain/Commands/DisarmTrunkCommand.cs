using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Снятие багажника с охраны.
/// </summary>
public class DisarmTrunkCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.DisarmTrunk;

    [JsonPropertyName("disarm_trunk")]
    public CommandAction DisarmTrunk { get; set; } = CommandAction.Execute;
}
