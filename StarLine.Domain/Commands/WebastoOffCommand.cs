using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выключение предпускового подогревателя.
/// </summary>
public class WebastoOffCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.WebastoOff;

    [JsonPropertyName("webasto_off")]
    public CommandAction WebastoOff { get; set; } = CommandAction.Execute;
}
