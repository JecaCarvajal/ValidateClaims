using ValidateClaims.Models;

namespace ValidateClaims.Services.interfaces;

public interface IClaimService
{
    public ClaimSummary ValidateClaims(List<Claim> claims);
}
