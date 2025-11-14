namespace MediaBazar.UserControls.EmployeeListUC
{
    partial class UC_EmployeeList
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
            components = new System.ComponentModel.Container();
            datagrid_DisplayAllEmployees = new DataGridView();
            employeeBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)datagrid_DisplayAllEmployees).BeginInit();
            ((System.ComponentModel.ISupportInitialize)employeeBindingSource).BeginInit();
            SuspendLayout();
            // 
            // datagrid_DisplayAllEmployees
            // 
            datagrid_DisplayAllEmployees.AllowUserToAddRows = false;
            datagrid_DisplayAllEmployees.AllowUserToDeleteRows = false;
            datagrid_DisplayAllEmployees.AutoGenerateColumns = false;
            datagrid_DisplayAllEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagrid_DisplayAllEmployees.DataSource = employeeBindingSource;
            datagrid_DisplayAllEmployees.Dock = DockStyle.Fill;
            datagrid_DisplayAllEmployees.Location = new Point(0, 0);
            datagrid_DisplayAllEmployees.Margin = new Padding(2, 1, 2, 1);
            datagrid_DisplayAllEmployees.Name = "datagrid_DisplayAllEmployees";
            datagrid_DisplayAllEmployees.RowHeadersWidth = 82;
            datagrid_DisplayAllEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datagrid_DisplayAllEmployees.Size = new Size(915, 465);
            datagrid_DisplayAllEmployees.TabIndex = 0;
            datagrid_DisplayAllEmployees.CellContentClick += datagrid_DisplayAllEmployees_CellContentClick;
            datagrid_DisplayAllEmployees.CellDoubleClick += datagrid_DisplayAllEmployees_CellDoubleClick;
            // 
            // employeeBindingSource
            // 
            employeeBindingSource.DataSource = typeof(EntityClasses.Employee);
            // 
            // UC_EmployeeList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(datagrid_DisplayAllEmployees);
            Name = "UC_EmployeeList";
            Size = new Size(915, 465);
            ((System.ComponentModel.ISupportInitialize)datagrid_DisplayAllEmployees).EndInit();
            ((System.ComponentModel.ISupportInitialize)employeeBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView datagrid_DisplayAllEmployees;
        private BindingSource employeeBindingSource;
        private DataGridViewTextBoxColumn userNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
    }
}
