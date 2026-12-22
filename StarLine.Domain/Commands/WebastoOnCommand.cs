using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Включение предпускового подогревателя.
/// </summary>
public class WebastoOnCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.WebastoOn;

    [JsonPropertyName("webasto_on")]
    public CommandAction WebastoOn { get; set; } = CommandAction.Execute;
}
