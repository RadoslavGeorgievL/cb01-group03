namespace MediaBazar.Forms
{
    partial class ProductsOptions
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
            panel2 = new Panel();
            panel1 = new Panel();
            label1 = new Label();
            btn_addproduct = new Button();
            btn_viewproducts = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_viewproducts);
            panel2.Controls.Add(btn_addproduct);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(298, 338);
            panel2.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(298, 52);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 29);
            label1.Name = "label1";
            label1.Size = new Size(243, 24);
            label1.TabIndex = 4;
            label1.Text = "What would you like to edit?";
            // 
            // btn_addproduct
            // 
            btn_addproduct.FlatStyle = FlatStyle.Flat;
            btn_addproduct.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_addproduct.Location = new Point(53, 125);
            btn_addproduct.Name = "btn_addproduct";
            btn_addproduct.Size = new Size(185, 37);
            btn_addproduct.TabIndex = 5;
            btn_addproduct.Text = "Add new product";
            btn_addproduct.UseVisualStyleBackColor = true;
            btn_addproduct.Click += btn_addproduct_Click;
            // 
            // btn_viewproducts
            // 
            btn_viewproducts.FlatStyle = FlatStyle.Flat;
            btn_viewproducts.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_viewproducts.Location = new Point(53, 217);
            btn_viewproducts.Name = "btn_viewproducts";
            btn_viewproducts.Size = new Size(185, 37);
            btn_viewproducts.TabIndex = 7;
            btn_viewproducts.Text = "View all products";
            btn_viewproducts.UseVisualStyleBackColor = true;
            btn_viewproducts.Click += btn_viewproducts_Click;
            // 
            // ProductsOptions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(298, 390);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ProductsOptions";
            Text = "ProductsOptions";
            Load += ProductsOptions_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button btn_viewproducts;
        private Button btn_addproduct;
        private Label label1;
        private Panel panel1;
    }
}