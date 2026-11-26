-- ============================================================
-- NexBank - Script 06: Synthetic Seed Data
-- Demo users, roles, permissions, regions, branches, sample customers
-- Passwords are hashed placeholders - replace with real PBKDF2 hashes in application
-- Default demo password for all users: NexBank@2026 (MUST be hashed in real use)
-- ============================================================

USE NexBank;
GO

SET NOCOUNT ON;

-- ------------------------------------------------------------
-- 1. Application Settings
-- ------------------------------------------------------------
INSERT INTO dbo.ApplicationSettings (SettingKey, SettingValue, Description) VALUES
('BankName', 'NexBank', 'Official bank name'),
('BankCode', 'NEXB', 'Bank short code'),
('DefaultCurrency', 'INR', 'Default currency'),
('MaxFailedLoginAttempts', '5', 'Account lockout threshold'),
('SessionTimeoutMinutes', '30', 'Web session timeout'),
('HighValueTransferThreshold', '100000', 'Amount requiring maker-checker'),
('MinSavingsBalance', '1000', 'Minimum savings account balance'),
('DemoMode', 'true', 'Simulated transactions only');
GO

-- ------------------------------------------------------------
-- 2. Regions
-- ------------------------------------------------------------
INSERT INTO dbo.Regions (RegionCode, RegionName, CountryCode) VALUES
('WEST', 'Western Region', 'IN'),
('NORTH', 'Northern Region', 'IN'),
('SOUTH', 'Southern Region', 'IN'),
('EAST', 'Eastern Region', 'IN');
GO

-- ------------------------------------------------------------
-- 3. Branches
-- ------------------------------------------------------------
INSERT INTO dbo.Branches (BranchCode, BranchName, RegionId, AddressLine1, City, State, PostalCode, Phone, IFSCCode, OpenedDate) VALUES
('PUN001', 'Pune Main Branch', 1, 'FC Road', 'Pune', 'Maharashtra', '411004', '020-12345678', 'NEXB0000001', '2018-01-15'),
('PUN002', 'Pune Hinjewadi Branch', 1, 'Hinjewadi Phase 1', 'Pune', 'Maharashtra', '411057', '020-23456789', 'NEXB0000002', '2019-06-01'),
('MUM001', 'Mumbai Corporate Branch', 1, 'Bandra Kurla Complex', 'Mumbai', 'Maharashtra', '400051', '022-34567890', 'NEXB0000003', '2017-03-20'),
('DEL001', 'Delhi Connaught Place', 2, 'Connaught Place', 'New Delhi', 'Delhi', '110001', '011-45678901', 'NEXB0000004', '2018-08-10'),
('BLR001', 'Bengaluru MG Road', 3, 'MG Road', 'Bengaluru', 'Karnataka', '560001', '080-56789012', 'NEXB0000005', '2019-01-05');
GO

-- ------------------------------------------------------------
-- 4. Departments
-- ------------------------------------------------------------
INSERT INTO dbo.Departments (DepartmentCode, DepartmentName) VALUES
('FIN', 'Finance'),
('OPS', 'Operations'),
('IT', 'Information Technology'),
('SEC', 'Security'),
('RSK', 'Risk Management'),
('CMP', 'Compliance'),
('AUD', 'Internal Audit'),
('CRD', 'Credit'),
('TRS', 'Treasury'),
('PAY', 'Payment Operations'),
('CS', 'Customer Service'),
('HR', 'Human Resources');
GO

-- ------------------------------------------------------------
-- 5. Designations (sample)
-- ------------------------------------------------------------
INSERT INTO dbo.Designations (DesignationCode, DesignationName, HierarchyLevel) VALUES
('CEO', 'Chief Executive Officer', 1),
('CFO', 'Chief Financial Officer', 1),
('COO', 'Chief Operating Officer', 1),
('CIO', 'Chief Information Officer', 1),
('BM', 'Branch Manager', 4),
('DBM', 'Deputy Branch Manager', 4),
('TELLER', 'Teller', 5),
('CASHIER', 'Cashier', 5),
('CSE', 'Customer Service Executive', 5),
('LO', 'Loan Officer', 5),
('KYC', 'KYC Verification Officer', 5),
('SYSADMIN', 'System Administrator', 6),
('APPADMIN', 'Application Administrator', 6);
GO

