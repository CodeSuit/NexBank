-- ============================================================
-- NexBank - Script 02: Tables
-- Complete schema with referential integrity
-- ============================================================

USE NexBank;
GO

-- ------------------------------------------------------------
-- 1. Core Identity & Access
-- ------------------------------------------------------------

CREATE TABLE dbo.Users
(
    UserId              INT IDENTITY(1,1) NOT NULL,
    Username            NVARCHAR(50) NOT NULL,
    Email               NVARCHAR(150) NOT NULL,
    PasswordHash        NVARCHAR(256) NOT NULL,
    PasswordSalt        NVARCHAR(128) NOT NULL,
    UserType            TINYINT NOT NULL,          -- 1=Employee, 2=Customer, 3=System
    Status              TINYINT NOT NULL DEFAULT 1, -- 1=Active, 2=Inactive, 3=Locked, 4=Suspended
    FailedLoginAttempts INT NOT NULL DEFAULT 0,
    LastFailedLoginAt   DATETIME2(0) NULL,
    LastLoginAt         DATETIME2(0) NULL,
    PasswordChangedAt   DATETIME2(0) NULL,
    MustChangePassword  BIT NOT NULL DEFAULT 0,
    IsMfaEnabled        BIT NOT NULL DEFAULT 0,
    MfaSecret           NVARCHAR(256) NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy           INT NULL,
    UpdatedAt           DATETIME2(0) NULL,
    UpdatedBy           INT NULL,
    RowVersion          ROWVERSION NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_UserType CHECK (UserType IN (1,2,3)),
    CONSTRAINT CK_Users_Status CHECK (Status IN (1,2,3,4))
);
GO

CREATE TABLE dbo.Roles
(
    RoleId          INT IDENTITY(1,1) NOT NULL,
    RoleCode        NVARCHAR(50) NOT NULL,
    RoleName        NVARCHAR(100) NOT NULL,
    Description     NVARCHAR(500) NULL,
    HierarchyLevel  TINYINT NOT NULL,           -- 1=Board/Exec ... 7=Customer
    IsSystemRole    BIT NOT NULL DEFAULT 0,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy       INT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY CLUSTERED (RoleId),
    CONSTRAINT UQ_Roles_RoleCode UNIQUE (RoleCode),
    CONSTRAINT CK_Roles_HierarchyLevel CHECK (HierarchyLevel BETWEEN 1 AND 7)
);
GO

CREATE TABLE dbo.Permissions
(
    PermissionId    INT IDENTITY(1,1) NOT NULL,
    PermissionCode  NVARCHAR(80) NOT NULL,
    PermissionName  NVARCHAR(150) NOT NULL,
    Module          NVARCHAR(50) NOT NULL,      -- Auth, Customer, Account, Transfer, Loan, Admin, Report, Audit...
    Description     NVARCHAR(500) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Permissions PRIMARY KEY CLUSTERED (PermissionId),
    CONSTRAINT UQ_Permissions_PermissionCode UNIQUE (PermissionCode)
);
GO

CREATE TABLE dbo.RolePermissions
(
    RolePermissionId INT IDENTITY(1,1) NOT NULL,
    RoleId           INT NOT NULL,
    PermissionId     INT NOT NULL,
    GrantedAt        DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    GrantedBy        INT NULL,
    CONSTRAINT PK_RolePermissions PRIMARY KEY CLUSTERED (RolePermissionId),
    CONSTRAINT UQ_RolePermissions UNIQUE (RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId),
    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(PermissionId)
);
GO

