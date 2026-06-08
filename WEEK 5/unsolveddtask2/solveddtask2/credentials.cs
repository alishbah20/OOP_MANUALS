using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solveddtask2
{
    using System;
    using System.Collections.Generic;

    namespace DepartmentalStore
    {
        public class Credentials
        {
            public string username;
            public string password;
            public string role;

            public Credentials(string username, string password, string role)
            {
                this.username = username;
                this.password = password;
                this.role = role;
            }

            public static List<Credentials> users = new List<Credentials>();

            static Credentials()
            {
                users.Add(new Credentials("admin", "admin123", "admin"));
                users.Add(new Credentials("customer", "cust123", "customer"));
            }

            public static Credentials SignIn(string username, string password)
            {
                foreach (Credentials u in users)
                    if (u.username == username && u.password == password) return u;
                return null;
            }

            public static void SignUp()
            {
                Console.Write("Enter Username: ");
                string username = Console.ReadLine();

                foreach (Credentials u in users)
                    if (u.username == username) { Console.WriteLine("Username exists!"); return; }

                Console.Write("Enter Password: ");
                string password = Console.ReadLine();
                Console.Write("Enter Role (admin/customer): ");
                string role = Console.ReadLine();

                users.Add(new Credentials(username, password, role));
                Console.WriteLine("User registered!");
            }
        }
    }
}
