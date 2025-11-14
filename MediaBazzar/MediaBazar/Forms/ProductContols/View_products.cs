using EntityClasses;
using LogicLayer;
using MediaBazar.Forms.EditEmployeeForm;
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

namespace MediaBazar.Forms.ProductContols
{
    public partial class View_products : Form
    {
        private ProductManager manager;
        private List<Products> ProductsList;
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi523694_mediabazar;User Id=dbi523694_mediabazar;Password=112233;TrustServerCertificate=true;";

        public View_products()
        {
            InitializeComponent();
            LoadDataGrid();
            manager = new ProductManager();
        }
        public void LoadDataGrid()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products";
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

        private void datagrid_DisplayAllProducts_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedProductID = (int)datagrid_DisplayAllProducts.SelectedRows[0].Cells["id"].Value;
            Form form = new options_selected_product(selectedProductID);
            form.Show();
        }

        private void datagrid_DisplayAllProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bt_dellProduct_Click(object sender, EventArgs e)
        {
            int selectedProductID = (int)datagrid_DisplayAllProducts.SelectedRows[0].Cells["id"].Value;
            manager.DeleteProduct(selectedProductID);
            LoadDataGrid();


        }

        public void LoadDataGridCT(string category)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE Category = @Category";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Category", category);

                connection.Open();

                DataTable dataTable = new DataTable();
                dataTable.Load(command.ExecuteReader());

                datagrid_DisplayAllProducts.DataSource = dataTable;

                datagrid_DisplayAllProducts.AutoGenerateColumns = true;
            }
        }

        private void bt_surch_Click(object sender, EventArgs e)
        {
            string selectedCategory = comboBox1.Text;
            if (selectedCategory== "All")
            {
                LoadDataGrid();
            }
           else if (!string.IsNullOrEmpty(selectedCategory))
            {
                LoadDataGridCT(selectedCategory);
            }
            else
            {
                MessageBox.Show("Please select a category.");
            }
        }

    }
}
