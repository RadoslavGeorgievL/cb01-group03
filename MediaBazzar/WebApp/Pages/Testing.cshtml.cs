using EntityClasses;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class TestingModel : PageModel
    {
        private readonly EmployeeManager _employeeManager;
        public List<Employee> Employees { get; set; }

        public TestingModel(EmployeeManager employeeManager)
        {
            _employeeManager = employeeManager;
        }

        public void OnGet()
        {
            Employees = _employeeManager.GetEmployees().ToList();
        }
    }
}
