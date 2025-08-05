using InventoryRecords.Interfaces;
using System.Text.Json;

namespace InventoryRecords;

public class InventoryLogger<T> where T : IInventoryEntity
{
    private List<T> _log = new();
    private string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Add(T item)
    {
        _log.Add(item);
    }

    public List<T> GetAll()
    {
        return new List<T>(_log);
    }

    public void SaveToFile()
    {
        try
        {
            var jsonString = JsonSerializer.Serialize(_log, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            
            using (var writer = new StreamWriter(_filePath))
            {
                writer.Write(jsonString);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error saving to file: {ex.Message}", ex);
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                _log = new List<T>();
                return;
            }

            using (var reader = new StreamReader(_filePath))
            {
                var jsonString = reader.ReadToEnd();
                if (!string.IsNullOrEmpty(jsonString))
                {
                    _log = JsonSerializer.Deserialize<List<T>>(jsonString) ?? new List<T>();
                }
                else
                {
                    _log = new List<T>();
                }
            }
        }
        catch (JsonException ex)
        {
            throw new Exception($"Error parsing JSON from file: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error loading from file: {ex.Message}", ex);
        }
    }
} 