using LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MediaBazar.Forms
{
    public partial class Statistics : Form
    {
        private DepartmentManager departmentManager;
        private ProductManager productManager;

        public Statistics()
        {
            InitializeComponent();
            departmentManager = new DepartmentManager();
            productManager = new ProductManager();
            LoadEmployeeStatistics();
            LoadProductStockChart();
        }

        private void LoadEmployeeStatistics()
        {
            Dictionary<string, int> employeeStatistics = departmentManager.GetEmployeeCountPerDepartment();

            // Clear existing data
            chart1.Series.Clear();

            // Create a new series and set its chart type to Pie
            Series series = new Series
            {
                Name = "EmployeeDistribution",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Pie
            };

            // Add data points to the series
            foreach (var kvp in employeeStatistics)
            {
                DataPoint point = new DataPoint
                {
                    AxisLabel = kvp.Key,
                    YValues = new double[] { kvp.Value },
                    Label = $"{kvp.Key} ({kvp.Value})"
                };
                series.Points.Add(point);
            }

            // Add series to the chart
            chart1.Series.Add(series);

            // Set chart title and legend
            chart1.Titles.Clear();
            chart1.Titles.Add("Employee Distribution per Department");
            chart1.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);

            chart1.Legends[0].Enabled = true;
            chart1.Legends[0].Docking = Docking.Bottom;
            chart1.Legends[0].Font = new Font("Arial", 10, FontStyle.Regular);

            // Customize series appearance
            series["PieLabelStyle"] = "Outside";
            series.BorderWidth = 1;
            series.BorderColor = Color.FromArgb(255, 255, 255);
            series.Font = new Font("Arial", 10, FontStyle.Regular);
            series.LabelForeColor = Color.Black;

            // Refresh chart
            chart1.Invalidate();
        }

       private void LoadProductStockChart()
        {
            Dictionary<string, int> productStock = productManager.GetProductStock();

            // Debugging output
            Console.WriteLine("Loading Product Stock Chart with the following data:");
            foreach (var kvp in productStock)
            {
                Console.WriteLine($"Product: {kvp.Key}, Stock: {kvp.Value}");
            }

            // Clear existing data
            chart2.Series.Clear();
            chart2.Titles.Clear();
            chart2.ChartAreas.Clear();
            chart2.Legends.Clear();

            // Create a new chart area
            ChartArea chartArea = new ChartArea();
            chart2.ChartAreas.Add(chartArea);

            // Create a new series and set its chart type to Column (vertical bars)
            Series series = new Series
            {
                Name = "ProductStock",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Int32
            };

            // Index to keep track of the position on the X-axis
            int index = 0;

            // Add data points to the series
            foreach (var kvp in productStock)
            {
                DataPoint point = new DataPoint
                {
                    AxisLabel = kvp.Key, // Use product name as axis label
                    YValues = new double[] { kvp.Value }, // Value of the product stock
                    Label = $"{kvp.Value}" // Display value as label
                };

                // Explicitly set the X value to the index
                point.SetValueXY(index++, kvp.Value);

                // Add each data point to the series
                series.Points.Add(point);
            }

            // Add the series to the chart
            chart2.Series.Add(series);

            // Set chart title
            chart2.Titles.Add("Product Stock");
            chart2.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);

            // Add legend
            Legend legend = new Legend();
            chart2.Legends.Add(legend);
            chart2.Legends[0].Enabled = true;
            chart2.Legends[0].Docking = Docking.Bottom;
            chart2.Legends[0].Font = new Font("Arial", 10, FontStyle.Regular);

            // Customize the axis
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.Angle = -45; // Rotate labels for better readability
            chartArea.AxisX.LabelStyle.Font = new Font("Arial", 10, FontStyle.Regular);
            chartArea.AxisX.MajorGrid.Enabled = false; // Disable major grid lines
            chartArea.AxisX.MinorGrid.Enabled = false; // Disable minor grid lines

            chartArea.AxisY.LabelStyle.Font = new Font("Arial", 10, FontStyle.Regular);
            chartArea.AxisY.Title = "Stock Quantity";
            chartArea.AxisY.TitleFont = new Font("Arial", 12, FontStyle.Bold);
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray; // Optional: Customize Y-axis grid lines

            // Adjust chart area margins to ensure labels are fully visible
            chartArea.InnerPlotPosition = new ElementPosition(10, 10, 80, 80);

            // Refresh chart
            chart2.Invalidate();
        }

    }
}
