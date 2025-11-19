using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    // Łączy TrainingSession i ExerciseType + szczegóły: ciężar, serie, powtórzenia
    public class SessionExercise
    {
        public int Id { get; set; }

        // FK do sesji treningowej
        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; } = null!;

        // FK do typu ćwiczenia
        public int ExerciseTypeId { get; set; }
        public ExerciseType ExerciseType { get; set; } = null!;

        [Display(Name = "Ciężar (kg)")]
        public float Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzenia w serii")]
        public int Reps { get; set; }
    }
}
