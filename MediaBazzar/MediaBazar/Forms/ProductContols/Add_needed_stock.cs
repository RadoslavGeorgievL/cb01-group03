using EntityClasses;
using LogicLayer;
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
    public partial class Add_needed_stock : Form
    {
        private int productId;

        public Add_needed_stock(int selectedProductId)
        {
            InitializeComponent();
            productId = selectedProductId;

        }

        private void btn_Addamount_Click(object sender, EventArgs e)
        {

        }

        private void Add_needed_stock_Load(object sender, EventArgs e)
        {
            try
            {
                ProductManager pm = new ProductManager();
                pm.AddToNeededStock(productId, Convert.ToInt32(tb_amount.Text));

                MessageBox.Show($"Successfully added {Convert.ToInt32(tb_amount.Text)} units to needed stock.", "Needed Stock Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding to needed stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
