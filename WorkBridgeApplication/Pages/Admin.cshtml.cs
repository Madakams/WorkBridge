using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace WorkBridgeApplication.Pages
{
    public class AdminModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public AdminModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> Users { get; set; }
        public List<ContactMessage> ContactMessages { get; set; }

        public string AdminFullName { get; set; }

        public IActionResult OnGet()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");

            if (role != "Admin" || string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Login");
            }

            // Get the admin user from DB
            var adminUser = _context.User.FirstOrDefault(u => u.Username == username);

            // Fallback just in case
            AdminFullName = adminUser != null ? $"{adminUser.FullName}" : username;

            Users = _context.User.ToList();
            ContactMessages = _context.ContactMessages.ToList();
            return Page();
        }

    }
}
