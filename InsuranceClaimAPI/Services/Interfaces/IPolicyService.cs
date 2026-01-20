namespace InsuranceClaimAPI.Services.Interfaces
    {
    public class IPolicyService
        {
        private readonly IPolicyService _policyService;

        public IPolicyService(IPolicyService policyService)
            {
            _policyService = policyService;
            }
        }
    }