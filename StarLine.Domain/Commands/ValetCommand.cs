using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление сервисным режимом: 1 — включить, 0 — выключить.
/// </summary>
public class ValetCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Valet;

    [JsonPropertyName("valet")]
    public SwitchState Valet { get; set; }
}
