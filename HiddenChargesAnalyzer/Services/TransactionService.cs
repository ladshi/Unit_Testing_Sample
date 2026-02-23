using HiddenChargesAnalyzer.Models;
using HiddenChargesAnalyzer.Services;

namespace HiddenChargesAnalyzer.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly List<Transaction> _transactions = new();
        public void AddTransaction(Transaction tx) => _transactions.Add(tx);

        public decimal CalculateTotalHiddenCharges(int userId)
        {
            return _transactions
                .Where(t => t.UserId == userId)
                .Sum(t => t.ServiceCharge + t.BankCharge);
        }
    }
}