using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Data.SqlClient;

namespace BookNest
{
    public static class AuthManager
    {
        public static bool RegisterUser(string username, string email, string contactNo, string password, out string message)
        {
            message = "";
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string query = "INSERT INTO Users (Username, Email,ContactNo,PasswordHash,Role) VALUES (@u,@e,@c,@p,'EndUser')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@c", contactNo);
                cmd.Parameters.AddWithValue("@p", hash);
                
                try
                {
                    cmd.ExecuteNonQuery();
                    message = "Registration successful!";
                    return true;
                }
                catch (SqlException ex)
                {
                    message = ex.Number == 2627 ? "Username already exists." : "Registration failed.";
                    return false;
                }
            }
        }
    }

}
