using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Запуск двигателя.
/// </summary>
public class IgnStartCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.IgnStart;

    [JsonPropertyName("ign_start")]
    public CommandAction IgnStart { get; set; } = CommandAction.Execute;
}
