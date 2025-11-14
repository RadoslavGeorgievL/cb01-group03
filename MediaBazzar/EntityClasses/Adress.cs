
namespace EntityClasses
{
    public class Adress
    {
        private string street;
        private int houseNR;
        private string city;
        private string postCode;

        public string Street { get { return street; } }
        public int HouseNR { get { return houseNR; } }
        public string City { get { return city; } }
        public string PostCode { get { return postCode; } }

        public Adress(string street, int houseNR, string city, string postCode)
        {
            this.street = street;
            this.houseNR = houseNR;
            this.city = city;
            this.postCode = postCode;
        }
    }
}
