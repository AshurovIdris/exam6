public interface ITicketService
{
    Task<string> BuyTicketAsync(BuyTicketDto dto);
}