using HiddenChargesAnalyzer.Models;

namespace HiddenChargesAnalyzer.Services
{
    public class ChargeAnalysisService : IChargeAnalysisService
    {
        public ChargeAnalysisResult AnalyzeCharges(ChargeAnalysisRequest request)
        {
            if (request.BaseAmount <= 0)
                throw new ArgumentException("Base amount must be greater than zero");

            var result = new ChargeAnalysisResult();
            decimal totalCharges = 0;

            foreach (var charge in request.Charges)
            {
                var singleCharge = CalculateSingleCharge(request.BaseAmount, charge);
                var totalRecurringCharge = singleCharge * charge.RecurrenceCount;
                var percentageOfBase = (singleCharge / request.BaseAmount) * 100;

                result.ChargeBreakdowns.Add(new ChargeBreakdown
                {
                    ChargeType = charge.ChargeType,
                    SingleChargeAmount = singleCharge,
                    TotalRecurringCharge = totalRecurringCharge,
                    PercentageOfBaseAmount = percentageOfBase
                });

                totalCharges += totalRecurringCharge;
            }

            result.TotalHiddenCharges = totalCharges;
            result.ChargePercentageImpact = request.BaseAmount > 0 ? (totalCharges / request.BaseAmount) * 100 : 0;
            result.EstimatedYearlyLeakage = totalCharges * 12; // Assuming monthly analysis
            result.RiskLabel = DetermineRiskLevel(result.ChargePercentageImpact);

            return result;
        }

        private decimal CalculateSingleCharge(decimal baseAmount, Charge charge)
        {
            return charge.ValueType switch
            {
                ChargeValueType.Flat => charge.ChargeValue,
                ChargeValueType.Percentage => (charge.ChargeValue / 100) * baseAmount,
                _ => throw new ArgumentException("Invalid charge value type")
            };
        }

        private RiskLevel DetermineRiskLevel(decimal percentageImpact)
        {
            return percentageImpact switch
            {
                < 5 => RiskLevel.Low,
                < 15 => RiskLevel.Moderate,
                _ => RiskLevel.High
            };
        }
    }
}
