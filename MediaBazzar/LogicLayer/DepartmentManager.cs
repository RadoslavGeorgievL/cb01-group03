using EntityClasses;
using Microsoft.Data.SqlClient;
using System.ComponentModel;

namespace LogicLayer
{
    public class DepartmentManager
    {
        private List<Department> departments;
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi523694_mediabazar;User Id=dbi523694_mediabazar;Password=112233;TrustServerCertificate=true;";


        public DepartmentManager()
        {
           
        }
        



        public List<Department> GetDepartments()
        {
            List<Department> departments = new List<Department>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Department";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int departmentId = reader.GetInt32(reader.GetOrdinal("department_id"));
                        string departmentName = reader.GetString(reader.GetOrdinal("name"));
                        Department department = new Department(departmentId, departmentName);
                        departments.Add(department);
                    }
                }
            }

            return departments;
        }
        public List<Role> GetRoles(int departmentId)
        {
            List<Role> roles = new List<Role>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT role_id, role_name FROM Role WHERE department_id = @departmentId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@departmentId", departmentId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int roleId = reader.GetInt32(reader.GetOrdinal("role_id"));
                        string roleName = reader.IsDBNull(reader.GetOrdinal("role_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("role_name"));
                        Role role = new Role(roleName, departmentId, roleId);
                        roles.Add(role);
                    }
                }
            }

            return roles;
        }
        public void UpdateEmployee(int employeeId, int roleId, int departmentId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Employee SET role_id = @role_id, department_id = @department_id " +
                               "WHERE id = @employee_id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employee_id", employeeId);
                command.Parameters.AddWithValue("@role_id", roleId);
                command.Parameters.AddWithValue("@department_id", departmentId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void AddContract(int employeeId, int salary, DateTime startDate, DateTime endDate, string reasonEnd)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Contract (employee_id,salary, start_date, end_date, reason_end) " +
                               "VALUES (@employee_id,@salary, @start_date, @end_date, @reason_end)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employee_id", employeeId);
                command.Parameters.AddWithValue("@salary", salary);
                command.Parameters.AddWithValue("@start_date", startDate);
                command.Parameters.AddWithValue("@end_date", endDate);
                command.Parameters.AddWithValue("@reason_end", reasonEnd);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }


      
        public void AddDepartment(string name)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Department (name) " +
                                "VALUES (@name)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void EditDepartment(string name, int department_id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Department
                                SET
                                name = @name
                                WHERE department_id = @department_id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@department_id", department_id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void DeleteDepartment(int Id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Department WHERE department_id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", Id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void AddRoleToDepartment(Department department, Role role)
        {
        }

        public List<Shift> GetShiftsByDepartmentId(int departmentId)
        {
            List<Shift> shifts = new List<Shift>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT s.Id AS ShiftID, s.shift_date AS ShiftDate, s.shift_type AS ShiftType, 
                                s.employeeid AS EmployeeID
                         FROM shift s
                         INNER JOIN employee e ON s.employeeid = e.id
                         INNER JOIN department d ON e.department_id = d.department_id
                         WHERE d.department_id = @departmentId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@departmentId", departmentId);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int shiftID = reader.GetInt32(reader.GetOrdinal("ShiftID"));
                    DateOnly shiftDate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ShiftDate")));
                    ShiftType shiftType = (ShiftType)Enum.Parse(typeof(ShiftType), reader.GetString(reader.GetOrdinal("ShiftType")), true);
                    int employeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID"));

                    Shift shift = new Shift(shiftDate, shiftType, shiftID, employeeID);
                    shifts.Add(shift);
                }
            }

            return shifts;
        }
        public Dictionary<string, int> GetEmployeeCountPerDepartment()
        {
            Dictionary<string, int> employeeCount = new Dictionary<string, int>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT d.name AS DepartmentName, COUNT(e.id) AS EmployeeCount
        FROM department d
        LEFT JOIN employee e ON d.department_id = e.department_id
        GROUP BY d.name";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string departmentName = reader.GetString(reader.GetOrdinal("DepartmentName"));
                        int count = reader.GetInt32(reader.GetOrdinal("EmployeeCount"));
                        employeeCount.Add(departmentName, count);
                    }
                }
            }

            return employeeCount;
        }

    }
}

