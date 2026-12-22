using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №6.
/// </summary>
public class Flex6Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex6;

    [JsonPropertyName("flex_6")]
    public CommandAction Flex6 { get; set; } = CommandAction.Execute;
}
