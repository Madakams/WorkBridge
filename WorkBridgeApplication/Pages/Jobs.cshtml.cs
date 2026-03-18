using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;

namespace WorkBridgeApplication.Pages
{
    public class JobsModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public JobsModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Job Job { get; set; }

        public IActionResult OnGet(int id)
        {
            Job = _context.Job.FirstOrDefault(j => j.Id == id);

            if (Job == null)
            {
                return RedirectToPage("/BrowseJobs");
            }

            return Page();
        }

        public IActionResult OnPostApply(int JobId)
        {
            // ✅ Get logged-in user from session
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                // If not logged in, redirect to login
                TempData["Error"] = "Please log in to apply for jobs.";
                return RedirectToPage("/Login");
            }

            // ✅ Check if already applied
            var existing = _context.JobApplication
                .FirstOrDefault(a => a.JobId == JobId && a.UserId == userId);

            if (existing != null)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToPage("/Profile");
            }

            // ✅ Create new Job Application
            var application = new JobApplication
            {
                JobId = JobId,
                UserId = userId.Value,
                AppliedOn = DateTime.Now // <-- REQUIRED for your Profile table
            };

            _context.JobApplication.Add(application);
            _context.SaveChanges();

            TempData["Success"] = "Your application has been submitted!";
            return RedirectToPage("/Profile");
        }
    }
    }
