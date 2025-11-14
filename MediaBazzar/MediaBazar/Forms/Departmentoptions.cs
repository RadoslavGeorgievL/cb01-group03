using MediaBazar.Forms.DepartmentControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazar.Forms
{
    public partial class Departmentoptions : Form
    {
        public Departmentoptions()
        {
            InitializeComponent();
        }

        private void btn_adddepartment_Click(object sender, EventArgs e)
        {
            AddDepartment addDepartment = new AddDepartment();
            addDepartment.Show();
        }

        private void btn_viewdepartment_Click(object sender, EventArgs e)
        {
            SeeAllDepartments seeAllDepartments = new SeeAllDepartments();
            seeAllDepartments.Show();
        }
    }
}
