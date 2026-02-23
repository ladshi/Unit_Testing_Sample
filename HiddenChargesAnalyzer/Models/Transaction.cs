namespace HiddenChargesAnalyzer.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public decimal ServiceCharge { get; set; }
        public decimal BankCharge { get; set; }
        public decimal TotalAmount => Amount + ServiceCharge + BankCharge;
    }
}
