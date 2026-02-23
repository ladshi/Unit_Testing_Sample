namespace HiddenChargesAnalyzer.Models
{
    public class ChargeAnalysisRequest
    {
        public decimal BaseAmount { get; set; }
        public List<Charge> Charges { get; set; } = new();
    }

    public class Charge
    {
        public string ChargeType { get; set; } = string.Empty; // bank fee, service fee, card fee, etc.
        public decimal ChargeValue { get; set; }
        public ChargeValueType ValueType { get; set; } // Flat or Percentage
        public int RecurrenceCount { get; set; } // monthly or yearly frequency
    }

    public enum ChargeValueType
    {
        Flat = 1,
        Percentage = 2
    }
}
