using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Запрос координат.
/// </summary>
public class UpdatePositionCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.UpdatePosition;

    [JsonPropertyName("update_position")]
    public CommandAction UpdatePosition { get; set; } = CommandAction.Execute;
}
