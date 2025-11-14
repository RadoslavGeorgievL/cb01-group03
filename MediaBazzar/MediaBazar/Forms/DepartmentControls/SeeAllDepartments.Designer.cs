namespace MediaBazar.Forms.DepartmentControls
{
    partial class SeeAllDepartments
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
            components = new System.ComponentModel.Container();
            bt_dellProduct = new Button();
            datagrid_DisplayAllProducts = new DataGridView();
            departmentBindingSource = new BindingSource(components);
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)datagrid_DisplayAllProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)departmentBindingSource).BeginInit();
            SuspendLayout();
            // 
            // bt_dellProduct
            // 
            bt_dellProduct.BackColor = Color.FromArgb(192, 255, 192);
            bt_dellProduct.FlatStyle = FlatStyle.Flat;
            bt_dellProduct.Font = new Font("Microsoft Sans Serif", 9.75F);
            bt_dellProduct.Location = new Point(185, 407);
            bt_dellProduct.Name = "bt_dellProduct";
            bt_dellProduct.Size = new Size(98, 43);
            bt_dellProduct.TabIndex = 4;
            bt_dellProduct.Text = "Remove";
            bt_dellProduct.UseVisualStyleBackColor = false;
            bt_dellProduct.Click += bt_dellProduct_Click;
            // 
            // datagrid_DisplayAllProducts
            // 
            datagrid_DisplayAllProducts.AllowUserToAddRows = false;
            datagrid_DisplayAllProducts.AllowUserToDeleteRows = false;
            datagrid_DisplayAllProducts.AutoGenerateColumns = false;
            datagrid_DisplayAllProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagrid_DisplayAllProducts.Columns.AddRange(new DataGridViewColumn[] { nameDataGridViewTextBoxColumn });
            datagrid_DisplayAllProducts.DataSource = departmentBindingSource;
            datagrid_DisplayAllProducts.Location = new Point(-3, 0);
            datagrid_DisplayAllProducts.Margin = new Padding(2, 1, 2, 1);
            datagrid_DisplayAllProducts.Name = "datagrid_DisplayAllProducts";
            datagrid_DisplayAllProducts.RowHeadersWidth = 82;
            datagrid_DisplayAllProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datagrid_DisplayAllProducts.Size = new Size(286, 450);
            datagrid_DisplayAllProducts.TabIndex = 3;
            datagrid_DisplayAllProducts.CellContentClick += datagrid_DisplayAllProducts_CellContentClick;
            datagrid_DisplayAllProducts.CellMouseDoubleClick += datagrid_DisplayAllProducts_CellMouseDoubleClick;
            // 
            // departmentBindingSource
            // 
            departmentBindingSource.DataSource = typeof(EntityClasses.Department);
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // SeeAllDepartments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(286, 450);
            Controls.Add(bt_dellProduct);
            Controls.Add(datagrid_DisplayAllProducts);
            Name = "SeeAllDepartments";
            Text = "SeeAllDepartments";
            Load += SeeAllDepartments_Load;
            ((System.ComponentModel.ISupportInitialize)datagrid_DisplayAllProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)departmentBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button bt_dellProduct;
        private DataGridView datagrid_DisplayAllProducts;
        private BindingSource departmentBindingSource;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
    }
}