using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapuasCakeAndPastriesSystem
{
    public class Order
    {
        private String orderID;
        private String customerName;
        private String contactNumber;
        private String productName;
        private int quantity;
        private String size;
        private String specialInstructions;
        private String status;
        private String pickupDate;
        private String pickupTime;
        private double totalAmount;

        public Order(String orderID, String customerName, String contactNumber, String productName,
            int quantity, String size, String specialInstructions, String status, String pickupDate,
            String pickupTime, double totalAmount)
        {
            this.orderID = orderID;
            this.customerName = customerName;
            this.contactNumber = contactNumber;
            this.productName = productName;
            this.quantity = quantity;
            this.size = size;
            this.specialInstructions = specialInstructions;
            this.status = status;
            this.pickupDate = pickupDate;
            this.pickupTime = pickupTime;
            this.totalAmount = totalAmount;
        }

        public String OrderID
        {
            get { return this.orderID; }
            set { this.orderID = value; }
        }

        public String CustomerName
        {
            get { return this.customerName; }
            set { this.customerName = value; }
        }

        public String ContactNumber
        {
            get { return this.contactNumber; }
            set { this.contactNumber = value; }
        }

        public String ProductName
        {
            get { return this.productName; }
            set { this.productName = value; }
        }

        public int Quantity
        {
            get { return this.quantity; }
            set { this.quantity = value; }
        }

        public String Size
        {
            get { return this.size; }
            set { this.size = value; }
        }

        public String SpecialInstructions
        {
            get { return this.specialInstructions; }
            set { this.specialInstructions = value; }
        }

        public String Status
        {
            get { return this.status; }
            set { this.status = value; }
        }

        public String PickupDate
        {
            get { return this.pickupDate; }
            set { this.pickupDate = value; }
        }

        public String PickupTime
        {
            get { return this.pickupTime; }
            set { this.pickupTime = value; }
        }

        public double TotalAmount
        {
            get { return this.totalAmount; }
            set { this.totalAmount = value; }
        }
    }
}