using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Управление режимом Антиограбление: 1 — включить, 0 — выключить.
/// Требует pin_code — код экстренного снятия с охраны.
/// </summary>
public class HijackCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.Hijack;

    [JsonPropertyName("hijack")]
    public SwitchState Hijack { get; set; }

    [JsonPropertyName("variables")]
    public List<PinCodeVariable> Variables { get; set; } = [];
}
