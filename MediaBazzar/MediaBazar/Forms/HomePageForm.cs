using LogicLayer;
using MediaBazar.UserControls.AddEmployeeUC;
using MediaBazar.UserControls.EmployeeListUC;
using MediaBazar.UserControls.HomePageUC;
using MediaBazar.UserControls.ShiftListUC;
using MediaBazar.UserControls.ViewContractsUC;
namespace MediaBazar.Forms
{
    public partial class HomePageForm : Form
    {
        private EmployeeManager manager;

        public HomePageForm(EmployeeManager manager)
        {
            InitializeComponent();
            this.manager = manager;

            UserControl uc = new UC_HomePage();
            LoadUserControl(uc);
        }

        public void LoadUserControl(UserControl uc)
        {
            panel_MainContent.Dock = DockStyle.Fill;
            panel_MainContent.Controls.Clear();
            panel_MainContent.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            Form form = new LoginForm();
            form.Show();
            this.Close();
        }

        private void button_Home_Click(object sender, EventArgs e)
        {
            UserControl uc = new UC_HomePage();
            LoadUserControl(uc);
        }

        private void button_AddEmployee_Click(object sender, EventArgs e)
        {
            UserControl uc = new UC_AddEmployee(manager);
            LoadUserControl(uc);
        }

        private void button_EmployeeList_Click(object sender, EventArgs e)
        {
            UserControl uc = new UC_EmployeeList(manager);
            LoadUserControl(uc);
        }

        private void btn_ViewAllContracts_Click(object sender, EventArgs e)
        {
            UserControl uc = new UC_ViewContracts(manager);
            LoadUserControl(uc);
        }

        private void button_ShiftList_Click(object sender, EventArgs e)
        {
            UserControl uc = new UC_ShiftList(manager);
            LoadUserControl(uc);
        }

        private void panel_NavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductsOptions productsOptions = new ProductsOptions();
            productsOptions.Show();
        }


        private void bt_Deparment_Click(object sender, EventArgs e)
        {
            Departmentoptions departmentOptions = new Departmentoptions();
            departmentOptions.Show();
        }

        private void btnOverAllCalender_Click(object sender, EventArgs e)
        {
            CalendarForm2 calendarForm2 = new CalendarForm2();
            calendarForm2.Show();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            Statistics statistics = new Statistics();
            statistics.Show();
        }
    }
}
