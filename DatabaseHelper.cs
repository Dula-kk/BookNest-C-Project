using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BCrypt.Net;
using System.Data;

namespace BookNest
{
    public class UserDto
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string Role { get; set; }
    }

    public static class DatabaseHelper
    {
         
        public static string ConnectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=MyShelf;Integrated Security=True;";

        // Validate User Credentials
        public static bool ValidateUser(string username, string password, out User user)
        {
            user = null;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username=@username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string hash = reader["PasswordHash"].ToString();
                    bool isMatch = BCrypt.Net.BCrypt.Verify(password, hash);
                    if (isMatch)
                    {
                        int userID = (int)reader["UserID"];
                        string role = reader["Role"].ToString();
                        user = role == "Admin" ? new Admin(userID, username) : new EndUser(userID, username);
                        return true;
                    }
                }
            }
            return false;
        }

        // Add a New Book
        public static void AddBook(Book book)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "INSERT INTO Books (Title, Author, Genre, PDFPath, CoverImagePath) VALUES (@t,@a,@g,@p,@c)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@t", book.Title);
                cmd.Parameters.AddWithValue("@a", book.Author);
                cmd.Parameters.AddWithValue("@g", book.Genre);
                cmd.Parameters.AddWithValue("@p", book.PDFPath);
                cmd.Parameters.AddWithValue("@c", book.CoverImagePath);
                cmd.ExecuteNonQuery();
            }
        }

        // Get All Books
        public static List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Books", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    books.Add(new Book(
                    (int)reader["BookID"],
                    reader["Title"].ToString(),
                    reader["Author"].ToString(),
                    reader["Genre"].ToString(),
                    reader["PDFPath"].ToString(),
                    reader["CoverImagePath"].ToString()
));

                }
            }
            return books;
        }

        // Update Existing Book
        public static void UpdateBook(Book book)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "UPDATE Books SET Title=@t, Author=@a, Genre=@g, PDFPath=@p, CoverImagePath=@c WHERE BookID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@t", book.Title);
                cmd.Parameters.AddWithValue("@a", book.Author);
                cmd.Parameters.AddWithValue("@g", book.Genre);
                cmd.Parameters.AddWithValue("@p", book.PDFPath);
                cmd.Parameters.AddWithValue("@c", book.CoverImagePath);
                cmd.Parameters.AddWithValue("@id", book.BookID);
                cmd.ExecuteNonQuery();
            }
        }


        // Delete a Book
        public static void DeleteBook(int bookID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "DELETE FROM Books WHERE BookID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bookID);
                cmd.ExecuteNonQuery();
            }
        }

        public static int GetBookCount()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Books";
                SqlCommand cmd = new SqlCommand(query, conn);
                return (int)cmd.ExecuteScalar();
            }
        }

        public static int GetUserCount()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Role = 'EndUser'";
                SqlCommand cmd = new SqlCommand(query, conn);
                return (int)cmd.ExecuteScalar();
            }
        }


        public static List<UserRecord> GetAllUsers()
        {
            List<UserRecord> list = new List<UserRecord>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new UserRecord
                    {
                        UserID = (int)reader["UserID"],
                        Username = reader["Username"].ToString(),
                        Email = reader["Email"].ToString(),
                        ContactNo = reader["ContactNo"].ToString(),
                        Role = reader["Role"].ToString()
                    });
                }
            }
            return list;
        }

        public static bool AddUser(string username, string email, string contact, string hash, string role)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "INSERT INTO Users (Username, Email, ContactNo, PasswordHash, Role) VALUES (@u,@e,@c,@p,@r)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@c", contact);
                cmd.Parameters.AddWithValue("@p", hash);
                cmd.Parameters.AddWithValue("@r", role);
                try
                {
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static void UpdateUser(UserRecord user)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET Email=@e, ContactNo=@c WHERE UserID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@e", user.Email);
                cmd.Parameters.AddWithValue("@c", user.ContactNo);
                cmd.Parameters.AddWithValue("@id", user.UserID);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteUser(int userID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "DELETE FROM Users WHERE UserID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userID);
                cmd.ExecuteNonQuery();
            }
        }
        public static void UpdateUserPassword(int userId, string hashedPassword)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET PasswordHash = @pwd WHERE UserID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pwd", hashedPassword);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }


        public static List<FeedbackRecord> GetAllFeedbacks()
        {
            var list = new List<FeedbackRecord>();
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            string sql = @"SELECT F.FeedbackID, F.UserID, U.Username, F.Message, F.SubmittedAt
               FROM Feedbacks F
               LEFT JOIN Users U ON U.UserID = F.UserID
               ORDER BY F.SubmittedAt DESC";

            using var cmd = new SqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new FeedbackRecord
                {
                    FeedbackID = (int)r["FeedbackID"],
                    UserID = (int)r["UserID"],
                    Username = r["Username"]?.ToString(),
                    Message = r["Message"].ToString(),
                    SubmittedAt = r["SubmittedAt"] as DateTime? ?? DateTime.MinValue
                });
            }
            return list;
        }
        public static bool AddToFavorites(int userId, int bookId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                // 1. Validate UserID exists in Users table
                string userCheckQuery = "SELECT COUNT(*) FROM Users WHERE UserID=@uid";
                SqlCommand userCheckCmd = new SqlCommand(userCheckQuery, conn);
                userCheckCmd.Parameters.AddWithValue("@uid", userId);
                int userExists = (int)userCheckCmd.ExecuteScalar();

                if (userExists == 0)
                {
                    MessageBox.Show("User does not exist. Cannot add to favorites.");
                    return false;
                }

                // 2. Check if already in favorites
                string checkQuery = "SELECT COUNT(*) FROM Favorites WHERE UserID=@uid AND BookID=@bid";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@uid", userId);
                checkCmd.Parameters.AddWithValue("@bid", bookId);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    // Already in favorites
                    return false;
                }

                // 3. Insert into Favorites
                string insertQuery = "INSERT INTO Favorites (UserID, BookID) VALUES (@uid, @bid)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@uid", userId);
                insertCmd.Parameters.AddWithValue("@bid", bookId);
                insertCmd.ExecuteNonQuery();

                return true;
            }
        }

        public static List<Book> GetFavorites(int userId)
        {
            List<Book> list = new List<Book>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT B.* FROM Books B JOIN Favorites F ON B.BookID = F.BookID WHERE F.UserID = @uid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Book(
                        (int)reader["BookID"],
                        reader["Title"].ToString(),
                        reader["Author"].ToString(),
                        reader["Genre"].ToString(),
                        reader["PDFPath"].ToString(),
                        reader["CoverImagePath"].ToString()
                    ));
                }
            }
            return list;
        }

        public static void RemoveFavorite(int userId, int bookId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "DELETE FROM Favorites WHERE UserID=@uid AND BookID=@bid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@bid", bookId);
                cmd.ExecuteNonQuery();
            }
        }
        public static bool SaveFeedback(int userId, string message)
        {
            string username = GetUsernameByID(userId);

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Feedbacks (UserID, Username, Message, SubmittedAt)
                       VALUES (@uid, @uname, @msg, GETDATE())";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@uname", username ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@msg", message);
                try
                {
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Saving feedback failed: " + ex.Message);
                    return false;
                }
            }
        }

        public static string GetUsernameByID(int userId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT Username FROM Users WHERE UserID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "Unknown";
            }
        }


        // Optional: a single place to keep PDFs & Covers. 
        public static string GetBooksLibraryPath()
        {
            string root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BookNest", "Books");
            Directory.CreateDirectory(root);
            return root;
        }
        public static string GetCoversLibraryPath()
        {
            string root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BookNest", "Covers");
            Directory.CreateDirectory(root);
            return root;
        }


        // Read the active plan for a user. Return "" if none.
        public static string GetUserPlan(int userId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                // If you track dates, keep the EndDate filter. If not, remove the EndDate condition.
                string query = @"SELECT TOP(1) [Plan]
                         FROM Subscriptions 
                         WHERE UserID = @uid 
                         ORDER BY SubscriptionID DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    object result = cmd.ExecuteScalar();
                    return result == null ? "" : result.ToString();
                }
            }
        }
        public static UserDto GetUserByID(int userId)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "SELECT UserID, Username, Email, ContactNo, Role FROM Users WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new UserDto
            {
                UserID = (int)r["UserID"],
                Username = r["Username"].ToString(),
                Email = r["Email"].ToString(),
                ContactNo = r["ContactNo"].ToString(),
                Role = r["Role"].ToString()
            };
        }
        public static bool UpdateUserInfo(int userId, string username, string email, string contactNo, string newPassword)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            // build SQL to optionally update password
            string sqlNoPwd = @"UPDATE Users
                                SET Username=@uname, Email=@mail, ContactNo=@contact
                                WHERE UserID=@uid";

            string sqlWithPwd = @"UPDATE Users
                                  SET Username=@uname, Email=@mail, ContactNo=@contact, PasswordHash=@pwd
                                  WHERE UserID=@uid";

            bool changePwd = !string.IsNullOrWhiteSpace(newPassword);
            var cmd = new SqlCommand(changePwd ? sqlWithPwd : sqlNoPwd, conn);

            cmd.Parameters.AddWithValue("@uname", username);
            cmd.Parameters.AddWithValue("@mail", email);
            cmd.Parameters.AddWithValue("@contact", string.IsNullOrWhiteSpace(contactNo) ? (object)DBNull.Value : contactNo);
            cmd.Parameters.AddWithValue("@uid", userId);

            if (changePwd)
            {
                // hash with BCrypt (work factor 12 is a good default)
                string hashed = BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 12);
                cmd.Parameters.AddWithValue("@pwd", hashed);
            }

            return cmd.ExecuteNonQuery() > 0;
        }

    }
}




  
