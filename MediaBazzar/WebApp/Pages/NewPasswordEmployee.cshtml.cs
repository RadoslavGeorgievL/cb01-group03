using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
namespace WebApp.Pages
{

    public class NewPasswordEmployeeModel : PageModel
    {
        private readonly EmployeeManager _manager;
        private readonly IHttpContextAccessor _httpContextAccessor;


        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }
        [BindProperty]
        public string ConfirmPassword { get; set; }
        public  NewPasswordEmployeeModel(EmployeeManager manager, IHttpContextAccessor httpContextAccessor)
        {
            _manager = manager;
            _httpContextAccessor = httpContextAccessor;

        }
        public void OnGet()
        {
            
        }
        public IActionResult OnPost()
        {
            int loggedInEmployeeId = (int)_httpContextAccessor.HttpContext.Session.GetInt32("LoggedinEmployeeID");
            if (loggedInEmployeeId != 0)
            {
                var loggedInEmployee = _manager.GetEmployeeByIdInfoPage(loggedInEmployeeId);
                if (loggedInEmployee != null)
                {
                    if(loggedInEmployee.Username == Username)
                    {
                        if (Password == ConfirmPassword)
                        {
                            _manager.EditEmployeePassword(Username, Password);
                            return RedirectToPage("Index");
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Passwords do not match. Please try again.");
                            return Page();
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Username Does not exist. Please try again.");
                        return Page();
                    }

                }
                ModelState.AddModelError(string.Empty, "Employee Not found");
                return Page();
                
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Username is incorrect");
                return Page();
            }
            
        }
    }
}
