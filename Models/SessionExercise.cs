using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SessionExercise
    {
        public int Id { get; set; }

        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        [Display(Name = "Sesja treningowa")]
        public TrainingSession TrainingSession { get; set; } = null!;

        [Display(Name = "Rodzaj ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Rodzaj ćwiczenia")]
        public ExerciseType ExerciseType { get; set; } = null!;

        [Display(Name = "Obciążenie (kg)")]
        public float Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzeń w serii")]
        public int Reps { get; set; }
    }
}
