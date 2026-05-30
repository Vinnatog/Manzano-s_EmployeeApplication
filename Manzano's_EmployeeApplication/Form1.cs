using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeInterface;
using EmployeeNamespace;
namespace Manzano_s_EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }



        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void BtnComputeSalary_Click(object sender, EventArgs e)
        {
            try {
                PartTimeEmployee partTimeEmployee = new PartTimeEmployee(txtFname.Text, txtLname.Text, txtDept.Text, txtJob.Text);
                int hoursWorked = int.Parse(txtTotalHours.Text);
                double ratePerHour = double.Parse(txtRPH.Text);
                partTimeEmployee.ComputeSalary(hoursWorked, ratePerHour);
                lblFname.Text = partTimeEmployee.FirstName;
                lblLname.Text = partTimeEmployee.LastName;
                lblBasicSalary.Text = partTimeEmployee.GetSalary().ToString("C");
                txtRPH.Clear();
                txtTotalHours.Clear();
                txtFname.Clear();
                txtLname.Clear();
                txtDept.Clear();
                txtJob.Clear();
                txtFname.Focus();

            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter valid numeric values for hours worked and rate per hour.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
