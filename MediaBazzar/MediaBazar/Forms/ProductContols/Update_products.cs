using EntityClasses;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazar.Forms.ProductContols
{
    public partial class Update_products : Form
    {
        private Products selectedProduct;
        private ProductManager manage;
        int price;
        int height;
        int wheit;
        int depth;
        public Update_products(int selectedProductId)
        {
            InitializeComponent();
            manage = new ProductManager();
            this.selectedProduct = manage.GetProduct(selectedProductId);

            if (selectedProduct != null )
            {

                tb_Model.Text = selectedProduct.Model;
                tb_Brand.Text = selectedProduct.Brand;
                tb_Price.Text = selectedProduct.Price.ToString();
                rtb_des.Text = selectedProduct.Des;
                tb_Hight.Text = selectedProduct.Hight.ToString();
                tb_Weight.Text = selectedProduct.Weight.ToString();
                tb_Depth.Text = selectedProduct.Depth.ToString();
                comboBox1.Text=selectedProduct.Category.ToString();
                tb_stock.Text = selectedProduct.Stock.ToString();

            }
        }

        private void btn_AddEmployee_Click(object sender, EventArgs e)
        {
            price = Convert.ToInt32(tb_Price.Text);
            height = Convert.ToInt32(tb_Hight.Text);
            wheit = Convert.ToInt32(tb_Weight.Text);
            depth = Convert.ToInt32(tb_Depth.Text);

            if (string.IsNullOrEmpty(tb_Model.Text))
            {
                MessageBox.Show("Please enter a Model.");
                return;
            }
            else if (string.IsNullOrEmpty(tb_Brand.Text))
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
            else if (string.IsNullOrEmpty(tb_Hight.Text))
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
            manage.EditProduct(selectedProduct.Pid,tb_Model.Text,tb_Brand.Text,Convert.ToInt32(tb_Price.Text),rtb_des.Text, Convert.ToInt32(tb_Weight.Text), Convert.ToInt32(tb_Hight.Text), Convert.ToInt32(tb_Depth.Text),comboBox1.Text,Convert.ToInt32(tb_stock.Text));
        }
    }
}
