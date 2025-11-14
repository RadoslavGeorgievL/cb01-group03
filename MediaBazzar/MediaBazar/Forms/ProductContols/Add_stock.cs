using EntityClasses;
using LogicLayer;
using System;
using System.Windows.Forms;

namespace MediaBazar.Forms.ProductContols
{
    public partial class Add_stock : Form
    {
        private int productId;

        public Add_stock(int selectedProductId)
        {
            InitializeComponent();
            productId = selectedProductId;
        }

        private void Add_stock_Load(object sender, EventArgs e)
        {
            try
            {
                ProductManager pm = new ProductManager();
                Products product = pm.GetProduct(productId);
                MessageBox.Show($"Current needed stock: {product.Neededstock}", "Needed Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product information: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Addamount_Click(object sender, EventArgs e)
        {
            try
            {
                ProductManager pm = new ProductManager();
                int amountToRestock = Convert.ToInt32(tb_amount.Text);
                pm.Restock(productId, amountToRestock);

                MessageBox.Show($"Successfully restocked {amountToRestock} units.", "Stock Restocked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error restocking: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
