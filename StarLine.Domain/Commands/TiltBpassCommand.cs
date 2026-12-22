using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Охрана с отключением датчика наклона.
/// </summary>
public class TiltBpassCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.TiltBpass;

    [JsonPropertyName("tilt_bpass")]
    public CommandAction TiltBpass { get; set; } = CommandAction.Execute;
}
