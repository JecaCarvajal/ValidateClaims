namespace ValidateClaims.Models;

public class Claim
{
    public required int Id { get; set; }

    public required string Provider { get; set; }

    public decimal Amount { get; set; }

    public required string DiagnosisCode { get; set; } 

    public required string Status {  get; set; }
}
