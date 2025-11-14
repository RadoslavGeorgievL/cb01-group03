
namespace EntityClasses
{
    public class Role
    {
        private int roleid;

        public int Roleid { get { return roleid; } }
        private int departmentid;

        public int Departmentid { get { return departmentid; } }
        private string  name;

        public string Name { get { return name; } } 

        public int DepartmentID
        { get; private set; }

        public Role(string name, int departmentID,int roleid)
        {
            roleid=roleid;
            name = name;
            DepartmentID = departmentID;
        }
    }
}
