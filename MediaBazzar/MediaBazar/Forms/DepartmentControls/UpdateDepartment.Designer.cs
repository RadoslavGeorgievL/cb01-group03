namespace MediaBazar.Forms.DepartmentControls
{
    partial class UpdateDepartment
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
            tb_Name = new TextBox();
            label1 = new Label();
            btn_UpdateDepartment = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tb_Name);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 23);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(267, 268);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Department";
            // 
            // tb_Name
            // 
            tb_Name.BackColor = SystemColors.Window;
            tb_Name.Location = new Point(126, 145);
            tb_Name.Name = "tb_Name";
            tb_Name.Size = new Size(135, 23);
            tb_Name.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 148);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 8;
            label1.Text = "Name";
            // 
            // btn_UpdateDepartment
            // 
            btn_UpdateDepartment.BackColor = Color.FromArgb(192, 255, 192);
            btn_UpdateDepartment.Cursor = Cursors.Hand;
            btn_UpdateDepartment.FlatStyle = FlatStyle.Flat;
            btn_UpdateDepartment.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_UpdateDepartment.Location = new Point(44, 350);
            btn_UpdateDepartment.Name = "btn_UpdateDepartment";
            btn_UpdateDepartment.Size = new Size(161, 46);
            btn_UpdateDepartment.TabIndex = 9;
            btn_UpdateDepartment.Text = "Update Department";
            btn_UpdateDepartment.UseVisualStyleBackColor = false;
            btn_UpdateDepartment.Click += btn_UpdateDepartment_Click;
            // 
            // UpdateDepartment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(287, 450);
            Controls.Add(groupBox1);
            Controls.Add(btn_UpdateDepartment);
            Name = "UpdateDepartment";
            Text = "UpdateDepartment";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox tb_Name;
        private Label label1;
        private Button btn_UpdateDepartment;
    }
}