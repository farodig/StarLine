using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление автономным подогревателем: 1 — включить, 0 — выключить.
/// </summary>
public class WebastoCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Webasto;

    [JsonPropertyName("webasto")]
    public SwitchState Webasto { get; set; }
}
