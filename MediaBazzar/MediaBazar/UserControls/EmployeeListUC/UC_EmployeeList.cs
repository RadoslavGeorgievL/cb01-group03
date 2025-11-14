using EntityClasses;
using LogicLayer;
using MediaBazar.Forms.EditEmployeeForm;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace MediaBazar.UserControls.EmployeeListUC
{
    public partial class UC_EmployeeList : UserControl
    {
        private EmployeeManager manager;
        private List<Employee> employeeList;
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi523694_mediabazar;User Id=dbi523694_mediabazar;Password=112233;TrustServerCertificate=true;";


        public UC_EmployeeList(EmployeeManager employeeManager)
        {
            InitializeComponent();
            LoadDataGrid();

            manager = employeeManager;
            employeeList = employeeManager.GetEmployees().ToList();

        }
        public void LoadDataGrid()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT id, first_name, last_name FROM Employee";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                // Create a DataTable to hold the employee data
                DataTable dataTable = new DataTable();
                dataTable.Load(command.ExecuteReader());

                // Bind the DataTable to the DataGridView
                datagrid_DisplayAllEmployees.DataSource = dataTable;

                // Set AutoGenerateColumns to true
                datagrid_DisplayAllEmployees.AutoGenerateColumns = true;
            }

        }

        private void datagrid_DisplayAllEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedEmployeeID = (int)datagrid_DisplayAllEmployees.SelectedRows[0].Cells["id"].Value;
            Form form = new EditEmployeeOptionsForm(selectedEmployeeID, manager);
            form.Show();

        }

        private void datagrid_DisplayAllEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
