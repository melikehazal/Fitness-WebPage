using loginDemo.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Pages
{
    public class RatingsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public RatingsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Feedback> FeedbackList { get; set; }
        public List<Challenge> ChallengeList { get; set; }

        public async Task OnGetAsync()
        {
            FeedbackList = await _context.Feedbacks.ToListAsync();
            ChallengeList = await _context.Challenges.ToListAsync();
        }
    }
}
