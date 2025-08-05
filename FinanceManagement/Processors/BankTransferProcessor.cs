using FinanceManagement.Interfaces;
using FinanceManagement.Models;

namespace FinanceManagement.Processors;

public class BankTransferProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Processing Bank Transfer: Amount ${transaction.Amount:F2} for {transaction.Category}");
    }
}