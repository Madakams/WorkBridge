using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WorkBridgeApplication.Pages
{
    public class ViewDataModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public ViewDataModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        public List<Job> Jobs { get; set; }
        public List<User> Users { get; set; }
        public List<JobApplication> JobApplications { get; set; }
        public List<ContactMessage> ContactMessages { get; set; }

        public async Task OnGetAsync()
        {
            Jobs = await _context.Job.OrderByDescending(j => j.PostedAt).ToListAsync();
            Users = await _context.User.OrderBy(u => u.FullName).ToListAsync();

            // ✅ Include Job & User details
            JobApplications = await _context.JobApplication
                                .Include(a => a.User)
                                .Include(a => a.Job)
                                .OrderByDescending(a => a.AppliedOn)
                                .ToListAsync();
            ContactMessages = await _context.ContactMessages
                       .OrderByDescending(c => c.Id)
                       .ToListAsync();

        }
    }
}
