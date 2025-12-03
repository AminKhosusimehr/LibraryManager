
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace CSharpProject
{
    internal class Missions : MYcontacts
    {
        private string address = "Data Source=.;Initial Catalog=Project;Integrated Security=true ";
        public bool Delete(int ContactID)
        {
            SqlConnection connection =new SqlConnection(address);
            try
            {
                string query = "Delete From Contacts Where ContactID=@ID";
                SqlCommand cmd = new SqlCommand(query,connection);
                cmd.Parameters.AddWithValue("@ID",ContactID);
                connection.Open();
                cmd.ExecuteNonQuery();
                return true;


            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();

            }
        }

        public bool Insert(string Name, string Family, int Age, string Phone, string Address, string Email)
        {
            SqlConnection connection = new SqlConnection(address);
            try
            {
                string query = "Insert Into Contacts (Name , Family , Age , phone, Email , Address ) Values ( @Name , @Family , @Age , @Phone, @Email , @Address) ";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Name", Name);
                cmd.Parameters.AddWithValue("@Family", Family);
                cmd.Parameters.AddWithValue("@Age", Age);
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Address", Address);
                connection.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        public DataTable ShowAll()
        {

            string query = "select * from Contacts";
            SqlConnection connection = new SqlConnection(address);
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable data = new DataTable();
            adapter.Fill(data);
            return data;



        }

        public DataTable ShowColumn(int ContactID)
        {
            string query = "Select * from Contacts where ContactID="+ContactID;
            SqlConnection connection = new SqlConnection(address);
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable data = new DataTable();
            adapter.Fill(data);
            return data;
        }

        public bool Update(int ContactID, string Name, string Family, int Age, string Phone, string Address, string Email)
        {
            throw new NotImplementedException();
        }
    }
}
