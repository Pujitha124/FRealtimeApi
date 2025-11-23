using ForexRealtimeApi.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace ForexRealtimeApi.Data
{
    public class ForexAppDbContext:DbContext
    {
        public ForexAppDbContext(DbContextOptions<ForexAppDbContext> options) : base(options) { }
        
        public DbSet<PriceTick> priceTicks { get; set; }

        public DbSet<SubscriptionAudit> subscriptionAudit { get; set; }

        public DbSet<Price> Prices { get; set; }
    }
}
