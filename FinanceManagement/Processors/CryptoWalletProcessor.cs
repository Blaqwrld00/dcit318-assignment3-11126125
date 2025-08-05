using FinanceManagement.Interfaces;
using FinanceManagement.Models;

namespace FinanceManagement.Processors;

public class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Processing Crypto Wallet: Amount ${transaction.Amount:F2} for {transaction.Category}");
    }
}