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
    public partial class Add_product : Form
    {
        int price;
        int wheit;
        int height;
        int depth;
        int stock;
        public Add_product()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_AddEmployee_Click(object sender, EventArgs e)
        {
            price = Convert.ToInt32(tb_Price.Text);
            height = Convert.ToInt32(tb_Height.Text);
            wheit = Convert.ToInt32(tb_Weight.Text);
            depth = Convert.ToInt32(tb_Depth.Text);
            stock = Convert.ToInt32(tb_stock.Text);

            if (string.IsNullOrEmpty(tb_Brand.Text))
            {
                MessageBox.Show("Please enter a Model.");
                return;
            }
            else if (string.IsNullOrEmpty(tb_Model.Text))
            {
                MessageBox.Show("Please enter a Brand.");
                return;
            }
            else if (string.IsNullOrEmpty(tb_Price.Text))
            {
                MessageBox.Show("Please enter a Price.");
                return;
            }
            else if (string.IsNullOrEmpty(rtb_des.Text))
            {
                MessageBox.Show("Please enter a Description.");
                return;
            }
            else if (string.IsNullOrEmpty(tb_Height.Text))
            {
                MessageBox.Show("Please enter a Height.");
                return;
            }
            else if (string.IsNullOrEmpty(tb_Depth.Text))
            {
                MessageBox.Show("Please enter a Depth.");
                return;
            }
            else if (string.IsNullOrEmpty(tb_Weight.Text))
            {
                MessageBox.Show("Please enter a Weight.");
                return;
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please enter a Category.");
                return;
            }
            else if (price < 1 || price > 2147483647)
            {
                MessageBox.Show("please enter a valid price");
                return;
            }
            else if (height < 1 || height > 2147483647)
            {
                MessageBox.Show("please enter a valid height");
                return;
            }
            else if (wheit < 1 || wheit > 2147483647)
            {
                MessageBox.Show("please enter a valid weight");
                return;
            }
            else if (depth < 1 || depth > 2147483647)
            {
                MessageBox.Show("please enter a valid depth");
                return;
            }
            ProductManager pm = new ProductManager();
            pm.AddProduct(tb_Brand.Text, tb_Model.Text, Convert.ToInt32(tb_Price.Text), rtb_des.Text, Convert.ToInt32(tb_Weight.Text), Convert.ToInt32(tb_Height.Text), Convert.ToInt32(tb_Depth.Text), comboBox1.Text, Convert.ToInt32(tb_stock.Text));
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
