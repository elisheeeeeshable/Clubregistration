using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Clubregistration
{
  
    internal class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
       private SqlDataAdapter sqlAdapter;
       private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString = @"Data Source=DESKTOP-34DO66K;Initial Catalog = ClubDB; Integrated Security = True; Pooling=False;Encrypt=True;TrustServerCertificate=True";
        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public void DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers"; // Correct: Plural

            try
            {
                using (sqlConnect = new SqlConnection(connectionString))
                {
                    sqlConnect.Open();
                    using (var adapter = new SqlDataAdapter(ViewClubMembers, sqlConnect))
                    {
                        dataTable = new DataTable();
                        adapter.Fill(dataTable);
                    }
                }

                if (bindingSource == null)
                    bindingSource = new BindingSource();

                bindingSource.DataSource = dataTable;
            }
            catch (SqlException ex)
            {
                // Provide clear feedback and keep bindingSource usable
                MessageBox.Show("Database error while loading club members: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataTable = new DataTable(); // ensure non-null table so UI binding doesn't crash
                if (bindingSource == null)
                    bindingSource = new BindingSource();
                bindingSource.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error while loading club members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataTable = new DataTable();
                if (bindingSource == null)
                    bindingSource = new BindingSource();
                bindingSource.DataSource = dataTable;
            }
        }
        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            try
            {
                using (sqlConnect = new SqlConnection(connectionString))
                {
                    

                    sqlCommand = new SqlCommand("INSERT INTO ClubMembers VALUES (@Id, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect);
                    sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = ID;
                    sqlCommand.Parameters.Add("@RegistrationID", SqlDbType.BigInt).Value = StudentID;
                    sqlCommand.Parameters.Add("@StudentID", SqlDbType.VarChar).Value = StudentID;
                    sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
                    sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
                    sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
                    sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
                    sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
                    sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;




                    sqlConnect.Open();
                    sqlCommand.ExecuteNonQuery();
                    sqlConnect.Close();

                    return true;

                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while registering student: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error while registering student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

     
    }
}
