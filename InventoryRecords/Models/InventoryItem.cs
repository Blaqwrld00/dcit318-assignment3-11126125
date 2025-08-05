using InventoryRecords.Interfaces;

namespace InventoryRecords.Models;

public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity; 