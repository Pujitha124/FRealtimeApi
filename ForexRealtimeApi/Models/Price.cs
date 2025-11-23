
       namespace ForexRealtimeApi.Models
    {
        public class Price
        {
         public int Id { get; set; }
         public string Symbol { get; set; }
          public decimal CurrentPrice { get; set; }

         public decimal Bid { get; set; }
         public decimal Ask { get; set; }
         public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // optional, useful for latest price

    }
}

