namespace StarLine.Domain.Commands;

/// <summary>
/// Управление состоянием: 1 — включить, 0 — выключить.
/// </summary>
public enum SwitchState : int
{
    /// <summary>
    /// Выключить
    /// </summary>
    Off = 0,
    
    /// <summary>
    /// Включить
    /// </summary>
    On = 1,
}