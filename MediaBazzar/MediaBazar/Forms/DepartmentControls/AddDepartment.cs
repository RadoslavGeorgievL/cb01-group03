using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazar.Forms.DepartmentControls
{
    public partial class AddDepartment : Form
    {
        public AddDepartment()
        {
            InitializeComponent();
        }

        private void btn_AddDepartment_Click(object sender, EventArgs e)
        {
            DepartmentManager dm = new DepartmentManager();
            dm.AddDepartment(tb_Name.Text);
        }
    }
}
