using EntityClasses;
using LogicLayer;

namespace MediaBazar.UserControls.ShiftListUC
{
    public partial class UC_ShiftList : UserControl
    {
        private EmployeeManager employeeManager;
        public UC_ShiftList(EmployeeManager employeeManager)
        {
            InitializeComponent();
            this.employeeManager = employeeManager;

            foreach(var value in Enum.GetValues(typeof(ShiftType)))
            {
                domainUpDownShiftType.Items.Add(value);
            }

        }

        private void btn_AddShiftToEmployee_Click(object sender, EventArgs e)
        {
            if (employeeManager != null)
            {
                DateTime datetime = dateTimePicker1.Value.Date;
                DateOnly dateOnly = DateOnly.FromDateTime(datetime);

                if (int.TryParse(textBox1.Text, out int Id))
                {
                    string selectedType = domainUpDownShiftType.SelectedItem.ToString();

                    if (Enum.TryParse(selectedType, out ShiftType type))
                    {
                        try
                        {
                            // Check if the new shift conflicts with existing shifts
                            var existingShifts = employeeManager.GetShiftsByEmployeeIdAndDate(Id, dateOnly, type);

                            // No conflict, add the new shift
                            employeeManager.Addshift(Id, dateOnly, type);
                            MessageBox.Show("Shift added successfully.");
                        }
                        catch (InvalidOperationException ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid shift type.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select a valid ID");
                }
            }
            else
            {
                MessageBox.Show("Employee manager is not initialized.");
            }
        }



        // Method to check if there is a shift conflict
        private bool HasShiftConflict(List<Shift> existingShifts, ShiftType newShiftType)
        {
            // Check if there is any existing shift with the same type
            foreach (var existingShift in existingShifts)
            {
                if (existingShift.type == newShiftType)
                {
                    return true; // Conflict found
                }
            }
            return false; // No conflict
        }



        private void btn_ViewEmployeeShifts_Click(object sender, EventArgs e)
        {
            int employeeId = Convert.ToInt32(textBox1.Text);
            IEnumerable<Shift> shifts = employeeManager.GetShiftsByEmployeeId(employeeId);

            // Clear existing data in DataGridView
            dataGridView1.Rows.Clear();

            // Add columns to DataGridView
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ColumnShiftId", "Shift ID");
            dataGridView1.Columns.Add("ColumnShiftDate", "Shift Date");
            dataGridView1.Columns.Add("ColumnShiftType", "Type");

            // Add shift data to DataGridView
            foreach (var shift in shifts)
            {
                dataGridView1.Rows.Add(shift.ShiftID, shift.shiftdate, shift.type);
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
