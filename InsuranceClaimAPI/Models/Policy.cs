using System.ComponentModel.DataAnnotations;

namespace InsuranceClaimAPI.Models
    {
    public class Policy
        {
        public int PolicyId { get; set; }
        public string? PolicyNumber { get; set; }
        public decimal CoverageAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Status { get; set; }
        }
    }
