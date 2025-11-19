using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Display(Name = "Początek treningu")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }

        public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
    }
}
