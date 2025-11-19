using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]   // tu możesz zmienić limit długości nazwy
        public string Name { get; set; } = string.Empty;

        // Nawigacja: jeden typ ćwiczenia może pojawić się w wielu seriach
        public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
    }
}
