namespace InsuranceClaimAPI.Services.Interfaces
    {
    public class IClaimService
        {
        private readonly IClaimService _claimService;

        public IClaimService(IClaimService claimService)
            {
            _claimService = claimService;
            }
        
        
        }
    }
