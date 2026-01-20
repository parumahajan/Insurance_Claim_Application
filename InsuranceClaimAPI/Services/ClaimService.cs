using System;
using InsuranceClaimAPI.Models;
using InsuranceClaimAPI.Repositories.Interfaces;
using InsuranceClaimAPI.Services.Interfaces;

namespace InsuranceClaimAPI.Services
    {
    public class ClaimService : Interfaces.IClaimService
        {
        private const string ActivePolicyStatus = "Active";
        private readonly IClaimRepository _repo;
        private readonly IPolicyService _policyService;

        public ClaimService(IClaimRepository repo, IPolicyService policyService)
            {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _policyService = policyService ?? throw new ArgumentNullException(nameof(policyService));
            }

        public void SubmitClaim(SubmitClaimRequest request)
            {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var policy = _policyService.GetPolicyById(request.PolicyId);

            if (policy.Status != ActivePolicyStatus)
                throw new InvalidOperationException($"Policy {request.PolicyId} is not active. Current status: {policy.Status}");

            if (request.ClaimDate < policy.StartDate || request.ClaimDate > policy.EndDate)
                throw new InvalidOperationException($"Claim date {request.ClaimDate:yyyy-MM-dd} is outside policy period ({policy.StartDate:yyyy-MM-dd} to {policy.EndDate:yyyy-MM-dd})");

            if (_repo.HasClaimOnSameDay(request.PolicyId, request.ClaimDate))
                throw new InvalidOperationException($"A claim already exists for policy {request.PolicyId} on {request.ClaimDate:yyyy-MM-dd}");

            var total = _repo.GetTotalActiveClaimAmount(request.PolicyId);
            if (total + request.ClaimAmount > policy.CoverageAmount)
                throw new InvalidOperationException($"Claim amount {request.ClaimAmount:C} would exceed policy coverage. Current total: {total:C}, Coverage limit: {policy.CoverageAmount:C}");

            _repo.SubmitClaim(new Claim
                {
                PolicyId = request.PolicyId,
                ClaimAmount = request.ClaimAmount,
                ClaimDate = request.ClaimDate
                }); 
            }

        public void ApproveClaim(int claimId)
            {
            if (claimId <= 0)
                throw new ArgumentException("Claim ID must be greater than zero", nameof(claimId));

            _repo.ApproveClaim(claimId);
            }
        }
    }
