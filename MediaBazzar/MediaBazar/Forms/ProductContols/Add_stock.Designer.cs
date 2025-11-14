namespace MediaBazar.Forms.ProductContols
{
    partial class Add_stock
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
            tb_amount = new TextBox();
            label1 = new Label();
            btn_Addamount = new Button();
            SuspendLayout();
            // 
            // tb_amount
            // 
            tb_amount.BackColor = SystemColors.Window;
            tb_amount.Location = new Point(201, 48);
            tb_amount.Name = "tb_amount";
            tb_amount.Size = new Size(135, 23);
            tb_amount.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 51);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 8;
            label1.Text = "amount";
            // 
            // btn_Addamount
            // 
            btn_Addamount.BackColor = Color.FromArgb(192, 255, 192);
            btn_Addamount.Cursor = Cursors.Hand;
            btn_Addamount.FlatStyle = FlatStyle.Flat;
            btn_Addamount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Addamount.Location = new Point(135, 115);
            btn_Addamount.Name = "btn_Addamount";
            btn_Addamount.Size = new Size(161, 46);
            btn_Addamount.TabIndex = 10;
            btn_Addamount.Text = "Add amount";
            btn_Addamount.UseVisualStyleBackColor = false;
            btn_Addamount.Click += btn_Addamount_Click;
            // 
            // Add_stock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 183);
            Controls.Add(btn_Addamount);
            Controls.Add(tb_amount);
            Controls.Add(label1);
            Name = "Add_stock";
            Text = "Add_stock";
            Load += Add_stock_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_amount;
        private Label label1;
        private Button btn_Addamount;
    }
}