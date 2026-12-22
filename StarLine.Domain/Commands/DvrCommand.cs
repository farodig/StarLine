using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление видеорегистратором: 1 — включить, 0 — выключить.
/// </summary>
public class DvrCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Dvr;

    [JsonPropertyName("dvr")]
    public SwitchState Dvr { get; set; }
}
