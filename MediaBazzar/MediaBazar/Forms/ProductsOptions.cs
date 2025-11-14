using MediaBazar.Forms.ProductContols;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazar.Forms
{
    public partial class ProductsOptions : Form
    {
        public ProductsOptions()
        {
            InitializeComponent();
        }

        private void btn_addproduct_Click(object sender, EventArgs e)
        {
            Add_product ap = new Add_product();
            ap.Show();
        }

        private void btn_viewproducts_Click(object sender, EventArgs e)
        {
            View_products vp = new View_products();
            vp.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void ProductsOptions_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
