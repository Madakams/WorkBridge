using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using WorkBridgeApplication.Data;
using WorkBridgeApplication.Models;

namespace WorkBridgeApplication.Pages
{
    public class BrowseJobsModel : PageModel
    {
        private readonly JobApplicationDbContext _context;

        public BrowseJobsModel(JobApplicationDbContext context)
        {
            _context = context;
        }

        public List<Job> Jobs { get; set; }

        public void OnGet()
        {
            Jobs = _context.Job.OrderByDescending(j => j.PostedAt).ToList();
        }
    }
}
