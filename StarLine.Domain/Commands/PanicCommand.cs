using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Включить режим тревоги на 15 секунд.
/// </summary>
public class PanicCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Panic;

    [JsonPropertyName("panic")]
    public CommandAction Panic { get; set; } = CommandAction.Execute;
}
