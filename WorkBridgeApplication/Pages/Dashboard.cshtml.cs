using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;

public class DashboardModel : PageModel
{
    private readonly JobApplicationDbContext _context;

    public DashboardModel(JobApplicationDbContext context)
    {
        _context = context;
    }

    public string FullName { get; set; }

    public IActionResult OnGet()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }

        var user = _context.User.Find(userId);
        FullName = user?.FullName ?? "Unknown";

        return Page();
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Login");
    }
}