-- ------------------------------------------------------------
-- 6. Roles
-- ------------------------------------------------------------
INSERT INTO dbo.Roles (RoleCode, RoleName, Description, HierarchyLevel, IsSystemRole) VALUES
-- Level 1
('BOARD', 'Board of Directors', 'Board member', 1, 1),
('CHAIRMAN', 'Chairman', 'Chairman of the Board', 1, 1),
('CEO', 'Chief Executive Officer', 'CEO / Managing Director', 1, 1),
('CFO', 'Chief Financial Officer', 'CFO', 1, 1),
('COO', 'Chief Operating Officer', 'COO', 1, 1),
('CIO', 'Chief Information Officer', 'CIO / CTO', 1, 1),
('CRO', 'Chief Risk Officer', 'Chief Risk Officer', 1, 1),
('CISO', 'Chief Information Security Officer', 'CISO', 1, 1),
('HEAD_COMPLIANCE', 'Head of Compliance', 'Head of Compliance', 1, 1),
('HEAD_AUDIT', 'Head of Internal Audit', 'Head of Internal Audit', 1, 1),
('HEAD_HR', 'Head of Human Resources', 'Head of HR', 1, 1),
-- Level 2
('FIN_MGR', 'Finance Manager', 'Finance Manager', 2, 1),
('OPS_MGR', 'Operations Manager', 'Operations Manager', 2, 1),
('IT_MGR', 'IT Manager', 'IT Manager', 2, 1),
('CREDIT_MGR', 'Credit Manager', 'Credit Manager', 2, 1),
-- Level 3
('ZONAL_MGR', 'Zonal Manager', 'Zonal Manager', 3, 1),
('REGIONAL_MGR', 'Regional Manager', 'Regional Manager', 3, 1),
-- Level 4
('BRANCH_MGR', 'Branch Manager', 'Branch Manager', 4, 1),
('DY_BRANCH_MGR', 'Deputy Branch Manager', 'Deputy Branch Manager', 4, 1),
-- Level 5
('TELLER', 'Teller', 'Branch Teller', 5, 1),
('CASHIER', 'Cashier', 'Cashier', 5, 1),
('CSE', 'Customer Service Executive', 'Customer Service', 5, 1),
('LOAN_OFFICER', 'Loan Officer', 'Loan Officer', 5, 1),
('KYC_OFFICER', 'KYC Verification Officer', 'KYC Officer', 5, 1),
('BANKING_OFFICER', 'Banking Officer', 'Banking Officer', 5, 1),
-- Level 6
('SYS_ADMIN', 'System Administrator', 'System Administrator', 6, 1),
('APP_ADMIN', 'Application Administrator', 'Application Administrator', 6, 1),
('DBA', 'Database Administrator', 'DBA', 6, 1),
('HELP_DESK', 'Help Desk Operator', 'Help Desk', 6, 1),
-- Level 7
('CUST_INDIVIDUAL', 'Individual Customer', 'Individual Customer', 7, 1),
('CUST_BUSINESS', 'Business Customer', 'Business Customer', 7, 1);
GO

