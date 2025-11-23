using MediatR;
using ForexRealtimeApi.Models;

namespace ForexRealtimeApi.Features.Prices.Queries
{
    public class GetLatestPriceQuery : IRequest<Price>
    {
        public string Symbol { get; set; }
    }
}
