using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №2.
/// </summary>
public class Flex2Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex2;

    [JsonPropertyName("flex_2")]
    public CommandAction Flex2 { get; set; } = CommandAction.Execute;
}
