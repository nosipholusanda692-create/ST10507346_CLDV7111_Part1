using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class EventTypeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EventType
        public async Task<IActionResult> Index()
        {
            return View(await _context.EventTypes.ToListAsync());
        }

        // GET: EventType/Create
        public IActionResult Create() => View();

        // POST: EventType/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventTypeId,Name,Description")] EventType eventType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eventType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Event type created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(eventType);
        }

        // GET: EventType/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var eventType = await _context.EventTypes.FindAsync(id);
            if (eventType == null) return NotFound();
            return View(eventType);
        }

        // POST: EventType/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventTypeId,Name,Description")] EventType eventType)
        {
            if (id != eventType.EventTypeId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(eventType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Event type updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(eventType);
        }

        // POST: EventType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventType = await _context.EventTypes.FindAsync(id);
            if (eventType != null)
            {
                _context.EventTypes.Remove(eventType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Event type deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
