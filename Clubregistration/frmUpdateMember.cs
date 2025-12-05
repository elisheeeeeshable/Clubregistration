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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Clubregistration
{
    public partial class frmUpdateMember : Form
    {
        private int id;
        public frmUpdateMember()

        {

            InitializeComponent();
            LoadProgramList();
            LoadGenderList();
            LoadStudentId();
        }
    private void LoadStudentId()
        {
            using (var connection = new SqlConnection(@"Data Source=DESKTOP-34DO66K;Initial Catalog = ClubDB; Integrated Security = True; Pooling=False;Encrypt=True;TrustServerCertificate=True"))
            {
                connection.Open();
                var sqlCommand = new SqlCommand("SELECT Id FROM dbo.ClubMembers", connection);
                var reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    comboBox3.Items.Add(reader["Id"].ToString());
                }
                connection.Close();
            }
        }

        private void LoadGenderList()
        {
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");
            //throw new NotImplementedException();
        }

        private void LoadProgramList()
        { 

         comboBox2.Items.Add("BSIT");
         comboBox2.Items.Add("BSCS");
            comboBox2.Items.Add("BSIS");
            comboBox2.Items.Add("BSEMC");

        }

        public void DisplayList()
        {

        }

        public void SetData(int id, int studentId, string lastName, string firstName, string middleName, int age, string gender, string program)
        {
            this.id = id;
            comboBox3.Text = studentId.ToString();
            // (Assuming cbGender and cbProgram are ComboBox controls)
            if (!comboBox1.Items.Contains(gender)) comboBox1.Items.Add(gender);
            if (!comboBox2.Items.Contains(program)) comboBox2.Items.Add(program);


           textBox2.Text = lastName;
            textBox3.Text = firstName;
            textBox4.Text = middleName;
            textBox5.Text = age.ToString();

            comboBox3.SelectedItem = studentId;
            comboBox1.SelectedItem = gender;
            comboBox2.SelectedItem = program;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Students WHERE StudentID = @StudentID";

            using (SqlConnection con = new SqlConnection("YourConnectionString"))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentID", comboBox3.Text);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        textBox2.Text = dr["LastName"].ToString();
                        textBox3.Text = dr["FirstName"].ToString();
                        textBox4.Text = dr["MiddleName"].ToString();
                        textBox5.Text = dr["Age"].ToString();
                        comboBox1.Text = dr["Gender"].ToString();
                        comboBox2.Text = dr["Program"].ToString();
                    }

                    dr.Close();
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void frmUpdateMember_Load(object sender, EventArgs e)
        {
           LoadStudentId();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(@"Data Source=DESKTOP-34DO66K;Initial Catalog = ClubDB; Integrated Security = True; Pooling=False;Encrypt=True;TrustServerCertificate=True"))
            {
                connection.Open();

                var sqlCommand = new SqlCommand("UPDATE dbo.ClubMembers SET Id = @Id, FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, Age = @Age, Gender = @Gender, Program = @Program WHERE Id = @Id", connection);
                sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = textBox3.Text;
                sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = textBox4.Text;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = textBox2.Text;
                sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = textBox5.Text.ToString();
                sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = comboBox1.SelectedItem.ToString();
                sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = comboBox2.SelectedItem.ToString();

                sqlCommand.ExecuteNonQuery();
                connection.Close();
            }


            this.Close();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
    
