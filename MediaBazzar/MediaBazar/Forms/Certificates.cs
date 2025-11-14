using EntityClasses;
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

namespace MediaBazar.Forms
{
    public partial class Certificates : Form
    {
        private EmployeeManager employeeManager;
        private List<Certificates> certificates;
        private Employee selectedEmployee;


        public Certificates(int selectedemployeesId)
        {
            InitializeComponent();
            employeeManager = new EmployeeManager();
            this.selectedEmployee = employeeManager.GetEmployeeById(selectedemployeesId);

            LoadCertificatesComboBox();
        }


        private void LoadCertificatesComboBox()
        {
            List<EntityClasses.Certificates> certificates = employeeManager.GetCertificates();
            comboBox2.DataSource = certificates;


            comboBox2.DisplayMember = "Certificate"; 
            comboBox2.ValueMember = "Id";
        }





        private void button1_Click(object sender, EventArgs e)
        {
           
            int certificateId = Convert.ToInt32(comboBox2.SelectedValue);

            employeeManager.AddEmployeeCertificate(selectedEmployee.UserID, certificateId);
        }

        private void Certificates_Load(object sender, EventArgs e)
        {
            string names = $"{selectedEmployee.FirstName} {selectedEmployee.LastName}";
            textBox1.Text = names;
        }
    }
}
