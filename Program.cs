using FinanceManagement;
using HealthcareSystem;
using WarehouseSystem;
using GradingSystem;
using InventoryRecords;

namespace Assignment3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Assignment 3 - C# Systems ===");
        Console.WriteLine();
        Console.WriteLine("Choose a system to run:");
        Console.WriteLine("1. Finance Management System");
        Console.WriteLine("2. Healthcare Management System");
        Console.WriteLine("3. Warehouse Inventory Management System");
        Console.WriteLine("4. School Grading System");
        Console.WriteLine("5. Inventory Records System");
        Console.WriteLine();
        Console.Write("Enter your choice (1, 2, 3, 4, or 5): ");

        var choice = Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine(new string('=', 50));
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                RunFinanceSystem();
                break;
            case "2":
                RunHealthcareSystem();
                break;
            case "3":
                RunWarehouseSystem();
                break;
            case "4":
                RunGradingSystem();
                break;
            case "5":
                RunInventoryRecordsSystem();
                break;
            default:
                Console.WriteLine("Invalid choice. Running Finance Management System by default.");
                RunFinanceSystem();
                break;
        }
    }

    static void RunWarehouseSystem()
    {
        var warehouseManager = new WareHouseManager();

        // Seed data
        warehouseManager.SeedData();

        // Print all grocery items
        warehouseManager.PrintAllItems(warehouseManager.Groceries);

        // Print all electronic items
        warehouseManager.PrintAllItems(warehouseManager.Electronics);

        // Test exception handling
        Console.WriteLine("=== Testing Exception Handling ===");

        // Try to add a duplicate item
        Console.WriteLine("\n1. Testing DuplicateItemException:");
        warehouseManager.AddItem(warehouseManager.Electronics, new WarehouseSystem.Models.ElectronicItem(1, "Duplicate Laptop", 5, "HP", 12));

        // Try to remove a non-existent item
        Console.WriteLine("\n2. Testing ItemNotFoundException:");
        warehouseManager.RemoveItemById(warehouseManager.Electronics, 999);

        // Try to update with invalid quantity
        Console.WriteLine("\n3. Testing InvalidQuantityException:");
        warehouseManager.UpdateItemQuantity(warehouseManager.Groceries, 1, -10);

        // Test successful operations
        Console.WriteLine("\n=== Testing Successful Operations ===");
        warehouseManager.IncreaseStock(warehouseManager.Electronics, 1, 5);
        warehouseManager.UpdateItemQuantity(warehouseManager.Groceries, 2, 50);
    }

    static void RunGradingSystem()
    {
        var processor = new StudentResultProcessor();
        var inputFile = "students_input.txt";
        var outputFile = "student_report.txt";

        try
        {
            // Read students from file
            var students = processor.ReadStudentsFromFile(inputFile);
            Console.WriteLine($"Successfully read {students.Count} students from file.");

            // Write report to file
            processor.WriteReportToFile(students, outputFile);
            Console.WriteLine($"Report written to {outputFile}");

            // Display summary
            Console.WriteLine("\n=== Student Summary ===");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Error: Input file not found - {ex.Message}");
        }
        catch (GradingSystem.Exceptions.InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Error: Invalid score format - {ex.Message}");
        }
        catch (GradingSystem.Exceptions.MissingDataFieldException ex)
        {
            Console.WriteLine($"Error: Missing field - {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    static void RunInventoryRecordsSystem()
    {
        var inventoryFile = "inventory_data.json";
        var app = new InventoryApp(inventoryFile);

        Console.WriteLine("=== Inventory Records System ===");
        
        // Seed sample data
        Console.WriteLine("\n1. Seeding sample data...");
        app.SeedSampleData();
        app.PrintAllItems();

        // Save data to file
        Console.WriteLine("2. Saving data to file...");
        app.SaveData();

        // Clear memory and simulate new session
        Console.WriteLine("\n3. Simulating new session (clearing memory)...");
        var newApp = new InventoryApp(inventoryFile);

        // Load data from file
        Console.WriteLine("4. Loading data from file...");
        newApp.LoadData();

        // Print all items to confirm data recovery
        Console.WriteLine("5. Confirming data recovery:");
        newApp.PrintAllItems();
    }

    static void RunFinanceSystem()
    {
        var financeApp = new FinanceApp();
        financeApp.Run();
    }

    static void RunHealthcareSystem()
    {
        var healthApp = new HealthSystemApp();

        // Seed data
        healthApp.SeedData();

        // Build prescription map
        healthApp.BuildPrescriptionMap();

        // Print all patients
        healthApp.PrintAllPatients();

        // Show prescriptions for a specific patient
        Console.WriteLine("Enter a Patient ID to view their prescriptions (1, 2, or 3):");
        if (int.TryParse(Console.ReadLine(), out int selectedPatientId))
        {
            healthApp.PrintPrescriptionsForPatient(selectedPatientId);
        }
        else
        {
            Console.WriteLine("Invalid input. Showing prescriptions for Patient ID 1:");
            healthApp.PrintPrescriptionsForPatient(1);
        }
    }
}