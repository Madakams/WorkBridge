using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace WorkBridgeApplication.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public RegisterModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty] public string FullName { get; set; }
        [BindProperty] public string Username { get; set; }
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string Password { get; set; }
        [BindProperty] public string Gender { get; set; }
        [BindProperty] public string MobileNumber { get; set; }
        [BindProperty] public string Education { get; set; }
        [BindProperty] public bool IsFresher { get; set; }
        [BindProperty] public int? ExperienceInYears { get; set; }
        [BindProperty] public DateTime? DateOfBirth { get; set; }
        [BindProperty] public IFormFile Resume { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || Resume == null)
            {
                Message = "Invalid input. Please fill all required fields.";
                return Page();
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = $"{Username}_{Path.GetFileName(Resume.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Resume.CopyToAsync(stream);
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(Password);

            var user = new User
            {
                FullName = FullName,
                Username = Username,
                Email = Email,
                Password = hashedPassword,
                Gender = Gender,
                MobileNumber = MobileNumber,
                ResumeFileName = fileName,
                ResumeUploadedOn = DateTime.Now,
                Role = "User",
                Education = Education,
                IsFresher = IsFresher,
                ExperienceInYears = IsFresher ? null : ExperienceInYears,
                DateOfBirth = DateOfBirth
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToPage("Login");
        }
    }
}
