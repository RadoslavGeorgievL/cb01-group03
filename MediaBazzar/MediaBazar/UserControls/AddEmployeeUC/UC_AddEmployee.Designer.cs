namespace MediaBazar.UserControls.AddEmployeeUC
{
    partial class UC_AddEmployee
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            tb_BSN = new TextBox();
            tb_PhoneNumber = new TextBox();
            label8 = new Label();
            datetime_DateOfBirth = new DateTimePicker();
            tb_Email = new TextBox();
            tb_LastName = new TextBox();
            tb_FirstName = new TextBox();
            label7 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tb_Password = new TextBox();
            tb_Username = new TextBox();
            label6 = new Label();
            label5 = new Label();
            groupBox2 = new GroupBox();
            tb_EContactPhoneNumber = new TextBox();
            tb_EContactRelation = new TextBox();
            tb_EContactName = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            tb_RePassword = new TextBox();
            label12 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            tb_City = new TextBox();
            label19 = new Label();
            tb_PostCode = new TextBox();
            tb_HouseNr = new TextBox();
            tb_Street = new TextBox();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            btn_AddEmployee = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tb_BSN);
            groupBox1.Controls.Add(tb_PhoneNumber);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(datetime_DateOfBirth);
            groupBox1.Controls.Add(tb_Email);
            groupBox1.Controls.Add(tb_LastName);
            groupBox1.Controls.Add(tb_FirstName);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(81, 14);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(331, 203);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Personal Information";
            // 
            // tb_BSN
            // 
            tb_BSN.Location = new Point(124, 136);
            tb_BSN.Name = "tb_BSN";
            tb_BSN.Size = new Size(135, 22);
            tb_BSN.TabIndex = 30;
            // 
            // tb_PhoneNumber
            // 
            tb_PhoneNumber.Location = new Point(124, 109);
            tb_PhoneNumber.Name = "tb_PhoneNumber";
            tb_PhoneNumber.Size = new Size(135, 22);
            tb_PhoneNumber.TabIndex = 29;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 167);
            label8.Name = "label8";
            label8.Size = new Size(81, 16);
            label8.TabIndex = 15;
            label8.Text = "Date of birth:";
            // 
            // datetime_DateOfBirth
            // 
            datetime_DateOfBirth.Format = DateTimePickerFormat.Short;
            datetime_DateOfBirth.Location = new Point(124, 164);
            datetime_DateOfBirth.Name = "datetime_DateOfBirth";
            datetime_DateOfBirth.Size = new Size(135, 22);
            datetime_DateOfBirth.TabIndex = 14;
            // 
            // tb_Email
            // 
            tb_Email.Location = new Point(124, 80);
            tb_Email.Name = "tb_Email";
            tb_Email.Size = new Size(135, 22);
            tb_Email.TabIndex = 9;
            // 
            // tb_LastName
            // 
            tb_LastName.Location = new Point(124, 52);
            tb_LastName.Name = "tb_LastName";
            tb_LastName.Size = new Size(135, 22);
            tb_LastName.TabIndex = 8;
            // 
            // tb_FirstName
            // 
            tb_FirstName.BackColor = SystemColors.Window;
            tb_FirstName.Location = new Point(124, 24);
            tb_FirstName.Name = "tb_FirstName";
            tb_FirstName.Size = new Size(135, 22);
            tb_FirstName.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 139);
            label7.Name = "label7";
            label7.Size = new Size(38, 16);
            label7.TabIndex = 6;
            label7.Text = "BSN:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 111);
            label4.Name = "label4";
            label4.Size = new Size(97, 16);
            label4.TabIndex = 3;
            label4.Text = "Phone number:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 83);
            label3.Name = "label3";
            label3.Size = new Size(44, 16);
            label3.TabIndex = 2;
            label3.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 55);
            label2.Name = "label2";
            label2.Size = new Size(72, 16);
            label2.TabIndex = 1;
            label2.Text = "Last name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 27);
            label1.Name = "label1";
            label1.Size = new Size(72, 16);
            label1.TabIndex = 0;
            label1.Text = "First name:";
            // 
            // tb_Password
            // 
            tb_Password.Location = new Point(124, 53);
            tb_Password.Name = "tb_Password";
            tb_Password.Size = new Size(135, 22);
            tb_Password.TabIndex = 12;
            // 
            // tb_Username
            // 
            tb_Username.Location = new Point(124, 25);
            tb_Username.Name = "tb_Username";
            tb_Username.Size = new Size(135, 22);
            tb_Username.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 56);
            label6.Name = "label6";
            label6.Size = new Size(70, 16);
            label6.TabIndex = 5;
            label6.Text = "Password:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 28);
            label5.Name = "label5";
            label5.Size = new Size(73, 16);
            label5.TabIndex = 4;
            label5.Text = "Username:";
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
            groupBox2.Location = new Point(503, 223);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(331, 141);
            groupBox2.TabIndex = 1;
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
            label9.Location = new Point(7, 84);
            label9.Name = "label9";
            label9.Size = new Size(97, 16);
            label9.TabIndex = 13;
            label9.Text = "Phone number:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(7, 56);
            label10.Name = "label10";
            label10.Size = new Size(60, 16);
            label10.TabIndex = 12;
            label10.Text = "Relation:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(7, 28);
            label11.Name = "label11";
            label11.Size = new Size(72, 16);
            label11.TabIndex = 11;
            label11.Text = "First name:";
            // 
            // tb_RePassword
            // 
            tb_RePassword.Location = new Point(124, 81);
            tb_RePassword.Name = "tb_RePassword";
            tb_RePassword.Size = new Size(135, 22);
            tb_RePassword.TabIndex = 17;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(11, 84);
            label12.Name = "label12";
            label12.Size = new Size(70, 16);
            label12.TabIndex = 16;
            label12.Text = "Password:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(tb_RePassword);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(tb_Username);
            groupBox3.Controls.Add(tb_Password);
            groupBox3.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(81, 223);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(331, 141);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Employee information";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(tb_City);
            groupBox4.Controls.Add(label19);
            groupBox4.Controls.Add(tb_PostCode);
            groupBox4.Controls.Add(tb_HouseNr);
            groupBox4.Controls.Add(tb_Street);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label15);
            groupBox4.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(503, 14);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(331, 203);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Adress";
            // 
            // tb_City
            // 
            tb_City.Location = new Point(110, 81);
            tb_City.Name = "tb_City";
            tb_City.Size = new Size(135, 22);
            tb_City.TabIndex = 24;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(7, 84);
            label19.Name = "label19";
            label19.Size = new Size(32, 16);
            label19.TabIndex = 23;
            label19.Text = "City:";
            // 
            // tb_PostCode
            // 
            tb_PostCode.Location = new Point(110, 108);
            tb_PostCode.Name = "tb_PostCode";
            tb_PostCode.Size = new Size(135, 22);
            tb_PostCode.TabIndex = 22;
            // 
            // tb_HouseNr
            // 
            tb_HouseNr.Location = new Point(110, 52);
            tb_HouseNr.Name = "tb_HouseNr";
            tb_HouseNr.Size = new Size(135, 22);
            tb_HouseNr.TabIndex = 21;
            // 
            // tb_Street
            // 
            tb_Street.Location = new Point(110, 24);
            tb_Street.Name = "tb_Street";
            tb_Street.Size = new Size(135, 22);
            tb_Street.TabIndex = 20;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(7, 111);
            label13.Name = "label13";
            label13.Size = new Size(68, 16);
            label13.TabIndex = 19;
            label13.Text = "Postcode:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(7, 55);
            label14.Name = "label14";
            label14.Size = new Size(67, 16);
            label14.TabIndex = 18;
            label14.Text = "House Nr.";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(7, 27);
            label15.Name = "label15";
            label15.Size = new Size(45, 16);
            label15.TabIndex = 17;
            label15.Text = "Street:";
            // 
            // btn_AddEmployee
            // 
            btn_AddEmployee.BackColor = Color.FromArgb(192, 255, 192);
            btn_AddEmployee.Cursor = Cursors.Hand;
            btn_AddEmployee.FlatStyle = FlatStyle.Flat;
            btn_AddEmployee.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_AddEmployee.Location = new Point(377, 390);
            btn_AddEmployee.Name = "btn_AddEmployee";
            btn_AddEmployee.Size = new Size(161, 46);
            btn_AddEmployee.TabIndex = 5;
            btn_AddEmployee.Text = "Add employee";
            btn_AddEmployee.UseVisualStyleBackColor = false;
            btn_AddEmployee.Click += btn_AddEmployee_Click;
            // 
            // UC_AddEmployee
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_AddEmployee);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "UC_AddEmployee";
            Size = new Size(915, 465);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox tb_FirstName;
        private Label label7;
        private Label label6;
        private Label label5;
        private DateTimePicker datetime_DateOfBirth;
        private TextBox tb_Password;
        private TextBox tb_Username;
        private TextBox tb_Email;
        private TextBox tb_LastName;
        private Label label8;
        private GroupBox groupBox2;
        private TextBox tb_EContactPhoneNumber;
        private TextBox tb_EContactRelation;
        private TextBox tb_EContactName;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox tb_RePassword;
        private Label label12;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TextBox tb_PostCode;
        private TextBox tb_HouseNr;
        private TextBox tb_Street;
        private Label label13;
        private Label label14;
        private Label label15;
        private Button btn_AddEmployee;
        private TextBox tb_City;
        private Label label19;
        private TextBox tb_BSN;
        private TextBox tb_PhoneNumber;
    }
}
