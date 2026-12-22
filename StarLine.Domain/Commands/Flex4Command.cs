using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №4.
/// </summary>
public class Flex4Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex4;

    [JsonPropertyName("flex_4")]
    public CommandAction Flex4 { get; set; } = CommandAction.Execute;
}
