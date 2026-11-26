-- ============================================================
-- NexBank - Script 03: Additional Constraints & Indexes
-- ============================================================

USE NexBank;
GO

-- ------------------------------------------------------------
-- Indexes for performance on common query patterns
-- ------------------------------------------------------------

-- Users
CREATE NONCLUSTERED INDEX IX_Users_Status ON dbo.Users(Status) INCLUDE (Username, Email, UserType);
CREATE NONCLUSTERED INDEX IX_Users_Email ON dbo.Users(Email);

-- LoginHistory
CREATE NONCLUSTERED INDEX IX_LoginHistory_UserId_CreatedAt ON dbo.LoginHistory(UserId, CreatedAt DESC);
CREATE NONCLUSTERED INDEX IX_LoginHistory_CreatedAt ON dbo.LoginHistory(CreatedAt DESC);

-- Employees
CREATE NONCLUSTERED INDEX IX_Employees_BranchId ON dbo.Employees(BranchId) INCLUDE (EmployeeCode, FirstName, LastName, EmploymentStatus);
CREATE NONCLUSTERED INDEX IX_Employees_DepartmentId ON dbo.Employees(DepartmentId);
CREATE NONCLUSTERED INDEX IX_Employees_ReportingManagerId ON dbo.Employees(ReportingManagerId);

-- Customers
CREATE NONCLUSTERED INDEX IX_Customers_BranchId ON dbo.Customers(BranchId) INCLUDE (CustomerCode, FirstName, LastName, CustomerStatus);
CREATE NONCLUSTERED INDEX IX_Customers_CustomerStatus ON dbo.Customers(CustomerStatus);
CREATE NONCLUSTERED INDEX IX_Customers_KYCStatus ON dbo.Customers(KYCStatus);
CREATE NONCLUSTERED INDEX IX_Customers_Mobile ON dbo.Customers(Mobile);
CREATE NONCLUSTERED INDEX IX_Customers_Email ON dbo.Customers(Email);

-- Accounts
CREATE NONCLUSTERED INDEX IX_Accounts_CustomerId ON dbo.Accounts(CustomerId) INCLUDE (AccountNumber, AccountType, AccountStatus, CurrentBalance);
CREATE NONCLUSTERED INDEX IX_Accounts_BranchId ON dbo.Accounts(BranchId) INCLUDE (AccountNumber, AccountStatus);
CREATE NONCLUSTERED INDEX IX_Accounts_AccountStatus ON dbo.Accounts(AccountStatus);

-- AccountLedger (critical for statements and balance reconstruction)
CREATE NONCLUSTERED INDEX IX_AccountLedger_AccountId_PostedAt ON dbo.AccountLedger(AccountId, PostedAt DESC) 
    INCLUDE (EntryType, Amount, BalanceAfter, TransactionType, TransactionReference);
CREATE NONCLUSTERED INDEX IX_AccountLedger_TransactionReference ON dbo.AccountLedger(TransactionReference);
CREATE NONCLUSTERED INDEX IX_AccountLedger_ValueDate ON dbo.AccountLedger(ValueDate);

-- Transfers
CREATE NONCLUSTERED INDEX IX_Transfers_FromAccountId ON dbo.Transfers(FromAccountId) INCLUDE (Status, Amount, InitiatedAt);
CREATE NONCLUSTERED INDEX IX_Transfers_ToAccountId ON dbo.Transfers(ToAccountId);
CREATE NONCLUSTERED INDEX IX_Transfers_Status ON dbo.Transfers(Status);
CREATE NONCLUSTERED INDEX IX_Transfers_InitiatedAt ON dbo.Transfers(InitiatedAt DESC);
CREATE NONCLUSTERED INDEX IX_Transfers_IdempotencyKey ON dbo.Transfers(IdempotencyKey);

-- Beneficiaries
CREATE NONCLUSTERED INDEX IX_Beneficiaries_CustomerId ON dbo.Beneficiaries(CustomerId) INCLUDE (IsActive, VerificationStatus);

-- ApprovalRequests
CREATE NONCLUSTERED INDEX IX_ApprovalRequests_CurrentStatus ON dbo.ApprovalRequests(CurrentStatus) INCLUDE (RequestType, RequestedBy, RequestedAt);
CREATE NONCLUSTERED INDEX IX_ApprovalRequests_RequestedBy ON dbo.ApprovalRequests(RequestedBy);
CREATE NONCLUSTERED INDEX IX_ApprovalRequests_BranchId ON dbo.ApprovalRequests(BranchId);
CREATE NONCLUSTERED INDEX IX_ApprovalRequests_Entity ON dbo.ApprovalRequests(EntityType, EntityId);

-- Loans
CREATE NONCLUSTERED INDEX IX_Loans_CustomerId ON dbo.Loans(CustomerId);
CREATE NONCLUSTERED INDEX IX_Loans_LoanStatus ON dbo.Loans(LoanStatus);
CREATE NONCLUSTERED INDEX IX_LoanRepayments_LoanId_DueDate ON dbo.LoanRepayments(LoanId, DueDate);
CREATE NONCLUSTERED INDEX IX_LoanRepayments_Status ON dbo.LoanRepayments(Status);

-- Journal
CREATE NONCLUSTERED INDEX IX_JournalEntries_EntryDate ON dbo.JournalEntries(EntryDate);
CREATE NONCLUSTERED INDEX IX_JournalEntryLines_GLAccountId ON dbo.JournalEntryLines(GLAccountId);

-- Notifications
CREATE NONCLUSTERED INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications(UserId, IsRead) INCLUDE (CreatedAt);

-- Audit
CREATE NONCLUSTERED INDEX IX_AuditLogs_UserId_CreatedAt ON dbo.AuditLogs(UserId, CreatedAt DESC);
CREATE NONCLUSTERED INDEX IX_AuditLogs_Entity ON dbo.AuditLogs(EntityType, EntityId);
CREATE NONCLUSTERED INDEX IX_AuditLogs_CreatedAt ON dbo.AuditLogs(CreatedAt DESC);

-- Service / Complaints
CREATE NONCLUSTERED INDEX IX_ServiceRequests_CustomerId ON dbo.ServiceRequests(CustomerId);
CREATE NONCLUSTERED INDEX IX_ServiceRequests_Status ON dbo.ServiceRequests(Status);
CREATE NONCLUSTERED INDEX IX_Complaints_CustomerId ON dbo.Complaints(CustomerId);
CREATE NONCLUSTERED INDEX IX_Complaints_Status ON dbo.Complaints(Status);

PRINT 'Indexes created successfully.';
GO
