using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BookNest
{
    public static class Subscription
    {
        public static bool IsSubscribed(int userID)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Subscriptions WHERE UserID=@id AND EndDate >= GETDATE()";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userID);
                SqlDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;
            }
        }

        public static void Subscribe(int userID, string plan)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                // Verify user exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE UserID = @id";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@id", userID);
                int userExists = (int)checkCmd.ExecuteScalar();

                if (userExists == 0)
                {
                    MessageBox.Show("User ID not found. Cannot subscribe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Remove existing subscription
                string deleteQuery = "DELETE FROM Subscriptions WHERE UserID = @id";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                deleteCmd.Parameters.AddWithValue("@id", userID);
                deleteCmd.ExecuteNonQuery();

                // Insert new subscription
                string insertQuery = "INSERT INTO Subscriptions (UserID, [Plan], StartDate, EndDate) " +
                                     "VALUES (@id, @plan, GETDATE(), DATEADD(month, 1, GETDATE()))";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@id", userID);
                insertCmd.Parameters.AddWithValue("@plan", plan);
                insertCmd.ExecuteNonQuery();
            }
        }

        public static string GetPlan(int userID)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string query = "SELECT TOP 1 [Plan] FROM Subscriptions WHERE UserID=@id AND EndDate >= GETDATE() ORDER BY EndDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userID);
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "None";
            }
        }
    }
}
