
using EntityClasses;
using LogicLayer;

namespace MediaBazar.Forms.EditEmployeeForm
{
    public partial class AddContractForm : Form
    {
        private Form prevForm;
        private DepartmentManager deptManager;
        private Employee selectedEmployee;
        private EmployeeManager manager = new EmployeeManager();
        private EmployeeManager employeeManager;
        private int D_id;

        public AddContractForm(Form prevForm, EmployeeManager employeeManager, int SelectedEmployee)
        {
            InitializeComponent();
            this.prevForm = prevForm;
            deptManager = new DepartmentManager();
            cbbx_EmployeeDepertment.DisplayMember = "Name";
            this.selectedEmployee = manager.GetEmployeeById(SelectedEmployee);
            this.employeeManager = employeeManager;
            PopulateDepartmentsComboBox();
        }


        private void btn_Back_Click(object sender, EventArgs e)
        {
            prevForm.Show();
            this.Close();
        }
        private void PopulateDepartmentsComboBox()
        {
            List<Department> departments = deptManager.GetDepartments();

            cbbx_EmployeeDepertment.Items.Clear();

            foreach (Department department in departments)
            {
                cbbx_EmployeeDepertment.Items.Add(department);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {

            Department selectedDepartment = (Department)cbbx_EmployeeDepertment.SelectedItem;

            if (selectedDepartment != null)
            {
                string selectedRole = cbbx_Role.SelectedItem.ToString();

                int roleId = GetRoleId(selectedRole);

                int salary = Convert.ToInt32(tb_salary.Text);
                DateTime startDate = datetime_StartDate.Value;
                DateTime endDate = datetime_EndDate.Value;
                string reasonEnd = tb_reson.Text;


                DepartmentManager departmentManager = new DepartmentManager();
                departmentManager.AddContract(selectedEmployee.UserID, salary, startDate, endDate, reasonEnd);
            }
        }
        private int GetRoleId(string roleName)
        {

            Dictionary<string, int> roleLookup = new Dictionary<string, int>()
            {
                { "HR mangers", 1 },
                { "sales representative", 3 },
                { "support employee", 4 },
                { "customer", 5 },
                { "security guard", 6 },
                { "support worker", 9 }
            };

            return roleLookup[roleName];
        }

        private void cbbx_EmployeeDepertment_SelectedIndexChanged(object sender, EventArgs e)
        {
            Department selectedDepartment = (Department)cbbx_EmployeeDepertment.SelectedItem;


            if (selectedDepartment != null)
            {
                PopulateRolesComboBox(selectedDepartment.Departmentid);
                D_id = selectedDepartment.Departmentid;
            }
        }

        private void PopulateRolesComboBox(int departmentId)
        {
            cbbx_Role.Items.Clear();
            if (departmentId == 1)
            {
                cbbx_Role.Items.Add("HR mangers");
            }
            else if (departmentId == 2)
            {
                cbbx_Role.Items.Add("sales representative");
                cbbx_Role.Items.Add("support employee");
                cbbx_Role.Items.Add("customer");
            }
            else if (departmentId == 3)
            {
                cbbx_Role.Items.Add("security guard");

            }
            else if (departmentId == 4)
            {
                cbbx_Role.Items.Add("support worker");

            }
        }



        private void cb_ToggleEndDate_CheckedChanged(object sender, EventArgs e)
        {
            datetime_EndDate.Enabled = !datetime_EndDate.Enabled;
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tb_salary_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_reson_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
