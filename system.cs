using System;




namespace InventoryManagementSystem
{
    interface IInventoryOperations
    {
        void AddProduct(Product product);
        void RemoveProduct(int id);
        void UpdateProduct(int id, double newPrice, int newQuantity);
        void DisplayInventory();
    }

    class Item
    {
        private int id;
        private string name;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Name: " + Name);
        }
    }

    class Supplier
    {
        private int id;
        private string name;
        private string phone;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public void DisplaySupplier()
        {
            Console.WriteLine("Supplier ID: " + Id);
            Console.WriteLine("Supplier Name: " + Name);
            Console.WriteLine("Supplier Phone: " + Phone);
        }
    }

    class Product : Item
    {
        private double price;
        private int quantity;
        private Supplier supplier;

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public Supplier Supplier
        {
            get { return supplier; }
            set { supplier = value; }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("----------------------");
            Console.WriteLine("Product ID: " + Id);
            Console.WriteLine("Product Name: " + Name);
            Console.WriteLine("Price: " + Price);
            Console.WriteLine("Quantity: " + Quantity);

            if (Supplier != null)
            {
                Console.WriteLine("Supplier Name: " + Supplier.Name);
                Console.WriteLine("Supplier Phone: " + Supplier.Phone);
            }

            Console.WriteLine("----------------------");
        }
    }

    class Inventory : IInventoryOperations
    {
        private Product[] products = new Product[100];
        private int count = 0;

        public void AddProduct(Product product)
        {
            if (count < products.Length)
            {
                products[count] = product;
                count++;
                Console.WriteLine("Product added successfully.");
            }
            else
            {
                Console.WriteLine("Inventory is full.");
            }
        }

        public void RemoveProduct(int id)
        {
            int index = -1;

            for (int i = 0; i < count; i++)
            {
                if (products[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                for (int i = index; i < count - 1; i++)
                {
                    products[i] = products[i + 1];
                }

                products[count - 1] = null;
                count--;

                Console.WriteLine("Product removed successfully.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public void UpdateProduct(int id, double newPrice, int newQuantity)
        {
            for (int i = 0; i < count; i++)
            {
                if (products[i].Id == id)
                {
                    products[i].Price = newPrice;
                    products[i].Quantity = newQuantity;
                    Console.WriteLine("Product updated successfully.");
                    return;
                }
            }

            Console.WriteLine("Product not found.");
        }

        public void DisplayInventory()
        {
            if (count == 0)
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            Console.WriteLine("\n===== Inventory Products =====");

            for (int i = 0; i < count; i++)
            {
                products[i].DisplayInfo();
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();

            int choice;

            do
            {
                Console.WriteLine("\n===== Inventory Management System =====");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Remove Product");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Display Inventory");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Product product = new Product();

                    Console.Write("Enter Product ID: ");
                    product.Id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Product Name: ");
                    product.Name = Console.ReadLine();

                    Console.Write("Enter Product Price: ");
                    product.Price = double.Parse(Console.ReadLine());

                    Console.Write("Enter Product Quantity: ");
                    product.Quantity = int.Parse(Console.ReadLine());

                    Supplier supplier = new Supplier();

                    Console.Write("Enter Supplier ID: ");
                    supplier.Id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Supplier Name: ");
                    supplier.Name = Console.ReadLine();

                    Console.Write("Enter Supplier Phone: ");
                    supplier.Phone = Console.ReadLine();

                    product.Supplier = supplier;

                    inventory.AddProduct(product);
                }
                else if (choice == 2)
                {
                    Console.Write("Enter Product ID to remove: ");
                    int id = int.Parse(Console.ReadLine());

                    inventory.RemoveProduct(id);
                }
                else if (choice == 3)
                {
                    Console.Write("Enter Product ID to update: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter New Price: ");
                    double price = double.Parse(Console.ReadLine());

                    Console.Write("Enter New Quantity: ");
                    int quantity = int.Parse(Console.ReadLine());

                    inventory.UpdateProduct(id, price, quantity);
                }
                else if (choice == 4)
                {
                    inventory.DisplayInventory();
                }
                else if (choice == 5)
                {
                    Console.WriteLine("Program ended.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }

            } while (choice != 5);

            Console.ReadKey();
        }
    }
}
