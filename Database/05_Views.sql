-- ============================================================
-- NexBank - Script 05: Reporting Views
-- ============================================================

USE NexBank;
GO

CREATE OR ALTER VIEW dbo.vw_AccountSummary
AS
SELECT 
    a.AccountId,
    a.AccountNumber,
    a.AccountType,
    a.AccountStatus,
    a.CurrentBalance,
    a.AvailableBalance,
    a.CurrencyCode,
    a.OpenedDate,
    a.BranchId,
    b.BranchCode,
    b.BranchName,
    c.CustomerId,
    c.CustomerCode,
    CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName, '') ELSE c.BusinessName END AS CustomerName,
    c.CustomerType,
    a.LastTransactionAt
FROM dbo.Accounts a
INNER JOIN dbo.Customers c ON a.CustomerId = c.CustomerId
INNER JOIN dbo.Branches b ON a.BranchId = b.BranchId;
GO

CREATE OR ALTER VIEW dbo.vw_TransactionHistory
AS
SELECT 
    l.LedgerEntryId,
    l.AccountId,
    a.AccountNumber,
    l.TransactionReference,
    l.EntryType,
    l.Amount,
    l.BalanceAfter,
    l.TransactionType,
    l.Narration,
    l.ValueDate,
    l.PostedAt,
    l.IsReversal,
    c.CustomerCode,
    CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName, '') ELSE c.BusinessName END AS CustomerName,
    b.BranchCode
FROM dbo.AccountLedger l
INNER JOIN dbo.Accounts a ON l.AccountId = a.AccountId
INNER JOIN dbo.Customers c ON a.CustomerId = c.CustomerId
INNER JOIN dbo.Branches b ON a.BranchId = b.BranchId;
GO

CREATE OR ALTER VIEW dbo.vw_BranchPerformance
AS
SELECT 
    b.BranchId,
    b.BranchCode,
    b.BranchName,
    r.RegionCode,
    r.RegionName,
    COUNT(DISTINCT c.CustomerId) AS TotalCustomers,
    COUNT(DISTINCT a.AccountId) AS TotalAccounts,
    SUM(CASE WHEN a.AccountStatus = 1 THEN a.CurrentBalance ELSE 0 END) AS TotalDeposits,
    COUNT(DISTINCT e.EmployeeId) AS TotalEmployees
FROM dbo.Branches b
INNER JOIN dbo.Regions r ON b.RegionId = r.RegionId
LEFT JOIN dbo.Customers c ON c.BranchId = b.BranchId AND c.CustomerStatus = 1
LEFT JOIN dbo.Accounts a ON a.BranchId = b.BranchId
LEFT JOIN dbo.Employees e ON e.BranchId = b.BranchId AND e.EmploymentStatus = 1
WHERE b.IsActive = 1
GROUP BY b.BranchId, b.BranchCode, b.BranchName, r.RegionCode, r.RegionName;
GO

CREATE OR ALTER VIEW dbo.vw_PendingApprovals
AS
SELECT 
    ar.ApprovalRequestId,
    ar.RequestReference,
    ar.RequestType,
    ar.EntityType,
    ar.EntityId,
    ar.Amount,
    ar.RequestedAt,
    ar.CurrentStatus,
    ar.RequiredApprovalLevel,
    ar.CurrentApprovalLevel,
    ar.BranchId,
    b.BranchCode,
    u.Username AS RequestedByUsername,
    e.FirstName + ' ' + e.LastName AS RequestedByName
FROM dbo.ApprovalRequests ar
INNER JOIN dbo.Users u ON ar.RequestedBy = u.UserId
LEFT JOIN dbo.Employees e ON e.UserId = u.UserId
LEFT JOIN dbo.Branches b ON ar.BranchId = b.BranchId
WHERE ar.CurrentStatus = 0;
GO

CREATE OR ALTER VIEW dbo.vw_LoanPortfolio
AS
SELECT 
    l.LoanId,
    l.LoanNumber,
    l.PrincipalAmount,
    l.OutstandingPrincipal,
    l.InterestRate,
    l.TenureMonths,
    l.EMIAmount,
    l.LoanStatus,
    l.DisbursedAt,
    l.MaturityDate,
    c.CustomerCode,
    CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName, '') ELSE c.BusinessName END AS CustomerName,
    lp.ProductName
FROM dbo.Loans l
INNER JOIN dbo.Customers c ON l.CustomerId = c.CustomerId
INNER JOIN dbo.LoanApplications la ON l.LoanApplicationId = la.LoanApplicationId
INNER JOIN dbo.LoanProducts lp ON la.LoanProductId = lp.LoanProductId;
GO

PRINT 'Views created successfully.';
GO
