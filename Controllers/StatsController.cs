using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var fourWeeksAgo = DateTime.Today.AddDays(-28);

            var stats = await _context.SessionExercises
                .Where(se => se.TrainingSession.CreatedById == userId)    // ❗ Filtr użytkownika
                .Where(se => se.TrainingSession.StartTime >= fourWeeksAgo)
                .GroupBy(se => se.ExerciseType.Name)
                .Select(g => new ExerciseStats
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Count(),
                    TotalReps = g.Sum(se => se.Sets * se.Reps),
                    AverageWeight = g.Average(se => se.Weight),
                    MaxWeight = g.Max(se => se.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}
