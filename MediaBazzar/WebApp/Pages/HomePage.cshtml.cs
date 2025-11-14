using EntityClasses;
using LogicLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;

namespace WebApp.Pages
{
    public class HomePageModel : PageModel
    {
        private readonly EmployeeManager _manager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public Employee LoggedInEmployee { get; private set; }
        public IEnumerable<Shift> Shifts { get; private set; }

        public HomePageModel(EmployeeManager manager, IHttpContextAccessor httpContextAccessor)
        {
            _manager = manager;
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnGet()
        {
            // Retrieve the logged-in employee ID from session
            int? loggedInEmployeeID = _httpContextAccessor.HttpContext.Session.GetInt32("LoggedinEmployeeID");

            // Ensure that the user is logged in
            if (loggedInEmployeeID.HasValue)
            {
                LoggedInEmployee = _manager.GetEmployeeByIdInfoPage(loggedInEmployeeID.Value);
                Shifts = _manager.GetShiftsByEmployeeId(loggedInEmployeeID.Value);
            }
        }

        public IActionResult OnPost(string action)
        {
            // Retrieve the logged-in employee ID from session
            int? loggedInEmployeeID = _httpContextAccessor.HttpContext.Session.GetInt32("LoggedinEmployeeID");

            // Ensure that the user is logged in
            if (!loggedInEmployeeID.HasValue)
            {
                TempData["checkinErorr"] = "No employee is logged in.";
                return Page();
            }

            LoggedInEmployee = _manager.GetEmployeeByIdInfoPage(loggedInEmployeeID.Value);
            Shifts = _manager.GetShiftsByEmployeeId(loggedInEmployeeID.Value);


            if (action == "checkin")
            {
                if (LoggedInEmployee.Checkedin == false)
                {
                    LoggedInEmployee.Checkedin = true;
                    TempData["Checkin"] = $"{LoggedInEmployee.FirstName} checked in at {DateTime.Now:yyyy-MM-dd}";

                    // Persist the change to the database
                    _manager.UpdateEmployeeCheckinStatus(LoggedInEmployee.UserID,LoggedInEmployee.Checkedin);
                }
                else
                {
                    TempData["checkinErorr"] = $"{LoggedInEmployee.FirstName} is already checked in.";
                }
            }
            else if (action == "checkout")
            {
                LoggedInEmployee = _manager.GetEmployeeByIdInfoPage(loggedInEmployeeID.Value);

                if (LoggedInEmployee.Checkedin == true)
                {
                    LoggedInEmployee.Checkedin = false;
                    TempData["Checkout"] = $"{LoggedInEmployee.FirstName} checked out at {DateTime.Now:yyyy-MM-dd}";

                    // Persist the change to the database
                    _manager.UpdateEmployeeCheckinStatus(LoggedInEmployee.UserID,LoggedInEmployee.Checkedin);
                }
                else
                {
                    TempData["checkinErorr"] = $"{LoggedInEmployee.FirstName} is not checked in.";
                }
            }

            return Page();
        }
    }
}
