using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace WorkBridgeApplication.Pages
{
    public class EditProfileModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public EditProfileModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User User { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/Login");

            User = await _context.User.FirstOrDefaultAsync(u => u.Id == userId);
            if (User == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/Login");

            var existingUser = await _context.User.FirstOrDefaultAsync(u => u.Id == userId);
            if (existingUser == null)
                return NotFound();

            // ✅ Ignore validation for fields not in the Edit form
            ModelState.Remove("User.Username");
            ModelState.Remove("User.Password");
            ModelState.Remove("User.ResumeFileName");

            if (!ModelState.IsValid)
            {
                // Optional: Log or show validation errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine("Validation Error: " + error.ErrorMessage);
                }
                return Page();
            }

            // ✅ Update editable fields only
            existingUser.FullName = User.FullName;
            existingUser.Email = User.Email;
            existingUser.Gender = User.Gender;
            existingUser.Education = User.Education;
            existingUser.MobileNumber = User.MobileNumber;
            existingUser.DateOfBirth = User.DateOfBirth;

            // Handle Fresher/Experience logic
            existingUser.IsFresher = User.IsFresher;
            existingUser.ExperienceInYears = User.IsFresher ? 0 : User.ExperienceInYears ?? 0;

            await _context.SaveChangesAsync();

            // Optional: Set success message
            TempData["SuccessMessage"] = "Your profile has been updated successfully.";

            return RedirectToPage("/Profile");
        }

    }
}
