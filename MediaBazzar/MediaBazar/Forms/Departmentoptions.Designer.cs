namespace MediaBazar.Forms
{
    partial class Departmentoptions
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
            btn_viewdepartment = new Button();
            btn_adddepartment = new Button();
            label1 = new Label();
            panel1 = new Panel();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_viewdepartment);
            panel2.Controls.Add(btn_adddepartment);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(289, 398);
            panel2.TabIndex = 5;
            // 
            // btn_viewdepartment
            // 
            btn_viewdepartment.FlatStyle = FlatStyle.Flat;
            btn_viewdepartment.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_viewdepartment.Location = new Point(53, 217);
            btn_viewdepartment.Name = "btn_viewdepartment";
            btn_viewdepartment.Size = new Size(185, 37);
            btn_viewdepartment.TabIndex = 7;
            btn_viewdepartment.Text = "View all departments";
            btn_viewdepartment.UseVisualStyleBackColor = true;
            btn_viewdepartment.Click += btn_viewdepartment_Click;
            // 
            // btn_adddepartment
            // 
            btn_adddepartment.FlatStyle = FlatStyle.Flat;
            btn_adddepartment.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_adddepartment.Location = new Point(53, 125);
            btn_adddepartment.Name = "btn_adddepartment";
            btn_adddepartment.Size = new Size(185, 37);
            btn_adddepartment.TabIndex = 5;
            btn_adddepartment.Text = "Add new department";
            btn_adddepartment.UseVisualStyleBackColor = true;
            btn_adddepartment.Click += btn_adddepartment_Click;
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
            panel1.Size = new Size(289, 52);
            panel1.TabIndex = 4;
            // 
            // Departmentoptions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Departmentoptions";
            Text = "Departmentoptions";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button btn_viewdepartment;
        private Button btn_adddepartment;
        private Label label1;
        private Panel panel1;
    }
}