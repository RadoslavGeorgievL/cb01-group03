namespace MediaBazar.Forms.ProductContols
{
    partial class Add_product
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            tb_stock = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            rtb_des = new RichTextBox();
            comboBox1 = new ComboBox();
            label8 = new Label();
            tb_Depth = new TextBox();
            label6 = new Label();
            tb_Height = new TextBox();
            label5 = new Label();
            tb_Weight = new TextBox();
            tb_Price = new TextBox();
            tb_Brand = new TextBox();
            tb_Model = new TextBox();
            label7 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btn_AddEmployee = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tb_stock);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(rtb_des);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(tb_Depth);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(tb_Height);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tb_Weight);
            groupBox1.Controls.Add(tb_Price);
            groupBox1.Controls.Add(tb_Brand);
            groupBox1.Controls.Add(tb_Model);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(24, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(331, 323);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Product";
            // 
            // tb_stock
            // 
            tb_stock.Location = new Point(124, 295);
            tb_stock.Name = "tb_stock";
            tb_stock.Size = new Size(135, 22);
            tb_stock.TabIndex = 41;
            tb_stock.TextAlign = HorizontalAlignment.Right;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(7, 298);
            label12.Name = "label12";
            label12.Size = new Size(41, 16);
            label12.TabIndex = 40;
            label12.Text = "Stock";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(265, 166);
            label11.Name = "label11";
            label11.Size = new Size(15, 16);
            label11.TabIndex = 39;
            label11.Text = "g";
            label11.Click += label11_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(265, 222);
            label10.Name = "label10";
            label10.Size = new Size(25, 16);
            label10.TabIndex = 38;
            label10.Text = "cm";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(265, 194);
            label9.Name = "label9";
            label9.Size = new Size(25, 16);
            label9.TabIndex = 37;
            label9.Text = "cm";
            // 
            // rtb_des
            // 
            rtb_des.Location = new Point(124, 111);
            rtb_des.Name = "rtb_des";
            rtb_des.Size = new Size(135, 40);
            rtb_des.TabIndex = 36;
            rtb_des.Text = "";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Home", "Outside", "Bathroom" });
            comboBox1.Location = new Point(124, 256);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(135, 24);
            comboBox1.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(10, 251);
            label8.Name = "label8";
            label8.Size = new Size(62, 16);
            label8.TabIndex = 35;
            label8.Text = "Category";
            // 
            // tb_Depth
            // 
            tb_Depth.Location = new Point(124, 219);
            tb_Depth.Name = "tb_Depth";
            tb_Depth.Size = new Size(135, 22);
            tb_Depth.TabIndex = 34;
            tb_Depth.TextAlign = HorizontalAlignment.Right;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 222);
            label6.Name = "label6";
            label6.Size = new Size(43, 16);
            label6.TabIndex = 33;
            label6.Text = "Depth";
            // 
            // tb_Height
            // 
            tb_Height.Location = new Point(124, 191);
            tb_Height.Name = "tb_Height";
            tb_Height.Size = new Size(135, 22);
            tb_Height.TabIndex = 32;
            tb_Height.TextAlign = HorizontalAlignment.Right;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 194);
            label5.Name = "label5";
            label5.Size = new Size(46, 16);
            label5.TabIndex = 31;
            label5.Text = "Height";
            // 
            // tb_Weight
            // 
            tb_Weight.Location = new Point(124, 163);
            tb_Weight.Name = "tb_Weight";
            tb_Weight.Size = new Size(135, 22);
            tb_Weight.TabIndex = 30;
            tb_Weight.TextAlign = HorizontalAlignment.Right;
            // 
            // tb_Price
            // 
            tb_Price.Location = new Point(124, 80);
            tb_Price.Name = "tb_Price";
            tb_Price.Size = new Size(135, 22);
            tb_Price.TabIndex = 9;
            // 
            // tb_Brand
            // 
            tb_Brand.Location = new Point(124, 52);
            tb_Brand.Name = "tb_Brand";
            tb_Brand.Size = new Size(135, 22);
            tb_Brand.TabIndex = 8;
            // 
            // tb_Model
            // 
            tb_Model.BackColor = SystemColors.Window;
            tb_Model.Location = new Point(124, 24);
            tb_Model.Name = "tb_Model";
            tb_Model.Size = new Size(135, 22);
            tb_Model.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 166);
            label7.Name = "label7";
            label7.Size = new Size(49, 16);
            label7.TabIndex = 6;
            label7.Text = "Weight";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 111);
            label4.Name = "label4";
            label4.Size = new Size(75, 16);
            label4.TabIndex = 3;
            label4.Text = "Description";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 83);
            label3.Name = "label3";
            label3.Size = new Size(38, 16);
            label3.TabIndex = 2;
            label3.Text = "Price";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 55);
            label2.Name = "label2";
            label2.Size = new Size(46, 16);
            label2.TabIndex = 1;
            label2.Text = "Brand ";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 27);
            label1.Name = "label1";
            label1.Size = new Size(45, 16);
            label1.TabIndex = 0;
            label1.Text = "Model";
            // 
            // btn_AddEmployee
            // 
            btn_AddEmployee.BackColor = Color.FromArgb(192, 255, 192);
            btn_AddEmployee.Cursor = Cursors.Hand;
            btn_AddEmployee.FlatStyle = FlatStyle.Flat;
            btn_AddEmployee.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_AddEmployee.Location = new Point(96, 341);
            btn_AddEmployee.Name = "btn_AddEmployee";
            btn_AddEmployee.Size = new Size(161, 46);
            btn_AddEmployee.TabIndex = 6;
            btn_AddEmployee.Text = "Add product";
            btn_AddEmployee.UseVisualStyleBackColor = false;
            btn_AddEmployee.Click += btn_AddEmployee_Click;
            // 
            // Add_product
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(365, 382);
            Controls.Add(btn_AddEmployee);
            Controls.Add(groupBox1);
            Name = "Add_product";
            Text = "Add_product";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox tb_Weight;
        private TextBox tb_Price;
        private TextBox tb_Brand;
        private TextBox tb_Model;
        private Label label7;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btn_AddEmployee;
        private TextBox tb_Depth;
        private Label label6;
        private TextBox tb_Height;
        private Label label5;
        private ComboBox comboBox1;
        private Label label8;
        private RichTextBox rtb_des;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox tb_stock;
        private Label label12;
    }
}