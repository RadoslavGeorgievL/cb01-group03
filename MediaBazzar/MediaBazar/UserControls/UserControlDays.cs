using EntityClasses;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazar.UserControls
{
    public partial class UserControlDays : UserControl
    {
        public event EventHandler DayClicked;

        EmployeeManager EmployeeManager;
        public UserControlDays()
        {
            InitializeComponent();
            EmployeeManager = new EmployeeManager();
        }

        public DateTime Date { get; private set; } // Property to store the date
        public List<Shift> Shifts { get; set; } // Property to store the shifts for that day

        public void Initialize(DateTime date, List<Shift> shifts)
        {
            Date = date;
            Shifts = shifts;
            lbldays.Text = date.Day.ToString(); // Set the day label
            DisplayShifts();
        }

        private void DisplayShifts()
        {
            foreach (Shift shift in Shifts)
            {
                Employee employee = EmployeeManager.GetEmployeeById(shift.EmployeeID);
                string employeeName = employee != null ? $"{employee.FirstName} {employee.LastName}" : "Unknown";
                listBoxShifts.Items.Add($"{shift.type}: {employeeName}");
            }
        }
        private void UserControlDays_Click(object sender, EventArgs e)
        {
            // Raise the DayClicked event
            DayClicked?.Invoke(this, EventArgs.Empty);
        }

    }

}
