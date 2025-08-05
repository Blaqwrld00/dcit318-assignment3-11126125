# DCIT 318 – Programming II: Assignment 3

## 📘 Project Title
**Modular Applications in C# – OOP, Collections, Interfaces, Exception Handling, and File I/O**

## 📌 Course Information
- **Course Code:** DCIT 318  
- **Course Title:** Programming II  
- **Assignment:** 3  
- **Language:** C#  
- **Environment:** Console Applications  
- **Author:** Isaac Aiseko  
- **Institution:** University of Ghana  

---

## 📖 Overview

This assignment involves implementing five modular C# applications that demonstrate advanced features of the language, including:

- Records and sealed classes
- Interfaces and inheritance
- Generics and collections
- Custom exceptions
- File reading and writing

Each question focuses on a different real-world system and is designed to showcase proper design, data safety, reusability, and exception handling.

---

## 🔹 Question 1 – Finance Management System

### ✅ Features:
- Uses **records** to define immutable `Transaction` objects
- Implements **ITransactionProcessor** interface with `BankTransfer`, `MobileMoney`, and `CryptoWallet` classes
- Defines a sealed `SavingsAccount` subclass with transaction logic
- Simulates system behavior via `FinanceApp`

### 📦 Components:
- `Transaction` (record)
- `ITransactionProcessor` (interface)
- `Account` (base class)
- `SavingsAccount` (sealed class)
- `FinanceApp` (main logic runner)

---

## 🔹 Question 2 – Healthcare Management System

### ✅ Features:
- Implements a **generic repository** for `Patient` and `Prescription` entities
- Uses **Dictionary** to group prescriptions by patient ID
- Implements methods to fetch prescriptions per patient
- Uses functional programming techniques like `Func<T, bool>`

### 📦 Components:
- `Repository<T>`
- `Patient`, `Prescription` classes
- `HealthSystemApp` with:
  - `SeedData()`
  - `BuildPrescriptionMap()`
  - `PrintAllPatients()`
  - `PrintPrescriptionsForPatient(int id)`

---

## 🔹 Question 3 – Warehouse Inventory Management

### ✅ Features:
- Implements **marker interface** `IInventoryItem`
- Defines two product types: `ElectronicItem` and `GroceryItem`
- Uses **generic inventory repository** with custom exceptions:
  - `DuplicateItemException`
  - `ItemNotFoundException`
  - `InvalidQuantityException`
- Demonstrates exception handling with try-catch blocks

### 📦 Components:
- `InventoryRepository<T>` (generic class)
- `WareHouseManager` with:
  - `SeedData()`
  - `PrintAllItems<T>()`
  - `IncreaseStock<T>()`
  - `RemoveItemById<T>()`

---

## 🔹 Question 4 – Grading System with File I/O

### ✅ Features:
- Reads student scores from `.txt` file
- Validates data and assigns grades
- Writes a formatted summary to output file
- Handles errors with custom exceptions:
  - `InvalidScoreFormatException`
  - `MissingFieldException`

### 📦 Components:
- `Student` class with `GetGrade()`
- `StudentResultProcessor` with:
  - `ReadStudentsFromFile(string path)`
  - `WriteReportToFile(List<Student>, string path)`

---

## 🔹 Question 5 – Inventory Logger with Records and File Storage

### ✅ Features:
- Uses C# **records** to define immutable inventory data
- Implements **marker interface** `IInventoryEntity`
- Builds **generic inventory logger** for file persistence
- Saves and loads data using file I/O and JSON/streaming
- Handles file errors safely

### 📦 Components:
- `InventoryItem` (record)
- `InventoryLogger<T>` (generic class)
- `InventoryApp` with:
  - `SeedSampleData()`
  - `SaveData()`
  - `LoadData()`
  - `PrintAllItems()`

---

## 🧪 How to Run

Each question is implemented in a modular format (one app per question):

1. Open solution in Visual Studio or any C#-compatible IDE.
2. Build the solution.
3. Run the appropriate class with a `Main()` method.
4. For file-based operations, ensure input files are placed in the correct directory.

---

## ⚙️ Technologies Used

- C# (.NET Core)
- Records, interfaces, sealed classes
- Generics and collections
- Exception handling
- File input/output with StreamReader/StreamWriter
- JSON serialization (optional for Question 5)

---

## 📂 Folder Structure (Suggested)


---

## 🧠 Learning Outcomes

- Applied advanced C# OOP design principles
- Built scalable and reusable systems with generics
- Handled real-world exceptions with custom error messages
- Implemented file operations for persistent data storage
- Modeled clean architecture with modular and maintainable code

---

## 📌 Author

- **Name:** Issaka Issifu  
- **Course:** DCIT 318 – Programming II  
- **Student ID:** 11126125 
- **Email:** [iissifu009@st.ug.edu.gh]  

---

## 📝 Notes

- Each module was committed separately to ensure modular development.
- This project demonstrates the integration of practical programming concepts aligned with real-world systems such as finance, health, inventory, and education.

---

