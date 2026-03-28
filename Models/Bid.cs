using System;

namespace AuctionSystem.Models
{
    public class Bid
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public int AuctionId { get; set; }

        public int UserId { get; set; }   

        public string UserEmail { get; set; }  

        public DateTime BidTime { get; set; } = DateTime.Now;

        // Relations
        public Auction Auction { get; set; }

        public User User { get; set; }
    }
}