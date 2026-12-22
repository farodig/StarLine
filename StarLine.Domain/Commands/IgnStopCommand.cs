using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выключение двигателя.
/// </summary>
public class IgnStopCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.IgnStop;

    [JsonPropertyName("ign_stop")]
    public CommandAction IgnStop { get; set; } = CommandAction.Execute;
}
