using HiddenChargesAnalyzer.Models;

namespace HiddenChargesAnalyzer.Services
{
    public interface IChargeAnalysisService
    {
        ChargeAnalysisResult AnalyzeCharges(ChargeAnalysisRequest request);
    }
}
