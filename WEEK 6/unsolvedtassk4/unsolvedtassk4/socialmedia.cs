using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk4
{
    public class SocialMediaPlatform
    {
        private List<User> users;

        public SocialMediaPlatform()
        {
            users = new List<User>();
        }

        public void AddUser(User user)
        {
            users.Add(user);
            Console.WriteLine($"Welcome {user.Username} to the platform!");
        }

        public User FindUser(string username)
        {
            return users.Find(u => u.Username == username);
        }

        public void DisplayAllUsers()
        {
            Console.WriteLine("\n=== ALL USERS ===");
            foreach (User user in users)
                Console.WriteLine($"• {user.Username} ({user.Email})");
        }
    }
}