-- ------------------------------------------------------------
-- 7. Permissions (core set)
-- ------------------------------------------------------------
INSERT INTO dbo.Permissions (PermissionCode, PermissionName, Module, Description) VALUES
-- Auth
('AUTH.LOGIN', 'Login', 'Auth', 'Ability to login'),
('AUTH.CHANGE_PASSWORD', 'Change Password', 'Auth', 'Change own password'),
-- Customer
('CUST.VIEW_OWN', 'View Own Profile', 'Customer', 'View own customer profile'),
('CUST.VIEW_BRANCH', 'View Branch Customers', 'Customer', 'View customers of own branch'),
('CUST.VIEW_ALL', 'View All Customers', 'Customer', 'View any customer (restricted)'),
('CUST.CREATE', 'Create Customer', 'Customer', 'Onboard new customer'),
('CUST.EDIT', 'Edit Customer', 'Customer', 'Edit customer details'),
('CUST.KYC_VERIFY', 'Verify KYC', 'Customer', 'Perform KYC verification'),
-- Accounts
('ACCT.VIEW_OWN', 'View Own Accounts', 'Account', 'View own accounts'),
('ACCT.VIEW_BRANCH', 'View Branch Accounts', 'Account', 'View accounts in branch'),
('ACCT.OPEN', 'Open Account', 'Account', 'Open new account'),
('ACCT.ACTIVATE', 'Activate Account', 'Account', 'Activate pending account'),
('ACCT.SUSPEND', 'Suspend Account', 'Account', 'Suspend account'),
('ACCT.CLOSE', 'Close Account', 'Account', 'Close account'),
('ACCT.DEPOSIT', 'Deposit', 'Account', 'Perform deposit'),
('ACCT.WITHDRAW', 'Withdraw', 'Account', 'Perform withdrawal'),
-- Transfers
('XFER.INITIATE', 'Initiate Transfer', 'Transfer', 'Initiate fund transfer'),
('XFER.VIEW_OWN', 'View Own Transfers', 'Transfer', 'View own transfers'),
('XFER.APPROVE', 'Approve Transfer', 'Transfer', 'Approve high-value transfer'),
('XFER.BENEFICIARY_MANAGE', 'Manage Beneficiaries', 'Transfer', 'Add/edit beneficiaries'),
-- Approvals
('APPR.VIEW', 'View Approvals', 'Approval', 'View approval queue'),
('APPR.DECIDE', 'Decide Approvals', 'Approval', 'Approve or reject requests'),
-- Loans
('LOAN.APPLY', 'Apply for Loan', 'Loan', 'Submit loan application'),
('LOAN.REVIEW', 'Review Loan', 'Loan', 'Review loan application'),
('LOAN.APPROVE', 'Approve Loan', 'Loan', 'Approve loan'),
('LOAN.VIEW_PORTFOLIO', 'View Loan Portfolio', 'Loan', 'View loan portfolio reports'),
-- Reports
('REPORT.BRANCH', 'Branch Reports', 'Report', 'Branch performance reports'),
('REPORT.REGIONAL', 'Regional Reports', 'Report', 'Regional reports'),
('REPORT.BANK_WIDE', 'Bank-wide Reports', 'Report', 'CEO/CFO level reports'),
('REPORT.AUDIT', 'Audit Reports', 'Report', 'Audit and compliance reports'),
-- Admin
('ADMIN.USERS', 'Manage Users', 'Admin', 'Create/edit users and roles'),
('ADMIN.ROLES', 'Manage Roles', 'Admin', 'Manage roles and permissions'),
('ADMIN.BRANCHES', 'Manage Branches', 'Admin', 'Manage regions and branches'),
('ADMIN.SETTINGS', 'Manage Settings', 'Admin', 'Application settings'),
('ADMIN.AUDIT_VIEW', 'View Audit Logs', 'Admin', 'View security and audit logs'),
-- Dashboard
('DASH.CEO', 'CEO Dashboard', 'Dashboard', 'Access CEO dashboard'),
('DASH.CFO', 'CFO Dashboard', 'Dashboard', 'Access CFO dashboard'),
('DASH.COO', 'COO Dashboard', 'Dashboard', 'Access COO dashboard'),
('DASH.BRANCH', 'Branch Dashboard', 'Dashboard', 'Access branch dashboard'),
('DASH.CUSTOMER', 'Customer Dashboard', 'Dashboard', 'Access customer portal');
GO

-- ------------------------------------------------------------
-- 8. Role-Permission mappings (simplified demo set)
-- ------------------------------------------------------------
-- Helper: assign common permissions
DECLARE @RoleId INT, @PermId INT;

-- APP_ADMIN gets almost everything admin related
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'APP_ADMIN';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN ('AUTH.LOGIN','AUTH.CHANGE_PASSWORD','ADMIN.USERS','ADMIN.ROLES','ADMIN.BRANCHES','ADMIN.SETTINGS','ADMIN.AUDIT_VIEW','CUST.VIEW_ALL','DASH.BRANCH');

