using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using System.Security.Claims;

namespace BeFit.Controllers
{
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: TrainingSessions
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            return View(await _context.TrainingSessions
                .Where(ts => ts.CreatedById == userId)
                .OrderBy(ts => ts.StartTime)
                .ToListAsync());
        }

        // GET: TrainingSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var session = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null)
                return NotFound();

            return View(session);
        }

        // GET: TrainingSessions/Create
        public IActionResult Create()
        {
            return View(new TrainingSessionDTO());
        }

        // POST: TrainingSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StartTime,EndTime")] TrainingSessionDTO dto)
        {
            if (dto.EndTime <= dto.StartTime)
            {
                ModelState.AddModelError("EndTime", "Koniec sesji musi być później niż początek.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var trainingSession = new TrainingSession
            {
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                CreatedById = GetUserId()
            };

            _context.TrainingSessions.Add(trainingSession);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: TrainingSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var session = await _context.TrainingSessions.FindAsync(id);

            if (session == null)
                return NotFound();

            return View(session);
        }

        // POST: TrainingSessions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,EndTime")] TrainingSession trainingSession)
        {
            if (id != trainingSession.Id)
                return NotFound();

            if (trainingSession.EndTime <= trainingSession.StartTime)
                ModelState.AddModelError("EndTime", "Koniec sesji musi być później niż początek.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrainingSessionExists(trainingSession.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(trainingSession);
        }

        // GET: TrainingSessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var session = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null)
                return NotFound();

            return View(session);
        }

        // POST: TrainingSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _context.TrainingSessions.FindAsync(id);

            if (session != null)
                _context.TrainingSessions.Remove(session);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrainingSessionExists(int id)
        {
            return _context.TrainingSessions.Any(e => e.Id == id);
        }
    }
}
