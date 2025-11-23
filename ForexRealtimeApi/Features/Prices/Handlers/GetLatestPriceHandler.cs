
using MediatR;
using Microsoft.EntityFrameworkCore;
using ForexRealtimeApi.Models;
using ForexRealtimeApi.Features.Prices.Queries;
using ForexRealtimeApi.Data;

namespace ForexRealtimeApi.Features.Prices.Handlers
{
    public class GetLatestPriceHandler : IRequestHandler<GetLatestPriceQuery, Price>
    {
        private readonly ForexAppDbContext _context;

        public GetLatestPriceHandler(ForexAppDbContext context)
        {
            _context = context;
        }
        public async Task<Price> Handle(GetLatestPriceQuery request, CancellationToken cancellationToken)
        {
            // Decode "%2F" to "/" and normalize symbol
            var symbol = Uri.UnescapeDataString(request.Symbol).Trim().ToUpper();

            var price = await _context.Prices
                .FirstOrDefaultAsync(p => p.Symbol.ToUpper() == symbol, cancellationToken);

            if (price == null) return null;

            // Map entity to DTO
            return new Price
            {
                Id = price.Id,
                Symbol = price.Symbol,
                CurrentPrice = price.CurrentPrice,
                Bid = price.Bid,
                Ask = price.Ask,
                UpdatedAt = price.UpdatedAt
            };
        }
    }
}

    
