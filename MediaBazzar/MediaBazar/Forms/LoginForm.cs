using LogicLayer;
using MediaBazar.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MediaBazar
{
    public partial class LoginForm : Form
    {
        EmployeeManager manager;

        public LoginForm()
        {
            InitializeComponent();
            manager = new EmployeeManager();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            if (manager.AuthenticateUser(tb_Username.Text, tb_Password.Text))
            {
                MessageBox.Show("Login successful!");
                HomePageForm form = new(manager);
                form.Show();
                this.Hide();
                return;
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }


        }

        private void btn_CloseApplication_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
