using LogicLayer;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly EmployeeManager _manager;
    private readonly IHttpContextAccessor _httpContextAccessor;


    [BindProperty]
    public string Username { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public IndexModel(ILogger<IndexModel> logger, EmployeeManager manager, IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _manager = manager;
        _httpContextAccessor = httpContextAccessor;
    }

    public void OnGet()
    {

    }

    public IActionResult OnPost()
    {
        if (Password == Username)
        {
            if (_manager.AuthenticateUser(Username, Password))
            {
                _manager.SetLoggedInEmployee(Username, Password);
                _httpContextAccessor.HttpContext.Session.SetInt32("LoggedinEmployeeID", _manager.LoggedInEmployee.UserID);
                return RedirectToPage("NewPasswordEmployee");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials. Please try again.");
                return Page();
            }
        }
        else if (Password != Username)
        {
            if (_manager.AuthenticateUser(Username, Password))
            {
                _manager.SetLoggedInEmployee(Username, Password);
                _httpContextAccessor.HttpContext.Session.SetInt32("LoggedinEmployeeID",_manager.LoggedInEmployee.UserID);
                //TempData["LoggedInEmployeeID"] = _manager.LoggedInEmployee.UserID;
                
                return RedirectToPage("HomePage");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials. Please try again.");
                return Page();
            }
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Invalid credentials. Please try again.");
            return Page();
        }
        
    }

}
