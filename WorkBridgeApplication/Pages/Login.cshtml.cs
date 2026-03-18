using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using WorkBridgeApplication.Data;
using System.Linq;

public class LoginModel : PageModel
{
    private readonly JobApplicationDbContext _context;

    public LoginModel(JobApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Username { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public string Message { get; set; }

    public IActionResult OnPost()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                Message = "Please enter both username and password.";
                return Page();
            }

            var user = _context.User.SingleOrDefault(u => u.Username == Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(Password, user.Password))
            {
                Message = "User doesn't exist or password is incorrect.";
                return Page();
            }

            // ✅ Set session values
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role ?? "");
            HttpContext.Session.SetString("Username", user.Username);
            Console.WriteLine("✅ Session Role Set: " + HttpContext.Session.GetString("Role"));


            // ✅ Logging for debugging
            Console.WriteLine("🔐 Login successful");
            Console.WriteLine($"👤 Username: {user.Username}");
            Console.WriteLine($"🧑 Role: {user.Role}");

            // ✅ Redirect based on role
            if (user.Role == "Admin")
            {
                Console.WriteLine("➡️ Redirecting to Admin");
                return RedirectToPage("/Admin");
            }
            else
            {
                Console.WriteLine("➡️ Redirecting to Dashboard");
                return RedirectToPage("/Dashboard");
            }
        }
        catch (Exception ex)
        {
            Message = $"Login failed: {ex.Message}";
            Console.WriteLine("❌ Exception in login: " + ex.Message);
            return Page();
        }
    }
}
