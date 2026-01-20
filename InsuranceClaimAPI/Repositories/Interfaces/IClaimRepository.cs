using InsuranceClaimAPI.Models;

namespace InsuranceClaimAPI.Repositories.Interfaces
    {
    public interface IClaimRepository
        {
        void SubmitClaim(Claim claim);
        void ApproveClaim(int claimId);
        decimal GetTotalActiveClaimAmount(int policyId);
        bool HasClaimOnSameDay(int policyId, DateTime date);
        }
    }
