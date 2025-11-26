using BeFit.Models;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SessionExercise
    {
        public int Id { get; set; }

        public int TrainingSessionId { get; set; }

        [Display(Name = "Sesja treningowa")]
        public TrainingSession TrainingSession { get; set; } = null!;

        public int ExerciseTypeId { get; set; }

        [Display(Name = "Rodzaj ćwiczenia")]
        public ExerciseType ExerciseType { get; set; } = null!;

        [Display(Name = "Obciążenie (kg)")]
        public float Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzeń w serii")]
        public int Reps { get; set; }

        public string CreatedById { get; set; } = null!;
        public AppUser CreatedBy { get; set; } = null!;

    }
}