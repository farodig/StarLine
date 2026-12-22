using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выполнение команды гибкой логики №5.
/// </summary>
public class Flex5Command
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Flex5;

    [JsonPropertyName("flex_5")]
    public CommandAction Flex5 { get; set; } = CommandAction.Execute;
}
