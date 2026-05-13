using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTicketSales.Data;
using OnlineTicketSales.Models;
using System.Security.Claims;

namespace OnlineTicketSales.Controllers
{
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Buy(int id)
        {
            var evnt = await _context.Events.FindAsync(id);
            if (evnt == null) return NotFound();
            return View(evnt);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyConfirm(int eventId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var evnt = await _context.Events
                    .FirstOrDefaultAsync(e => e.Id == eventId);

                if (evnt == null)
                    return NotFound();

                if (evnt.AvailableSeats <= 0)
                {
                    TempData["Error"] = "Bilet qalmayıb!";
                    return RedirectToAction("Index", "Event");
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                evnt.AvailableSeats--;

                int nextSeat = await _context.Tickets
                    .Where(t => t.EventId == eventId)
                    .Select(t => (int?)t.SeatNumber)
                    .MaxAsync() ?? 0;
                nextSeat++;

                var ticket = new Ticket
                {
                    EventId = eventId,
                    UserId = userId,
                    PurchaseDate = DateTime.Now,
                    SeatNumber = nextSeat,
                    PricePaid = evnt.Price
                };

                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Bilet uğurla alındı!";
                return RedirectToAction("MyTickets");
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Xəta baş verdi. Yenidən cəhd edin.";
                return RedirectToAction("Index", "Event");
            }
        }

        [Authorize]
        public async Task<IActionResult> MyTickets()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var tickets = await _context.Tickets
                .Include(t => t.Event)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.PurchaseDate)
                .ToListAsync();

            return View(tickets);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var ticket = await _context.Tickets
                .Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (ticket == null)
                return NotFound();

            if (ticket.Event == null || ticket.Event.Date <= DateTime.Now)
            {
                TempData["Error"] = "Keçmiş event biletini ləğv etmək olmaz.";
                return RedirectToAction("MyTickets");
            }

            ticket.Event.AvailableSeats++;
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Bilet uğurla ləğv edildi.";
            return RedirectToAction("MyTickets");
        }
    }
}