CREATE TABLE dbo.UserRoles
(
    UserRoleId      INT IDENTITY(1,1) NOT NULL,
    UserId          INT NOT NULL,
    RoleId          INT NOT NULL,
    AssignedAt      DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    AssignedBy      INT NULL,
    ExpiresAt       DATETIME2(0) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CONSTRAINT PK_UserRoles PRIMARY KEY CLUSTERED (UserRoleId),
    CONSTRAINT UQ_UserRoles UNIQUE (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);
GO

CREATE TABLE dbo.LoginHistory
(
    LoginHistoryId  BIGINT IDENTITY(1,1) NOT NULL,
    UserId          INT NULL,
    UsernameAttempt NVARCHAR(50) NULL,
    LoginStatus     TINYINT NOT NULL,            -- 1=Success, 2=Failed, 3=Locked, 4=Suspended
    IpAddress       NVARCHAR(45) NULL,
    UserAgent       NVARCHAR(500) NULL,
    FailureReason   NVARCHAR(200) NULL,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_LoginHistory PRIMARY KEY CLUSTERED (LoginHistoryId),
    CONSTRAINT FK_LoginHistory_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
);
GO

-- ------------------------------------------------------------
-- 2. Organization Structure
-- ------------------------------------------------------------

CREATE TABLE dbo.Regions
(
    RegionId        INT IDENTITY(1,1) NOT NULL,
    RegionCode      NVARCHAR(20) NOT NULL,
    RegionName      NVARCHAR(100) NOT NULL,
    CountryCode     CHAR(2) NOT NULL DEFAULT 'IN',
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy       INT NULL,
    UpdatedAt       DATETIME2(0) NULL,
    UpdatedBy       INT NULL,
    CONSTRAINT PK_Regions PRIMARY KEY CLUSTERED (RegionId),
    CONSTRAINT UQ_Regions_RegionCode UNIQUE (RegionCode)
);
GO

CREATE TABLE dbo.Branches
(
    BranchId        INT IDENTITY(1,1) NOT NULL,
    BranchCode      NVARCHAR(20) NOT NULL,
    BranchName      NVARCHAR(150) NOT NULL,
    RegionId        INT NOT NULL,
    AddressLine1    NVARCHAR(200) NOT NULL,
    AddressLine2    NVARCHAR(200) NULL,
    City            NVARCHAR(100) NOT NULL,
    State           NVARCHAR(100) NOT NULL,
    PostalCode      NVARCHAR(20) NOT NULL,
    CountryCode     CHAR(2) NOT NULL DEFAULT 'IN',
    Phone           NVARCHAR(30) NULL,
    Email           NVARCHAR(150) NULL,
    IFSCCode        NVARCHAR(15) NULL,           -- Simulated
    IsActive        BIT NOT NULL DEFAULT 1,
    OpenedDate      DATE NULL,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy       INT NULL,
    UpdatedAt       DATETIME2(0) NULL,
    UpdatedBy       INT NULL,
    CONSTRAINT PK_Branches PRIMARY KEY CLUSTERED (BranchId),
    CONSTRAINT UQ_Branches_BranchCode UNIQUE (BranchCode),
    CONSTRAINT FK_Branches_Regions FOREIGN KEY (RegionId) REFERENCES dbo.Regions(RegionId)
);
GO

CREATE TABLE dbo.Departments
(
    DepartmentId    INT IDENTITY(1,1) NOT NULL,
    DepartmentCode  NVARCHAR(20) NOT NULL,
    DepartmentName  NVARCHAR(100) NOT NULL,
    Description     NVARCHAR(300) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Departments PRIMARY KEY CLUSTERED (DepartmentId),
    CONSTRAINT UQ_Departments_DepartmentCode UNIQUE (DepartmentCode)
);
GO

CREATE TABLE dbo.Designations
(
    DesignationId   INT IDENTITY(1,1) NOT NULL,
    DesignationCode NVARCHAR(30) NOT NULL,
    DesignationName NVARCHAR(100) NOT NULL,
    HierarchyLevel  TINYINT NOT NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Designations PRIMARY KEY CLUSTERED (DesignationId),
    CONSTRAINT UQ_Designations_DesignationCode UNIQUE (DesignationCode)
);
GO

CREATE TABLE dbo.Employees
(
    EmployeeId          INT IDENTITY(1,1) NOT NULL,
    UserId              INT NOT NULL,
    EmployeeCode        NVARCHAR(30) NOT NULL,
    FirstName           NVARCHAR(80) NOT NULL,
    MiddleName          NVARCHAR(80) NULL,
    LastName            NVARCHAR(80) NOT NULL,
    DateOfBirth         DATE NULL,
    Gender              CHAR(1) NULL,             -- M/F/O
    DepartmentId        INT NULL,
    DesignationId       INT NULL,
    BranchId            INT NULL,
    ReportingManagerId  INT NULL,                 -- Self-referencing
    DateOfJoining       DATE NOT NULL,
    DateOfLeaving       DATE NULL,
    EmploymentStatus    TINYINT NOT NULL DEFAULT 1, -- 1=Active, 2=OnLeave, 3=Terminated, 4=Resigned
    OfficialEmail       NVARCHAR(150) NULL,
    Mobile              NVARCHAR(20) NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy           INT NULL,
    UpdatedAt           DATETIME2(0) NULL,
    UpdatedBy           INT NULL,
    CONSTRAINT PK_Employees PRIMARY KEY CLUSTERED (EmployeeId),
    CONSTRAINT UQ_Employees_EmployeeCode UNIQUE (EmployeeCode),
    CONSTRAINT UQ_Employees_UserId UNIQUE (UserId),
    CONSTRAINT FK_Employees_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId),
    CONSTRAINT FK_Employees_Designations FOREIGN KEY (DesignationId) REFERENCES dbo.Designations(DesignationId),
    CONSTRAINT FK_Employees_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(BranchId),
    CONSTRAINT FK_Employees_ReportingManager FOREIGN KEY (ReportingManagerId) REFERENCES dbo.Employees(EmployeeId),
    CONSTRAINT CK_Employees_EmploymentStatus CHECK (EmploymentStatus IN (1,2,3,4)),
    CONSTRAINT CK_Employees_Gender CHECK (Gender IS NULL OR Gender IN ('M','F','O'))
);
GO

