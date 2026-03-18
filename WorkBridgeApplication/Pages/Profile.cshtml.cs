using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;

public class ProfileModel : PageModel
{
    private readonly JobApplicationDbContext _context;

    public ProfileModel(JobApplicationDbContext context)
    {
        _context = context;
    }

    public User User { get; set; }
    public List<JobApplication> Applications { get; set; } = new();

    public IActionResult OnGet()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }

        User = _context.User.FirstOrDefault(u => u.Id == userId);
        if (User == null)
        {
            return RedirectToPage("/Login");
        }

        Applications = _context.JobApplication
            .Include(j => j.Job)
            .Where(j => j.UserId == userId)
            .OrderByDescending(j => j.AppliedOn)
            .ToList();

        return Page();
    }
}
