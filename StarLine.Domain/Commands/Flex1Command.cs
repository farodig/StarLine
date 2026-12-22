using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №1.
/// </summary>
public class Flex1Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex1;

    [JsonPropertyName("flex_1")]
    public CommandAction Flex1 { get; set; } = CommandAction.Execute;
}
