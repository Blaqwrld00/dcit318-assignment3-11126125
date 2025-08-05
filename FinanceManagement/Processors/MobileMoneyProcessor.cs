using FinanceManagement.Interfaces;
using FinanceManagement.Models;

namespace FinanceManagement.Processors;

public class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Processing Mobile Money: Amount ${transaction.Amount:F2} for {transaction.Category}");
    }
}