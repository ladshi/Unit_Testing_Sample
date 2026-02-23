using HiddenChargesAnalyzer.Models;
using HiddenChargesAnalyzer.Services;
using Xunit;

public class ChargeAnalysisServiceTests
{
    private readonly ChargeAnalysisService _service;

    public ChargeAnalysisServiceTests()
    {
        _service = new ChargeAnalysisService();
    }

    [Fact]
    public void AnalyzeCharges_SingleFlatCharge_ReturnsCorrectCalculation()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Bank Fee",
                    ChargeValue = 50,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(50, result.TotalHiddenCharges);
        Assert.Equal(5, result.ChargePercentageImpact); // 50/1000 * 100
        Assert.Equal(RiskLevel.Moderate, result.RiskLabel);
        Assert.Single(result.ChargeBreakdowns);
        Assert.Equal(50, result.ChargeBreakdowns[0].SingleChargeAmount);
        Assert.Equal(5, result.ChargeBreakdowns[0].PercentageOfBaseAmount);
    }

    [Fact]
    public void AnalyzeCharges_MultipleFlatCharges_ReturnsSumOfAllCharges()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Bank Fee",
                    ChargeValue = 50,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                },
                new Charge
                {
                    ChargeType = "Service Fee",
                    ChargeValue = 30,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(80, result.TotalHiddenCharges);
        Assert.Equal(8, result.ChargePercentageImpact); // 80/1000 * 100
        Assert.Equal(RiskLevel.Moderate, result.RiskLabel);
        Assert.Equal(2, result.ChargeBreakdowns.Count);
    }

    [Fact]
    public void AnalyzeChrases_RecurringFlatCharge_CalculatesTotalCorrectly()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Monthly Maintenance",
                    ChargeValue = 25,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 12 // 12 months
                }
            }
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(300, result.TotalHiddenCharges); // 25 * 12
        Assert.Equal(30, result.ChargePercentageImpact); // 300/1000 * 100
        Assert.Equal(RiskLevel.High, result.RiskLabel);
        Assert.Equal(3600, result.EstimatedYearlyLeakage); // 300 * 12
    }

    [Fact]
    public void AnalyzeCharges_SinglePercentageCharge_ReturnsCorrectCalculation()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Service Fee",
                    ChargeValue = 2.5m, // 2.5%
                    ValueType = ChargeValueType.Percentage,
                    RecurrenceCount = 1
                }
            }
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(25, result.TotalHiddenCharges); // 2.5% of 1000
        Assert.Equal(2.5m, result.ChargePercentageImpact); // 25/1000 * 100
        Assert.Equal(RiskLevel.Low, result.RiskLabel);
        Assert.Single(result.ChargeBreakdowns);
        Assert.Equal(25, result.ChargeBreakdowns[0].SingleChargeAmount);
        Assert.Equal(2.5m, result.ChargeBreakdowns[0].PercentageOfBaseAmount);
    }

    [Fact]
    public void AnalyzeCharges_MixedFlatAndPercentageCharges_ReturnsCorrectTotal()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Bank Fee",
                    ChargeValue = 50,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                },
                new Charge
                {
                    ChargeType = "Service Fee",
                    ChargeValue = 3, // 3%
                    ValueType = ChargeValueType.Percentage,
                    RecurrenceCount = 1
                }
            }
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(80, result.TotalHiddenCharges); // 50 + (3% of 1000)
        Assert.Equal(8, result.ChargePercentageImpact); // 80/1000 * 100
        Assert.Equal(RiskLevel.Moderate, result.RiskLabel);
        Assert.Equal(2, result.ChargeBreakdowns.Count);
    }

    #region Edge Case Tests

    [Fact]
    public void AnalyzeCharges_ZeroBaseAmount_ThrowsArgumentException()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 0,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Bank Fee",
                    ChargeValue = 50,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.AnalyzeCharges(request));
    }

    [Fact]
    public void AnalyzeCharges_NegativeBaseAmount_ThrowsArgumentException()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = -1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Bank Fee",
                    ChargeValue = 50,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.AnalyzeCharges(request));
    }

    [Fact]
    public void AnalyzeCharges_EmptyChargesList_ReturnsZeroCharges()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>()
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(0, result.TotalHiddenCharges);
        Assert.Equal(0, result.ChargePercentageImpact);
        Assert.Equal(RiskLevel.Low, result.RiskLabel);
        Assert.Empty(result.ChargeBreakdowns);
    }

    [Fact]
    public void AnalyzeCharges_ZeroChargeValue_ReturnsZeroImpact()
    {
        // Arrange
        var request = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Zero Fee",
                    ChargeValue = 0,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        // Act
        var result = _service.AnalyzeCharges(request);

        // Assert
        Assert.Equal(0, result.TotalHiddenCharges);
        Assert.Equal(0, result.ChargePercentageImpact);
        Assert.Equal(RiskLevel.Low, result.RiskLabel);
    }

    [Fact]
    public void AnalyzeCharges_BoundaryRiskLevels_ClassifiesCorrectly()
    {
        // Test exactly 5% - should be Moderate
        var request1 = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Test Fee",
                    ChargeValue = 50,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        var result1 = _service.AnalyzeCharges(request1);
        Assert.Equal(RiskLevel.Moderate, result1.RiskLabel);

        // Test exactly 15% - should be High
        var request2 = new ChargeAnalysisRequest
        {
            BaseAmount = 1000,
            Charges = new List<Charge>
            {
                new Charge
                {
                    ChargeType = "Test Fee",
                    ChargeValue = 150,
                    ValueType = ChargeValueType.Flat,
                    RecurrenceCount = 1
                }
            }
        };

        var result2 = _service.AnalyzeCharges(request2);
        Assert.Equal(RiskLevel.High, result2.RiskLabel);
    }

    #endregion
}
