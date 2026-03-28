using Microsoft.EntityFrameworkCore;
using AuctionSystem.Models;
using System.Collections.Generic;

namespace AuctionSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Auction> Auctions { get; set; }

        public DbSet<Bid> Bids { get; set; }
    }
}