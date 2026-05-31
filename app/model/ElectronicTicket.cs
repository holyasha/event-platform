namespace event_platform.model;

/// <summary>
/// Электронный билет для скачивания.
/// </summary>
public class ElectronicTicket
{
    /// <summary>
    /// Содержимое билета в виде байтов.
    /// </summary>
    public byte[] Content { get; set; } = [];

    /// <summary>
    /// MIME-тип содержимого.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Имя файла билета.
    /// </summary>
    public string FileName { get; set; } = string.Empty;
}