CREATE TABLE dbo.ReportingLines
(
    ReportingLineId INT IDENTITY(1,1) NOT NULL,
    EmployeeId      INT NOT NULL,
    ManagerId       INT NOT NULL,
    EffectiveFrom   DATE NOT NULL,
    EffectiveTo     DATE NULL,
    IsCurrent       BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy       INT NULL,
    CONSTRAINT PK_ReportingLines PRIMARY KEY CLUSTERED (ReportingLineId),
    CONSTRAINT FK_ReportingLines_Employee FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(EmployeeId),
    CONSTRAINT FK_ReportingLines_Manager FOREIGN KEY (ManagerId) REFERENCES dbo.Employees(EmployeeId)
);
GO

-- ------------------------------------------------------------
-- 3. Customer Management
-- ------------------------------------------------------------

CREATE TABLE dbo.Customers
(
    CustomerId          INT IDENTITY(1,1) NOT NULL,
    UserId              INT NULL,                 -- Linked after registration
    CustomerCode        NVARCHAR(30) NOT NULL,
    CustomerType        TINYINT NOT NULL,         -- 1=Individual, 2=Business
    FirstName           NVARCHAR(80) NULL,
    MiddleName          NVARCHAR(80) NULL,
    LastName            NVARCHAR(80) NULL,
    BusinessName        NVARCHAR(200) NULL,
    DateOfBirth         DATE NULL,
    Gender              CHAR(1) NULL,
    Nationality         NVARCHAR(50) NULL DEFAULT 'Indian',
    Email               NVARCHAR(150) NULL,
    Mobile              NVARCHAR(20) NULL,
    AlternateMobile     NVARCHAR(20) NULL,
    AddressLine1        NVARCHAR(200) NULL,
    AddressLine2        NVARCHAR(200) NULL,
    City                NVARCHAR(100) NULL,
    State               NVARCHAR(100) NULL,
    PostalCode          NVARCHAR(20) NULL,
    CountryCode         CHAR(2) NOT NULL DEFAULT 'IN',
    BranchId            INT NULL,                 -- Primary branch
    KYCStatus           TINYINT NOT NULL DEFAULT 0, -- 0=Pending, 1=InProgress, 2=Verified, 3=Rejected, 4=Expired
    CustomerStatus      TINYINT NOT NULL DEFAULT 1, -- 1=Active, 2=Inactive, 3=Blocked, 4=Closed
    RiskCategory        TINYINT NOT NULL DEFAULT 1, -- 1=Low, 2=Medium, 3=High
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy           INT NULL,
    UpdatedAt           DATETIME2(0) NULL,
    UpdatedBy           INT NULL,
    CONSTRAINT PK_Customers PRIMARY KEY CLUSTERED (CustomerId),
    CONSTRAINT UQ_Customers_CustomerCode UNIQUE (CustomerCode),
    CONSTRAINT FK_Customers_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Customers_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(BranchId),
    CONSTRAINT CK_Customers_CustomerType CHECK (CustomerType IN (1,2)),
    CONSTRAINT CK_Customers_KYCStatus CHECK (KYCStatus IN (0,1,2,3,4)),
    CONSTRAINT CK_Customers_CustomerStatus CHECK (CustomerStatus IN (1,2,3,4)),
    CONSTRAINT CK_Customers_RiskCategory CHECK (RiskCategory IN (1,2,3))
);
GO

CREATE TABLE dbo.CustomerDocuments
(
    DocumentId      INT IDENTITY(1,1) NOT NULL,
    CustomerId      INT NOT NULL,
    DocumentType    NVARCHAR(50) NOT NULL,        -- PAN, Aadhaar, Passport, GST, etc. (synthetic)
    DocumentNumber  NVARCHAR(50) NOT NULL,
    IssueDate       DATE NULL,
    ExpiryDate      DATE NULL,
    FileReference   NVARCHAR(500) NULL,           -- Path or storage key (demo)
    VerificationStatus TINYINT NOT NULL DEFAULT 0, -- 0=Pending, 1=Verified, 2=Rejected
    VerifiedAt      DATETIME2(0) NULL,
    VerifiedBy      INT NULL,
    Remarks         NVARCHAR(500) NULL,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CustomerDocuments PRIMARY KEY CLUSTERED (DocumentId),
    CONSTRAINT FK_CustomerDocuments_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
);
GO

CREATE TABLE dbo.CustomerKYC
(
    KYCId               INT IDENTITY(1,1) NOT NULL,
    CustomerId          INT NOT NULL,
    KYCLevel            TINYINT NOT NULL DEFAULT 1,
    VerificationStatus  TINYINT NOT NULL DEFAULT 0,
    SubmittedAt         DATETIME2(0) NULL,
    ReviewedAt          DATETIME2(0) NULL,
    ReviewedBy          INT NULL,
    Remarks             NVARCHAR(1000) NULL,
    NextReviewDate      DATE NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CustomerKYC PRIMARY KEY CLUSTERED (KYCId),
    CONSTRAINT FK_CustomerKYC_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
);
GO

-- ------------------------------------------------------------
-- 4. Accounts & Ledger (Core Banking)
-- ------------------------------------------------------------

