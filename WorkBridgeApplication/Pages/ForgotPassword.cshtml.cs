using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;
using System.Linq;
using System.Threading.Tasks;

public class ForgotPasswordModel : PageModel
{
    private readonly JobApplicationDbContext _context;

    public ForgotPasswordModel(JobApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Email { get; set; }

    public string Message { get; set; }
    public string ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Please enter your email.";
            return Page();
        }

        var user = _context.User.FirstOrDefault(u => u.Email == Email);
        if (user == null)
        {
            ErrorMessage = "No user found with that email.";
            return Page();
        }

        // Generate a temporary password
        var tempPassword = Guid.NewGuid().ToString().Substring(0, 8);
        user.Password = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        await _context.SaveChangesAsync();

        Message = $"Your temporary password is: {tempPassword}. Please login and change it.";

        return Page();
    }
}
