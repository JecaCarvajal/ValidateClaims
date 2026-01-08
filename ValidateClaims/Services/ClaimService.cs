using System.Text.RegularExpressions;
using ValidateClaims.Models;
using ValidateClaims.Services.interfaces;

namespace ValidateClaims.Services;

public class ClaimService : IClaimService
{
    private const string DiagnosisCodePattern = @"^[a-zA-Z]\d{2,4}$";
    public ClaimSummary ValidateClaims(List<Claim> claims)
    {
        var claimSummary = new ClaimSummary();

        foreach (var claim in claims)
        {
            claimSummary.TotalClaims++;

            if(!Validate(claim))
            {
                claimSummary.InvalidClaims ++;
                continue;
            }

            claimSummary.TotalApprovedAmount += claim.Amount;
            claimSummary.ValidClaims++;
        }

        return claimSummary;
    }

    private static bool Validate(Claim claim)
    {
        if(claim.Amount < 0)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(claim.DiagnosisCode)) return false;

        return Regex.IsMatch(claim.DiagnosisCode, DiagnosisCodePattern);
    }
}
