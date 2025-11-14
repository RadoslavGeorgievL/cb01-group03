namespace MediaBazar.UserControls
{
    partial class UserControlDayWithShifts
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
            listBoxShifts = new ListBox();
            labeldate = new Label();
            SuspendLayout();
            // 
            // listBoxShifts
            // 
            listBoxShifts.FormattingEnabled = true;
            listBoxShifts.ItemHeight = 15;
            listBoxShifts.Location = new Point(3, 31);
            listBoxShifts.Name = "listBoxShifts";
            listBoxShifts.Size = new Size(140, 64);
            listBoxShifts.TabIndex = 0;
            // 
            // labeldate
            // 
            labeldate.AutoSize = true;
            labeldate.Location = new Point(56, 13);
            labeldate.Name = "labeldate";
            labeldate.Size = new Size(30, 15);
            labeldate.TabIndex = 1;
            labeldate.Text = "date";
            // 
            // UserControlDayWithShifts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labeldate);
            Controls.Add(listBoxShifts);
            Name = "UserControlDayWithShifts";
            Size = new Size(146, 93);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxShifts;
        private Label labeldate;
    }
}
