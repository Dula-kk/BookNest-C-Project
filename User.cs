using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using BCrypt.Net;

namespace BookNest
{
    public abstract class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }

        protected User(int userID, string username, string role)
        {
            UserID = userID;
            Username = username;
            Role = role;
        }

        public abstract void LoadDashboard();
    }
}
