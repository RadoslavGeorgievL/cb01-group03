
namespace EntityClasses
{
    public class EmergencyContact
    {
        private string firstName;
        private string relation;
        private string phoneNumber;

        public string FirstName { get { return firstName; } }
        public string Relation { get { return relation; } }
        public string PhoneNumber { get { return phoneNumber; } }

        public EmergencyContact(string firstName, string relation, string phoneNumber)
        {
            this.firstName = firstName;
            this.relation = relation;
            this.phoneNumber = phoneNumber;
        }
    }
}
