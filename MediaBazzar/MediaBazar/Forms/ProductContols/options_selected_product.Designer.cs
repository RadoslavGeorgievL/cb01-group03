namespace MediaBazar.Forms.ProductContols
{
    partial class options_selected_product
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
            bt_add_needed = new Button();
            bt_add_stock = new Button();
            btn_updateproduct = new Button();
            label1 = new Label();
            panel1 = new Panel();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(bt_add_needed);
            panel2.Controls.Add(bt_add_stock);
            panel2.Controls.Add(btn_updateproduct);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(296, 398);
            panel2.TabIndex = 5;
            // 
            // bt_add_needed
            // 
            bt_add_needed.FlatStyle = FlatStyle.Flat;
            bt_add_needed.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bt_add_needed.Location = new Point(53, 330);
            bt_add_needed.Name = "bt_add_needed";
            bt_add_needed.Size = new Size(185, 37);
            bt_add_needed.TabIndex = 9;
            bt_add_needed.Text = "Add needed stock";
            bt_add_needed.UseVisualStyleBackColor = true;
            bt_add_needed.Click += button1_Click;
            // 
            // bt_add_stock
            // 
            bt_add_stock.FlatStyle = FlatStyle.Flat;
            bt_add_stock.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bt_add_stock.Location = new Point(53, 231);
            bt_add_stock.Name = "bt_add_stock";
            bt_add_stock.Size = new Size(185, 37);
            bt_add_stock.TabIndex = 8;
            bt_add_stock.Text = "Add stock";
            bt_add_stock.UseVisualStyleBackColor = true;
            bt_add_stock.Click += bt_add_stock_Click;
            // 
            // btn_updateproduct
            // 
            btn_updateproduct.FlatStyle = FlatStyle.Flat;
            btn_updateproduct.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_updateproduct.Location = new Point(53, 125);
            btn_updateproduct.Name = "btn_updateproduct";
            btn_updateproduct.Size = new Size(185, 37);
            btn_updateproduct.TabIndex = 5;
            btn_updateproduct.Text = "update product";
            btn_updateproduct.UseVisualStyleBackColor = true;
            btn_updateproduct.Click += btn_updateproduct_Click;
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
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(296, 52);
            panel1.TabIndex = 4;
            // 
            // options_selected_product
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(296, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "options_selected_product";
            Text = "options_selected_product";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button bt_add_stock;
        private Button btn_updateproduct;
        private Label label1;
        private Panel panel1;
        private Button bt_add_needed;
    }
}