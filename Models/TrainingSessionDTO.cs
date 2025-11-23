using System;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSessionDTO
    {
        public int Id { get; set; }

        [Display(Name = "Start treningu")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }
    }
}
