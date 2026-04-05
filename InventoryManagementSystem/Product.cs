using System;

namespace InventoryManagementSystem
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }
        public int CategoryId { get; private set; }
        public int SupplierId { get; private set; }

        public Product(int id, string name, decimal price, int quantity, int categoryId, int supplierId)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
        }

        // Encapsulated methods for updating state
        public void UpdateDetails(string name, decimal price, int categoryId, int supplierId)
        {
            Name = name;
            Price = price;
            CategoryId = categoryId;
            SupplierId = supplierId;
        }

        public void AddStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
            Quantity += amount;
        }

        public void DeductStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
            if (Quantity < amount) throw new InvalidOperationException("Insufficient stock to deduct.");
            Quantity -= amount;
        }
    }
}