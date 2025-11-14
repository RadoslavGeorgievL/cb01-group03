namespace MediaBazar.Forms.ProductContols
{
    partial class View_products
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
            datagrid_DisplayAllProducts = new DataGridView();
            pidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            modelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            brandDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            desDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hightDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            weightDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            depthDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            stockDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productsBindingSource = new BindingSource(components);
            bt_dellProduct = new Button();
            bt_surch = new Button();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)datagrid_DisplayAllProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productsBindingSource).BeginInit();
            SuspendLayout();
            // 
            // datagrid_DisplayAllProducts
            // 
            datagrid_DisplayAllProducts.AllowUserToAddRows = false;
            datagrid_DisplayAllProducts.AllowUserToDeleteRows = false;
            datagrid_DisplayAllProducts.AutoGenerateColumns = false;
            datagrid_DisplayAllProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagrid_DisplayAllProducts.Columns.AddRange(new DataGridViewColumn[] { pidDataGridViewTextBoxColumn, modelDataGridViewTextBoxColumn, brandDataGridViewTextBoxColumn, priceDataGridViewTextBoxColumn, desDataGridViewTextBoxColumn, hightDataGridViewTextBoxColumn, weightDataGridViewTextBoxColumn, depthDataGridViewTextBoxColumn, categoryDataGridViewTextBoxColumn, stockDataGridViewTextBoxColumn });
            datagrid_DisplayAllProducts.DataSource = productsBindingSource;
            datagrid_DisplayAllProducts.Location = new Point(0, 0);
            datagrid_DisplayAllProducts.Margin = new Padding(2, 1, 2, 1);
            datagrid_DisplayAllProducts.Name = "datagrid_DisplayAllProducts";
            datagrid_DisplayAllProducts.RowHeadersWidth = 82;
            datagrid_DisplayAllProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datagrid_DisplayAllProducts.Size = new Size(1078, 450);
            datagrid_DisplayAllProducts.TabIndex = 1;
            datagrid_DisplayAllProducts.CellContentClick += datagrid_DisplayAllProducts_CellContentClick;
            datagrid_DisplayAllProducts.CellContentDoubleClick += datagrid_DisplayAllProducts_CellContentDoubleClick;
            // 
            // pidDataGridViewTextBoxColumn
            // 
            pidDataGridViewTextBoxColumn.DataPropertyName = "Pid";
            pidDataGridViewTextBoxColumn.HeaderText = "Pid";
            pidDataGridViewTextBoxColumn.Name = "pidDataGridViewTextBoxColumn";
            pidDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // modelDataGridViewTextBoxColumn
            // 
            modelDataGridViewTextBoxColumn.DataPropertyName = "Model";
            modelDataGridViewTextBoxColumn.HeaderText = "Model";
            modelDataGridViewTextBoxColumn.Name = "modelDataGridViewTextBoxColumn";
            modelDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // brandDataGridViewTextBoxColumn
            // 
            brandDataGridViewTextBoxColumn.DataPropertyName = "Brand";
            brandDataGridViewTextBoxColumn.HeaderText = "Brand";
            brandDataGridViewTextBoxColumn.Name = "brandDataGridViewTextBoxColumn";
            brandDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // priceDataGridViewTextBoxColumn
            // 
            priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            priceDataGridViewTextBoxColumn.HeaderText = "Price";
            priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            priceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // desDataGridViewTextBoxColumn
            // 
            desDataGridViewTextBoxColumn.DataPropertyName = "Des";
            desDataGridViewTextBoxColumn.HeaderText = "Des";
            desDataGridViewTextBoxColumn.Name = "desDataGridViewTextBoxColumn";
            desDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // hightDataGridViewTextBoxColumn
            // 
            hightDataGridViewTextBoxColumn.DataPropertyName = "Hight";
            hightDataGridViewTextBoxColumn.HeaderText = "Hight";
            hightDataGridViewTextBoxColumn.Name = "hightDataGridViewTextBoxColumn";
            hightDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // weightDataGridViewTextBoxColumn
            // 
            weightDataGridViewTextBoxColumn.DataPropertyName = "Weight";
            weightDataGridViewTextBoxColumn.HeaderText = "Weight";
            weightDataGridViewTextBoxColumn.Name = "weightDataGridViewTextBoxColumn";
            weightDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // depthDataGridViewTextBoxColumn
            // 
            depthDataGridViewTextBoxColumn.DataPropertyName = "Depth";
            depthDataGridViewTextBoxColumn.HeaderText = "Depth";
            depthDataGridViewTextBoxColumn.Name = "depthDataGridViewTextBoxColumn";
            depthDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // categoryDataGridViewTextBoxColumn
            // 
            categoryDataGridViewTextBoxColumn.DataPropertyName = "Category";
            categoryDataGridViewTextBoxColumn.HeaderText = "Category";
            categoryDataGridViewTextBoxColumn.Name = "categoryDataGridViewTextBoxColumn";
            categoryDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // stockDataGridViewTextBoxColumn
            // 
            stockDataGridViewTextBoxColumn.DataPropertyName = "Stock";
            stockDataGridViewTextBoxColumn.HeaderText = "Stock";
            stockDataGridViewTextBoxColumn.Name = "stockDataGridViewTextBoxColumn";
            stockDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // productsBindingSource
            // 
            productsBindingSource.DataSource = typeof(EntityClasses.Products);
            // 
            // bt_dellProduct
            // 
            bt_dellProduct.BackColor = Color.FromArgb(192, 255, 192);
            bt_dellProduct.FlatStyle = FlatStyle.Flat;
            bt_dellProduct.Font = new Font("Microsoft Sans Serif", 9.75F);
            bt_dellProduct.Location = new Point(980, 407);
            bt_dellProduct.Name = "bt_dellProduct";
            bt_dellProduct.Size = new Size(98, 43);
            bt_dellProduct.TabIndex = 2;
            bt_dellProduct.Text = "Remove";
            bt_dellProduct.UseVisualStyleBackColor = false;
            bt_dellProduct.Click += bt_dellProduct_Click;
            // 
            // bt_surch
            // 
            bt_surch.BackColor = Color.FromArgb(192, 255, 192);
            bt_surch.FlatStyle = FlatStyle.Flat;
            bt_surch.Font = new Font("Microsoft Sans Serif", 9.75F);
            bt_surch.Location = new Point(0, 407);
            bt_surch.Name = "bt_surch";
            bt_surch.Size = new Size(113, 43);
            bt_surch.TabIndex = 3;
            bt_surch.Text = "search ";
            bt_surch.UseVisualStyleBackColor = false;
            bt_surch.Click += bt_surch_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "All", "Home", "Outside", "Bathroom" });
            comboBox1.Location = new Point(0, 387);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(113, 23);
            comboBox1.TabIndex = 4;
            // 
            // View_products
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 450);
            Controls.Add(comboBox1);
            Controls.Add(bt_surch);
            Controls.Add(bt_dellProduct);
            Controls.Add(datagrid_DisplayAllProducts);
            Name = "View_products";
            Text = "View_products";
            ((System.ComponentModel.ISupportInitialize)datagrid_DisplayAllProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)productsBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView datagrid_DisplayAllProducts;
        private Button bt_dellProduct;
        private Button bt_surch;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn strockDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn pidDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn modelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brandDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn desDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hightDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn weightDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn depthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn categoryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn stockDataGridViewTextBoxColumn;
        private BindingSource productsBindingSource;
    }
}