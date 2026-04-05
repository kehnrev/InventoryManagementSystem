using System;

namespace InventoryManagementSystem
{
    public class TransactionRecord
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public string Type { get; private set; } // "RESTOCK" or "DEDUCT"
        public int Quantity { get; private set; }
        public DateTime Date { get; private set; }
        public int UserId { get; private set; }

        public TransactionRecord(int id, int productId, string type, int quantity, int userId)
        {
            Id = id;
            ProductId = productId;
            Type = type;
            Quantity = quantity;
            Date = DateTime.Now;
            UserId = userId;
        }
    }
}