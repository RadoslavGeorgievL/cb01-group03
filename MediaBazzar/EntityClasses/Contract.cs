
namespace EntityClasses
{
    public class Contract
    {
        private int id;
        private int employeeid;
        private int  salary;
        private DateTime startDate;
        private DateTime endDate;
        private string reason;

        public Contract(int id, int employeeid, int salary, DateTime startDate, DateTime endDate, string reason)
        {
            this.id = id;
            this.employeeid = employeeid;
            this.salary = salary;
            this.startDate = startDate;
            this.endDate = endDate;
            this.reason = reason;
        }
        public int Id { get { return id; } }
        public int Employeeid { get { return employeeid; } }
        public int Salary { get { return salary; } }
        public DateTime StartDate { get { return startDate; } }
        public DateTime entDate { get { return endDate; } }
        public string Reason { get { return reason; } }


        //public Contract(Employee employee, Department department, DateTime startDate, DateTime endDate)
        //{
        //    this.employee = employee;
        //    this.department = department;
        //    this.startDate = startDate;
        //    this.endDate = endDate;
        //}
        //public Contract(Employee employee, Department department, DateTime startDate)
        //{
        //    this.employee = employee;
        //    this.department = department;
        //    this.startDate = startDate;
        //}

        //public void setEndDate(DateTime endDate)
        //{
        //    this.endDate = endDate;
        //}

        //public override string ToString()
        //{
        //    string endDateString = endDate == DateTime.MinValue ? "N/A" : endDate.ToShortDateString();
        //    return $"Contract Details:\n" +
        //        $"Employee: {employee.FirstName} {employee.LastName}\n" +
        //        $"Department: {department.Name}\n" +
        //        $"Start Date: {startDate.ToShortDateString()}\n" +
        //        $"End Date: {endDateString}";
        //}
    }
}
