-- CREATE DATABASE
CREATE DATABASE InsuranceClaimDB;
GO

-- USE DATABASE
USE InsuranceClaimDB;
GO

-- CREATE TABLE: POLICIES
CREATE TABLE Policies (
    PolicyId INT IDENTITY(1,1) PRIMARY KEY,
    PolicyNumber VARCHAR(50) NOT NULL UNIQUE,
    CoverageAmount DECIMAL(12,2) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Status VARCHAR(20) NOT NULL
);
GO

-- CREATE TABLE: CLAIMS
CREATE TABLE Claims (
    ClaimId INT IDENTITY(1,1) PRIMARY KEY,
    PolicyId INT NOT NULL,
    ClaimAmount DECIMAL(12,2) NOT NULL,
    ClaimDate DATE NOT NULL,
    Status VARCHAR(20) NOT NULL,

    CONSTRAINT FK_Claims_Policies 
    FOREIGN KEY (PolicyId) REFERENCES Policies(PolicyId)
);
GO

-- INSERT DATA: POLICIES
INSERT INTO Policies (PolicyNumber, CoverageAmount, StartDate, EndDate, Status)
VALUES 
('POL123', 500000, '2024-01-01', '2026-12-31', 'Active'),
('POL124', 300000, '2023-01-01', '2024-12-31', 'Expired');
GO


-- STORED PROCEDURE: SUBMIT CLAIM
CREATE PROCEDURE sp_SubmitClaim
    @PolicyId INT,
    @ClaimAmount DECIMAL(12,2),
    @ClaimDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Claims (PolicyId, ClaimAmount, ClaimDate, Status)
    VALUES (@PolicyId, @ClaimAmount, @ClaimDate, 'Submitted');
END
GO


-- STORED PROCEDURE: APPROVE CLAIM
CREATE PROCEDURE sp_ApproveClaim
    @ClaimId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Claims
    SET Status = 'Approved'
    WHERE ClaimId = @ClaimId
      AND Status = 'Submitted';
END
GO

-- STORED PROCEDURE: POLICY CLAIM SUMMARY
CREATE PROCEDURE sp_GetPolicyClaimSummary
    @PolicyNumber VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PolicyNumber,
        p.CoverageAmount,
        COUNT(c.ClaimId) AS TotalClaimsRaised,
        ISNULL(SUM(CASE WHEN c.Status = 'Approved' THEN c.ClaimAmount END), 0) AS TotalApprovedAmount,
        p.CoverageAmount -
        ISNULL(SUM(CASE WHEN c.Status = 'Approved' THEN c.ClaimAmount END), 0) AS RemainingCoverage
    FROM Policies p
    LEFT JOIN Claims c ON p.PolicyId = c.PolicyId
    WHERE p.PolicyNumber = @PolicyNumber
    GROUP BY p.PolicyNumber, p.CoverageAmount;
END
GO

SELECT * FROM Policies;