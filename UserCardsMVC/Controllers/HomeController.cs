using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserCardsMVC.Models;
using UserCardsMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace UserCardsMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _db.Users
                .OrderBy(x => x.Id)
                .ToListAsync();

            return View(users);
        }

        public IActionResult About() => View();

        public IActionResult Contacts() => View();
    }
}
