using ValidateClaims.Models;
using ValidateClaims.Services;

namespace Test
{
    public class ClaimServiceTests
    {
        private readonly ClaimService _claimService;

        public ClaimServiceTests()
        {
            _claimService = new ClaimService();
        }

        [Fact]
        public void ValidateClaims_Should_CalculateTotalsCorrectly_WhenClaimsAreValid()
        {
            // Arrange
            var claims = new List<Claim>
            {
                new() { Id = 1, Provider = "Test1", Amount = 100, DiagnosisCode = "A01" , Status = "Approved"},
                new() { Id = 2, Provider = "Test2", Amount = 100, DiagnosisCode = "A02" , Status = "Approved"},
            };

            // Act
            var result = _claimService.ValidateClaims(claims);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.TotalClaims);
            Assert.Equal(2, result.ValidClaims);
            Assert.Equal(0, result.InvalidClaims);
            Assert.Equal(200, result.TotalApprovedAmount);
        }

        [Theory]
        [InlineData("A01", 1)]    
        [InlineData("B1234", 1)] 
        [InlineData("123A", 0)] 
        [InlineData("A1", 0)]    
        [InlineData("A12345", 0)]
        public void DiagnosisCode_ShouldFollow_RegexPattern(string code, int expectedIsValid)
        {
            // Arrange
            var claims = new List<Claim>
            {
                new() { Id= 1, Amount = 10, DiagnosisCode = code, Provider = "Test", Status = "Approved" }
            };

            // Act
            var result = _claimService.ValidateClaims(claims);

            // Assert
            Assert.Equal(expectedIsValid, result.ValidClaims);
        }

        [Fact]
        public void ValidateClaims_Should_HandleNegativeAmounts_AsInvalid()
        {
            // Arrange
            var claims = new List<Claim>
            {
                new Claim { Id = 1, Provider = "Test1", Amount = -50, DiagnosisCode = "A01" , Status = "Approved" }
            };

            // Act
            var result = _claimService.ValidateClaims(claims);

            // Assert
            Assert.Equal(1, result.InvalidClaims);
            
        }
    }
}
