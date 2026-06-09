using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GamingClubApp2.Data;
using GamingClubApp2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GamingClubApp2.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public ReservationsController(
            UserManager<User> userManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // =========================
        // ROUND TIME
        // =========================
        private DateTime RoundUpToHalfHour(DateTime dt)
        {
            if (dt.Minute == 0 || dt.Minute == 30)
                return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);

            if (dt.Minute < 30)
                return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, 30, 0);

            return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour + 1, 0, 0);
        }

        // =========================
        // INDEX (ADMIN / SMM)
        // =========================
        [Authorize(Roles = "Admin,SMM")]
        public async Task<IActionResult> Index()
        {
            var reservations = _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.Room)
                .Include(r => r.User);

            return View(await reservations.ToListAsync());
        }

        // =========================
        // DETAILS (ADMIN / SMM)
        // =========================
        [Authorize(Roles = "Admin,SMM")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.Room)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reservation == null) return NotFound();

            return View(reservation);
        }

        // =========================
        // CREATE (USER + ADMIN + SMM)
        // =========================
        [Authorize]
        public IActionResult Create()
        {
            ViewData["ComputerId"] = new SelectList(
                _context.Computers.Include(c => c.Room)
                    .Where(c => c.Room.Type == RoomType.MainHall),
                "Id", "Id");

            ViewData["RoomId"] = new SelectList(
                _context.Rooms.Where(r => r.Type == RoomType.Private),
                "Id", "Id");

            return View();
        }

        // =========================
        // CREATE POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            reservation.StartTime = RoundUpToHalfHour(reservation.StartTime);
            reservation.EndTime = RoundUpToHalfHour(reservation.EndTime);

            // validation
            if (reservation.RoomId == null && reservation.ComputerId == null)
                ModelState.AddModelError("", "Вибери кімнату або ком'ютер.");

            if (reservation.RoomId != null && reservation.ComputerId != null)
                ModelState.AddModelError("", "Ти не можеш зарезервувати кімнату і комп'ютер одночасно.");

            // set user (IMPORTANT FIX)
            reservation.UserId = _userManager.GetUserId(User);
            reservation.Status = "Pending";

            // ROOM conflict
            if (reservation.RoomId != null)
            {
                bool roomConflict = _context.Reservations.Any(r =>
                    r.RoomId == reservation.RoomId &&
                    reservation.StartTime < r.EndTime &&
                    reservation.EndTime > r.StartTime);

                if (roomConflict)
                    ModelState.AddModelError("", "Кімната вже зарезервована на цей час.");
            }

            // PC conflict
            if (reservation.ComputerId != null)
            {
                bool pcConflict = _context.Reservations.Any(r =>
                    r.ComputerId == reservation.ComputerId &&
                    reservation.StartTime < r.EndTime &&
                    reservation.EndTime > r.StartTime);

                if (pcConflict)
                    ModelState.AddModelError("", "Кімната вже зарезервована на цей час.");
            }
            if (reservation.StartTime >= reservation.EndTime)
            {
                ModelState.AddModelError("", "Кінець резервації повинен бути пізніше ніж її початок");
            }
            if (reservation.StartTime < DateTime.Now.AddMinutes(1))
            {
                ModelState.AddModelError("", "Ти не можеш зарезервувати в минуле.");
            }

            if (ModelState.IsValid)
            {
                reservation.Status = "Pending";
                reservation.UserId = _userManager.GetUserId(User);

                _context.Add(reservation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(MyReservations));
            }

            ViewData["ComputerId"] = new SelectList(_context.Computers, "Id", "Id", reservation.ComputerId);
            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Id", reservation.RoomId);

            return View(reservation);
        }

        // =========================
        // MY RESERVATIONS (USER)
        // =========================
        public async Task<IActionResult> MyReservations()
        {
            var userId = _userManager.GetUserId(User);

            var reservations = await _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.Room)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            return View(reservations);
        }

        // =========================
        // EDIT (ADMIN / SMM)
        // =========================
        [Authorize(Roles = "Admin,SMM")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();

            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Name");
            ViewData["ComputerId"] = new SelectList(_context.Computers, "Id", "Name");

            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,SMM")]
        public async Task<IActionResult> Edit(int id, Reservation reservation)
        {
            if (id != reservation.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Reservations.Any(e => e.Id == reservation.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(reservation);
        }

        // =========================
        // DELETE (ADMIN / SMM)
        // =========================
        [Authorize(Roles = "Admin,SMM")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.Room)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reservation == null) return NotFound();

            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,SMM")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation != null)
                _context.Reservations.Remove(reservation);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> GeneratePdf(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Computer)
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("CyberPlay - Підтвердження резервації")
                        .FontSize(20)
                        .Bold();

                    page.Content().PaddingVertical(20).Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Резервація #{reservation.Id}")
                            .FontSize(18)
                            .Bold();

                        column.Item().LineHorizontal(1);

                        column.Item().Text($"Користувач: {reservation.User?.Email}");

                        column.Item().Text(
                            $"Початок: {reservation.StartTime:dd.MM.yyyy HH:mm}");

                        column.Item().Text(
                            $"Кінець: {reservation.EndTime:dd.MM.yyyy HH:mm}");

                        if (reservation.Computer != null)
                            column.Item().Text($"Комп'ютер: PC {reservation.Computer.Id}");

                        if (reservation.Room != null)
                            column.Item().Text($"Кімната: {reservation.Room.Id}");

                        column.Item().Text($"Статус: {reservation.Status}");

                        column.Item().LineHorizontal(1);

                        column.Item().Text(
                            $"Дата вигенерування: {DateTime.Now:dd.MM.yyyy HH:mm}");
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("CyberPlay");
                });
            });

            var bytes = pdf.GeneratePdf();

            return File(
                bytes,
                "application/pdf",
                $"Reservation_{reservation.Id}.pdf");
        }
    }
}
