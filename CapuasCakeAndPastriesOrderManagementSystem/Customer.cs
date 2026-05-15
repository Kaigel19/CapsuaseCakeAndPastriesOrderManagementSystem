using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapuasCakeAndPastriesSystem
{
    public class Customer
    {
        private String customerID;
        private String name;
        private String contactNumber;
        private int totalOrders;

        public Customer(String customerID, String name, String contactNumber, int totalOrders)
        {
            this.customerID = customerID;
            this.name = name;
            this.contactNumber = contactNumber;
            this.totalOrders = totalOrders;
        }

        public String CustomerID
        {
            get { return this.customerID; }
            set { this.customerID = value; }
        }

        public String Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        public String ContactNumber
        {
            get { return this.contactNumber; }
            set { this.contactNumber = value; }
        }

        public int TotalOrders
        {
            get { return this.totalOrders; }
            set { this.totalOrders = value; }
        }
    }
}