-- BRANCH_MGR
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'BRANCH_MGR';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN (
    'AUTH.LOGIN','AUTH.CHANGE_PASSWORD',
    'CUST.VIEW_BRANCH','CUST.CREATE','CUST.EDIT','CUST.KYC_VERIFY',
    'ACCT.VIEW_BRANCH','ACCT.OPEN','ACCT.ACTIVATE','ACCT.DEPOSIT','ACCT.WITHDRAW',
    'XFER.APPROVE','APPR.VIEW','APPR.DECIDE',
    'LOAN.REVIEW','LOAN.APPROVE','LOAN.VIEW_PORTFOLIO',
    'REPORT.BRANCH','DASH.BRANCH'
);

-- TELLER
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'TELLER';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN (
    'AUTH.LOGIN','AUTH.CHANGE_PASSWORD',
    'CUST.VIEW_BRANCH',
    'ACCT.VIEW_BRANCH','ACCT.DEPOSIT','ACCT.WITHDRAW',
    'DASH.BRANCH'
);

-- CSE
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'CSE';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN (
    'AUTH.LOGIN','AUTH.CHANGE_PASSWORD',
    'CUST.VIEW_BRANCH','CUST.CREATE','CUST.EDIT',
    'ACCT.VIEW_BRANCH','ACCT.OPEN',
    'DASH.BRANCH'
);

-- CUST_INDIVIDUAL
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'CUST_INDIVIDUAL';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN (
    'AUTH.LOGIN','AUTH.CHANGE_PASSWORD',
    'CUST.VIEW_OWN','ACCT.VIEW_OWN',
    'XFER.INITIATE','XFER.VIEW_OWN','XFER.BENEFICIARY_MANAGE',
    'LOAN.APPLY','DASH.CUSTOMER'
);

-- CEO (dashboard + high-level reports, limited operational)
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'CEO';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN (
    'AUTH.LOGIN','AUTH.CHANGE_PASSWORD',
    'REPORT.BANK_WIDE','REPORT.REGIONAL','REPORT.BRANCH',
    'DASH.CEO','DASH.CFO','DASH.COO','ADMIN.AUDIT_VIEW'
);

-- CFO
SELECT @RoleId = RoleId FROM dbo.Roles WHERE RoleCode = 'CFO';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleId, PermissionId FROM dbo.Permissions
WHERE PermissionCode IN (
    'AUTH.LOGIN','AUTH.CHANGE_PASSWORD',
    'REPORT.BANK_WIDE','REPORT.REGIONAL','DASH.CFO','ADMIN.AUDIT_VIEW'
);
GO

-- ------------------------------------------------------------
-- 9. Demo Users
-- PasswordHash / PasswordSalt are placeholders.
-- In real application use PBKDF2 (or supported library) with unique salt.
-- For demo login testing, the application layer must hash "NexBank@2026"
-- ------------------------------------------------------------

-- System / Admin user
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status, MustChangePassword)
VALUES ('admin', 'admin@nexbank.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 1, 1, 1);

-- Branch Manager - Pune Main
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status)
VALUES ('bm.pune', 'bm.pune@nexbank.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 1, 1);

-- Teller
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status)
VALUES ('teller01', 'teller01@nexbank.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 1, 1);

-- Customer Service Executive
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status)
VALUES ('cse01', 'cse01@nexbank.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 1, 1);

-- CEO
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status)
VALUES ('ceo', 'ceo@nexbank.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 1, 1);

-- Sample Customer
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status)
VALUES ('cust.rahul', 'rahul.sharma@email.demo', 'PLACEHOLDER_HASH_REPLACE_IN_APP', 'PLACEHOLDER_SALT', 2, 1);
GO

