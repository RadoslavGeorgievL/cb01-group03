using EntityClasses;
using LogicLayer;

namespace MediaBazar.UserControls.ViewContractsUC
{
    public partial class UC_ViewContracts : UserControl
    {
        private EmployeeManager manager;

        public UC_ViewContracts(EmployeeManager manager)
        {
            InitializeComponent();
            this.manager = manager;


            //string displayString = "";
            //foreach (var employee in manager.GetEmployees())
            //{
            //    displayString += $"{AddContract(employee)}\n";
            //}
            //lb_DisplayInfo.Text = displayString;
        }

        //public string AddContract(Employee employee)
        //{
        //    string output = $"{employee.UserName}:\n\n";
        //    if (employee.GetContract().Length == 0)
        //    {
        //        return $"{output}Has no contracts yet.\n" +
        //            $"=====================";
        //    }
        //    foreach (var item in employee.GetContract())
        //    {
        //        output += $"{item.GetInfo()}\n\n";
        //    }
        //    return $"{output}\n" +
        //        $"=====================";
        //}

        private void btn_Search_Click(object sender, EventArgs e)
        {

            int employeeId = Convert.ToInt32(textBox1.Text);
            IEnumerable<Contract> contracts = manager.GetContractsByEmployeeId(employeeId);

            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ColumnContractId", "Contract ID");
            dataGridView1.Columns.Add("ColumnSalary", "Salary");
            dataGridView1.Columns.Add("ColumnStartDate", "Start Date");
            dataGridView1.Columns.Add("ColumnEndDate", "End Date");
            dataGridView1.Columns.Add("ColumnReasonEnd", "Reason for End");

            foreach (var contract in contracts)
            {
                dataGridView1.Rows.Add(contract.Id, contract.Salary, contract.StartDate, contract.entDate, contract.Reason);
            }


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
