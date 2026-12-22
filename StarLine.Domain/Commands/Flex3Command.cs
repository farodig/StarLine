using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №3.
/// </summary>
public class Flex3Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex3;

    [JsonPropertyName("flex_3")]
    public CommandAction Flex3 { get; set; } = CommandAction.Execute;
}
