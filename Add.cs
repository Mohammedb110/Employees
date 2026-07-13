using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manegmant_Emplyees
{
    public partial class Add : Form
    {
        public Employee Newemployee { get; set; }
        public Add(Employee emp)
        {
            Newemployee = new Employee();
            Newemployee = emp;
            InitializeComponent();
            textBox1.Text = emp.FirstName;
            textBox2.Text = emp.LastName;
            textBox5.Text = emp.Major;
            textBox6.Text = emp.age.ToString();
        }
        public Add()
        {
            
            InitializeComponent();
            Newemployee = new Employee();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            Newemployee.FirstName = textBox1.Text;
            Newemployee.LastName = textBox2.Text;
            Newemployee.Major = textBox5.Text;
            Newemployee.age =int.Parse( textBox6.Text);
            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
