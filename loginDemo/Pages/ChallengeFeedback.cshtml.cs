using loginDemo.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Pages
{
    public class ChallengeFeedbackModel : PageModel
    {
        private readonly ILogger<ChallengeFeedbackModel> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ChallengeFeedbackModel(ILogger<ChallengeFeedbackModel> logger, ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public FeedbackInput Input { get; set; }

        public List<Challenge> ChallengeList { get; set; } // Add this line

        public class FeedbackInput
        {
            public int ChallengeId { get; set; }
            public int Rating { get; set; }
            public string? Comments { get; set; }
        }

        public async Task OnGetAsync()
        {
            ChallengeList = await _context.Challenges.ToListAsync(); // Populate the ChallengeList
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ChallengeList = await _context.Challenges.ToListAsync(); // Repopulate the ChallengeList
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            var challenge = await _context.Challenges.FindAsync(Input.ChallengeId);

            var feedback = new Models.Feedback
            {
                ChallengeId = Input.ChallengeId,
                Rating = Input.Rating,
                Comments = Input.Comments,
                DateSubmitted = DateTime.UtcNow,
                Username = user.UserName // Add this line
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            _logger.LogInformation("New feedback submitted for Challenge: {ChallengeTitle} by {Username}", challenge.Title, user.UserName);

            return RedirectToPage("/Ratings");
        }
    }
}
