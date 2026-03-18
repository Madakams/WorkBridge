using System;
using System.ComponentModel.DataAnnotations;

namespace WorkBridgeApplication.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public string Location { get; set; }

        public DateTime Deadline { get; set; }

        public DateTime PostedAt { get; set; } = DateTime.Now;

        [Required]
        public string Role { get; set; }

        [Range(0, 50, ErrorMessage = "Years of experience must be between 0 and 50.")]
        public int YearsOfExperience { get; set; }
    }
}
