using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CHALLENGE_04
{
    using System;

    class Account
    {
        public string title;
        public int accNo;
        public double balance;

        public void Deposit(double amount)
        {
            balance += amount;
        }

        public void Show()
        {
            Console.WriteLine(title + " | Balance: " + balance);
        }
    }

    class StudentAccount : Account
    {
        double limit = 500000;

        public void Withdraw(double amount)
        {
            if (amount <= balance && amount <= limit)
            {
                balance -= amount;
                Console.WriteLine("Withdraw Successful");
            }
            else
            {
                Console.WriteLine("Limit Exceeded");
            }
        }
    }

    class SavingAccount : Account
    {
        public void AddProfit()
        {
            balance += balance * 0.1; 
        }
    }

    class Program
    {
        static void Main()
        {
            StudentAccount s = new StudentAccount();
            s.title = "Student Account";
            s.balance = 10000;

            s.Deposit(5000);
            s.Withdraw(3000);
            s.Show();

            SavingAccount sa = new SavingAccount();
            sa.title = "Saving Account";
            sa.balance = 20000;

            sa.AddProfit();
            sa.Show();
        }
    }
}
