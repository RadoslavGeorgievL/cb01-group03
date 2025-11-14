namespace MediaBazar
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btn_CloseApplication = new Button();
            label3 = new Label();
            panel2 = new Panel();
            btn_Login = new Button();
            tb_Password = new TextBox();
            tb_Username = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel3 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Controls.Add(btn_CloseApplication);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(640, 111);
            panel1.TabIndex = 0;
            // 
            // btn_CloseApplication
            // 
            btn_CloseApplication.BackColor = Color.White;
            btn_CloseApplication.Cursor = Cursors.Hand;
            btn_CloseApplication.FlatStyle = FlatStyle.Flat;
            btn_CloseApplication.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_CloseApplication.Location = new Point(596, 5);
            btn_CloseApplication.Margin = new Padding(2, 1, 2, 1);
            btn_CloseApplication.Name = "btn_CloseApplication";
            btn_CloseApplication.Size = new Size(37, 21);
            btn_CloseApplication.TabIndex = 5;
            btn_CloseApplication.Text = "X";
            btn_CloseApplication.UseVisualStyleBackColor = false;
            btn_CloseApplication.Click += btn_CloseApplication_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(168, 28);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(305, 55);
            label3.TabIndex = 1;
            label3.Text = "Media Bazar";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(btn_Login);
            panel2.Controls.Add(tb_Password);
            panel2.Controls.Add(tb_Username);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(165, 63);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(311, 230);
            panel2.TabIndex = 1;
            // 
            // btn_Login
            // 
            btn_Login.BackColor = Color.Gainsboro;
            btn_Login.Cursor = Cursors.Hand;
            btn_Login.FlatStyle = FlatStyle.Flat;
            btn_Login.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Login.Location = new Point(100, 180);
            btn_Login.Margin = new Padding(2, 1, 2, 1);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(111, 35);
            btn_Login.TabIndex = 4;
            btn_Login.Text = "Login";
            btn_Login.UseVisualStyleBackColor = false;
            btn_Login.Click += btn_Login_Click;
            // 
            // tb_Password
            // 
            tb_Password.BorderStyle = BorderStyle.FixedSingle;
            tb_Password.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb_Password.Location = new Point(69, 134);
            tb_Password.Margin = new Padding(2, 1, 2, 1);
            tb_Password.Name = "tb_Password";
            tb_Password.Size = new Size(175, 26);
            tb_Password.TabIndex = 3;
            // 
            // tb_Username
            // 
            tb_Username.BorderStyle = BorderStyle.FixedSingle;
            tb_Username.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb_Username.Location = new Point(69, 61);
            tb_Username.Margin = new Padding(2, 1, 2, 1);
            tb_Username.Name = "tb_Username";
            tb_Username.Size = new Size(175, 26);
            tb_Username.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(69, 113);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(97, 24);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(69, 40);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(102, 24);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // panel3
            // 
            panel3.Controls.Add(panel2);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 111);
            panel3.Margin = new Padding(2, 1, 2, 1);
            panel3.Name = "panel3";
            panel3.Size = new Size(640, 358);
            panel3.TabIndex = 1;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(640, 469);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2, 1, 2, 1);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Button btn_Login;
        private TextBox tb_Password;
        private TextBox tb_Username;
        private Label label3;
        private Panel panel3;
        private Button btn_CloseApplication;
    }
}
