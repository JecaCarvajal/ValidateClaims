using System.Text.Json.Serialization;

namespace ValidateClaims.Models;

public class ClaimSummary
{
    [JsonPropertyName("totalClaims")]
    public int TotalClaims { get; set; }

    [JsonPropertyName("validClaims")]
    public int ValidClaims { get; set; }

    [JsonPropertyName("invalidClaims")]
    public int InvalidClaims { get; set; }

    [JsonPropertyName("totalApprovedAmount")]
    public decimal TotalApprovedAmount { get; set; }
}
