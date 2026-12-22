using System.Text.Json.Serialization;

namespace StarLine.Domain.Commands;

/// <summary>
/// Выключение доп. датчика.
/// </summary>
public class AddSensBpassCommand
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = StarLineCommandType.AddSensBpass;

    [JsonPropertyName("add_sens_bpass")]
    public CommandAction AddSensBpass { get; set; } = CommandAction.Execute;
}
