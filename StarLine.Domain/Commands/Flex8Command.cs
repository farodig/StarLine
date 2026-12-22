using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №8.
/// </summary>
public class Flex8Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex8;

    [JsonPropertyName("flex_8")]
    public CommandAction Flex8 { get; set; } = CommandAction.Execute;
}
