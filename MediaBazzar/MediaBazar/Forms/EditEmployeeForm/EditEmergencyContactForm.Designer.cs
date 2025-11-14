namespace MediaBazar.Forms.EditEmployeeForm
{
    partial class EditEmergencyContactForm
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
            panel1 = new Panel();
            btn_Back = new Button();
            panel2 = new Panel();
            btn_Save = new Button();
            groupBox2 = new GroupBox();
            tb_EContactPhoneNumber = new TextBox();
            tb_EContactRelation = new TextBox();
            tb_EContactName = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.Controls.Add(btn_Back);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(340, 52);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btn_Back
            // 
            btn_Back.BackColor = Color.White;
            btn_Back.FlatStyle = FlatStyle.Flat;
            btn_Back.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Back.Location = new Point(237, 7);
            btn_Back.Name = "btn_Back";
            btn_Back.Size = new Size(95, 36);
            btn_Back.TabIndex = 21;
            btn_Back.Text = "Back";
            btn_Back.UseVisualStyleBackColor = false;
            btn_Back.Click += btn_Back_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_Save);
            panel2.Controls.Add(groupBox2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(340, 275);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btn_Save
            // 
            btn_Save.BackColor = Color.FromArgb(192, 255, 192);
            btn_Save.FlatStyle = FlatStyle.Flat;
            btn_Save.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Save.Location = new Point(123, 214);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(95, 36);
            btn_Save.TabIndex = 22;
            btn_Save.Text = "Save";
            btn_Save.UseVisualStyleBackColor = false;
            btn_Save.Click += btn_Save_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tb_EContactPhoneNumber);
            groupBox2.Controls.Add(tb_EContactRelation);
            groupBox2.Controls.Add(tb_EContactName);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label11);
            groupBox2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(41, 40);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(259, 141);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Emergency contact";
            // 
            // tb_EContactPhoneNumber
            // 
            tb_EContactPhoneNumber.Location = new Point(110, 81);
            tb_EContactPhoneNumber.Name = "tb_EContactPhoneNumber";
            tb_EContactPhoneNumber.Size = new Size(135, 22);
            tb_EContactPhoneNumber.TabIndex = 16;
            // 
            // tb_EContactRelation
            // 
            tb_EContactRelation.Location = new Point(110, 53);
            tb_EContactRelation.Name = "tb_EContactRelation";
            tb_EContactRelation.Size = new Size(135, 22);
            tb_EContactRelation.TabIndex = 15;
            // 
            // tb_EContactName
            // 
            tb_EContactName.Location = new Point(110, 25);
            tb_EContactName.Name = "tb_EContactName";
            tb_EContactName.Size = new Size(135, 22);
            tb_EContactName.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 85);
            label9.Name = "label9";
            label9.Size = new Size(97, 16);
            label9.TabIndex = 13;
            label9.Text = "Phone number:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(9, 57);
            label10.Name = "label10";
            label10.Size = new Size(60, 16);
            label10.TabIndex = 12;
            label10.Text = "Relation:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(9, 30);
            label11.Name = "label11";
            label11.Size = new Size(72, 16);
            label11.TabIndex = 11;
            label11.Text = "First name:";
            // 
            // EditEmergencyContactForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 327);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EditEmergencyContactForm";
            Text = "EditEmergencyContactForm";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private GroupBox groupBox2;
        private TextBox tb_EContactPhoneNumber;
        private TextBox tb_EContactRelation;
        private TextBox tb_EContactName;
        private Label label9;
        private Label label10;
        private Label label11;
        private Button btn_Back;
        private Button btn_Save;
    }
}