using Microsoft.AspNetCore.Mvc;
using AuctionSystem.Data;
using AuctionSystem.Models;
using System.Linq;

namespace AuctionSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ================= REGISTER =================

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            // CLEAN DATA
            user.Name = user.Name?.Trim();
            user.Email = user.Email?.Trim().ToLower();
            user.Password = user.Password?.Trim();

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // ================= LOGIN =================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter email and password";
                return View();
            }

            var user = _context.Users
      .FirstOrDefault(u => u.Email.Trim().ToLower() == email.Trim().ToLower());

            if (user != null && user.Password.Trim() == password.Trim())
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name ?? "");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Login";
            return View();  

            if (user != null)
            {
                
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name ?? "");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Login";
            return View();
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}