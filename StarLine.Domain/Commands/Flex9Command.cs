using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №9.
/// </summary>
public class Flex9Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex9;

    [JsonPropertyName("flex_9")]
    public CommandAction Flex9 { get; set; } = CommandAction.Execute;
}
