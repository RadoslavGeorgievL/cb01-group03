namespace MediaBazar.Forms
{
    partial class Statistics
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tabControl1 = new TabControl();
            Departments = new TabPage();
            Stock = new TabPage();
            chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            tabControl1.SuspendLayout();
            Departments.SuspendLayout();
            Stock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart2).BeginInit();
            SuspendLayout();
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(6, 6);
            chart1.Name = "chart1";
            chart1.Size = new Size(751, 374);
            chart1.TabIndex = 0;
            chart1.Text = "chart1";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Departments);
            tabControl1.Controls.Add(Stock);
            tabControl1.Location = new Point(14, 14);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(771, 430);
            tabControl1.TabIndex = 1;
            // 
            // Departments
            // 
            Departments.Controls.Add(chart1);
            Departments.Location = new Point(4, 24);
            Departments.Name = "Departments";
            Departments.Padding = new Padding(3);
            Departments.Size = new Size(763, 402);
            Departments.TabIndex = 0;
            Departments.Text = "Departments";
            Departments.UseVisualStyleBackColor = true;
            // 
            // Stock
            // 
            Stock.Controls.Add(chart2);
            Stock.Location = new Point(4, 24);
            Stock.Name = "Stock";
            Stock.Padding = new Padding(3);
            Stock.Size = new Size(763, 402);
            Stock.TabIndex = 1;
            Stock.Text = "Stock";
            Stock.UseVisualStyleBackColor = true;
            // 
            // chart2
            // 
            chartArea2.Name = "ChartArea2";
            chart2.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend2";
            chart2.Legends.Add(legend2);
            chart2.Location = new Point(3, 6);
            chart2.Name = "chart2";
            chart2.Size = new Size(754, 390);
            chart2.TabIndex = 0;
            chart2.Text = "chart2";
            // 
            // Statistics
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Statistics";
            Text = "Statistics";
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            tabControl1.ResumeLayout(false);
            Departments.ResumeLayout(false);
            Stock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart2).EndInit();
            ResumeLayout(false);
        }

        private TabControl tabControl1;
        private TabPage Departments;
        private TabPage Stock;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
    }
}
