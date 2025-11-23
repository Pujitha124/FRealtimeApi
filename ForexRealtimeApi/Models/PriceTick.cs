namespace ForexRealtimeApi.Models
{
    public class PriceTick
    {
            public int Id { get; set; }
            public string Symbol { get; set; }
            public decimal Price { get; set; }
            public decimal Bid { get; set; }
            public decimal Ask { get; set; }
            public DateTime Ts { get; set; } = DateTime.UtcNow;
        }

    }

