using ForexRealtimeApi.Data;
using ForexRealtimeApi.Hubs;
using ForexRealtimeApi.Models;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ForexRealtimeApi.Features.Prices.Commands
{
    public class UpdatePriceHandler : IRequestHandler<UpdatePriceCommand, Price>
    {
        private readonly ForexAppDbContext _context;
        private readonly IHubContext<PriceHub> _hubContext;

        public UpdatePriceHandler(
            ForexAppDbContext context,
            IHubContext<PriceHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<Price> Handle(UpdatePriceCommand request, CancellationToken cancellationToken)
        {
            var price = await _context.Prices
                .FirstOrDefaultAsync(p => p.Symbol == request.Symbol, cancellationToken);

            if (price == null)
            {
                price = new Price
                {
                    Symbol = request.Symbol,
                    CurrentPrice = request.CurrentPrice,
                    Bid = request.Bid,
                    Ask = request.Ask,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Prices.Add(price);
            }
            else
            {
                price.CurrentPrice = request.CurrentPrice;
                price.Bid = request.Bid;
                price.Ask = request.Ask;
                price.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);

            
            await _hubContext.Clients.All.SendAsync("ReceivePrice", price);

            return price;
        }
    }
}
