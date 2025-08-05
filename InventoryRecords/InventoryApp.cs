using InventoryRecords.Models;

namespace InventoryRecords;

public class InventoryApp
{
    private InventoryLogger<InventoryItem> _logger;

    public InventoryApp(string filePath)
    {
        _logger = new InventoryLogger<InventoryItem>(filePath);
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Laptop", 10, DateTime.Now.AddDays(-5)));
        _logger.Add(new InventoryItem(2, "Mouse", 50, DateTime.Now.AddDays(-3)));
        _logger.Add(new InventoryItem(3, "Keyboard", 25, DateTime.Now.AddDays(-2)));
        _logger.Add(new InventoryItem(4, "Monitor", 15, DateTime.Now.AddDays(-1)));
        _logger.Add(new InventoryItem(5, "Headphones", 30, DateTime.Now));
    }

    public void SaveData()
    {
        try
        {
            _logger.SaveToFile();
            Console.WriteLine("Data saved successfully to file.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving data: {ex.Message}");
        }
    }

    public void LoadData()
    {
        try
        {
            _logger.LoadFromFile();
            Console.WriteLine("Data loaded successfully from file.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading data: {ex.Message}");
        }
    }

    public void PrintAllItems()
    {
        var items = _logger.GetAll();
        
        if (items.Count == 0)
        {
            Console.WriteLine("No inventory items found.");
            return;
        }

        Console.WriteLine("=== Inventory Items ===");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Date Added: {item.DateAdded:yyyy-MM-dd}");
        }
        Console.WriteLine($"Total Items: {items.Count}");
        Console.WriteLine();
    }
} 