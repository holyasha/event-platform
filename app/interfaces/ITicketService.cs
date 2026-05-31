using event_platform.model;

namespace event_platform.interfaces;

public interface ITicketService
{
    ElectronicTicket BuildTicket(Booking booking);
}
