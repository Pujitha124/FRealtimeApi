
using MediatR;
using ForexRealtimeApi.Models;

namespace ForexRealtimeApi.Features.Prices.Commands
{
    public class UpdatePriceCommand : IRequest<Price>
    {
        public string Symbol { get; set; }
        public decimal CurrentPrice { get; set; }

        public decimal Bid { get; set; }
        public decimal Ask { get; set; }
    }
}
