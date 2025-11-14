namespace MediaBazar
{
    partial class CalendarForm2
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
            btnnext = new Button();
            btnPrevious = new Button();
            lblSunday = new Label();
            lblMonday = new Label();
            lblWednesday = new Label();
            lblTuesday = new Label();
            lblFriday = new Label();
            lblThursday = new Label();
            lblSaturday = new Label();
            daycontainter = new FlowLayoutPanel();
            lblMonthYear = new Label();
            comboBox1 = new ComboBox();
            btnViewShiftDP = new Button();
            btnViewAllShifts = new Button();
            SuspendLayout();
            // 
            // btnnext
            // 
            btnnext.Location = new Point(1014, 796);
            btnnext.Name = "btnnext";
            btnnext.Size = new Size(69, 24);
            btnnext.TabIndex = 1;
            btnnext.Text = "Next";
            btnnext.UseVisualStyleBackColor = true;
            btnnext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(927, 796);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(69, 24);
            btnPrevious.TabIndex = 2;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // lblSunday
            // 
            lblSunday.AutoSize = true;
            lblSunday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSunday.Location = new Point(60, 89);
            lblSunday.Name = "lblSunday";
            lblSunday.Size = new Size(62, 21);
            lblSunday.TabIndex = 3;
            lblSunday.Text = "Sunday";
            // 
            // lblMonday
            // 
            lblMonday.AutoSize = true;
            lblMonday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonday.Location = new Point(204, 89);
            lblMonday.Name = "lblMonday";
            lblMonday.Size = new Size(67, 21);
            lblMonday.TabIndex = 4;
            lblMonday.Text = "Monday";
            // 
            // lblWednesday
            // 
            lblWednesday.AutoSize = true;
            lblWednesday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWednesday.Location = new Point(508, 89);
            lblWednesday.Name = "lblWednesday";
            lblWednesday.Size = new Size(90, 21);
            lblWednesday.TabIndex = 6;
            lblWednesday.Text = "Wednesday";
            // 
            // lblTuesday
            // 
            lblTuesday.AutoSize = true;
            lblTuesday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTuesday.Location = new Point(354, 89);
            lblTuesday.Name = "lblTuesday";
            lblTuesday.Size = new Size(67, 21);
            lblTuesday.TabIndex = 5;
            lblTuesday.Text = "Tuesday";
            // 
            // lblFriday
            // 
            lblFriday.AutoSize = true;
            lblFriday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFriday.Location = new Point(826, 89);
            lblFriday.Name = "lblFriday";
            lblFriday.Size = new Size(53, 21);
            lblFriday.TabIndex = 8;
            lblFriday.Text = "Friday";
            // 
            // lblThursday
            // 
            lblThursday.AutoSize = true;
            lblThursday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblThursday.Location = new Point(664, 89);
            lblThursday.Name = "lblThursday";
            lblThursday.Size = new Size(74, 21);
            lblThursday.TabIndex = 7;
            lblThursday.Text = "Thursday";
            // 
            // lblSaturday
            // 
            lblSaturday.AutoSize = true;
            lblSaturday.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSaturday.Location = new Point(966, 89);
            lblSaturday.Name = "lblSaturday";
            lblSaturday.Size = new Size(72, 21);
            lblSaturday.TabIndex = 9;
            lblSaturday.Text = "Saturday";
            // 
            // daycontainter
            // 
            daycontainter.Location = new Point(12, 132);
            daycontainter.Name = "daycontainter";
            daycontainter.Size = new Size(1071, 637);
            daycontainter.TabIndex = 0;
            // 
            // lblMonthYear
            // 
            lblMonthYear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonthYear.Location = new Point(250, 9);
            lblMonthYear.Name = "lblMonthYear";
            lblMonthYear.Size = new Size(607, 46);
            lblMonthYear.TabIndex = 10;
            lblMonthYear.Text = "MONTH YEAR";
            lblMonthYear.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.DisplayMember = "Name";
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 796);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 11;
            // 
            // btnViewShiftDP
            // 
            btnViewShiftDP.Location = new Point(147, 796);
            btnViewShiftDP.Name = "btnViewShiftDP";
            btnViewShiftDP.Size = new Size(124, 24);
            btnViewShiftDP.TabIndex = 12;
            btnViewShiftDP.Text = "View Shifts";
            btnViewShiftDP.UseVisualStyleBackColor = true;
            btnViewShiftDP.Click += btnViewShiftDP_Click;
            // 
            // btnViewAllShifts
            // 
            btnViewAllShifts.Location = new Point(277, 796);
            btnViewAllShifts.Name = "btnViewAllShifts";
            btnViewAllShifts.Size = new Size(124, 24);
            btnViewAllShifts.TabIndex = 13;
            btnViewAllShifts.Text = "View All Shifts";
            btnViewAllShifts.UseVisualStyleBackColor = true;
            btnViewAllShifts.Click += btnViewAllShifts_Click;
            // 
            // CalendarForm2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1109, 846);
            Controls.Add(btnViewAllShifts);
            Controls.Add(btnViewShiftDP);
            Controls.Add(comboBox1);
            Controls.Add(lblMonthYear);
            Controls.Add(lblSaturday);
            Controls.Add(lblFriday);
            Controls.Add(lblThursday);
            Controls.Add(lblWednesday);
            Controls.Add(lblTuesday);
            Controls.Add(lblMonday);
            Controls.Add(lblSunday);
            Controls.Add(btnPrevious);
            Controls.Add(btnnext);
            Controls.Add(daycontainter);
            Name = "CalendarForm2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calendar";
            Load += Calendar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnnext;
        private Button btnPrevious;
        private Label lblSunday;
        private Label lblMonday;
        private Label lblWednesday;
        private Label lblTuesday;
        private Label lblFriday;
        private Label lblThursday;
        private Label lblSaturday;
        private FlowLayoutPanel daycontainter;
        private Label lblMonthYear;
        private ComboBox comboBox1;
        private Button btnViewShiftDP;
        private Button btnViewAllShifts;

        // Add this list as a field


    }
}