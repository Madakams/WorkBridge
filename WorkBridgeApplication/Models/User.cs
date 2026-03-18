using System;
using System.ComponentModel.DataAnnotations;

namespace WorkBridgeApplication.Models
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [Phone]
        public string MobileNumber { get; set; }

        public string ResumeFileName { get; set; }

        public DateTime? ResumeUploadedOn { get; set; }

        public string Role { get; set; } = "User";

        [Required]
        public string Education { get; set; }

        public bool IsFresher { get; set; }

        public int? ExperienceInYears { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
    }
}
