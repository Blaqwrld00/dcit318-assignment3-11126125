using FinanceManagement.Models;

namespace FinanceManagement.Interfaces;

public interface ITransactionProcessor
{
    void Process(Transaction transaction);
}