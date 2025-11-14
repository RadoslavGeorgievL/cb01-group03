using System.Globalization;

namespace EntityClasses
{
    public class Employee
    {
        private int userID;
        private string username;
        private string email;
        private string firstName;
        private string lastName;
        private int phoneNumber;
        private int bsn;
        private DateTime dateOfBirth;
        private string adress;
        private string password;
        private Role currentRole;
        private string ec_name;
        private string ec_relationship;
        private int ec_number;
        private List<Contract> contracts;
        private bool checkedin;


        public int UserID { get { return userID; } }
        public string Username { get { return username; } }
        public string Email { get { return email; } }
        public string FirstName { get { return firstName; } }
        public string LastName { get { return lastName; } }
        public int PhoneNumber { get { return phoneNumber; } }
        public int BSN { get { return bsn; } }
        public DateTime DateOfBirth { get { return dateOfBirth; } }
        public string Adress { get { return adress; } }
        public string Password { get { return password; } }
        public Role CurrentRole { get { return currentRole; } }
        public string Ec_name { get { return ec_name; } }

        public string Ec_relationship { get { return ec_relationship; } }

        public int Ec_number { get { return ec_number; } }
        public bool Checkedin { get { return checkedin; } set { checkedin = value; } }


        public Employee(int userID, string Username, string Email,string Firstname, string Lastname,int Phonenumber, int BSN, DateTime DateOfBirth, string Address, string Password, Role Currentrole, string  Ec_name, string Ec_relationship, int Ec_number)
        {
            this.userID = userID;
            this.username= Username;
            this.email = Email;
            this.firstName = FirstName;
            this.lastName = LastName;
            this.phoneNumber = PhoneNumber;
            this.bsn = BSN;
            this.dateOfBirth = DateOfBirth;
            this.adress = Address;
            this.password = Password;
            this.currentRole = CurrentRole;
            this.ec_name = Ec_name;
            this.ec_relationship = Ec_relationship;
            this.ec_number = Ec_number;
        }

        public Employee(int userID, string firstName)
        {
            this.userID = userID;
            this.firstName = firstName;
        }
        public Employee(int userID, string Username, string Email, string Firstname, string Lastname, int Phonenumber, int BSN, DateTime DateOfBirth, string Address, string Password, Role Currentrole, bool checkedIn)
        {
            this.userID = userID;
            this.username = Username;
            this.email = Email;
            this.firstName = Firstname;
            this.lastName = Lastname;
            this.phoneNumber = Phonenumber;
            this.bsn = BSN;
            this.dateOfBirth = DateOfBirth;
            this.adress = Address;
            this.password = Password;
            this.currentRole = Currentrole;
            this.checkedin = checkedIn;
           
        }
      
        public Employee()
        {

        }

        public void AddContract(Contract newContract)
        {
            contracts.Add(newContract);
        }

        
    }
}
