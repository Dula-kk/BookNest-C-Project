using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest
{
    public class EndUser : User
    {
        public EndUser(int userID, string username) : base(userID, username, "EndUser") { }

        public override void LoadDashboard()
        {
            var dashboard = new UserDashboard(this.UserID, this.Username);
            dashboard.Show();
        }

        public bool HasSubscription()
        {
            return Subscription.IsSubscribed(this.UserID);
        }
    }
}
