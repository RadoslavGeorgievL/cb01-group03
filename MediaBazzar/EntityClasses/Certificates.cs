
namespace EntityClasses
{
    public class Certificates
    {
        private int id;
        private string certificates;
        public Certificates(int Id, string certificateName)
        {
            id = Id;
            certificates = certificateName;
        }
        public int Id { get { return id; } }
        public string Certificate { get { return certificates; } }

        public override string ToString()
        {
            return certificates;
        }
    }
}
