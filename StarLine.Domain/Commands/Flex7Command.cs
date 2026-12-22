using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №7.
/// </summary>
public class Flex7Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex7;

    [JsonPropertyName("flex_7")]
    public CommandAction Flex7 { get; set; } = CommandAction.Execute;
}
