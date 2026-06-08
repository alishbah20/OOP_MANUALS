using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtassk3
{
    public class MenuItem
    {
        public string name;
        public string type;
        public int price;

        public MenuItem(string name, string type, int price)
        {
            this.name = name;
            this.type = type;
            this.price = price;
        }
    }

    public class CoffeeShop
    {
        public string name;
        public List<MenuItem> menu = new List<MenuItem>();
        public Queue<string> orders = new Queue<string>();

        public CoffeeShop(string name)
        {
            this.name = name;
        }

        public void addMenuItem(MenuItem item)
        {
            menu.Add(item);
        }

        public string addOrder(string itemName)
        {
            foreach (MenuItem item in menu)
            {
                if (item.name == itemName)
                {
                    orders.Enqueue(itemName);
                    return "Order added!";
                }
            }
            return "Item not available!";
        }

        public string fulfillOrder()
        {
            if (orders.Count == 0)
                return "All orders have been fulfilled!";
            string item = orders.Dequeue();
            return "The " + item + " is ready!";
        }

        public int dueAmount()
        {
            int total = 0;
            foreach (string order in orders)
            {
                foreach (MenuItem item in menu)
                {
                    if (item.name == order)
                        total += item.price;
                }
            }
            return total;
        }
    }

    class Program
    {
        static void Main()
        {
            CoffeeShop shop = new CoffeeShop("Tesha Coffee Shop");
            shop.addMenuItem(new MenuItem("Lemonade", "Drink", 50));
            shop.addMenuItem(new MenuItem("iced coffee", "Drink", 140));
            shop.addMenuItem(new MenuItem("cinnamon roll", "Food", 150));

            Console.WriteLine(shop.addOrder("cinnamon roll"));
            Console.WriteLine(shop.addOrder("iced coffee"));
            Console.WriteLine("Total Amount: " + shop.dueAmount());
            Console.WriteLine(shop.fulfillOrder());
            Console.WriteLine(shop.fulfillOrder());
            Console.WriteLine(shop.fulfillOrder());
        }
    }

}
