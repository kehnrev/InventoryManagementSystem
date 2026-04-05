using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementSystem
{
    class Program
    {
        private static List<Category> categories = new List<Category>();
        private static List<Supplier> suppliers = new List<Supplier>();
        private static List<Product> products = new List<Product>();
        private static List<User> users = new List<User>();
        private static List<TransactionRecord> transactions = new List<TransactionRecord>();

        private static int categoryIdCounter = 1;
        private static int supplierIdCounter = 1;
        private static int productIdCounter = 1;
        private static int transactionIdCounter = 1;

        private static User currentUser;

        static void Main(string[] args)
        {
            currentUser = new User(1, "Admin", "Administrator");
            users.Add(currentUser);

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("======================================");
                Console.WriteLine("    INVENTORY MANAGEMENT SYSTEM       ");
                Console.WriteLine("======================================");
                Console.WriteLine("1.  Add Category");
                Console.WriteLine("2.  Add Supplier");
                Console.WriteLine("3.  Add Product");
                Console.WriteLine("4.  View All Products");
                Console.WriteLine("5.  Search Products");
                Console.WriteLine("6.  Update Product");
                Console.WriteLine("7.  Delete Product");
                Console.WriteLine("8.  Restock Product");
                Console.WriteLine("9.  Deduct Stock");
                Console.WriteLine("10. View Transaction History");
                Console.WriteLine("11. Show Low-Stock Items");
                Console.WriteLine("12. Compute Total Inventory Value");
                Console.WriteLine("0.  Exit");
                Console.WriteLine("======================================");

                int choice = ReadValidInt("Enter your choice (0-12): ");

                try
                {
                    switch (choice)
                    {
                        case 1: AddCategory(); break;
                        case 2: AddSupplier(); break;
                        case 3: AddProduct(); break;
                        case 4: ViewProducts(); break;
                        case 5: SearchProducts(); break;
                        case 6: UpdateProduct(); break;
                        case 7: DeleteProduct(); break;
                        case 8: RestockProduct(); break;
                        case 9: DeductStock(); break;
                        case 10: ViewTransactions(); break;
                        case 11: ShowLowStockItems(); break;
                        case 12: ComputeTotalValue(); break;
                        case 0: isRunning = false; break;
                        default: Console.WriteLine("Invalid option. Please choose a number between 0 and 12."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERROR]: {ex.Message}");
                }

                if (isRunning)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey();
                }
            }
        }

        static void AddCategory()
        {
            Console.WriteLine("\n--- ADD CATEGORY ---");
            string name = ReadValidText("Enter Category Name (Letters only): ");
            categories.Add(new Category(categoryIdCounter++, name));
            Console.WriteLine("Category added successfully!");
        }

        static void AddSupplier()
        {
            Console.WriteLine("\n--- ADD SUPPLIER ---");
            string name = ReadValidText("Enter Supplier Name (Letters only): ");
            string contact = ReadValidString("Enter Supplier Contact Info: ");
            suppliers.Add(new Supplier(supplierIdCounter++, name, contact));
            Console.WriteLine("Supplier added successfully!");
        }

        static void AddProduct()
        {
            Console.WriteLine("\n--- ADD PRODUCT ---");

            if (categories.Count == 0 || suppliers.Count == 0)
            {
                Console.WriteLine("[ERROR] You must add at least one Category and one Supplier first.");
                return;
            }

            string name = ReadValidText("Enter Product Name (Letters only): ");
            decimal price = ReadValidDecimal("Enter Price: ");
            int quantity = ReadValidInt("Enter Initial Quantity: ");

            Console.WriteLine("\nAvailable Categories:");
            foreach (var c in categories) Console.WriteLine($"[{c.Id}] {c.Name}");
            int catId = ReadValidInt("Enter Category ID: ", id => categories.Any(x => x.Id == id));

            Console.WriteLine("\nAvailable Suppliers:");
            foreach (var s in suppliers) Console.WriteLine($"[{s.Id}] {s.Name}");
            int supId = ReadValidInt("Enter Supplier ID: ", id => suppliers.Any(x => x.Id == id));

            products.Add(new Product(productIdCounter++, name, price, quantity, catId, supId));
            Console.WriteLine("Product added successfully!");
        }

        static void ViewProducts()
        {
            Console.WriteLine("\n--- ALL PRODUCTS ---");
            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            PrintProductTable(products);
        }

        static void SearchProducts()
        {
            Console.WriteLine("\n--- SEARCH PRODUCTS ---");
            string keyword = ReadValidString("Enter search keyword (ID or Name): ").ToLower();

            var results = products.Where(p =>
                p.Id.ToString() == keyword ||
                p.Name.ToLower().Contains(keyword)
            ).ToList();

            if (results.Count == 0)
                Console.WriteLine("No matching products found.");
            else
                PrintProductTable(results);
        }

        static void UpdateProduct()
        {
            Console.WriteLine("\n--- UPDATE PRODUCT ---");
            int id = ReadValidInt("Enter Product ID to update: ");
            Product product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            string name = ReadValidText($"Enter New Name (Current: {product.Name}, Letters only): ");
            decimal price = ReadValidDecimal($"Enter New Price (Current: {product.Price:C}): ");

            int catId = ReadValidInt($"Enter New Category ID (Current: {product.CategoryId}): ", i => categories.Any(c => c.Id == i));
            int supId = ReadValidInt($"Enter New Supplier ID (Current: {product.SupplierId}): ", i => suppliers.Any(s => s.Id == i));

            product.UpdateDetails(name, price, catId, supId);
            Console.WriteLine("Product updated successfully!");
        }

        static void DeleteProduct()
        {
            Console.WriteLine("\n--- DELETE PRODUCT ---");
            int id = ReadValidInt("Enter Product ID to delete: ");
            Product product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            products.Remove(product);
            Console.WriteLine("Product deleted successfully!");
        }

        static void RestockProduct()
        {
            Console.WriteLine("\n--- RESTOCK PRODUCT ---");
            int id = ReadValidInt("Enter Product ID to restock: ");
            Product product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            int amount = ReadValidInt("Enter amount to add: ");
            try
            {
                product.AddStock(amount);
                transactions.Add(new TransactionRecord(transactionIdCounter++, product.Id, "RESTOCK", amount, currentUser.Id));
                Console.WriteLine("Stock added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }

        static void DeductStock()
        {
            Console.WriteLine("\n--- DEDUCT STOCK ---");
            int id = ReadValidInt("Enter Product ID to deduct from: ");
            Product product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            int amount = ReadValidInt("Enter amount to deduct: ");
            try
            {
                product.DeductStock(amount);
                transactions.Add(new TransactionRecord(transactionIdCounter++, product.Id, "DEDUCT", amount, currentUser.Id));
                Console.WriteLine("Stock deducted successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }

        static void ViewTransactions()
        {
            Console.WriteLine("\n--- TRANSACTION HISTORY ---");
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions recorded yet.");
                return;
            }

            Console.WriteLine($"{"Txn ID",-10} | {"Product ID",-12} | {"Type",-10} | {"Qty",-5} | {"User ID",-10} | {"Date"}");
            Console.WriteLine(new string('-', 80));
            foreach (var t in transactions)
            {
                Console.WriteLine($"{t.Id,-10} | {t.ProductId,-12} | {t.Type,-10} | {t.Quantity,-5} | {t.UserId,-10} | {t.Date}");
            }
        }

        static void ShowLowStockItems()
        {
            Console.WriteLine("\n--- LOW STOCK ITEMS ---");
            int threshold = ReadValidInt("Enter low-stock threshold quantity: ");

            var lowStockProducts = products.Where(p => p.Quantity <= threshold).ToList();

            if (lowStockProducts.Count == 0)
                Console.WriteLine($"No products with stock {threshold} or below.");
            else
                PrintProductTable(lowStockProducts);
        }

        static void ComputeTotalValue()
        {
            Console.WriteLine("\n--- TOTAL INVENTORY VALUE ---");
            decimal totalValue = products.Sum(p => p.Price * p.Quantity);
            Console.WriteLine($"The total value of all items currently in inventory is: {totalValue:C}");
        }

        static void PrintProductTable(List<Product> productList)
        {
            Console.WriteLine($"{"ID",-5} | {"Name",-20} | {"Price",-10} | {"Qty",-5} | {"Cat ID",-8} | {"Sup ID",-8}");
            Console.WriteLine(new string('-', 70));
            foreach (var p in productList)
            {
                Console.WriteLine($"{p.Id,-5} | {p.Name,-20} | {p.Price,-10:C} | {p.Quantity,-5} | {p.CategoryId,-8} | {p.SupplierId,-8}");
            }
        }

        static string ReadValidText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                    continue;
                }

                if (input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    return input.Trim();
                }

                Console.WriteLine("Invalid input! Please enter letters only (no numbers allowed).");
            }
        }

        static int ReadValidInt(string prompt, Func<int, bool> validationRule = null)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    if (validationRule == null || validationRule(result))
                        return result;
                    else
                        Console.WriteLine("Number is valid, but violates business rules (e.g., ID not found).");
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a whole number, not letters or symbols.");
                }
            }
        }

        static decimal ReadValidDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0)
                {
                    return result;
                }
                Console.WriteLine("Invalid input! Please enter a valid positive number.");
            }
        }

        static string ReadValidString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }
    }
}