using MediatR;

namespace ForexRealtimeApi.Commands
{
    public class UpdatePriceCommand : IRequest<bool>
    {
        public string Symbol { get; set; }
        public decimal CurrentPrice { get; set; }

        public UpdatePriceCommand() { }

        public UpdatePriceCommand(string symbol, decimal currentPrice)
        {
            Symbol = symbol;
            CurrentPrice = currentPrice;
        }
    }
}
