using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;

namespace WorkBridgeApplication.Pages
{
    public class ContactUsModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public ContactUsModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Message { get; set; }

        public string ConfirmationMessage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Message))
            {
                ConfirmationMessage = "Please fill in all fields.";
                return Page();
            }

            var contact = new ContactMessage
            {
                Name = Name,
                Email = Email,
                Message = Message
            };

            _context.ContactMessages.Add(contact);
            await _context.SaveChangesAsync();

            ConfirmationMessage = "Thank you for contacting us!";
            return Page();
        }
    }
}