-- ------------------------------------------------------------
-- 10. Employees
-- ------------------------------------------------------------
DECLARE @AdminUserId INT = (SELECT UserId FROM dbo.Users WHERE Username = 'admin');
DECLARE @BMUserId INT = (SELECT UserId FROM dbo.Users WHERE Username = 'bm.pune');
DECLARE @TellerUserId INT = (SELECT UserId FROM dbo.Users WHERE Username = 'teller01');
DECLARE @CSEUserId INT = (SELECT UserId FROM dbo.Users WHERE Username = 'cse01');
DECLARE @CEOUserId INT = (SELECT UserId FROM dbo.Users WHERE Username = 'ceo');

DECLARE @PuneMain INT = (SELECT BranchId FROM dbo.Branches WHERE BranchCode = 'PUN001');
DECLARE @DeptOps INT = (SELECT DepartmentId FROM dbo.Departments WHERE DepartmentCode = 'OPS');
DECLARE @DeptIT INT = (SELECT DepartmentId FROM dbo.Departments WHERE DepartmentCode = 'IT');
DECLARE @DesigBM INT = (SELECT DesignationId FROM dbo.Designations WHERE DesignationCode = 'BM');
DECLARE @DesigTeller INT = (SELECT DesignationId FROM dbo.Designations WHERE DesignationCode = 'TELLER');
DECLARE @DesigCSE INT = (SELECT DesignationId FROM dbo.Designations WHERE DesignationCode = 'CSE');
DECLARE @DesigCEO INT = (SELECT DesignationId FROM dbo.Designations WHERE DesignationCode = 'CEO');
DECLARE @DesigSysAdmin INT = (SELECT DesignationId FROM dbo.Designations WHERE DesignationCode = 'SYSADMIN');

INSERT INTO dbo.Employees (UserId, EmployeeCode, FirstName, LastName, DepartmentId, DesignationId, BranchId, DateOfJoining, EmploymentStatus, OfficialEmail, Mobile)
VALUES
(@AdminUserId, 'EMP0001', 'System', 'Administrator', @DeptIT, @DesigSysAdmin, @PuneMain, '2018-01-01', 1, 'admin@nexbank.demo', '9999999999'),
(@BMUserId, 'EMP0002', 'Priya', 'Deshmukh', @DeptOps, @DesigBM, @PuneMain, '2019-03-15', 1, 'bm.pune@nexbank.demo', '9876543210'),
(@TellerUserId, 'EMP0003', 'Amit', 'Patil', @DeptOps, @DesigTeller, @PuneMain, '2020-07-01', 1, 'teller01@nexbank.demo', '9876543211'),
(@CSEUserId, 'EMP0004', 'Sneha', 'Kulkarni', @DeptOps, @DesigCSE, @PuneMain, '2021-01-10', 1, 'cse01@nexbank.demo', '9876543212'),
(@CEOUserId, 'EMP0005', 'Rajesh', 'Mehta', NULL, @DesigCEO, NULL, '2017-01-01', 1, 'ceo@nexbank.demo', '9876543200');
GO

-- ------------------------------------------------------------
-- 11. User Roles assignment
-- ------------------------------------------------------------
INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.UserId, r.RoleId FROM dbo.Users u CROSS JOIN dbo.Roles r
WHERE u.Username = 'admin' AND r.RoleCode = 'APP_ADMIN';

INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.UserId, r.RoleId FROM dbo.Users u CROSS JOIN dbo.Roles r
WHERE u.Username = 'bm.pune' AND r.RoleCode = 'BRANCH_MGR';

INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.UserId, r.RoleId FROM dbo.Users u CROSS JOIN dbo.Roles r
WHERE u.Username = 'teller01' AND r.RoleCode = 'TELLER';

INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.UserId, r.RoleId FROM dbo.Users u CROSS JOIN dbo.Roles r
WHERE u.Username = 'cse01' AND r.RoleCode = 'CSE';

INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.UserId, r.RoleId FROM dbo.Users u CROSS JOIN dbo.Roles r
WHERE u.Username = 'ceo' AND r.RoleCode = 'CEO';

INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.UserId, r.RoleId FROM dbo.Users u CROSS JOIN dbo.Roles r
WHERE u.Username = 'cust.rahul' AND r.RoleCode = 'CUST_INDIVIDUAL';
GO

