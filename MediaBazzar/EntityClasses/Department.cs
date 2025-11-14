
namespace EntityClasses
{
    public class Department
    {
        private int id;
        private string name;

        public Department(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public int Departmentid { get { return id; } }
        public string Name { get { return name; } }

    }
}
