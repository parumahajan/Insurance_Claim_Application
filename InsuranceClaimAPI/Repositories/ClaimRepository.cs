using InsuranceClaimAPI.Data;
using InsuranceClaimAPI.Models;
using Microsoft.Data.SqlClient;

namespace InsuranceClaimAPI.Repositories
    {
    public class ClaimRepository : Interfaces.IClaimRepository
        {
        private readonly DbConnectionFactory _factory;

        public ClaimRepository(DbConnectionFactory factory)
            {
            _factory = factory;
            }

        public void SubmitClaim(Claim claim)
            {
            using var conn = _factory.CreateConnection();
            using var cmd = new SqlCommand("sp_SubmitClaim", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PolicyId", claim.PolicyId);
            cmd.Parameters.AddWithValue("@ClaimAmount", claim.ClaimAmount);
            cmd.Parameters.AddWithValue("@ClaimDate", claim.ClaimDate);

            conn.Open();
            cmd.ExecuteNonQuery();
            }

        public void ApproveClaim(int claimId)
            {
            using var conn = _factory.CreateConnection();
            using var cmd = new SqlCommand("sp_ApproveClaim", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ClaimId", claimId);
            conn.Open();
            cmd.ExecuteNonQuery();
            }

        public decimal GetTotalActiveClaimAmount(int policyId)
            {
            using var conn = _factory.CreateConnection();
            var cmd = new SqlCommand(
                "SELECT ISNULL(SUM(ClaimAmount),0) FROM Claims WHERE PolicyId=@PolicyId AND Status IN ('Submitted','Approved')",
                conn);

            cmd.Parameters.AddWithValue("@PolicyId", policyId);
            conn.Open();
            return (decimal)cmd.ExecuteScalar();
            }

        public bool HasClaimOnSameDay(int policyId, DateTime date)
            {
            using var conn = _factory.CreateConnection();
            var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Claims WHERE PolicyId=@PolicyId AND ClaimDate=@Date",
                conn);

            cmd.Parameters.AddWithValue("@PolicyId", policyId);
            cmd.Parameters.AddWithValue("@Date", date);

            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
