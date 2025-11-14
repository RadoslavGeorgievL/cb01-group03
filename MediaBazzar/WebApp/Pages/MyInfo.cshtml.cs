using System.ComponentModel.DataAnnotations;
using System.IO;
using EntityClasses;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
//using Org.BouncyCastle.Crypto;  // Add this if needed

namespace WebApp.Pages
{
    public class MyInfoModel : PageModel
    {
        private readonly EmployeeManager _manager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        [BindProperty]
        public int UserID { get; set; }
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string FirstName { get; set; }
        [BindProperty]
        public string LastName { get; set; }
        [BindProperty]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "Phone number must be exactly 9 digits.")]
        public int PhoneNumber { get; set; }
        [BindProperty]
        public int BSN { get; set; }
        [BindProperty]
        public DateTime DateOfBirth { get; set; }
        [BindProperty]
        public string Adress { get; set; }

        public MyInfoModel(EmployeeManager manager, IHttpContextAccessor httpContextAccessor)
        {
            _manager = manager;
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnGet()
        {
            int loggedInEmployeeId = (int)_httpContextAccessor.HttpContext.Session.GetInt32("LoggedinEmployeeID");
            if (loggedInEmployeeId != 0)
            {
                var loggedInEmployee = _manager.GetEmployeeByIdInfoPage(loggedInEmployeeId);
                if (loggedInEmployee != null)
                {
                    UserID = loggedInEmployee.UserID;
                    Username = loggedInEmployee.Username;
                    Email = loggedInEmployee.Email;
                    FirstName = loggedInEmployee.FirstName;
                    LastName = loggedInEmployee.LastName;
                    PhoneNumber = loggedInEmployee.PhoneNumber;
                    BSN = loggedInEmployee.BSN;
                    DateOfBirth = loggedInEmployee.DateOfBirth;
                    Adress = loggedInEmployee.Adress;
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User not found.");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Logged in user ID not found.");
            }
        }

        public IActionResult OnPost()
        {
            Employee editEmployee = _manager.GetEmployeeByIdInfoPage(UserID);
            if (editEmployee != null)
            {
                _manager.EditEmployeeInfoPage(UserID, Username, Email, FirstName, LastName, PhoneNumber, Adress);
                return RedirectToPage("HomePage");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Error updating.");
                return Page();
            }
        }

        public IActionResult OnPostExportToPdf()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                document.Add(new Paragraph("User Information"));
                document.Add(new Paragraph($"UserID: {UserID}"));
                document.Add(new Paragraph($"Username: {Username}"));
                document.Add(new Paragraph($"Email: {Email}"));
                document.Add(new Paragraph($"FirstName: {FirstName}"));
                document.Add(new Paragraph($"LastName: {LastName}"));
                document.Add(new Paragraph($"PhoneNumber: {PhoneNumber}"));
                document.Add(new Paragraph($"BSN: {BSN}"));
                document.Add(new Paragraph($"DateOfBirth: {DateOfBirth.ToShortDateString()}"));
                document.Add(new Paragraph($"Address: {Adress}"));

                document.Close();

                return File(ms.ToArray(), "application/pdf", "UserInfo.pdf");
            }
        }
    }
}
