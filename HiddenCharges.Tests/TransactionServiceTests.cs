using HiddenChargesAnalyzer.Models;
using HiddenChargesAnalyzer.Services;
using Xunit;

public class TransactionServiceTests
{
    [Fact]
    public void CalculateTotalHiddenCharges_ReturnsCorrectSum()
    {
        // Arrange
        var service = new TransactionService();

        service.AddTransaction(new Transaction
        {
            UserId = 1,
            ServiceCharge = 20,
            BankCharge = 5
        });

        service.AddTransaction(new Transaction
        {
            UserId = 1,
            ServiceCharge = 30,
            BankCharge = 10
        });

        // Act
        var total = service.CalculateTotalHiddenCharges(1);

        // Assert
        Assert.Equal(65, total);
    }
}