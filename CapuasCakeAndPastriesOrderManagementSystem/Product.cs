using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapuasCakeAndPastriesSystem
{
    public class Product
    {
        private String productID;
        private String productName;
        private String category;
        private double price;
        private String description;

        public Product(String productID, String productName, String category, double price, String description)
        {
            this.productID = productID;
            this.productName = productName;
            this.category = category;
            this.price = price;
            this.description = description;
        }

        public String ProductID
        {
            get { return this.productID; }
            set { this.productID = value; }
        }

        public String ProductName
        {
            get { return this.productName; }
            set { this.productName = value; }
        }

        public String Category
        {
            get { return this.category; }
            set { this.category = value; }
        }

        public double Price
        {
            get { return this.price; }
            set { this.price = value; }
        }

        public String Description
        {
            get { return this.description; }
            set { this.description = value; }
        }
    }
}