CREATE TABLE dbo.Accounts
(
    AccountId           INT IDENTITY(1,1) NOT NULL,
    AccountNumber       NVARCHAR(20) NOT NULL,    -- Unique account number
    CustomerId          INT NOT NULL,             -- Primary holder
    BranchId            INT NOT NULL,
    AccountType         TINYINT NOT NULL,         -- 1=Savings, 2=Current, 3=FixedDeposit (demo)
    CurrencyCode        CHAR(3) NOT NULL DEFAULT 'INR',
    AccountStatus       TINYINT NOT NULL DEFAULT 0, -- 0=Pending, 1=Active, 2=Suspended, 3=Closed, 4=Dormant
    OpenedDate          DATE NULL,
    ClosedDate          DATE NULL,
    InterestRate        DECIMAL(8,4) NULL,        -- Configurable for demo
    MinimumBalance      DECIMAL(18,2) NOT NULL DEFAULT 0,
    DailyWithdrawalLimit DECIMAL(18,2) NULL,
    DailyTransferLimit  DECIMAL(18,2) NULL,
    CurrentBalance      DECIMAL(18,2) NOT NULL DEFAULT 0, -- Maintained in sync with ledger (never update directly)
    AvailableBalance    DECIMAL(18,2) NOT NULL DEFAULT 0,
    LastTransactionAt   DATETIME2(0) NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy           INT NULL,
    UpdatedAt           DATETIME2(0) NULL,
    UpdatedBy           INT NULL,
    RowVersion          ROWVERSION NOT NULL,
    CONSTRAINT PK_Accounts PRIMARY KEY CLUSTERED (AccountId),
    CONSTRAINT UQ_Accounts_AccountNumber UNIQUE (AccountNumber),
    CONSTRAINT FK_Accounts_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT FK_Accounts_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(BranchId),
    CONSTRAINT CK_Accounts_AccountType CHECK (AccountType IN (1,2,3)),
    CONSTRAINT CK_Accounts_AccountStatus CHECK (AccountStatus IN (0,1,2,3,4)),
    CONSTRAINT CK_Accounts_Balances CHECK (CurrentBalance >= 0 AND AvailableBalance >= 0)
);
GO

CREATE TABLE dbo.AccountHolders
(
    AccountHolderId INT IDENTITY(1,1) NOT NULL,
    AccountId       INT NOT NULL,
    CustomerId      INT NOT NULL,
    HolderType      TINYINT NOT NULL,             -- 1=Primary, 2=Joint, 3=AuthorizedSignatory
    OwnershipPercent DECIMAL(5,2) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    AddedAt         DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    AddedBy         INT NULL,
    CONSTRAINT PK_AccountHolders PRIMARY KEY CLUSTERED (AccountHolderId),
    CONSTRAINT UQ_AccountHolders UNIQUE (AccountId, CustomerId),
    CONSTRAINT FK_AccountHolders_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts(AccountId),
    CONSTRAINT FK_AccountHolders_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT CK_AccountHolders_HolderType CHECK (HolderType IN (1,2,3))
);
GO

-- Immutable posted ledger entries (source of truth for balances)
CREATE TABLE dbo.AccountLedger
(
    LedgerEntryId       BIGINT IDENTITY(1,1) NOT NULL,
    AccountId           INT NOT NULL,
    TransactionReference NVARCHAR(40) NOT NULL,  -- Unique across system
    EntryType           CHAR(1) NOT NULL,         -- D=Debit, C=Credit
    Amount              DECIMAL(18,2) NOT NULL,
    BalanceAfter        DECIMAL(18,2) NOT NULL,   -- Running balance after this entry
    TransactionType     NVARCHAR(30) NOT NULL,    -- Deposit, Withdrawal, TransferIn, TransferOut, Interest, Fee, Reversal...
    RelatedAccountId    INT NULL,                 -- For transfers
    Narration           NVARCHAR(300) NULL,
    ValueDate           DATE NOT NULL,
    PostedAt            DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    PostedBy            INT NULL,
    IsReversal          BIT NOT NULL DEFAULT 0,
    ReversedLedgerId    BIGINT NULL,              -- Points to original if this is a reversal
    JournalEntryId      BIGINT NULL,              -- Link to GL
    CONSTRAINT PK_AccountLedger PRIMARY KEY CLUSTERED (LedgerEntryId),
    CONSTRAINT UQ_AccountLedger_TransactionReference_EntryType UNIQUE (TransactionReference, EntryType, AccountId),
    CONSTRAINT FK_AccountLedger_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts(AccountId),
    CONSTRAINT FK_AccountLedger_RelatedAccount FOREIGN KEY (RelatedAccountId) REFERENCES dbo.Accounts(AccountId),
    CONSTRAINT CK_AccountLedger_EntryType CHECK (EntryType IN ('D','C')),
    CONSTRAINT CK_AccountLedger_Amount CHECK (Amount > 0)
);
GO

-- ------------------------------------------------------------
-- 5. Transfers & Beneficiaries
-- ------------------------------------------------------------

