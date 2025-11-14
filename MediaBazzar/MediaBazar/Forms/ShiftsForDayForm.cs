using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EntityClasses;
using LogicLayer;

namespace MediaBazar.Forms
{
    public partial class ShiftsForDayForm : Form
    {
        private List<Shift> shifts;
        EmployeeManager employeeManager;
        public ShiftsForDayForm(List<Shift> shifts)
        {
            InitializeComponent();
            this.shifts = shifts;
            employeeManager = new EmployeeManager();
        }

        private void ShiftsForDayForm_Load(object sender, EventArgs e)
        {
            // Display shifts in the listbox
            foreach (Shift shift in shifts)
            {
                // Fetch employee information
                Employee employee = employeeManager.GetEmployeeById(shift.EmployeeID);
                string employeeName = employee != null ? $"{employee.FirstName} {employee.LastName}" : "Unknown";

                // Display shift information with employee name
                listBox1.Items.Add($"{shift.type}: {employeeName}");
            }
        }

    }
}
