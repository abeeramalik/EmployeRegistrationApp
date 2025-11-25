namespace EmployeRegistrationApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Human Resources");
            comboBox1.Items.Add("Maintainence");
            comboBox1.Items.Add("Management");
            comboBox1.Items.Add("Security");


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Name cannot be empty");
                return;
            }
            string cnic = textBox4.Text;
            if (cnic.Length != 13 || !cnic.All(char.IsDigit))
            {
                MessageBox.Show("CNIC must be exactly 13 digits.");
                return;
            }
            if (!decimal.TryParse(textBox6.Text, out decimal salary))
            {
                MessageBox.Show("Salary must be a valid number.");
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a department.");
                return;
            }
            Employe employe = new Employe
            {

                EmployeId = Convert.ToInt32(textBox1.Text),
                Name = textBox2.Text,
                fatherName = textBox3.Text,
                CNIC = textBox4.Text,
                Designation = textBox5.Text,
                Salary = Convert.ToDecimal(textBox6.Text),
                Department = comboBox1.SelectedItem.ToString(),
                hireDate = dateTimePicker1.Value
            };

            using (EmployeContext db = new EmployeContext())
            {
                db.employees.Add(employe);
                db.SaveChanges();
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Name cannot be empty");
                return;
            }
            string cnic = textBox4.Text;
            if (cnic.Length != 13 || !cnic.All(char.IsDigit))
            {
                MessageBox.Show("CNIC must be exactly 13 digits.");
                return;
            }
            if (!decimal.TryParse(textBox6.Text, out decimal salary))
            {
                MessageBox.Show("Salary must be a valid number.");
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a department.");
                return;
            }
            Employe employe = new Employe
            {

                EmployeId = Convert.ToInt32(textBox1.Text),
                Name = textBox2.Text,
                fatherName = textBox3.Text,
                CNIC = textBox4.Text,
                Designation = textBox5.Text,
                Salary = Convert.ToDecimal(textBox6.Text),
                Department = comboBox1.SelectedItem.ToString(),
                hireDate = dateTimePicker1.Value
            };
            EmployeContext db = new EmployeContext();
            db.employees.Update(employe);
            db.SaveChanges();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Name cannot be empty");
                return;
            }
            string cnic = textBox4.Text;
            if (cnic.Length != 13 || !cnic.All(char.IsDigit))
            {
                MessageBox.Show("CNIC must be exactly 13 digits.");
                return;
            }
            if (!decimal.TryParse(textBox6.Text, out decimal salary))
            {
                MessageBox.Show("Salary must be a valid number.");
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a department.");
                return;
            }
            Employe employe = new Employe
            {

                EmployeId = Convert.ToInt32(textBox1.Text),
                Name = textBox2.Text,
                fatherName = textBox3.Text,
                CNIC = textBox4.Text,
                Designation = textBox5.Text,
                Salary = Convert.ToDecimal(textBox6.Text),
                Department = comboBox1.SelectedItem.ToString(),
                hireDate = dateTimePicker1.Value
            };
            EmployeContext db = new EmployeContext();
            db.employees.Remove(employe);
            db.SaveChanges();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            EmployeContext db = new EmployeContext();
            dataGridView1.DataSource = db.employees.ToList();

        }
    }
}
