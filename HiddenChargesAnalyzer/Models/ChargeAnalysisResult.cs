namespace HiddenChargesAnalyzer.Models
{
    public class ChargeAnalysisResult
    {
        public decimal TotalHiddenCharges { get; set; }
        public decimal ChargePercentageImpact { get; set; }
        public decimal EstimatedYearlyLeakage { get; set; }
        public RiskLevel RiskLabel { get; set; }
        public List<ChargeBreakdown> ChargeBreakdowns { get; set; } = new();
    }

    public class ChargeBreakdown
    {
        public string ChargeType { get; set; } = string.Empty;
        public decimal SingleChargeAmount { get; set; }
        public decimal TotalRecurringCharge { get; set; }
        public decimal PercentageOfBaseAmount { get; set; }
    }

    public enum RiskLevel
    {
        Low = 1,
        Moderate = 2,
        High = 3
    }
}
