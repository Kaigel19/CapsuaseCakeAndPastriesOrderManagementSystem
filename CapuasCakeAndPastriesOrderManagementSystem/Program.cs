using System;
using System.Collections;
using System.Windows.Forms;

namespace CapuasCakeAndPastriesSystem
{
    internal static class Program
    {
        public static ArrayList orders = new ArrayList();
        public static ArrayList products = new ArrayList();
        public static ArrayList customers = new ArrayList();
        public static string currentAdminUsername = "admin";
        public static string currentAdminPassword = "admin";
        public static string shopName = "Capua's Cake & Pastries";
        public static string shopAddress = "123 Bakeshop Street, Manila";
        public static string shopContact = "0912-345-6789";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LoadSampleData();

            // Application.Run(new LoginForm()); <-- Uncomment this if the LoginForm.cs is made
        }

        public static void LoadSampleData()
        {
            // SAMPLE PRODUCTS
            products.Add(new Product("P001", "Chocolate Cake", "Cake", 1200.00, "Rich chocolate cake with ganache"));
            products.Add(new Product("P002", "Ube Cake", "Cake", 1000.00, "Purple yam cake with cream cheese"));
            products.Add(new Product("P003", "Ensaymada", "Pastry", 50.00, "Soft brioche with butter and sugar"));
            products.Add(new Product("P004", "Croissant", "Pastry", 80.00, "Buttery and flaky French pastry"));
            products.Add(new Product("P005", "Red Velvet Cake", "Cake", 1300.00, "Red velvet with cream cheese frosting"));
            products.Add(new Product("P006", "Cheese Bread", "Bread", 45.00, "Soft bread filled with cheese"));

            // SAMPLE CUSTOMERS
            customers.Add(new Customer("C001", "Maria Santos", "09171234567", 2));
            customers.Add(new Customer("C002", "Juan Dela Cruz", "09181234568", 1));
            customers.Add(new Customer("C003", "Ana Reyes", "09191234569", 3));
            customers.Add(new Customer("C004", "Pedro Gonzales", "09201234560", 0));

            // SAMPLE ORDERS
            orders.Add(new Order("ORD001", "Maria Santos", "09171234567", "Chocolate Cake", 1, "Medium", "Happy Birthday Maria!", "picked up", "2026-04-26", "2:00 PM", 1200.00));
            orders.Add(new Order("ORD002", "Juan Dela Cruz", "09181234568", "Ensaymada", 6, "Regular", "", "ready", "2026-04-25", "4:00 PM", 300.00));
            orders.Add(new Order("ORD003", "Ana Reyes", "09191234569", "Ube Cake", 1, "Large", "Congratulations!", "baking", "2026-04-27", "11:00 AM", 1000.00));
            orders.Add(new Order("ORD004", "Maria Santos", "09171234567", "Croissant", 4, "Regular", "", "pending", "2026-04-28", "9:00 AM", 320.00));
            orders.Add(new Order("ORD005", "Pedro Gonzales", "09201234560", "Red Velvet Cake", 1, "Medium", "For wedding", "pending", "2026-04-29", "3:00 PM", 1300.00));
        }
    }
}