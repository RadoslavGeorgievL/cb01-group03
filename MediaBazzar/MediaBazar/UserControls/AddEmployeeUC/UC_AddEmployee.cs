
using EntityClasses;
using LogicLayer;
using System.Text.RegularExpressions;

namespace MediaBazar.UserControls.AddEmployeeUC
{
    public partial class UC_AddEmployee : UserControl
    {
        private EmployeeManager manager;

        public UC_AddEmployee(EmployeeManager manager)
        {
            InitializeComponent();
            this.manager = manager;
        }

        public void ClearForm()
        {
            tb_FirstName.Text = string.Empty;
            tb_LastName.Text = string.Empty;
            tb_Email.Text = string.Empty;
            tb_PhoneNumber.Text = string.Empty;
            tb_BSN.Text = string.Empty;
            datetime_DateOfBirth.Value = DateTime.Now;
            tb_Street.Text = string.Empty;
            tb_HouseNr.Text = string.Empty;
            tb_City.Text = string.Empty;
            tb_PostCode.Text = string.Empty;
            tb_Username.Text = string.Empty;
            tb_Password.Text = string.Empty;
            tb_RePassword.Text = string.Empty;
            tb_EContactName.Text = string.Empty;
            tb_EContactRelation.Text = string.Empty;
            tb_EContactPhoneNumber.Text = string.Empty;
        }

        private void btn_AddEmployee_Click(object sender, EventArgs e)
        {
            string firstName, lastName, email,  street, city, postCode, userName, password, eContactName, eContactRelation;
            int bsn, houseNR, phoneNumber, eContactPhoneNumber;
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
            if (string.IsNullOrEmpty(tb_Password.Text))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }
            if (tb_Password.Text != tb_RePassword.Text)
            {
                MessageBox.Show("Invalid password: Please make sure they're both spelled correctly.");
                return;
            }
            if (string.IsNullOrEmpty(tb_EContactName.Text) || string.IsNullOrEmpty(tb_EContactRelation.Text) || string.IsNullOrEmpty(tb_EContactPhoneNumber.Text))
            {
                MessageBox.Show("Please enter the information for an emergency contact.");
                return;
            }
            if (!int.TryParse(tb_EContactPhoneNumber.Text, out _) || tb_EContactPhoneNumber.Text.Length != 9)
            {
                MessageBox.Show("Please enter a valid phone number for the emergency contact.");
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
            eContactName = tb_EContactName.Text;
            eContactRelation = tb_EContactRelation.Text;
            eContactPhoneNumber = Convert.ToInt32( tb_EContactPhoneNumber.Text);

            manager.AddEmployee(userName, email ,firstName, lastName,phoneNumber, bsn, dateOfBirth, adress, userName, password, eContactName,eContactRelation,eContactPhoneNumber);
            MessageBox.Show("Operation completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
        }
    }
}
