using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solveddtask2
{
    using System;

    namespace DepartmentalStore
    {
        public class Product
        {
            public string name;
            public string category;
            public double price;
            public int stockQuantity;
            public int minStockThreshold;

            public Product(string name, string category, double price, int stockQuantity, int minStockThreshold)
            {
                this.name = name;
                this.category = category;
                this.price = price;
                this.stockQuantity = stockQuantity;
                this.minStockThreshold = minStockThreshold;
            }

            public double GetSalesTax()
            {
                if (category.ToLower() == "grocery") return price * 0.10;
                if (category.ToLower() == "fruit") return price * 0.05;
                return price * 0.15;
            }
        }
    }
}
