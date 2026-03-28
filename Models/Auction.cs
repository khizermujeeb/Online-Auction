using System;
using System.ComponentModel.DataAnnotations;

namespace AuctionSystem.Models
{
    public class Auction
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal StartingPrice { get; set; }

        public decimal CurrentPrice { get; set; }

        public string ImageUrl { get; set; }

        public DateTime EndTime { get; set; }

        public int UserId { get; set; }
    }
}