using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using WorkBridgeApplication.Data;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace WorkBridgeApplication.Pages
{
    public class UpdateResumeModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public UpdateResumeModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public IFormFile ResumeFile { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                Message = "Session expired. Please login again.";
                return RedirectToPage("/Login");
            }

            var user = _context.User.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                Message = "User is null.";
                return RedirectToPage("/Login");
            }

            if (ResumeFile == null || ResumeFile.Length == 0)
            {
                Message = "No file selected or file is empty.";
                return Page();
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{user.Username}_{Path.GetFileName(ResumeFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ResumeFile.CopyToAsync(stream);
                }

                user.ResumeFileName = fileName;
                await _context.SaveChangesAsync();

                Message = "Resume updated successfully!";
            }
            catch (Exception ex)
            {
                Message = "Error saving file: " + ex.Message;
            }

            return Page();
        }
    }
}
