using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Охрана с отключением датчика удара.
/// </summary>
public class ShockBpassCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.ShockBpass;

    [JsonPropertyName("shock_bpass")]
    public CommandAction ShockBpass { get; set; } = CommandAction.Execute;
}
