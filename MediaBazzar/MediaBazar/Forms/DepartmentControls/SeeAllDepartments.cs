using EntityClasses;
using LogicLayer;
using MediaBazar.Forms.ProductContols;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazar.Forms.DepartmentControls
{
    public partial class SeeAllDepartments : Form
    {
        private List<Department> DepartmentList;
        private DepartmentManager dm;
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi523694_mediabazar;User Id=dbi523694_mediabazar;Password=112233;TrustServerCertificate=true;";

        public SeeAllDepartments()
        {
            InitializeComponent();
            LoadDataGrid();
            dm = new DepartmentManager();
        }

        private void SeeAllDepartments_Load(object sender, EventArgs e)
        {

        }
        public void LoadDataGrid()
        {
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Department";
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();

                    // Create a DataTable to hold the employee data
                    DataTable dataTable = new DataTable();
                    dataTable.Load(command.ExecuteReader());

                    // Bind the DataTable to the DataGridView
                    datagrid_DisplayAllProducts.DataSource = dataTable;

                    // Set AutoGenerateColumns to true
                    datagrid_DisplayAllProducts.AutoGenerateColumns = true;
                }
            }
        }

        private void bt_dellProduct_Click(object sender, EventArgs e)
        {
            int selectedDepartmentID = (int)datagrid_DisplayAllProducts.SelectedRows[0].Cells["department_id"].Value;
            dm.DeleteDepartment(selectedDepartmentID);
            LoadDataGrid();
        }

        private void datagrid_DisplayAllProducts_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int selectedDepartmentID = (int)datagrid_DisplayAllProducts.SelectedRows[0].Cells["department_id"].Value;
            Form form = new UpdateDepartment(selectedDepartmentID);
            form.Show();
            this.Close();
        }

        private void datagrid_DisplayAllProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
