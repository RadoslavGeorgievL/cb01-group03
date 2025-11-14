namespace MediaBazar.Forms.EditEmployeeForm
{
    partial class AddContractForm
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
            groupBox5 = new GroupBox();
            tb_salary = new TextBox();
            cbbx_Role = new ComboBox();
            label20 = new Label();
            cb_ToggleEndDate = new CheckBox();
            datetime_EndDate = new DateTimePicker();
            datetime_StartDate = new DateTimePicker();
            cbbx_EmployeeDepertment = new ComboBox();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.Controls.Add(btn_Back);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(488, 52);
            panel1.TabIndex = 15;
            panel1.Paint += panel1_Paint;
            // 
            // btn_Back
            // 
            btn_Back.BackColor = Color.White;
            btn_Back.Cursor = Cursors.Hand;
            btn_Back.FlatStyle = FlatStyle.Flat;
            btn_Back.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Back.Location = new Point(391, 3);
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
            panel2.Controls.Add(groupBox5);
            panel2.Location = new Point(0, 52);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(486, 410);
            panel2.TabIndex = 16;
            // 
            // btn_Save
            // 
            btn_Save.BackColor = Color.FromArgb(192, 255, 192);
            btn_Save.Cursor = Cursors.Hand;
            btn_Save.FlatStyle = FlatStyle.Flat;
            btn_Save.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Save.Location = new Point(170, 352);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(95, 36);
            btn_Save.TabIndex = 20;
            btn_Save.Text = "Save";
            btn_Save.UseVisualStyleBackColor = false;
            btn_Save.Click += btn_Save_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(label1);
            groupBox5.Controls.Add(tb_salary);
            groupBox5.Controls.Add(cbbx_Role);
            groupBox5.Controls.Add(label20);
            groupBox5.Controls.Add(cb_ToggleEndDate);
            groupBox5.Controls.Add(datetime_EndDate);
            groupBox5.Controls.Add(datetime_StartDate);
            groupBox5.Controls.Add(cbbx_EmployeeDepertment);
            groupBox5.Controls.Add(label16);
            groupBox5.Controls.Add(label17);
            groupBox5.Controls.Add(label18);
            groupBox5.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox5.Location = new Point(17, 9);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(307, 249);
            groupBox5.TabIndex = 15;
            groupBox5.TabStop = false;
            groupBox5.Text = "Contract information";
            groupBox5.Enter += groupBox5_Enter;
            // 
            // tb_salary
            // 
            tb_salary.Location = new Point(153, 149);
            tb_salary.Name = "tb_salary";
            tb_salary.Size = new Size(135, 22);
            tb_salary.TabIndex = 29;
            // 
            // cbbx_Role
            // 
            cbbx_Role.FormattingEnabled = true;
            cbbx_Role.Location = new Point(153, 52);
            cbbx_Role.Name = "cbbx_Role";
            cbbx_Role.Size = new Size(135, 24);
            cbbx_Role.TabIndex = 28;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(19, 57);
            label20.Name = "label20";
            label20.Size = new Size(39, 16);
            label20.TabIndex = 27;
            label20.Text = "Role:";
            // 
            // cb_ToggleEndDate
            // 
            cb_ToggleEndDate.AutoSize = true;
            cb_ToggleEndDate.Cursor = Cursors.Hand;
            cb_ToggleEndDate.FlatStyle = FlatStyle.Flat;
            cb_ToggleEndDate.Location = new Point(125, 115);
            cb_ToggleEndDate.Name = "cb_ToggleEndDate";
            cb_ToggleEndDate.Size = new Size(12, 11);
            cb_ToggleEndDate.TabIndex = 26;
            cb_ToggleEndDate.UseVisualStyleBackColor = true;
            cb_ToggleEndDate.CheckedChanged += cb_ToggleEndDate_CheckedChanged;
            // 
            // datetime_EndDate
            // 
            datetime_EndDate.Enabled = false;
            datetime_EndDate.Format = DateTimePickerFormat.Short;
            datetime_EndDate.Location = new Point(153, 107);
            datetime_EndDate.Name = "datetime_EndDate";
            datetime_EndDate.Size = new Size(135, 22);
            datetime_EndDate.TabIndex = 25;
            // 
            // datetime_StartDate
            // 
            datetime_StartDate.Format = DateTimePickerFormat.Short;
            datetime_StartDate.Location = new Point(153, 79);
            datetime_StartDate.Name = "datetime_StartDate";
            datetime_StartDate.Size = new Size(135, 22);
            datetime_StartDate.TabIndex = 24;
            // 
            // cbbx_EmployeeDepertment
            // 
            cbbx_EmployeeDepertment.FormattingEnabled = true;
            cbbx_EmployeeDepertment.Location = new Point(153, 24);
            cbbx_EmployeeDepertment.Name = "cbbx_EmployeeDepertment";
            cbbx_EmployeeDepertment.Size = new Size(135, 24);
            cbbx_EmployeeDepertment.TabIndex = 23;
            cbbx_EmployeeDepertment.SelectedIndexChanged += cbbx_EmployeeDepertment_SelectedIndexChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(19, 112);
            label16.Name = "label16";
            label16.Size = new Size(64, 16);
            label16.TabIndex = 19;
            label16.Text = "End date:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(19, 84);
            label17.Name = "label17";
            label17.Size = new Size(67, 16);
            label17.TabIndex = 18;
            label17.Text = "Start date:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(19, 30);
            label18.Name = "label18";
            label18.Size = new Size(80, 16);
            label18.TabIndex = 17;
            label18.Text = "Department:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 152);
            label1.Name = "label1";
            label1.Size = new Size(47, 16);
            label1.TabIndex = 30;
            label1.Text = "salary:";
            // 
            // AddContractForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 461);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AddContractForm";
            Text = "AddContractForm";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private GroupBox groupBox5;
        private ComboBox cbbx_Role;
        private Label label20;
        private CheckBox cb_ToggleEndDate;
        private DateTimePicker datetime_EndDate;
        private DateTimePicker datetime_StartDate;
        private ComboBox cbbx_EmployeeDepertment;
        private Label label16;
        private Label label17;
        private Label label18;
        private Button btn_Back;
        private Button btn_Save;
        private TextBox tb_reson;
        private TextBox tb_salary;
        private Label label1;
    }
}