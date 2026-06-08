using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask_3
{


    public class Product
    {
        public string name;
        public string category;
        public int price;
        public int stock;
        public int mininstock;

        public float calculateTax()
        {
            float tax;

            if (category == "grocery")
                tax = price * 10 / 100f;
            else if (category == "fruit")
                tax = price * 5 / 100f;
            else
                tax = price * 15 / 100f;

            return tax;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Product p = new Product();
            p.name = "milk";
            p.category = "grocery";
            p.price = 92;
            p.stock = 10;

            float tax = p.calculateTax();
            Console.WriteLine("Tax on milk : " + tax);

            Product p1 = new Product();
            p1.name = "apple";
            p1.category = "fruit";
            p1.price = 22;
            p1.stock = 10;

            float tax1 = p1.calculateTax();
            Console.WriteLine("Tax on apple : " + tax1);
        }
    }
}