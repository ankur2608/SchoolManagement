using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


namespace MVC_LoginDemo
{
    public class DBManager
    {
        SqlConnection con = new SqlConnection("Data Source=WIN-NV8AV428RR2;Initial Catalog=SchoolManagement;User Id=sa;Password=sql@123");

        public bool InsertUpdateDelete(string command, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(command, con))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value);
                        }
                    }

                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public DataTable ReadBulkData(string command)
        {
            SqlDataAdapter sa = new SqlDataAdapter(command, con);
            DataTable datatbl = new DataTable();
            sa.Fill(datatbl);
            return datatbl;


        }
    }
}