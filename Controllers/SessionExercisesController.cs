using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace BeFit.Controllers
{
    [Authorize]
    public class SessionExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SessionExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: SessionExercises
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            var applicationDbContext = _context.SessionExercises
                .Where(se => se.CreatedById == userId)
                .Include(se => se.ExerciseType)
                .Include(se => se.TrainingSession);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: SessionExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var sessionExercise = await _context.SessionExercises
                .Include(s => s.ExerciseType)
                .Include(s => s.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.CreatedById == userId);

            if (sessionExercise == null)
                return NotFound();

            return View(sessionExercise);
        }

        // GET: SessionExercises/Create
        public IActionResult Create()
        {
            var userId = GetUserId();

            ViewData["ExerciseTypeId"] =
                new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessionId"] =
                new SelectList(_context.TrainingSessions
                    .Where(ts => ts.CreatedById == userId),
                    "Id", "StartTime");

            return View(new SessionExerciseDTO());
        }

        // POST: SessionExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")]
            SessionExerciseDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var userId = GetUserId();

                ViewData["ExerciseTypeId"] =
                    new SelectList(_context.ExerciseTypes, "Id", "Name", dto.ExerciseTypeId);

                ViewData["TrainingSessionId"] =
                    new SelectList(_context.TrainingSessions
                        .Where(ts => ts.CreatedById == userId),
                        "Id", "StartTime", dto.TrainingSessionId);

                return View(dto);
            }

            var sessionExercise = new SessionExercise
            {
                TrainingSessionId = dto.TrainingSessionId,
                ExerciseTypeId = dto.ExerciseTypeId,
                Weight = dto.Weight,
                Sets = dto.Sets,
                Reps = dto.Reps,
                CreatedById = GetUserId()
            };

            _context.SessionExercises.Add(sessionExercise);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: SessionExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var sessionExercise = await _context.SessionExercises
                .FirstOrDefaultAsync(se => se.Id == id && se.CreatedById == userId);

            if (sessionExercise == null)
                return NotFound();

            ViewData["ExerciseTypeId"] =
                new SelectList(_context.ExerciseTypes, "Id", "Name", sessionExercise.ExerciseTypeId);

            ViewData["TrainingSessionId"] =
                new SelectList(_context.TrainingSessions
                    .Where(ts => ts.CreatedById == userId),
                    "Id", "StartTime", sessionExercise.TrainingSessionId);

            return View(sessionExercise);
        }

        // POST: SessionExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")]
            SessionExercise sessionExercise)
        {
            if (id != sessionExercise.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                var userIdInvalid = GetUserId();

                ViewData["ExerciseTypeId"] =
                    new SelectList(_context.ExerciseTypes, "Id", "Name", sessionExercise.ExerciseTypeId);

                ViewData["TrainingSessionId"] =
                    new SelectList(_context.TrainingSessions
                        .Where(ts => ts.CreatedById == userIdInvalid),
                        "Id", "StartTime", sessionExercise.TrainingSessionId);

                return View(sessionExercise);
            }

            var userId = GetUserId();

            var existing = await _context.SessionExercises
                .FirstOrDefaultAsync(se => se.Id == id && se.CreatedById == userId);

            if (existing == null)
                return NotFound();

            existing.TrainingSessionId = sessionExercise.TrainingSessionId;
            existing.ExerciseTypeId = sessionExercise.ExerciseTypeId;
            existing.Weight = sessionExercise.Weight;
            existing.Sets = sessionExercise.Sets;
            existing.Reps = sessionExercise.Reps;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: SessionExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var sessionExercise = await _context.SessionExercises
                .Include(s => s.ExerciseType)
                .Include(s => s.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.CreatedById == userId);

            if (sessionExercise == null)
                return NotFound();

            return View(sessionExercise);
        }

        // POST: SessionExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetUserId();

            var sessionExercise = await _context.SessionExercises
                .FirstOrDefaultAsync(se => se.Id == id && se.CreatedById == userId);

            if (sessionExercise != null)
            {
                _context.SessionExercises.Remove(sessionExercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SessionExerciseExists(int id)
        {
            return _context.SessionExercises.Any(e => e.Id == id);
        }
    }
}
