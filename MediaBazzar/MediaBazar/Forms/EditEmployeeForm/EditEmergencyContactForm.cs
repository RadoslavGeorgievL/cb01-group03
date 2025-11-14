

using EntityClasses;
using LogicLayer;

namespace MediaBazar.Forms.EditEmployeeForm
{
    public partial class EditEmergencyContactForm : Form
    {
        private Employee selectedEmployee;
        private EmployeeManager manager;
        public EditEmergencyContactForm(EmployeeManager manager, int selectedEmployeeId)
        {
            InitializeComponent();
            this.manager = manager;

            this.selectedEmployee = manager.GetEmployeeById(selectedEmployeeId);

            if (this.selectedEmployee != null)
            {
                tb_EContactName.Text = selectedEmployee.Ec_name;
                tb_EContactPhoneNumber.Text = selectedEmployee.Ec_number.ToString();
                tb_EContactRelation.Text = selectedEmployee.Ec_relationship;

            }

        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            manager.EditEmployeeContact(selectedEmployee.UserID, tb_EContactName.Text, tb_EContactRelation.Text, Convert.ToInt32(tb_EContactPhoneNumber.Text));
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
