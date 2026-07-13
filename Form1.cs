using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manegmant_Emplyees
{
    public partial class Form1 : Form
    {
        private List<Employee> employees = new List<Employee>();

        public Form1()
        {
            InitializeComponent();
            employees.Add(new Employee
            {
                FirstName = "Mohammed",
                LastName = "Alqahtani",
                age = 20,
                Major = "Software Engineering"
            });
            Ref();
        }

        private void Ref()
        {
            dataGridView1.Rows.Clear();
            foreach (Employee emp in employees)
            {
                dataGridView1.Rows.Add(emp.FirstName, emp.LastName, emp.Major, emp.age);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string S = textBox1.Text.ToLower();
            dataGridView1.Rows.Clear();

            foreach (Employee emp in employees)
            {
                if (emp.FirstName.ToLower().Contains(S))
                {
                    dataGridView1.Rows.Add(
                        emp.FirstName
                            , emp.LastName
                            ,emp.Major,
                            emp.age
                    );
                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add add = new Add();
            if (add.ShowDialog() == DialogResult.OK)
            {
                employees.Add(add.Newemployee);
                Ref();

            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show("hi this for testing");
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void Deleate_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("delete empo?", "Confirm", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                int index = dataGridView1.CurrentRow.Index;
                employees.RemoveAt(index);
                Ref();
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            Employee emp=employees[index];
            Add a = new Add(emp);
            if (a.ShowDialog() == DialogResult.OK)
            {
             
                Ref();
            }
            
         
        }
    }
}
