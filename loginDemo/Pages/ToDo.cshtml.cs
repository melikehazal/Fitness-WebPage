using loginDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace
{
    public class ToDoModel : PageModel
    {
        [BindProperty]
        public Challenge NewChallenge { get; set; } = default!;

        public ApplicationDbContext ToDo=  new();

        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid || NewChallenge == null)
            {
                return Page();
            }
            ToDo.Add(NewChallenge);
            ToDo.SaveChanges();
            return RedirectToAction("Get");
        }
    }

}
