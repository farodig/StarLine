using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Сигнал.
/// </summary>
public class PokeCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Poke;

    [JsonPropertyName("poke")]
    public CommandAction Poke { get; set; } = CommandAction.Execute;
}
