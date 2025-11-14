using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using EntityClasses;
using LogicLayer;
using MediaBazar.Forms;
using MediaBazar.Forms.DepartmentControls;
using MediaBazar.UserControls;

namespace MediaBazar
{
    public partial class CalendarForm2 : Form
    {
        private int month;
        private int year;
        private EmployeeManager employeeManager;
        private DepartmentManager departmentManager;
        private List<Shift> allShifts;
        private List<Department> departmentList;

        public CalendarForm2()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager();
            departmentManager = new DepartmentManager();
        }

        private void Calendar_Load(object sender, EventArgs e)
        {
            departmentList = departmentManager.GetDepartments();
            comboBox1.DataSource = departmentList;
            comboBox1.DisplayMember = "Name"; // Display department name in the ComboBox
            comboBox1.ValueMember = "Departmentid"; // Use department id as the value

            // Initialize the current month and year
            DateTime now = DateTime.Now;
            month = now.Month;
            year = now.Year;
            DisplayMonthOverview(month, year);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Move to the next month
            month++;
            if (month > 12)
            {
                month = 1;
                year++;
            }
            DisplayMonthOverview(month, year);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            // Move to the previous month
            month--;
            if (month < 1)
            {
                month = 12;
                year--;
            }
            DisplayMonthOverview(month, year);
        }

        private void DisplayMonthOverview(int month, int year, List<Shift> shifts = null)
        {
            // Clear existing controls in the day container
            daycontainter.Controls.Clear();

            // Find the first day of the month
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            int startingDayIndex = (int)firstDayOfMonth.DayOfWeek;

            lblMonthYear.Text = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month)} {year}";
            allShifts = shifts ?? employeeManager.GetShiftsByMonthAndYear(month, year);

            for (int i = 0; i < startingDayIndex; i++)
            {
                UserControlDays emptyDay = new UserControlDays();
                emptyDay.Enabled = false;
                daycontainter.Controls.Add(emptyDay);
            }

            for (int day = 1; day <= DateTime.DaysInMonth(year, month); day++)
            {
                DateTime currentDate = new DateTime(year, month, day);
                List<Shift> shiftsForDate = GetShiftsForDate(currentDate);

                UserControlDays dayControl = new UserControlDays();
                dayControl.Initialize(currentDate, shiftsForDate);
                dayControl.DayClicked += UserControlDay_Clicked;

                daycontainter.Controls.Add(dayControl);
            }
        }

        private List<Shift> GetShiftsForDate(DateTime date)
        {
            List<Shift> shiftsForDate = new List<Shift>();
            foreach (Shift shift in allShifts)
            {
                if (shift.shiftdate.Year == date.Year &&
                    shift.shiftdate.Month == date.Month &&
                    shift.shiftdate.Day == date.Day)
                {
                    shiftsForDate.Add(shift);
                }
            }
            return shiftsForDate;
        }

        private void UserControlDay_Clicked(object sender, EventArgs e)
        {
            UserControlDays clickedDay = sender as UserControlDays;
            if (clickedDay != null)
            {
                // Open ShiftsForDayForm to display shifts for the selected day
                using (ShiftsForDayForm shiftsForDayForm = new ShiftsForDayForm(clickedDay.Shifts))
                {
                    shiftsForDayForm.ShowDialog();
                }
            }
        }

        private void btnViewShiftDP_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                var department = (Department)comboBox1.SelectedItem;
                List<Shift> departmentShifts = departmentManager.GetShiftsByDepartmentId(department.Departmentid);
                DisplayMonthOverview(month, year, departmentShifts);
            }
            else
            {
                MessageBox.Show("Please select a Department");
            }
        }

        private void btnViewAllShifts_Click(object sender, EventArgs e)
        {
            DisplayMonthOverview(month, year, null);
        }
    }
}
