using FinanceManagement.Accounts;
using FinanceManagement.Models;
using FinanceManagement.Processors;

namespace FinanceManagement;

public class FinanceApp
{
    private List<Transaction> _transactions = new();

    public void Run()
    {
        // i. Instantiate a SavingsAccount with an account number and initial balance (e.g., 1000)
        var savingsAccount = new SavingsAccount("SA001", 1000m);
        Console.WriteLine($"Initial balance: ${savingsAccount.Balance:F2}");

        // ii. Create three Transaction records with sample values
        var transaction1 = new Transaction(1, DateTime.Now, 50.00m, "Groceries");
        var transaction2 = new Transaction(2, DateTime.Now, 75.50m, "Utilities");
        var transaction3 = new Transaction(3, DateTime.Now, 25.00m, "Entertainment");

        // iii. Use the following processors to process each transaction
        var mobileMoneyProcessor = new MobileMoneyProcessor();
        var bankTransferProcessor = new BankTransferProcessor();
        var cryptoWalletProcessor = new CryptoWalletProcessor();

        // Process transactions
        mobileMoneyProcessor.Process(transaction1);
        bankTransferProcessor.Process(transaction2);
        cryptoWalletProcessor.Process(transaction3);

        // iv. Apply each transaction to the SavingsAccount using ApplyTransaction
        savingsAccount.ApplyTransaction(transaction1);
        savingsAccount.ApplyTransaction(transaction2);
        savingsAccount.ApplyTransaction(transaction3);

        // v. Add all transactions to _transactions
        _transactions.Add(transaction1);
        _transactions.Add(transaction2);
        _transactions.Add(transaction3);

        Console.WriteLine($"\nFinal balance: ${savingsAccount.Balance:F2}");
        Console.WriteLine($"Total transactions processed: {_transactions.Count}");
    }
}