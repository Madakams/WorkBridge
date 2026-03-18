using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;

namespace WorkBridgeApplication.Pages
{
    public class PostJobModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public PostJobModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Job Job { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            Job.PostedAt = DateTime.Now;
            _context.Job.Add(Job);
            _context.SaveChanges();

            return RedirectToPage("/Admin");
        }
    }
}
