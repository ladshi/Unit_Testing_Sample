using HiddenChargesAnalyzer.Models;

namespace HiddenChargesAnalyzer.Services
{
    public interface ITransactionService
    {
        void AddTransaction(Transaction tx);
        decimal CalculateTotalHiddenCharges(int userId);
    }
}
