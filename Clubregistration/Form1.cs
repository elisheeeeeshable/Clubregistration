using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.SqlServer.Server;
using System.Xml.Linq;

namespace Clubregistration
{
    public partial class Form1 : Form
    {

        ClubRegistrationQuery clubRegistrationQuery;
        private int ID, StudentID, Age;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void ClearInputs()
        {
            // Clear TextBoxes
           textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox5.Clear();
            textBox5.Clear();

            // Clear ComboBoxes
            // Set SelectedIndex to -1 to show nothing is selected.
            comboBox2.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var rowRow = dataGridView1.CurrentRow;

            var updateMember = new frmUpdateMember();


            StudentID = Convert.ToInt32(rowRow.Cells["StudentID"].Value.ToString());
            Age = NewMethod(rowRow);
            FirstName = rowRow.Cells["FirstName"].Value.ToString();
            MiddleName = rowRow.Cells["MiddleName"].Value.ToString();
            LastName = rowRow.Cells["LastName"].Value.ToString();
            Gender = rowRow.Cells["Gender"].Value.ToString();
            Program = rowRow.Cells["Program"].Value.ToString();
         
            updateMember.SetData(ID, StudentID, LastName, FirstName, MiddleName, Age, Gender, Program);
            updateMember.ShowDialog();
            
        }
        private long Student;

        private static int NewMethod(DataGridViewRow rowRow)
        {
            return Convert.ToInt32(rowRow.Cells["Age"].Value.ToString());
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var row = dataGridView1.CurrentRow; var updateMember = new frmUpdateMember();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }


        public Form1()
        {
            InitializeComponent();
            clubRegistrationQuery = new ClubRegistrationQuery();

        }
       
   
            private void Form1_Load(object sender, EventArgs e)
            {

            }

            private void label8_Click(object sender, EventArgs e)
            {

            }

            private void label6_Click(object sender, EventArgs e)
            {

            }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                 string.IsNullOrWhiteSpace(textBox2.Text) ||
                 string.IsNullOrWhiteSpace(textBox3.Text) ||
                 string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Registration Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ID = RegistrationID();
                Student = long.Parse(textBox1.Text);
                FirstName = textBox2.Text;
                MiddleName = textBox5.Text;
                LastName = textBox3.Text;
                Age = int.Parse(textBox4.Text);
                Gender = comboBox1.Text;
                Program = comboBox2.Text;

                clubRegistrationQuery.RegisterStudent(ID,StudentID, FirstName, MiddleName, LastName, Age, Gender, Program);

                MessageBox.Show("Student registered successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (FormatException)
            {
                MessageBox.Show("Student ID and Age must be numeric.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            clubRegistrationQuery = new ClubRegistrationQuery();

            comboBox2.Items.Add("Male");
            comboBox2.Items.Add("Female");

            comboBox1.Items.Add("IT");
            comboBox1.Items.Add("CS");

            RefreshListOfClubMembers();
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
            {
            }

         

        public int RegistrationID()
        {
            bool isValid = true;

         
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text) ||
                string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Please fill out all registration fields.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
            }
            ID = 0;
            var firstName = textBox3.Text.Trim();
            var middleName = textBox5.Text.Trim();
            var lastName = textBox2.Text.Trim();

            if (!int.TryParse(textBox4.Text, out int age))
            {
                MessageBox.Show("Please enter a valid age.");
                return -1;
            }

            var gender = comboBox2.SelectedItem?.ToString() ?? "";
            var program =comboBox1.SelectedItem?.ToString() ?? "";

            var isSuccess = clubRegistrationQuery.RegisterStudent(ID, long.Parse(textBox1.Text.Trim()), firstName, middleName, lastName, age, gender, program);

            if (!isSuccess)
            {
                return -1;
            }

            return ID;
        }
        private void RefreshListOfClubMembers()

        { 
         clubRegistrationQuery.DisplayList();
           
            try
            {
                dataGridView1.DataSource = clubRegistrationQuery.bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing list: " + ex.ToString());
            }
        }
    }
}
