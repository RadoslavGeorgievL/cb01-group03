namespace MediaBazar.UserControls.ShiftListUC
{
    partial class UC_ShiftList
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
            label1 = new Label();
            panel1 = new Panel();
            label4 = new Label();
            textBox1 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            btn_ViewEmployeeShifts = new Button();
            btn_AddShiftToEmployee = new Button();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            domainUpDownShiftType = new DomainUpDown();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 33);
            label1.Name = "label1";
            label1.Size = new Size(14, 20);
            label1.TabIndex = 4;
            label1.Text = ".";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(domainUpDownShiftType);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btn_ViewEmployeeShifts);
            panel1.Controls.Add(btn_AddShiftToEmployee);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(375, 620);
            panel1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10.125F);
            label4.Location = new Point(30, 71);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 16;
            label4.Text = "Shift Time";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(141, 112);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(114, 27);
            textBox1.TabIndex = 15;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(141, 25);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(228, 27);
            dateTimePicker1.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10.125F);
            label3.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            label3.Location = new Point(30, 112);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 12;
            label3.Text = "Employee id:";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.125F);
            label2.Location = new Point(30, 33);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 11;
            label2.Text = "Date of Shift";
            // 
            // btn_ViewEmployeeShifts
            // 
            btn_ViewEmployeeShifts.Location = new Point(107, 275);
            btn_ViewEmployeeShifts.Name = "btn_ViewEmployeeShifts";
            btn_ViewEmployeeShifts.Size = new Size(145, 41);
            btn_ViewEmployeeShifts.TabIndex = 10;
            btn_ViewEmployeeShifts.Text = "View Shifts";
            btn_ViewEmployeeShifts.UseVisualStyleBackColor = true;
            btn_ViewEmployeeShifts.Click += btn_ViewEmployeeShifts_Click;
            // 
            // btn_AddShiftToEmployee
            // 
            btn_AddShiftToEmployee.Location = new Point(107, 184);
            btn_AddShiftToEmployee.Name = "btn_AddShiftToEmployee";
            btn_AddShiftToEmployee.Size = new Size(145, 51);
            btn_AddShiftToEmployee.TabIndex = 9;
            btn_AddShiftToEmployee.Text = "Add Shift";
            btn_AddShiftToEmployee.UseVisualStyleBackColor = true;
            btn_AddShiftToEmployee.Click += btn_AddShiftToEmployee_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel2.Location = new Point(375, 0);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(671, 620);
            panel2.TabIndex = 6;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(671, 620);
            dataGridView1.TabIndex = 5;
            // 
            // domainUpDownShiftType
            // 
            domainUpDownShiftType.Location = new Point(141, 71);
            domainUpDownShiftType.Name = "domainUpDownShiftType";
            domainUpDownShiftType.Size = new Size(220, 27);
            domainUpDownShiftType.TabIndex = 17;
            domainUpDownShiftType.Text = "Shift Time";
            // 
            // UC_ShiftList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2, 1, 2, 1);
            Name = "UC_ShiftList";
            Size = new Size(1046, 620);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Panel panel1;
        private Label label3;
        private Label label2;
        private Button btn_ViewEmployeeShifts;
        private Button btn_AddShiftToEmployee;
        private Panel panel2;
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private DataGridView dataGridView1;
        private Label label4;
        private DomainUpDown domainUpDownShiftType;
    }
}
