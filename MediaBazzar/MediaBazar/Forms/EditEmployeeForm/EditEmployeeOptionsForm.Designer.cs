namespace MediaBazar.Forms.EditEmployeeForm
{
    partial class EditEmployeeOptionsForm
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
            btn_Exit = new Button();
            panel2 = new Panel();
            btn_AddContract = new Button();
            btn_EditEmergencyContact = new Button();
            btn_EditEmployeeInformation = new Button();
            label1 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.Controls.Add(btn_Exit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(307, 52);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btn_Exit
            // 
            btn_Exit.BackColor = Color.White;
            btn_Exit.FlatStyle = FlatStyle.Flat;
            btn_Exit.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Exit.ForeColor = Color.Black;
            btn_Exit.Location = new Point(250, 13);
            btn_Exit.Name = "btn_Exit";
            btn_Exit.Size = new Size(45, 27);
            btn_Exit.TabIndex = 6;
            btn_Exit.Text = "Exit";
            btn_Exit.UseVisualStyleBackColor = false;
            btn_Exit.Click += btn_Exit_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(button1);
            panel2.Controls.Add(btn_AddContract);
            panel2.Controls.Add(btn_EditEmergencyContact);
            panel2.Controls.Add(btn_EditEmployeeInformation);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(307, 332);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btn_AddContract
            // 
            btn_AddContract.FlatStyle = FlatStyle.Flat;
            btn_AddContract.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_AddContract.Location = new Point(53, 226);
            btn_AddContract.Name = "btn_AddContract";
            btn_AddContract.Size = new Size(185, 37);
            btn_AddContract.TabIndex = 7;
            btn_AddContract.Text = "Add Contract";
            btn_AddContract.UseVisualStyleBackColor = true;
            btn_AddContract.Click += btn_AddContract_Click;
            // 
            // btn_EditEmergencyContact
            // 
            btn_EditEmergencyContact.FlatStyle = FlatStyle.Flat;
            btn_EditEmergencyContact.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_EditEmergencyContact.Location = new Point(53, 155);
            btn_EditEmergencyContact.Name = "btn_EditEmergencyContact";
            btn_EditEmergencyContact.Size = new Size(185, 37);
            btn_EditEmergencyContact.TabIndex = 6;
            btn_EditEmergencyContact.Text = "Edit  emergency contact";
            btn_EditEmergencyContact.UseVisualStyleBackColor = true;
            btn_EditEmergencyContact.Click += btn_EditEmergencyContact_Click;
            // 
            // btn_EditEmployeeInformation
            // 
            btn_EditEmployeeInformation.FlatStyle = FlatStyle.Flat;
            btn_EditEmployeeInformation.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_EditEmployeeInformation.Location = new Point(53, 84);
            btn_EditEmployeeInformation.Name = "btn_EditEmployeeInformation";
            btn_EditEmployeeInformation.Size = new Size(185, 37);
            btn_EditEmployeeInformation.TabIndex = 5;
            btn_EditEmployeeInformation.Text = "Edit employee information";
            btn_EditEmployeeInformation.UseVisualStyleBackColor = true;
            btn_EditEmployeeInformation.Click += btn_EditEmployeeInformation_Click;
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
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(53, 283);
            button1.Name = "button1";
            button1.Size = new Size(185, 37);
            button1.TabIndex = 8;
            button1.Text = "Add Certificate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // EditEmployeeOptionsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 384);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EditEmployeeOptionsForm";
            Text = "EditEmployeeOptionsForm";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn_Exit;
        private Panel panel2;
        private Button btn_AddContract;
        private Button btn_EditEmergencyContact;
        private Button btn_EditEmployeeInformation;
        private Label label1;
        private Button button1;
    }
}