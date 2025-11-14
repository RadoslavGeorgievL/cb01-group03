using EntityClasses;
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
    public partial class options_selected_product : Form
    {
        private int selectedProduct;

        public options_selected_product(int selectedProductId)
        {
            selectedProduct = selectedProductId;
            InitializeComponent();
        }

        private void btn_updateproduct_Click(object sender, EventArgs e)
        {
            Form form = new Update_products(selectedProduct);
            form.Show();
        }

        private void bt_add_stock_Click(object sender, EventArgs e)
        {
            Form form = new Add_stock(selectedProduct);
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new Add_needed_stock(selectedProduct);
            form.Show();
        }
    }
}
