using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace BeFit.Models
{
    public class AppUser : IdentityUser
    {
        public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
        public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
    }
}
