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
    public partial class UserControlDayWithShifts : UserControl
    {
        EmployeeManager employeeManager;
        public UserControlDayWithShifts()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager();
        }
        public void SetShifts(List<Shift> shifts)
        {
            foreach (Shift shift in shifts)
            {
                Employee employee = employeeManager.GetEmployeeById(shift.EmployeeID);
                string employeeName = employee != null ? $"{employee.FirstName} {employee.LastName}" : "Unknown";
                listBoxShifts.Items.Add($" {shift.type}: {employeeName} ");
            }


        }
        public void SetDate(DateTime date)
        {
            labeldate.Text = date.Day.ToString();
        }
    }
}
