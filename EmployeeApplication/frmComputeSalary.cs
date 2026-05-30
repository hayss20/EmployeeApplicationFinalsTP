using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
         (
             int nLeftRect,
             int nTopRect,
             int nRightRect,
             int nBottomRect,
             int nWidthEllipse,
             int nHeightEllipse
            );
        public Form1()
        {
            InitializeComponent();

            panel1.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, panel1.Width, panel1.Height, 15, 15));
            computebtn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, computebtn.Width, computebtn.Height, 15, 15));
            button1.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, button1.Width, button1.Height, 15, 15));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void computebtn_Click(object sender, EventArgs e)
        {
            bool condition = string.IsNullOrWhiteSpace(fnametb.Text) && string.IsNullOrWhiteSpace(lnametb.Text) && string.IsNullOrWhiteSpace(text5.Text) && string.IsNullOrWhiteSpace(text4.Text) && string.IsNullOrWhiteSpace(text.Text) && string.IsNullOrWhiteSpace(text2.Text);
            if (condition)
            {
                MessageBox.Show("Please fill in all of the text fields.");
                return;
            }
            else
            {
                PartTimeEmployee employee = new PartTimeEmployee(fnametb.Text, lnametb.Text, text4.Text, text5.Text);
                employee.computeSalary(int.Parse(thwtb.Text), double.Parse(rphtb.Text));
                employee.getSalary();

                fnamelbl.Text = "First name: " + employee.FirstName;
                lnamelbl.Text = "Last name: " + employee.LastName;
                bslbl.Text = "Basic Salary: " + employee.BasicSalary;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fnametb.Clear();
            lnametb.Clear();
            departmenttb.Clear();
            jobtitletb.Clear();
            thwtb.Clear();
            rphtb.Clear();
        }
    }
}
