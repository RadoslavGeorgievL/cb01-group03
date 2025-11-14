using EntityClasses;
using LogicLayer;

namespace MediaBazar.Forms.EditEmployeeForm
{
    public partial class EditEmployeeInformationForm : Form
    {
        private Form previousForm;
        private Employee selectedEmployee;
        private EmployeeManager manager;

        public EditEmployeeInformationForm(EmployeeManager manager, int selectedEmployeeId)
        {
            InitializeComponent();
            this.manager = manager; 

            this.selectedEmployee = manager.GetEmployeeById(selectedEmployeeId);

            if (this.selectedEmployee != null)
            {
                tb_FirstName.Text = selectedEmployee.FirstName;
                tb_LastName.Text = selectedEmployee.LastName;
                tb_PhoneNumber.Text = selectedEmployee.PhoneNumber.ToString(); 
                tb_BSN.Text = selectedEmployee.BSN.ToString();
                datetime_DateOfBirth.Value = selectedEmployee.DateOfBirth;
                tb_Password.Text = selectedEmployee.Password;
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string firstName, lastName, email, street, city, postCode, userName, password, ec_name, ec_relecion;
            int bsn, houseNR, ec_number, phoneNumber;
            DateTime dateOfBirth;

            if (string.IsNullOrEmpty(tb_FirstName.Text))
            {
                MessageBox.Show("Please enter a first name.");
                return;
            }
            if (string.IsNullOrEmpty(tb_LastName.Text))
            {
                MessageBox.Show("Please enter a last name.");
                return;
            }
            if (string.IsNullOrEmpty(tb_Email.Text))
            {
                MessageBox.Show("Please enter a email.");
                return;
            }
            else if (!tb_Email.Text.EndsWith("@email.com"))
            {
                MessageBox.Show("Please enter a valid email. (Example@email.com)");
                return;
            }
            if (string.IsNullOrEmpty(tb_PhoneNumber.Text))
            {
                MessageBox.Show("Please enter a phone number.");
                return;
            }
            else if (!int.TryParse(tb_PhoneNumber.Text, out _) || tb_PhoneNumber.Text.Length != 9)
            {
                MessageBox.Show("This phone number is invalid, please enter a valid phone number. (9 char.)");
                return;
            }
            if (string.IsNullOrEmpty(tb_BSN.Text))
            {
                MessageBox.Show("Please enter a BSN.");
                return;
            }
            else if (!int.TryParse(tb_BSN.Text, out bsn) || tb_BSN.Text.Length != 9)
            {
                MessageBox.Show("This BSN is invalid, please enter a valid BSN. (9 char)");
                return;
            }
            if (string.IsNullOrEmpty(tb_Street.Text))
            {
                MessageBox.Show("Please enter your street.");
                return;
            }
            if (string.IsNullOrEmpty(tb_HouseNr.Text))
            {
                MessageBox.Show("Please enter your house Nr.");
                return;
            }
            else if (!int.TryParse(tb_HouseNr.Text, out houseNR))
            {
                MessageBox.Show("This house Nr. is invalid, please enter a valid house Nr.");
                return;
            }
            if (string.IsNullOrEmpty(tb_City.Text))
            {
                MessageBox.Show("Please enter your city.");
                return;
            }
            if (string.IsNullOrEmpty(tb_PostCode.Text))
            {
                MessageBox.Show("Please enter your post cod.");
                return;
            }
            if (string.IsNullOrEmpty(tb_Username.Text))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }
            firstName = tb_FirstName.Text;
            lastName = tb_LastName.Text;
            email = tb_Email.Text;
            phoneNumber = Convert.ToInt32( tb_PhoneNumber.Text);
            dateOfBirth = datetime_DateOfBirth.Value;
            street = tb_Street.Text;
            city = tb_City.Text;
            postCode = tb_PostCode.Text;
            string adress = $"{street}, {houseNR}, {city}, {postCode}";
            userName = tb_Username.Text;
            password = tb_Password.Text;
            ec_name =tb_EContactName.Text;
            ec_relecion =tb_EContactRelation.Text;
            ec_number =Convert.ToInt32( tb_EContactPhoneNumber.Text);

            manager.EditEmployee(selectedEmployee.UserID,userName,email,firstName, lastName, phoneNumber, bsn, dateOfBirth, adress, password);

        }

        private void cb_EnablePassword_CheckedChanged(object sender, EventArgs e)
        {
            tb_Password.Enabled = cb_EnablePassword.Checked;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
