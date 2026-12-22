namespace StarLine.Domain.Commands;

/// <summary>
/// Атомарные команды требуют передачи состояния = 1
/// </summary>
public enum CommandAction : int
{
    /// <summary>
    /// Выполнить команду
    /// </summary>
    Execute = 1,
}