CREATE TABLE dbo.Beneficiaries
(
    BeneficiaryId       INT IDENTITY(1,1) NOT NULL,
    CustomerId          INT NOT NULL,             -- Owner of the beneficiary
    BeneficiaryName     NVARCHAR(150) NOT NULL,
    AccountNumber       NVARCHAR(20) NOT NULL,
    IFSCCode            NVARCHAR(15) NULL,        -- Simulated
    BankName            NVARCHAR(150) NULL,
    BranchName          NVARCHAR(150) NULL,
    Nickname            NVARCHAR(80) NULL,
    VerificationStatus  TINYINT NOT NULL DEFAULT 0, -- 0=Pending, 1=Verified, 2=Rejected
    IsActive            BIT NOT NULL DEFAULT 1,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy           INT NULL,
    VerifiedAt          DATETIME2(0) NULL,
    VerifiedBy          INT NULL,
    CONSTRAINT PK_Beneficiaries PRIMARY KEY CLUSTERED (BeneficiaryId),
    CONSTRAINT FK_Beneficiaries_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
);
GO

CREATE TABLE dbo.Transfers
(
    TransferId          BIGINT IDENTITY(1,1) NOT NULL,
    TransferReference   NVARCHAR(40) NOT NULL,    -- Unique
    FromAccountId       INT NOT NULL,
    ToAccountId         INT NULL,                 -- Internal
    BeneficiaryId       INT NULL,                 -- External/registered
    Amount              DECIMAL(18,2) NOT NULL,
    CurrencyCode        CHAR(3) NOT NULL DEFAULT 'INR',
    TransferType        TINYINT NOT NULL,         -- 1=OwnAccount, 2=Internal, 3=Beneficiary
    Status              TINYINT NOT NULL DEFAULT 0, -- 0=Initiated, 1=PendingApproval, 2=Approved, 3=Processing, 4=Completed, 5=Failed, 6=Reversed, 7=Cancelled
    IdempotencyKey      NVARCHAR(64) NOT NULL,    -- Client-provided unique key
    Narration           NVARCHAR(300) NULL,
    InitiatedBy         INT NOT NULL,
    InitiatedAt         DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    ProcessedAt         DATETIME2(0) NULL,
    FailureReason       NVARCHAR(500) NULL,
    ApprovalRequestId   INT NULL,
    CONSTRAINT PK_Transfers PRIMARY KEY CLUSTERED (TransferId),
    CONSTRAINT UQ_Transfers_TransferReference UNIQUE (TransferReference),
    CONSTRAINT UQ_Transfers_IdempotencyKey UNIQUE (IdempotencyKey),
    CONSTRAINT FK_Transfers_FromAccount FOREIGN KEY (FromAccountId) REFERENCES dbo.Accounts(AccountId),
    CONSTRAINT FK_Transfers_ToAccount FOREIGN KEY (ToAccountId) REFERENCES dbo.Accounts(AccountId),
    CONSTRAINT FK_Transfers_Beneficiaries FOREIGN KEY (BeneficiaryId) REFERENCES dbo.Beneficiaries(BeneficiaryId),
    CONSTRAINT CK_Transfers_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Transfers_Status CHECK (Status BETWEEN 0 AND 7)
);
GO

-- ------------------------------------------------------------
-- 6. Maker-Checker Approval Workflow
-- ------------------------------------------------------------

