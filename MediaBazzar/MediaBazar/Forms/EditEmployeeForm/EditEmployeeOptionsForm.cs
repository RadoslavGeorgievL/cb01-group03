

using EntityClasses;
using LogicLayer;

namespace MediaBazar.Forms.EditEmployeeForm
{
    public partial class EditEmployeeOptionsForm : Form
    {
        private int selectedEmployee;
        private EmployeeManager manager;

        public EditEmployeeOptionsForm(int selectedemployee, EmployeeManager manager)
        {
            InitializeComponent();
            selectedEmployee = selectedemployee;
            this.manager = manager;
        }

        private void btn_EditEmployeeInformation_Click(object sender, EventArgs e)
        {
            Form form = new EditEmployeeInformationForm(manager, selectedEmployee);
            form.Show();
            this.Hide();
        }

        private void btn_EditEmergencyContact_Click(object sender, EventArgs e)
        {
            Form form = new EditEmergencyContactForm(manager, selectedEmployee);
            form.Show();
            this.Hide();
        }

        private void btn_AddContract_Click(object sender, EventArgs e)
        {
            Form form = new AddContractForm(this, manager, selectedEmployee);
            form.Show();
            this.Hide();

        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new Certificates( selectedEmployee);
            form.Show();
        }
    }
}
