using Microsoft.AspNetCore.Mvc;
using AuctionSystem.Data;
using AuctionSystem.Models;

namespace AuctionSystem.Controllers
{
    public class AuctionController : Controller
    {
        private readonly AppDbContext _context;

        public AuctionController(AppDbContext context)
        {
            _context = context;
        }

    
        public IActionResult Index()
        {
            var auctions = _context.Auctions.ToList();
            return View(auctions);
        }

    
        public IActionResult Create()
        {
            return View();
        }

    
        [HttpPost]
        public IActionResult Create(Auction auction)
        {
            auction.CurrentPrice = auction.StartingPrice;
            auction.ImageUrl = "default.jpg";

            _context.Auctions.Add(auction);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

     
        [HttpPost]
        public IActionResult PlaceBid(int auctionId, decimal amount)
        {
            var auction = _context.Auctions.Find(auctionId);

            if (auction == null)
                return RedirectToAction("Index");

         
            if (amount <= auction.CurrentPrice)
                return RedirectToAction("Index");

            
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            
            auction.CurrentPrice = amount;

            
            var bid = new Bid
            {
                AuctionId = auctionId,
                Amount = amount,
                UserId = userId.Value,
                UserEmail = HttpContext.Session.GetString("UserName"), 
                BidTime = DateTime.Now
            };

            _context.Bids.Add(bid);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}