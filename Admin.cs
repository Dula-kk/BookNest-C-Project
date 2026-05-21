using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Data.SqlClient;
namespace BookNest
{
    public class Admin : User
    {
        public Admin(int userID, string username) : base(userID, username, "Admin") { }

        public override void LoadDashboard()
        {
            AdminDashboard dashboard = new AdminDashboard(this);
            dashboard.Show();
        }
    }

}
