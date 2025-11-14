using EntityClasses;
using Microsoft.Data.SqlClient;
using System.Net.Http;


namespace LogicLayer
{
    public class EmployeeManager
    {
        private Employee loggedInEmployee;

        private List<Employee> Employees;
        private List<Certificates> Certificates;
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi523694_mediabazar;User Id=dbi523694_mediabazar;Password=112233;TrustServerCertificate=true;";

        public Employee LoggedInEmployee
        {
            get { return loggedInEmployee; }
        }

        public EmployeeManager()
        {
            Employees = new List<Employee>();
            loggedInEmployee = null;
        }
        public void SetLoggedInEmployee(string eUsername, string ePassword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string querry = "SELECT * FROM Employee WHERE username = @eUsername AND password = @ePassword";
                using (SqlCommand cmd = new SqlCommand(querry, conn))
                {
                    cmd.Parameters.AddWithValue("@eUsername", eUsername);
                    cmd.Parameters.AddWithValue("@ePassword", ePassword);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id"));
                            string username = reader.GetString(reader.GetOrdinal("username"));
                            string email = reader.GetString(reader.GetOrdinal("email"));
                            string firstName = reader.GetString(reader.GetOrdinal("first_name"));
                            string lastName = reader.GetString(reader.GetOrdinal("last_name"));
                            int phoneNumber = reader.GetInt32(reader.GetOrdinal("number"));
                            int bsn = reader.GetInt32(reader.GetOrdinal("bsn"));
                            DateTime dateOfBirth = reader.GetDateTime(reader.GetOrdinal("date_birth"));
                            string address = reader.GetString(reader.GetOrdinal("addres"));
                            string password = reader.GetString(reader.GetOrdinal("password"));
                            string ec_name = reader.GetString(reader.GetOrdinal("ec_name"));
                            string ec_relationship = reader.GetString(reader.GetOrdinal("ec_relationship"));
                            int ec_number = reader.GetInt32(reader.GetOrdinal("ec_number"));

                            loggedInEmployee = new(id, username, email, firstName, lastName, phoneNumber, bsn, dateOfBirth, address, password, null, ec_name, ec_relationship, ec_number);

                        }
                    }
                }
                conn.Close();
            }
        }

        public bool AuthenticateUser(string username, string password)
        {
            bool isAuthenticated = false;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Employee WHERE username = @Username AND password = @Password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();

                    int count = (int)command.ExecuteScalar();

                    isAuthenticated = count > 0;
                }
            }

            return isAuthenticated;
        }

        public void AddEmployee(string username, string email, string firstName, string lastName, int phoneNumber, int bsn, DateTime dateOfBirth, string adress, string password, string ec_name,string ec_relationship, string eContactRelation, int ec_number)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Employee (username, email, first_name, last_name, number, bsn, date_birth, addres, password, ec_name, ec_relationship, ec_number) " +
                                "VALUES (@username, @email, @first_name, @last_name, @number, @bsn, @date_birth, @addres, @password, @ec_name, @ec_relationship, @ec_number)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@first_name", firstName);
                command.Parameters.AddWithValue("@last_name", lastName);
                command.Parameters.AddWithValue("@number", phoneNumber);
                command.Parameters.AddWithValue("@bsn", bsn);
                command.Parameters.AddWithValue("@date_birth", dateOfBirth);
                command.Parameters.AddWithValue("@addres", adress);
                command.Parameters.AddWithValue("@password", password);
                command.Parameters.AddWithValue("@ec_name", ec_name);
                command.Parameters.AddWithValue("@ec_relationship", ec_relationship);
                command.Parameters.AddWithValue("@ec_number", ec_number);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void EditEmployeePassword(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Employee
                                SET
                                password = @password
                                WHERE username = @username";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue ("@password", password);
                
                connection.Open ();
                command.ExecuteNonQuery();
            }
        }

        public void EditEmployee(int employeeId, string username, string email , string firstName, string lastName, int phoneNumber, int bsn, DateTime dateOfBirth, string address, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Employee 
                        SET 
                           username = @username, 
                            email = @email, 
                           first_name = @first_name, 
                            last_name = @last_name, 
                            number = @number, 
                            bsn = @bsn, 
                            date_birth = @date_birth, 
                            addres = @address, 
                            password = @password
                        WHERE id = @employeeId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@first_name", firstName);
                command.Parameters.AddWithValue("@last_name", lastName);
                command.Parameters.AddWithValue("@number", phoneNumber);
                command.Parameters.AddWithValue("@bsn", bsn);
                command.Parameters.AddWithValue("@date_birth", dateOfBirth);
                command.Parameters.AddWithValue("@address", address);
                command.Parameters.AddWithValue("@password", password);
               

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void EditEmployeeInfoPage(int employeeId, string username, string email, string firstname, string lastname, int phonenumber, string address)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            {
                string query = @"UPDATE Employee 
                         SET 
                             username = @username, 
                             email = @email, 
                             first_name = @first_name, 
                             last_name = @last_name, 
                             number = @number, 
                             addres = @address 
                         WHERE id = @employeeId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@first_name", firstname);
                command.Parameters.AddWithValue("@last_name", lastname);
                command.Parameters.AddWithValue("@number", phonenumber);
                command.Parameters.AddWithValue("@address", address);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void UpdateEmployeeCheckinStatus(int employeeId, bool checkinStatus)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            {
                string query = @"UPDATE Employee 
                         SET 
                             Checkedin = @Checkedin 
                         WHERE id = @employeeId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@Checkedin", checkinStatus);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }


        public void EditEmployeeContact(int employeeId,string ec_name, string ec_relationship, int ec_number)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Employee 
                        SET 
                            ec_name = @ec_name, 
                            ec_relationship = @ec_relationship, 
                            ec_number = @ec_number 
                        WHERE id = @employeeId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@ec_name", ec_name);
                command.Parameters.AddWithValue("@ec_relationship", ec_relationship);
                command.Parameters.AddWithValue("@ec_number", ec_number);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public Employee GetEmployeeById(int employeeId)
        {
            Employee employee = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Employee WHERE id = @employeeId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    int id = reader.GetInt32(reader.GetOrdinal("id"));
                    string username = reader.GetString(reader.GetOrdinal("username"));
                    string email = reader.GetString(reader.GetOrdinal("email"));
                    string firstName = reader.GetString(reader.GetOrdinal("first_name"));
                    string lastName = reader.GetString(reader.GetOrdinal("last_name"));
                    int phoneNumber = reader.GetInt32(reader.GetOrdinal("number"));
                    int bsn = reader.GetInt32(reader.GetOrdinal("bsn"));
                    DateTime dateOfBirth = reader.GetDateTime(reader.GetOrdinal("date_birth"));
                    string address = reader.GetString(reader.GetOrdinal("addres"));
                    string password = reader.GetString(reader.GetOrdinal("password"));
                    string ec_name = reader.GetString(reader.GetOrdinal("ec_name"));
                    string ec_relationship = reader.GetString(reader.GetOrdinal("ec_relationship"));
                    int ec_number = reader.GetInt32(reader.GetOrdinal("ec_number"));

                    // Create an Employee object
                    employee = new Employee(id, firstName);
                }
            }

            return employee;
        }
        public Employee GetEmployeeByIdInfoPage(int employeeId)
        {
            Employee employee = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Employee WHERE id = @employeeId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    int id = reader.GetInt32(reader.GetOrdinal("id"));
                    string username = reader.GetString(reader.GetOrdinal("username"));
                    string email = reader.GetString(reader.GetOrdinal("email"));
                    string firstName = reader.GetString(reader.GetOrdinal("first_name"));
                    string lastName = reader.GetString(reader.GetOrdinal("last_name"));
                    int phoneNumber = reader.GetInt32(reader.GetOrdinal("number"));
                    int bsn = reader.GetInt32(reader.GetOrdinal("bsn"));
                    DateTime dateOfBirth = reader.GetDateTime(reader.GetOrdinal("date_birth"));
                    string address = reader.GetString(reader.GetOrdinal("addres"));
                    string password = reader.GetString(reader.GetOrdinal("password"));
                    string ec_name = reader.GetString(reader.GetOrdinal("ec_name"));
                    string ec_relationship = reader.GetString(reader.GetOrdinal("ec_relationship"));
                    int ec_number = reader.GetInt32(reader.GetOrdinal("ec_number"));
                    bool checkedin = reader.GetBoolean(reader.GetOrdinal("Checkedin"));
                    //string roleString = reader.GetString(reader.GetOrdinal("role_id"));
                    //Role role = (Role)Enum.Parse(typeof(Role), roleString);


                    // Create an Employee object
                    employee = new Employee(id, username, email,firstName,lastName,phoneNumber,bsn,dateOfBirth,address,password,null,checkedin);
                }
            }
            return employee;
        }

        public void Addshift(int empoyee_id, DateOnly date,ShiftType type)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Shift (shift_date, shift_type, employeeid) " +
                               "VALUES (@shift_date, @shift_type, @employeeid)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@shift_date", date);
                command.Parameters.AddWithValue("@shift_type", type);
                command.Parameters.AddWithValue("@employeeid", empoyee_id);
              

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public IEnumerable<Shift> GetShiftsByEmployeeId(int employeeId)
        {
            List<Shift> shifts = new List<Shift>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT shift_date, shift_type, employeeid FROM Shift WHERE employeeid = @EmployeeId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime shiftDateTime = reader.GetDateTime(0); // Get shift_date as DateTime
                            DateOnly shiftDate = DateOnly.FromDateTime(shiftDateTime);

                            string shiftTypeString = reader.GetString(1); // Get shift_type as string
                            ShiftType type = (ShiftType)Enum.Parse(typeof(ShiftType), shiftTypeString);

                            int empId = reader.GetInt32(2); // Get employeeid

                            shifts.Add(new Shift(shiftDate, type, empId));
                        }
                    }
                }
            }

            return shifts;
        }
        public IEnumerable<Shift> GetAllShifts()
        {
            List<Shift> shifts = new List<Shift>();
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT shift_date, shift_type, employeeid FROM Shift ORDER BY shift_date";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime shiftDateTime = reader.GetDateTime(0); // Get shift_date as DateTime
                            DateOnly shiftDate = DateOnly.FromDateTime(shiftDateTime);

                            string shiftTypeString = reader.GetString(1); // Get shift_type as string
                            ShiftType type = (ShiftType)Enum.Parse(typeof(ShiftType), shiftTypeString);

                            int empId = reader.GetInt32(2); // Get employeeid

                            shifts.Add(new Shift(shiftDate, type, empId));
                        }
                    }
                }
            }
                return shifts;
        }
        public List<Shift> GetShiftsByEmployeeIdAndDate(int employeeId, DateOnly date, ShiftType newShiftType)
        {
            List<Shift> shifts = new List<Shift>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Id, shift_date, shift_type FROM Shift WHERE EmployeeId = @EmployeeId AND shift_date = @shift_date";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);
                    DateTime dateTime = date.ToDateTime(new TimeOnly(0)); // Convert DateOnly to DateTime
                    command.Parameters.AddWithValue("@shift_date", dateTime);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int shiftId = reader.GetInt32(reader.GetOrdinal("Id"));
                            ShiftType shiftType = (ShiftType)Enum.Parse(typeof(ShiftType), reader.GetString(reader.GetOrdinal("shift_type")));
                            // Assuming there's a constructor for Shift class that takes necessary parameters
                            Shift shift = new Shift(date, shiftType, shiftId);
                            shifts.Add(shift);
                        }
                    }
                }
            }

            // Check if the number of shifts for the employee on the specified date exceeds two
            if (shifts.Count >= 2)
            {
                throw new InvalidOperationException("The employee already has two shifts scheduled for this date.");
            }

            // Check if the new shift being added is adjacent to the existing shifts
            if (!IsShiftAdjacent(newShiftType, shifts))
            {
                
                throw new InvalidOperationException("The new shift is not adjacent to the existing shifts.");
            }

            return shifts;
        }


        private bool IsShiftAdjacent(ShiftType newShiftType, List<Shift> existingShifts)
        {
            if (existingShifts.Count == 0)
            {
                // If there are no existing shifts, the new shift is considered adjacent
                return true;
            }

            // Sort the existing shifts by type
            existingShifts.Sort((x, y) => x.type.CompareTo(y.type));

            // Get the type of the last shift in the sorted list
            ShiftType lastShiftType = existingShifts.Last().type;

            // Check if the new shift is adjacent to the last shift
            if (lastShiftType == ShiftType.MORNING && newShiftType == ShiftType.AFTERNOON)
            {
                return true;
            }
            else if (lastShiftType == ShiftType.AFTERNOON && newShiftType == ShiftType.EVENING)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<Shift> GetShiftsByMonthAndYear(int month, int year)
        {
            List<Shift> shifts = new List<Shift>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT shift_date, shift_type, Id, employeeid FROM shift WHERE MONTH(shift_date) = @Month AND YEAR(shift_date) = @Year";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Month", month);
                        command.Parameters.AddWithValue("@Year", year);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime shiftDateTime = reader.GetDateTime(0);
                                DateOnly shiftDate = new DateOnly(shiftDateTime.Year, shiftDateTime.Month, shiftDateTime.Day);
                                ShiftType shiftType = (ShiftType)Enum.Parse(typeof(ShiftType), reader.GetString(1));
                                int shiftID = reader.GetInt32(2);
                                int employeeid = reader.GetInt32(3);

                                shifts.Add(new Shift(shiftDate, shiftType, shiftID, employeeid));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                Console.WriteLine($"Error retrieving shifts: {ex.Message}");
                // You can log the error or throw it further up the call stack
            }

            return shifts;
        }




        public IEnumerable<Contract> GetContractsByEmployeeId(int employeeId)
        {
            List<Contract> contracts = new List<Contract>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT contract_id, salary, start_date, end_date, reason_end FROM Contract WHERE employee_id = @EmployeeId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int contractId = reader.GetInt32(0);
                            int salary = reader.GetInt32(1);
                            DateTime startDate = reader.GetDateTime(2);
                            DateTime endDate = reader.GetDateTime(3);
                            string reasonEnd = reader.GetString(4);

                            contracts.Add(new Contract(contractId, employeeId, salary, startDate, endDate, reasonEnd));
                        }
                    }
                }
            }

            return contracts;
        }

        public void EditEmployeeEContact(int employeeID, EmergencyContact empl)
        {
            //Employees[Employees.FindIndex(empl => empl.UserID == employeeID)].EmergencyContact = empl;
        }

        public void AddContractToEmployee(Employee employee, Contract contract)
        {
            employee.AddContract(contract);
        }

        public Employee[] GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Employee";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id"));
                            string username = reader.GetString(reader.GetOrdinal("username"));
                            string email = reader.GetString(reader.GetOrdinal("email"));
                            string firstName = reader.GetString(reader.GetOrdinal("first_name"));
                            string lastName = reader.GetString(reader.GetOrdinal("last_name"));
                            int phoneNumber = reader.GetInt32(reader.GetOrdinal("number"));
                            int bsn = reader.GetInt32(reader.GetOrdinal("bsn"));
                            DateTime dateOfBirth = reader.GetDateTime(reader.GetOrdinal("date_birth"));
                            string address = reader.GetString(reader.GetOrdinal("addres"));
                            string password = reader.GetString(reader.GetOrdinal("password"));
                            string ec_name = reader.GetString(reader.GetOrdinal("ec_name"));
                            string ec_relationship = reader.GetString(reader.GetOrdinal("ec_relationship"));
                            int ec_number = reader.GetInt32(reader.GetOrdinal("ec_number"));
                            
                            employees.Add(new Employee(id, firstName));
                        }
                    }
                }
            }

            return employees.ToArray();
        }

        public void AddEmployeeCertificate(int employeeId, int certificateId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO CertificateEmployee (employeeID, certificateID) " +
                               "VALUES (@employeeId, @certificateId)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@certificateId", certificateId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<int> GetCertificatesByEmployeeId(int employeeId)
        {
            List<int> certificateIds = new List<int>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT certificateID FROM EmployeeCertificates WHERE employeeID = @employeeId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int certificateId = reader.GetInt32(0);
                        certificateIds.Add(certificateId);
                    }
                }
            }

            return certificateIds;
        }

        public void UpdateEmployeeCertificate(int employeeId, int oldCertificateId, int newCertificateId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE EmployeeCertificates SET certificateID = @newCertificateId " +
                               "WHERE employeeID = @employeeId AND certificateID = @oldCertificateId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@oldCertificateId", oldCertificateId);
                command.Parameters.AddWithValue("@newCertificateId", newCertificateId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteEmployeeCertificate(int employeeId, int certificateId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM EmployeeCertificates WHERE employeeID = @employeeId AND certificateID = @certificateId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@certificateId", certificateId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Certificates> GetCertificates()
        {
            List<Certificates> certificates = new List<Certificates>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT id, certificate FROM Certificate";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string certificateName = reader.GetString(1);

                    certificates.Add(new Certificates(id, certificateName));
                }

                reader.Close();
            }

            return certificates;
        }

        public List<Employee> GetEmployeescombo()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT id, first_name, last_name FROM Employee";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string firstName = reader.GetString(1);

                    employees.Add(new Employee(id, firstName));
                }

                reader.Close();
            }

            return employees;
        }

    }
}
