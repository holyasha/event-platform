using System.Text;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class TicketService : ITicketService
{
    public ElectronicTicket BuildTicket(Booking booking)
    {
        var sb = new StringBuilder();
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine("                  ЭЛЕКТРОННЫЙ БИЛЕТ                    ");
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine();
        sb.AppendLine($"Номер бронирования: {booking.Id}");
        sb.AppendLine($"Дата бронирования:  {booking.CreatedAtUtc:yyyy-MM-dd HH:mm:ss} UTC");
        sb.AppendLine($"Статус:             {booking.Status}");
        sb.AppendLine();
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine("  ИНФОРМАЦИЯ О МЕРОПРИЯТИИ");
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine($"Мероприятие:        {booking.EventName}");
        sb.AppendLine();
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine("  ИНФОРМАЦИЯ ОБ УЧАСТНИКЕ");
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine($"Участник:           {booking.ParticipantName}");
        sb.AppendLine();
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine("  ДЕТАЛИ БРОНИРОВАНИЯ");
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine($"Количество мест:    {booking.SeatsBooked}");
        sb.AppendLine($"Общая стоимость:    {booking.TotalCost:F2} руб.");
        sb.AppendLine($"Начислено бонусов:  {booking.EarnedBonusPoints}");
        sb.AppendLine();
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine("  Спасибо за использование нашей платформы!");
        sb.AppendLine("═══════════════════════════════════════════════════════");

        var content = Encoding.UTF8.GetBytes(sb.ToString());
        var fileName = $"ticket_{booking.Id}.txt";

        return new ElectronicTicket
        {
            Content = content,
            ContentType = "text/plain; charset=utf-8",
            FileName = fileName
        };
    }
}
