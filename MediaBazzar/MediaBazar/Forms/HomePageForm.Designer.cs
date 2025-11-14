namespace MediaBazar.Forms
{
    partial class HomePageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePageForm));
            panel_Header = new Panel();
            btn_LogOut = new Button();
            panel_DisplayLogo = new Panel();
            label1 = new Label();
            panel_NavBar = new Panel();
            bt_Deparment = new Button();
            btnOverAllCalender = new Button();
            button1 = new Button();
            btn_ViewAllContracts = new Button();
            button_ShiftList = new Button();
            button_EmployeeList = new Button();
            button_AddEmployee = new Button();
            button_Home = new Button();
            panel_MainContent = new Panel();
            btnStats = new Button();
            panel_Header.SuspendLayout();
            panel_NavBar.SuspendLayout();
            SuspendLayout();
            // 
            // panel_Header
            // 
            panel_Header.BackColor = Color.Crimson;
            panel_Header.Controls.Add(btn_LogOut);
            panel_Header.Controls.Add(panel_DisplayLogo);
            panel_Header.Controls.Add(label1);
            panel_Header.Dock = DockStyle.Top;
            panel_Header.Location = new Point(0, 0);
            panel_Header.Margin = new Padding(2, 1, 2, 1);
            panel_Header.Name = "panel_Header";
            panel_Header.Size = new Size(1109, 65);
            panel_Header.TabIndex = 0;
            // 
            // btn_LogOut
            // 
            btn_LogOut.BackColor = Color.FromArgb(224, 224, 224);
            btn_LogOut.Cursor = Cursors.Hand;
            btn_LogOut.FlatStyle = FlatStyle.Flat;
            btn_LogOut.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_LogOut.Location = new Point(938, 2);
            btn_LogOut.Margin = new Padding(2, 1, 2, 1);
            btn_LogOut.Name = "btn_LogOut";
            btn_LogOut.Size = new Size(81, 43);
            btn_LogOut.TabIndex = 0;
            btn_LogOut.Text = "Log out";
            btn_LogOut.UseVisualStyleBackColor = false;
            btn_LogOut.Click += btn_LogOut_Click;
            // 
            // panel_DisplayLogo
            // 
            panel_DisplayLogo.BackgroundImage = (Image)resources.GetObject("panel_DisplayLogo.BackgroundImage");
            panel_DisplayLogo.BackgroundImageLayout = ImageLayout.Zoom;
            panel_DisplayLogo.Dock = DockStyle.Left;
            panel_DisplayLogo.Location = new Point(0, 0);
            panel_DisplayLogo.Margin = new Padding(2, 1, 2, 1);
            panel_DisplayLogo.Name = "panel_DisplayLogo";
            panel_DisplayLogo.Size = new Size(88, 65);
            panel_DisplayLogo.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(92, 19);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(145, 26);
            label1.TabIndex = 2;
            label1.Text = "Media Bazar";
            // 
            // panel_NavBar
            // 
            panel_NavBar.BackColor = Color.LightGray;
            panel_NavBar.Controls.Add(btnStats);
            panel_NavBar.Controls.Add(bt_Deparment);
            panel_NavBar.Controls.Add(btnOverAllCalender);
            panel_NavBar.Controls.Add(button1);
            panel_NavBar.Controls.Add(btn_ViewAllContracts);
            panel_NavBar.Controls.Add(button_ShiftList);
            panel_NavBar.Controls.Add(button_EmployeeList);
            panel_NavBar.Controls.Add(button_AddEmployee);
            panel_NavBar.Controls.Add(button_Home);
            panel_NavBar.Dock = DockStyle.Top;
            panel_NavBar.Location = new Point(0, 65);
            panel_NavBar.Name = "panel_NavBar";
            panel_NavBar.Size = new Size(1109, 53);
            panel_NavBar.TabIndex = 0;
            panel_NavBar.Paint += panel_NavBar_Paint;
            // 
            // bt_Deparment
            // 
            bt_Deparment.BackColor = Color.FromArgb(255, 192, 192);
            bt_Deparment.Cursor = Cursors.Hand;
            bt_Deparment.Dock = DockStyle.Left;
            bt_Deparment.FlatStyle = FlatStyle.Flat;
            bt_Deparment.Font = new Font("Microsoft Sans Serif", 14.25F);
            bt_Deparment.Location = new Point(822, 0);
            bt_Deparment.Name = "bt_Deparment";
            bt_Deparment.Size = new Size(128, 53);
            bt_Deparment.TabIndex = 6;
            bt_Deparment.Text = "Department";
            bt_Deparment.UseVisualStyleBackColor = false;
            bt_Deparment.Click += bt_Deparment_Click;
            // 
            // btnOverAllCalender
            // 
            btnOverAllCalender.Location = new Point(951, 0);
            btnOverAllCalender.Margin = new Padding(3, 2, 3, 2);
            btnOverAllCalender.Name = "btnOverAllCalender";
            btnOverAllCalender.Size = new Size(85, 53);
            btnOverAllCalender.TabIndex = 5;
            btnOverAllCalender.Text = "button2";
            btnOverAllCalender.UseVisualStyleBackColor = true;
            btnOverAllCalender.Click += btnOverAllCalender_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 192, 192);
            button1.Cursor = Cursors.Hand;
            button1.Dock = DockStyle.Left;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Microsoft Sans Serif", 14.25F);
            button1.Location = new Point(694, 0);
            button1.Name = "button1";
            button1.Size = new Size(128, 53);
            button1.TabIndex = 0;
            button1.Text = "Products";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btn_ViewAllContracts
            // 
            btn_ViewAllContracts.BackColor = Color.FromArgb(255, 192, 192);
            btn_ViewAllContracts.Cursor = Cursors.Hand;
            btn_ViewAllContracts.Dock = DockStyle.Left;
            btn_ViewAllContracts.FlatStyle = FlatStyle.Flat;
            btn_ViewAllContracts.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ViewAllContracts.Location = new Point(545, 0);
            btn_ViewAllContracts.Name = "btn_ViewAllContracts";
            btn_ViewAllContracts.Size = new Size(149, 53);
            btn_ViewAllContracts.TabIndex = 4;
            btn_ViewAllContracts.Text = "View Contracts";
            btn_ViewAllContracts.UseVisualStyleBackColor = false;
            btn_ViewAllContracts.Click += btn_ViewAllContracts_Click;
            // 
            // button_ShiftList
            // 
            button_ShiftList.BackColor = Color.FromArgb(255, 192, 192);
            button_ShiftList.Cursor = Cursors.Hand;
            button_ShiftList.Dock = DockStyle.Left;
            button_ShiftList.FlatStyle = FlatStyle.Flat;
            button_ShiftList.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_ShiftList.Location = new Point(410, 0);
            button_ShiftList.Name = "button_ShiftList";
            button_ShiftList.Size = new Size(135, 53);
            button_ShiftList.TabIndex = 3;
            button_ShiftList.Text = " Shift list";
            button_ShiftList.UseVisualStyleBackColor = false;
            button_ShiftList.Click += button_ShiftList_Click;
            // 
            // button_EmployeeList
            // 
            button_EmployeeList.BackColor = Color.FromArgb(255, 192, 192);
            button_EmployeeList.Cursor = Cursors.Hand;
            button_EmployeeList.Dock = DockStyle.Left;
            button_EmployeeList.FlatStyle = FlatStyle.Flat;
            button_EmployeeList.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_EmployeeList.Location = new Point(281, 0);
            button_EmployeeList.Name = "button_EmployeeList";
            button_EmployeeList.Size = new Size(129, 53);
            button_EmployeeList.TabIndex = 2;
            button_EmployeeList.Text = " Employee list";
            button_EmployeeList.UseVisualStyleBackColor = false;
            button_EmployeeList.Click += button_EmployeeList_Click;
            // 
            // button_AddEmployee
            // 
            button_AddEmployee.BackColor = Color.FromArgb(255, 192, 192);
            button_AddEmployee.Cursor = Cursors.Hand;
            button_AddEmployee.Dock = DockStyle.Left;
            button_AddEmployee.FlatStyle = FlatStyle.Flat;
            button_AddEmployee.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_AddEmployee.Location = new Point(132, 0);
            button_AddEmployee.Name = "button_AddEmployee";
            button_AddEmployee.Size = new Size(149, 53);
            button_AddEmployee.TabIndex = 1;
            button_AddEmployee.Text = " Add employee";
            button_AddEmployee.UseVisualStyleBackColor = false;
            button_AddEmployee.Click += button_AddEmployee_Click;
            // 
            // button_Home
            // 
            button_Home.BackColor = Color.FromArgb(255, 192, 192);
            button_Home.Cursor = Cursors.Hand;
            button_Home.Dock = DockStyle.Left;
            button_Home.FlatStyle = FlatStyle.Flat;
            button_Home.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_Home.Location = new Point(0, 0);
            button_Home.Name = "button_Home";
            button_Home.Size = new Size(132, 53);
            button_Home.TabIndex = 0;
            button_Home.Text = "Home";
            button_Home.UseVisualStyleBackColor = false;
            button_Home.Click += button_Home_Click;
            // 
            // panel_MainContent
            // 
            panel_MainContent.Dock = DockStyle.Fill;
            panel_MainContent.Location = new Point(0, 118);
            panel_MainContent.Name = "panel_MainContent";
            panel_MainContent.Size = new Size(1109, 398);
            panel_MainContent.TabIndex = 0;
            // 
            // btnStats
            // 
            btnStats.Location = new Point(1033, 0);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(76, 53);
            btnStats.TabIndex = 7;
            btnStats.Text = "Statistics";
            btnStats.UseVisualStyleBackColor = true;
            btnStats.Click += btnStats_Click;
            // 
            // HomePageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 516);
            Controls.Add(panel_MainContent);
            Controls.Add(panel_NavBar);
            Controls.Add(panel_Header);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2, 1, 2, 1);
            Name = "HomePageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HomePage";
            panel_Header.ResumeLayout(false);
            panel_Header.PerformLayout();
            panel_NavBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_Header;
        private Panel panel_DisplayLogo;
        private Label label1;
        private Panel panel_NavBar;
        private Button button_Home;
        private Panel panel_MainContent;
        private Button button_ShiftList;
        private Button button_EmployeeList;
        private Button button_AddEmployee;
        private Button btn_LogOut;
        private Button btn_ViewAllContracts;
        private Button button1;
        private Button btnOverAllCalender;
        private Button bt_Deparment;
        private Button btnStats;
    }
}