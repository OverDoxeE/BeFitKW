using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Display(Name = "Start treningu")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }

        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;

        public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
    }
}