CREATE TABLE dbo.ApprovalRequests
(
    ApprovalRequestId   INT IDENTITY(1,1) NOT NULL,
    RequestReference    NVARCHAR(40) NOT NULL,
    RequestType         NVARCHAR(50) NOT NULL,    -- Transfer, AccountActivation, Withdrawal, LoanApproval, RoleChange, etc.
    EntityType          NVARCHAR(50) NOT NULL,    -- Transfer, Account, Loan, User...
    EntityId            BIGINT NOT NULL,
    Amount              DECIMAL(18,2) NULL,
    RequestedBy         INT NOT NULL,
    RequestedAt         DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    BranchId            INT NULL,
    CurrentStatus       TINYINT NOT NULL DEFAULT 0, -- 0=Pending, 1=Approved, 2=Rejected, 3=Cancelled, 4=Expired
    RequiredApprovalLevel TINYINT NOT NULL DEFAULT 1,
    CurrentApprovalLevel TINYINT NOT NULL DEFAULT 0,
    Remarks             NVARCHAR(1000) NULL,
    ExpiresAt           DATETIME2(0) NULL,
    CONSTRAINT PK_ApprovalRequests PRIMARY KEY CLUSTERED (ApprovalRequestId),
    CONSTRAINT UQ_ApprovalRequests_RequestReference UNIQUE (RequestReference),
    CONSTRAINT FK_ApprovalRequests_Users FOREIGN KEY (RequestedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_ApprovalRequests_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(BranchId),
    CONSTRAINT CK_ApprovalRequests_Status CHECK (CurrentStatus BETWEEN 0 AND 4)
);
GO

CREATE TABLE dbo.ApprovalHistory
(
    ApprovalHistoryId   INT IDENTITY(1,1) NOT NULL,
    ApprovalRequestId   INT NOT NULL,
    Action              TINYINT NOT NULL,         -- 1=Submitted, 2=Approved, 3=Rejected, 4=Returned, 5=Cancelled
    ActionBy            INT NOT NULL,
    ActionAt            DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    ApprovalLevel       TINYINT NULL,
    Remarks             NVARCHAR(1000) NULL,
    PreviousStatus      TINYINT NULL,
    NewStatus           TINYINT NULL,
    CONSTRAINT PK_ApprovalHistory PRIMARY KEY CLUSTERED (ApprovalHistoryId),
    CONSTRAINT FK_ApprovalHistory_ApprovalRequests FOREIGN KEY (ApprovalRequestId) REFERENCES dbo.ApprovalRequests(ApprovalRequestId),
    CONSTRAINT FK_ApprovalHistory_Users FOREIGN KEY (ActionBy) REFERENCES dbo.Users(UserId)
);
GO

-- ------------------------------------------------------------
-- 7. Loans
-- ------------------------------------------------------------

CREATE TABLE dbo.LoanProducts
(
    LoanProductId   INT IDENTITY(1,1) NOT NULL,
    ProductCode     NVARCHAR(30) NOT NULL,
    ProductName     NVARCHAR(100) NOT NULL,
    InterestRate    DECIMAL(8,4) NOT NULL,
    MinAmount       DECIMAL(18,2) NOT NULL,
    MaxAmount       DECIMAL(18,2) NOT NULL,
    MinTenureMonths INT NOT NULL,
    MaxTenureMonths INT NOT NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_LoanProducts PRIMARY KEY CLUSTERED (LoanProductId),
    CONSTRAINT UQ_LoanProducts_ProductCode UNIQUE (ProductCode)
);
GO

CREATE TABLE dbo.LoanApplications
(
    LoanApplicationId   INT IDENTITY(1,1) NOT NULL,
    ApplicationNumber   NVARCHAR(30) NOT NULL,
    CustomerId          INT NOT NULL,
    LoanProductId       INT NOT NULL,
    RequestedAmount     DECIMAL(18,2) NOT NULL,
    RequestedTenureMonths INT NOT NULL,
    Purpose             NVARCHAR(300) NULL,
    ApplicationStatus   TINYINT NOT NULL DEFAULT 0, -- 0=Draft, 1=Submitted, 2=UnderReview, 3=Approved, 4=Rejected, 5=Disbursed, 6=Cancelled
    AppliedAt           DATETIME2(0) NULL,
    ReviewedBy          INT NULL,
    ReviewedAt          DATETIME2(0) NULL,
    ApprovedAmount      DECIMAL(18,2) NULL,
    ApprovedTenureMonths INT NULL,
    InterestRate        DECIMAL(8,4) NULL,
    Remarks             NVARCHAR(1000) NULL,
    BranchId            INT NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy           INT NULL,
    CONSTRAINT PK_LoanApplications PRIMARY KEY CLUSTERED (LoanApplicationId),
    CONSTRAINT UQ_LoanApplications_ApplicationNumber UNIQUE (ApplicationNumber),
    CONSTRAINT FK_LoanApplications_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT FK_LoanApplications_LoanProducts FOREIGN KEY (LoanProductId) REFERENCES dbo.LoanProducts(LoanProductId),
    CONSTRAINT FK_LoanApplications_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(BranchId)
);
GO

CREATE TABLE dbo.Loans
(
    LoanId              INT IDENTITY(1,1) NOT NULL,
    LoanNumber          NVARCHAR(30) NOT NULL,
    LoanApplicationId   INT NOT NULL,
    CustomerId          INT NOT NULL,
    AccountId           INT NULL,                 -- Disbursement account
    PrincipalAmount     DECIMAL(18,2) NOT NULL,
    InterestRate        DECIMAL(8,4) NOT NULL,
    TenureMonths        INT NOT NULL,
    EMIAmount           DECIMAL(18,2) NOT NULL,
    OutstandingPrincipal DECIMAL(18,2) NOT NULL,
    DisbursedAt         DATETIME2(0) NULL,
    MaturityDate        DATE NULL,
    LoanStatus          TINYINT NOT NULL DEFAULT 1, -- 1=Active, 2=Closed, 3=WrittenOff, 4=NPA
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Loans PRIMARY KEY CLUSTERED (LoanId),
    CONSTRAINT UQ_Loans_LoanNumber UNIQUE (LoanNumber),
    CONSTRAINT FK_Loans_LoanApplications FOREIGN KEY (LoanApplicationId) REFERENCES dbo.LoanApplications(LoanApplicationId),
    CONSTRAINT FK_Loans_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT FK_Loans_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts(AccountId)
);
GO

CREATE TABLE dbo.LoanRepayments
(
    RepaymentId         INT IDENTITY(1,1) NOT NULL,
    LoanId              INT NOT NULL,
    InstallmentNumber   INT NOT NULL,
    DueDate             DATE NOT NULL,
    PrincipalComponent  DECIMAL(18,2) NOT NULL,
    InterestComponent   DECIMAL(18,2) NOT NULL,
    TotalDue            DECIMAL(18,2) NOT NULL,
    AmountPaid          DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaidAt              DATETIME2(0) NULL,
    Status              TINYINT NOT NULL DEFAULT 0, -- 0=Pending, 1=Paid, 2=Overdue, 3=Partial
    TransactionReference NVARCHAR(40) NULL,
    CONSTRAINT PK_LoanRepayments PRIMARY KEY CLUSTERED (RepaymentId),
    CONSTRAINT UQ_LoanRepayments UNIQUE (LoanId, InstallmentNumber),
    CONSTRAINT FK_LoanRepayments_Loans FOREIGN KEY (LoanId) REFERENCES dbo.Loans(LoanId)
);
GO

-- ------------------------------------------------------------
-- 8. Accounting & General Ledger
-- ------------------------------------------------------------

CREATE TABLE dbo.ChartOfAccounts
(
    GLAccountId     INT IDENTITY(1,1) NOT NULL,
    AccountCode     NVARCHAR(20) NOT NULL,
    AccountName     NVARCHAR(150) NOT NULL,
    AccountType     TINYINT NOT NULL,             -- 1=Asset, 2=Liability, 3=Equity, 4=Income, 5=Expense
    ParentAccountId INT NULL,
    IsPostable      BIT NOT NULL DEFAULT 1,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_ChartOfAccounts PRIMARY KEY CLUSTERED (GLAccountId),
    CONSTRAINT UQ_ChartOfAccounts_AccountCode UNIQUE (AccountCode),
    CONSTRAINT FK_ChartOfAccounts_Parent FOREIGN KEY (ParentAccountId) REFERENCES dbo.ChartOfAccounts(GLAccountId),
    CONSTRAINT CK_ChartOfAccounts_AccountType CHECK (AccountType BETWEEN 1 AND 5)
);
GO

CREATE TABLE dbo.JournalEntries
(
    JournalEntryId      BIGINT IDENTITY(1,1) NOT NULL,
    JournalReference    NVARCHAR(40) NOT NULL,
    EntryDate           DATE NOT NULL,
    Description         NVARCHAR(500) NULL,
    SourceModule        NVARCHAR(50) NULL,        -- Transfer, Deposit, Loan, Manual...
    SourceReference     NVARCHAR(40) NULL,
    Status              TINYINT NOT NULL DEFAULT 1, -- 1=Posted, 2=Reversed
    PostedAt            DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    PostedBy            INT NULL,
    ReversedByJournalId BIGINT NULL,
    CONSTRAINT PK_JournalEntries PRIMARY KEY CLUSTERED (JournalEntryId),
    CONSTRAINT UQ_JournalEntries_JournalReference UNIQUE (JournalReference)
);
GO

CREATE TABLE dbo.JournalEntryLines
(
    JournalEntryLineId  BIGINT IDENTITY(1,1) NOT NULL,
    JournalEntryId      BIGINT NOT NULL,
    GLAccountId         INT NOT NULL,
    DebitAmount         DECIMAL(18,2) NOT NULL DEFAULT 0,
    CreditAmount        DECIMAL(18,2) NOT NULL DEFAULT 0,
    Narration           NVARCHAR(300) NULL,
    CONSTRAINT PK_JournalEntryLines PRIMARY KEY CLUSTERED (JournalEntryLineId),
    CONSTRAINT FK_JournalEntryLines_JournalEntries FOREIGN KEY (JournalEntryId) REFERENCES dbo.JournalEntries(JournalEntryId),
    CONSTRAINT FK_JournalEntryLines_ChartOfAccounts FOREIGN KEY (GLAccountId) REFERENCES dbo.ChartOfAccounts(GLAccountId),
    CONSTRAINT CK_JournalEntryLines_Amounts CHECK (
        (DebitAmount > 0 AND CreditAmount = 0) OR 
        (CreditAmount > 0 AND DebitAmount = 0)
    )
);
GO

-- ------------------------------------------------------------
-- 9. Reconciliation
-- ------------------------------------------------------------

CREATE TABLE dbo.ReconciliationRuns
(
    ReconciliationRunId INT IDENTITY(1,1) NOT NULL,
    RunDate             DATE NOT NULL,
    RunType             NVARCHAR(30) NOT NULL,    -- DailyCash, Settlement, GL
    Status              TINYINT NOT NULL DEFAULT 0, -- 0=InProgress, 1=Completed, 2=Failed
    StartedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CompletedAt         DATETIME2(0) NULL,
    StartedBy           INT NULL,
    MatchedCount        INT NOT NULL DEFAULT 0,
    UnmatchedCount      INT NOT NULL DEFAULT 0,
    Remarks             NVARCHAR(500) NULL,
    CONSTRAINT PK_ReconciliationRuns PRIMARY KEY CLUSTERED (ReconciliationRunId)
);
GO

CREATE TABLE dbo.ReconciliationExceptions
(
    ExceptionId         INT IDENTITY(1,1) NOT NULL,
    ReconciliationRunId INT NOT NULL,
    ExceptionType       NVARCHAR(50) NOT NULL,
    Reference           NVARCHAR(40) NULL,
    Amount              DECIMAL(18,2) NULL,
    Description         NVARCHAR(500) NULL,
    Status              TINYINT NOT NULL DEFAULT 0, -- 0=Open, 1=Resolved, 2=WrittenOff
    ResolvedAt          DATETIME2(0) NULL,
    ResolvedBy          INT NULL,
    ResolutionRemarks   NVARCHAR(500) NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_ReconciliationExceptions PRIMARY KEY CLUSTERED (ExceptionId),
    CONSTRAINT FK_ReconciliationExceptions_Runs FOREIGN KEY (ReconciliationRunId) REFERENCES dbo.ReconciliationRuns(ReconciliationRunId)
);
GO

-- ------------------------------------------------------------
-- 10. Notifications, Service Requests, Complaints, Audit
-- ------------------------------------------------------------

CREATE TABLE dbo.Notifications
(
    NotificationId      BIGINT IDENTITY(1,1) NOT NULL,
    UserId              INT NOT NULL,
    Title               NVARCHAR(200) NOT NULL,
    Message             NVARCHAR(1000) NOT NULL,
    NotificationType    NVARCHAR(50) NOT NULL,    -- Transaction, Login, Approval, System...
    IsRead              BIT NOT NULL DEFAULT 0,
    ReadAt              DATETIME2(0) NULL,
    RelatedEntityType   NVARCHAR(50) NULL,
    RelatedEntityId     BIGINT NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Notifications PRIMARY KEY CLUSTERED (NotificationId),
    CONSTRAINT FK_Notifications_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
);
GO

CREATE TABLE dbo.ServiceRequests
(
    ServiceRequestId    INT IDENTITY(1,1) NOT NULL,
    RequestNumber       NVARCHAR(30) NOT NULL,
    CustomerId          INT NOT NULL,
    RequestType         NVARCHAR(50) NOT NULL,
    Subject             NVARCHAR(200) NOT NULL,
    Description         NVARCHAR(2000) NULL,
    Status              TINYINT NOT NULL DEFAULT 0, -- 0=Open, 1=InProgress, 2=Resolved, 3=Closed, 4=Cancelled
    Priority            TINYINT NOT NULL DEFAULT 2, -- 1=High, 2=Medium, 3=Low
    AssignedTo          INT NULL,
    BranchId            INT NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    ResolvedAt          DATETIME2(0) NULL,
    CONSTRAINT PK_ServiceRequests PRIMARY KEY CLUSTERED (ServiceRequestId),
    CONSTRAINT UQ_ServiceRequests_RequestNumber UNIQUE (RequestNumber),
    CONSTRAINT FK_ServiceRequests_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
);
GO

CREATE TABLE dbo.Complaints
(
    ComplaintId         INT IDENTITY(1,1) NOT NULL,
    ComplaintNumber     NVARCHAR(30) NOT NULL,
    CustomerId          INT NOT NULL,
    Subject             NVARCHAR(200) NOT NULL,
    Description         NVARCHAR(2000) NULL,
    Status              TINYINT NOT NULL DEFAULT 0,
    Priority            TINYINT NOT NULL DEFAULT 2,
    AssignedTo          INT NULL,
    BranchId            INT NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    ResolvedAt          DATETIME2(0) NULL,
    ResolutionRemarks   NVARCHAR(1000) NULL,
    CONSTRAINT PK_Complaints PRIMARY KEY CLUSTERED (ComplaintId),
    CONSTRAINT UQ_Complaints_ComplaintNumber UNIQUE (ComplaintNumber),
    CONSTRAINT FK_Complaints_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
);
GO

CREATE TABLE dbo.AuditLogs
(
    AuditLogId          BIGINT IDENTITY(1,1) NOT NULL,
    UserId              INT NULL,
    Action              NVARCHAR(100) NOT NULL,
    EntityType          NVARCHAR(50) NULL,
    EntityId            NVARCHAR(50) NULL,
    OldValues           NVARCHAR(MAX) NULL,       -- JSON
    NewValues           NVARCHAR(MAX) NULL,       -- JSON
    IpAddress           NVARCHAR(45) NULL,
    UserAgent           NVARCHAR(500) NULL,
    CreatedAt           DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_AuditLogs PRIMARY KEY CLUSTERED (AuditLogId)
);
GO

CREATE TABLE dbo.ApplicationSettings
(
    SettingId           INT IDENTITY(1,1) NOT NULL,
    SettingKey          NVARCHAR(100) NOT NULL,
    SettingValue        NVARCHAR(MAX) NULL,
    Description         NVARCHAR(300) NULL,
    IsEncrypted         BIT NOT NULL DEFAULT 0,
    UpdatedAt           DATETIME2(0) NULL,
    UpdatedBy           INT NULL,
    CONSTRAINT PK_ApplicationSettings PRIMARY KEY CLUSTERED (SettingId),
    CONSTRAINT UQ_ApplicationSettings_SettingKey UNIQUE (SettingKey)
);
GO

PRINT 'All core tables created successfully.';
GO
