using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTicketSales.Data;
using OnlineTicketSales.Models;

namespace OnlineTicketSales.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new AdminDashboardViewModel
            {
                TotalEvents = await _context.Events.CountAsync(),
                TotalTickets = await _context.Tickets.CountAsync(),
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalRevenue = await _context.Tickets.SumAsync(t => t.PricePaid),
                RecentTickets = await _context.Tickets
                    .Include(t => t.Event)
                    .Include(t => t.User)
                    .OrderByDescending(t => t.PurchaseDate)
                    .Take(10)
                    .ToListAsync()
            };

            return View(stats);
        }

        public async Task<IActionResult> AllTickets()
        {
            var tickets = await _context.Tickets
                .Include(t => t.Event)
                .Include(t => t.User)
                .OrderByDescending(t => t.PurchaseDate)
                .ToListAsync();

            return View(tickets);
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalTickets { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Ticket> RecentTickets { get; set; } = new();
    }
}