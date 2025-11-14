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
    public partial class UpdateDepartment : Form
    {
        private int ID;
        public UpdateDepartment(int DepartmentID)
        {
            ID = DepartmentID;
            InitializeComponent();
        }

        private void btn_UpdateDepartment_Click(object sender, EventArgs e)
        {
            DepartmentManager dm = new DepartmentManager();
            dm.EditDepartment(tb_Name.Text,ID);
            this.Close();
        }
    }
}
