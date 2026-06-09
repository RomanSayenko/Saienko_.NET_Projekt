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

namespace GamingClubApp2.Controllers
{
    [Authorize(Roles = "Admin,SMM")]
    public class NewsController : Controller
    {
        private readonly AppDbContext _context;

        public NewsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: News
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var news = await _context.News
                .Include(n => n.Author)
                .Include(n => n.Tags)
                .ToListAsync();

            return View(news);
        }

        // GET: News/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var news = await _context.News
                .Include(n => n.Author)
                .Include(n => n.Tags)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (news == null) return NotFound();
            ViewBag.Tags = _context.Tags.ToList();
            return View(news);
        }

        // GET: News/Create
        public IActionResult Create()
        {
            ViewData["AuthorId"] = new SelectList(_context.Users, "Id", "Email");
            ViewBag.Tags = _context.Tags.ToList();

            return View();
        }

        // POST: News/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Title,Content,ImagePath,AuthorId")] News news,
            int[] selectedTags)
        {
            news.CreatedAt = DateTime.Now;

            // FIX ModelState issues
            ModelState.Remove("Tags");
            ModelState.Remove("Author");

            if (ModelState.IsValid)
            {
                if (selectedTags != null)
                {
                    foreach (var tagId in selectedTags)
                    {
                        var tag = await _context.Tags.FindAsync(tagId);
                        if (tag != null)
                            news.Tags.Add(tag);
                    }
                }

                _context.Add(news);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["AuthorId"] = new SelectList(_context.Users, "Id", "Email", news.AuthorId);
            ViewBag.Tags = _context.Tags.ToList();

            return View(news);
        }

        // GET: News/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var news = await _context.News
                .Include(n => n.Tags)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (news == null) return NotFound();

            ViewData["AuthorId"] = new SelectList(_context.Users, "Id", "Email", news.AuthorId);
            ViewBag.Tags = _context.Tags.ToList();

            return View(news);
        }

        // POST: News/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Title,Content,ImagePath,AuthorId,CreatedAt")] News news,
            int[] selectedTags)
        {
            if (id != news.Id) return NotFound();

            ModelState.Remove("Tags");
            ModelState.Remove("Author");

            if (ModelState.IsValid)
            {
                try
                {
                    var newsToUpdate = await _context.News
                        .Include(n => n.Tags)
                        .FirstOrDefaultAsync(n => n.Id == id);

                    if (newsToUpdate == null) return NotFound();

                    newsToUpdate.Title = news.Title;
                    newsToUpdate.Content = news.Content;
                    newsToUpdate.ImagePath = news.ImagePath;
                    newsToUpdate.AuthorId = news.AuthorId;

                    // update tags
                    newsToUpdate.Tags.Clear();

                    if (selectedTags != null)
                    {
                        foreach (var tagId in selectedTags)
                        {
                            var tag = await _context.Tags.FindAsync(tagId);
                            if (tag != null)
                                newsToUpdate.Tags.Add(tag);
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NewsExists(news.Id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["AuthorId"] = new SelectList(_context.Users, "Id", "Email", news.AuthorId);
            ViewBag.Tags = _context.Tags.ToList();

            return View(news);
        }

        // GET: News/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var news = await _context.News
                .Include(n => n.Author)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (news == null) return NotFound();

            return View(news);
        }

        // POST: News/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var news = await _context.News
                .Include(n => n.Tags)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (news != null)
            {
                news.Tags.Clear();
                _context.News.Remove(news);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool NewsExists(int id)
        {
            return _context.News.Any(e => e.Id == id);
        }
    }
}