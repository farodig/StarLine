using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Элемент массива variables: содержит код экстренного снятия с охраны.
/// </summary>
public class PinCodeVariable
{
    [JsonPropertyName("pin_code")]
    public string PinCode { get; set; } = string.Empty;
}
