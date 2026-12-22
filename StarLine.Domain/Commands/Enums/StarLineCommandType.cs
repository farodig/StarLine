namespace StarLine.Domain.Commands;

/// <summary>
/// Тип команды управления устройством.
/// </summary>
public static class StarLineCommandType
{
    /// <summary>
    /// Управление двигателем.
    /// </summary>
    public const string Ign = "ign";

    /// <summary>
    /// Запуск двигателя.
    /// </summary>
    public const string IgnStart = "ign_start";

    /// <summary>
    /// Выключение двигателя.
    /// </summary>
    public const string IgnStop = "ign_stop";

    /// <summary>
    /// Управление режимом охраны.
    /// </summary>
    public const string Arm = "arm";

    /// <summary>
    /// Постановка на охрану.
    /// </summary>
    public const string ArmStart = "arm_start";

    /// <summary>
    /// Снятие с охраны.
    /// </summary>
    public const string ArmStop = "arm_stop";

    /// <summary>
    /// Управление охраной бесшумно.
    /// </summary>
    public const string ArmQuiet = "arm_quiet";

    /// <summary>
    /// Постановка на охрану бесшумно.
    /// </summary>
    public const string ArmStartQuiet = "arm_start_quiet";

    /// <summary>
    /// Снятие с охраны бесшумно.
    /// </summary>
    public const string ArmStopQuiet = "arm_stop_quiet";

    /// <summary>
    /// Охрана с отключением датчика удара.
    /// </summary>
    public const string ShockBpass = "shock_bpass";

    /// <summary>
    /// Охрана с отключением датчика наклона.
    /// </summary>
    public const string TiltBpass = "tilt_bpass";

    /// <summary>
    /// Выключение доп. датчика.
    /// </summary>
    public const string AddSensBpass = "add_sens_bpass";

    /// <summary>
    /// Управление режимом Антиограбление.
    /// </summary>
    public const string Hijack = "hijack";

    /// <summary>
    /// Управление сервисным режимом.
    /// </summary>
    public const string Valet = "valet";

    /// <summary>
    /// Управление режимом Свободные руки.
    /// </summary>
    public const string Hfree = "hfree";

    /// <summary>
    /// Сигнал.
    /// </summary>
    public const string Poke = "poke";

    /// <summary>
    /// Снятие багажника с охраны.
    /// </summary>
    public const string DisarmTrunk = "disarm_trunk";

    /// <summary>
    /// Включить режим тревоги на 15 секунд.
    /// </summary>
    public const string Panic = "panic";

    /// <summary>
    /// Запросить баланс SIM-карты.
    /// </summary>
    public const string Getbalance = "getbalance";

    /// <summary>
    /// Запрос координат.
    /// </summary>
    public const string UpdatePosition = "update_position";

    /// <summary>
    /// Управление доп. каналом.
    /// </summary>
    public const string Out = "out";

    /// <summary>
    /// Управление видеорегистратором.
    /// </summary>
    public const string Dvr = "dvr";

    /// <summary>
    /// Управление автономным подогревателем.
    /// </summary>
    public const string Webasto = "webasto";

    /// <summary>
    /// Включение предпускового подогревателя.
    /// </summary>
    public const string WebastoOn = "webasto_on";

    /// <summary>
    /// Выключение предпускового подогревателя.
    /// </summary>
    public const string WebastoOff = "webasto_off";

    /// <summary>
    /// Выполнение команды гибкой логики №1.
    /// </summary>
    public const string Flex1 = "flex_1";

    /// <summary>
    /// Выполнение команды гибкой логики №2.
    /// </summary>
    public const string Flex2 = "flex_2";

    /// <summary>
    /// Выполнение команды гибкой логики №3.
    /// </summary>
    public const string Flex3 = "flex_3";

    /// <summary>
    /// Выполнение команды гибкой логики №4.
    /// </summary>
    public const string Flex4 = "flex_4";

    /// <summary>
    /// Выполнение команды гибкой логики №5.
    /// </summary>
    public const string Flex5 = "flex_5";

    /// <summary>
    /// Выполнение команды гибкой логики №6.
    /// </summary>
    public const string Flex6 = "flex_6";

    /// <summary>
    /// Выполнение команды гибкой логики №7.
    /// </summary>
    public const string Flex7 = "flex_7";

    /// <summary>
    /// Выполнение команды гибкой логики №8.
    /// </summary>
    public const string Flex8 = "flex_8";

    /// <summary>
    /// Выполнение команды гибкой логики №9.
    /// </summary>
    public const string Flex9 = "flex_9";
}