-- ------------------------------------------------------------
-- 12. Sample Customer + Account
-- ------------------------------------------------------------
DECLARE @CustUserId INT = (SELECT UserId FROM dbo.Users WHERE Username = 'cust.rahul');
DECLARE @PuneMain2 INT = (SELECT BranchId FROM dbo.Branches WHERE BranchCode = 'PUN001');

INSERT INTO dbo.Customers (UserId, CustomerCode, CustomerType, FirstName, LastName, DateOfBirth, Gender, Email, Mobile,
    AddressLine1, City, State, PostalCode, BranchId, KYCStatus, CustomerStatus, RiskCategory)
VALUES
(@CustUserId, 'CUST000001', 1, 'Rahul', 'Sharma', '1990-05-15', 'M', 'rahul.sharma@email.demo', '9123456789',
 'Baner Road', 'Pune', 'Maharashtra', '411045', @PuneMain2, 2, 1, 1);

DECLARE @CustomerId INT = SCOPE_IDENTITY();

INSERT INTO dbo.Accounts (AccountNumber, CustomerId, BranchId, AccountType, AccountStatus, OpenedDate, MinimumBalance, CurrentBalance, AvailableBalance)
VALUES ('100000000001', @CustomerId, @PuneMain2, 1, 1, '2022-03-01', 1000.00, 50000.00, 50000.00);

DECLARE @AccountId INT = SCOPE_IDENTITY();

INSERT INTO dbo.AccountHolders (AccountId, CustomerId, HolderType)
VALUES (@AccountId, @CustomerId, 1);

-- Opening balance ledger entry (for demo consistency)
INSERT INTO dbo.AccountLedger (AccountId, TransactionReference, EntryType, Amount, BalanceAfter, TransactionType, Narration, ValueDate, PostedBy)
VALUES (@AccountId, 'OPEN202203010001', 'C', 50000.00, 50000.00, 'OpeningBalance', 'Initial deposit - seed data', '2022-03-01', 1);
GO

-- ------------------------------------------------------------
-- 13. Loan Products (demo)
-- ------------------------------------------------------------
INSERT INTO dbo.LoanProducts (ProductCode, ProductName, InterestRate, MinAmount, MaxAmount, MinTenureMonths, MaxTenureMonths) VALUES
('HL001', 'Home Loan - Standard', 8.50, 500000, 10000000, 60, 360),
('PL001', 'Personal Loan', 12.00, 50000, 2000000, 12, 60),
('VL001', 'Vehicle Loan', 9.25, 100000, 5000000, 12, 84);
GO

-- ------------------------------------------------------------
-- 14. Chart of Accounts (simplified demo)
-- ------------------------------------------------------------
INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, IsPostable) VALUES
('1000', 'Assets', 1, 0),
('1100', 'Cash and Bank Balances', 1, 0),
('1110', 'Cash in Hand', 1, 1),
('1120', 'Balances with Banks', 1, 1),
('1200', 'Loans and Advances', 1, 0),
('1210', 'Retail Loans', 1, 1),
('2000', 'Liabilities', 2, 0),
('2100', 'Customer Deposits', 2, 0),
('2110', 'Savings Deposits', 2, 1),
('2120', 'Current Deposits', 2, 1),
('4000', 'Income', 4, 0),
('4100', 'Interest Income', 4, 1),
('4200', 'Fee Income', 4, 1),
('5000', 'Expenses', 5, 0),
('5100', 'Interest Expense', 5, 1),
('5200', 'Operating Expenses', 5, 1);
GO

PRINT 'Seed data loaded successfully.';
PRINT 'Demo Users (password must be hashed in application as NexBank@2026):';
PRINT '  admin / NexBank@2026          (Application Administrator)';
PRINT '  bm.pune / NexBank@2026        (Branch Manager - Pune Main)';
PRINT '  teller01 / NexBank@2026       (Teller)';
PRINT '  cse01 / NexBank@2026          (Customer Service Executive)';
PRINT '  ceo / NexBank@2026            (CEO)';
PRINT '  cust.rahul / NexBank@2026     (Individual Customer - Account 100000000001)';
GO
