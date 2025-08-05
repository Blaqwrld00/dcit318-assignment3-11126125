using WarehouseSystem.Models;
using WarehouseSystem.Repositories;
using WarehouseSystem.Interfaces;
using WarehouseSystem.Exceptions;

namespace WarehouseSystem;

public class WareHouseManager
{
    private InventoryRepository<ElectronicItem> _electronics;
    private InventoryRepository<GroceryItem> _groceries;

    public WareHouseManager()
    {
        _electronics = new InventoryRepository<ElectronicItem>();
        _groceries = new InventoryRepository<GroceryItem>();
    }

    public void SeedData()
    {
        // Add 2-3 items of each type
        _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
        _electronics.AddItem(new ElectronicItem(2, "Smartphone", 15, "Samsung", 12));
        _electronics.AddItem(new ElectronicItem(3, "Tablet", 8, "Apple", 18));

        _groceries.AddItem(new GroceryItem(1, "Milk", 50, DateTime.Now.AddDays(7)));
        _groceries.AddItem(new GroceryItem(2, "Bread", 30, DateTime.Now.AddDays(3)));
        _groceries.AddItem(new GroceryItem(3, "Eggs", 100, DateTime.Now.AddDays(14)));
    }

    public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
    {
        var items = repo.GetAllItems();
        
        if (typeof(T) == typeof(ElectronicItem))
        {
            Console.WriteLine("=== Electronic Items ===");
            foreach (var item in items.Cast<ElectronicItem>())
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Brand: {item.Brand}, Warranty: {item.WarrantyMonths} months");
            }
        }
        else if (typeof(T) == typeof(GroceryItem))
        {
            Console.WriteLine("=== Grocery Items ===");
            foreach (var item in items.Cast<GroceryItem>())
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Expiry: {item.ExpiryDate:yyyy-MM-dd}");
            }
        }
        Console.WriteLine();
    }

    public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
    {
        try
        {
            var item = repo.GetItemById(id);
            repo.UpdateQuantity(id, item.Quantity + quantity);
            Console.WriteLine($"Successfully increased stock for item ID {id} by {quantity} units.");
        }
        catch (ItemNotFoundException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (InvalidQuantityException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
    {
        try
        {
            repo.RemoveItem(id);
            Console.WriteLine($"Successfully removed item with ID {id}.");
        }
        catch (ItemNotFoundException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    public void AddItem<T>(InventoryRepository<T> repo, T item) where T : IInventoryItem
    {
        try
        {
            repo.AddItem(item);
            Console.WriteLine($"Successfully added item: {item.Name} (ID: {item.Id})");
        }
        catch (DuplicateItemException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    public void UpdateItemQuantity<T>(InventoryRepository<T> repo, int id, int newQuantity) where T : IInventoryItem
    {
        try
        {
            repo.UpdateQuantity(id, newQuantity);
            Console.WriteLine($"Successfully updated quantity for item ID {id} to {newQuantity}.");
        }
        catch (ItemNotFoundException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (InvalidQuantityException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    // Getters for repositories
    public InventoryRepository<ElectronicItem> Electronics => _electronics;
    public InventoryRepository<GroceryItem> Groceries => _groceries;
} 