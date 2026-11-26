-- ============================================================
-- NexBank - Script 08: Additional Seed Data
-- Second customer + account for transfer testing
-- ============================================================

USE NexBank;
GO

SET NOCOUNT ON;

-- Second customer user
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'cust.priya')
BEGIN
    INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status)
    VALUES ('cust.priya', 'priya.nair@email.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 2, 1);

    DECLARE @PriyaUserId INT = SCOPE_IDENTITY();
    DECLARE @CustRoleId INT = (SELECT RoleId FROM dbo.Roles WHERE RoleCode = 'CUST_INDIVIDUAL');
    DECLARE @PuneMain INT = (SELECT BranchId FROM dbo.Branches WHERE BranchCode = 'PUN001');

    INSERT INTO dbo.UserRoles (UserId, RoleId) VALUES (@PriyaUserId, @CustRoleId);

    INSERT INTO dbo.Customers (UserId, CustomerCode, CustomerType, FirstName, LastName, DateOfBirth, Gender, Email, Mobile,
        AddressLine1, City, State, PostalCode, BranchId, KYCStatus, CustomerStatus, RiskCategory)
    VALUES
    (@PriyaUserId, 'CUST000002', 1, 'Priya', 'Nair', '1992-08-22', 'F', 'priya.nair@email.demo', '9123456790',
     'Koregaon Park', 'Pune', 'Maharashtra', '411001', @PuneMain, 2, 1, 1);

    DECLARE @PriyaCustomerId INT = SCOPE_IDENTITY();

    INSERT INTO dbo.Accounts (AccountNumber, CustomerId, BranchId, AccountType, AccountStatus, OpenedDate, MinimumBalance, CurrentBalance, AvailableBalance)
    VALUES ('100000000002', @PriyaCustomerId, @PuneMain, 1, 1, '2023-01-15', 1000.00, 25000.00, 25000.00);

    DECLARE @PriyaAccountId INT = SCOPE_IDENTITY();

    INSERT INTO dbo.AccountHolders (AccountId, CustomerId, HolderType)
    VALUES (@PriyaAccountId, @PriyaCustomerId, 1);

    INSERT INTO dbo.AccountLedger (AccountId, TransactionReference, EntryType, Amount, BalanceAfter, TransactionType, Narration, ValueDate, PostedBy)
    VALUES (@PriyaAccountId, 'OPEN202301150001', 'C', 25000.00, 25000.00, 'OpeningBalance', 'Initial deposit - seed data', '2023-01-15', 1);

    PRINT 'Second customer cust.priya / Account 100000000002 created.';
END
GO

-- Sample beneficiary for Rahul pointing to Priya's account
DECLARE @RahulCustomerId INT = (SELECT CustomerId FROM dbo.Customers WHERE CustomerCode = 'CUST000001');
IF @RahulCustomerId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Beneficiaries WHERE CustomerId = @RahulCustomerId)
BEGIN
    INSERT INTO dbo.Beneficiaries (CustomerId, BeneficiaryName, AccountNumber, IFSCCode, BankName, BranchName, Nickname, VerificationStatus, IsActive)
    VALUES
    (@RahulCustomerId, 'Priya Nair', '100000000002', 'NEXB0000001', 'NexBank', 'Pune Main Branch', 'Priya', 1, 1);
    PRINT 'Sample beneficiary created for CUST000001.';
END
GO

PRINT 'Additional seed data completed.';
PRINT 'New demo user: cust.priya / NexBank@2026  Account: 100000000002';
GO
