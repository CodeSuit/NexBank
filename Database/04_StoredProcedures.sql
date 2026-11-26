-- ============================================================
-- NexBank - Script 04: Core Stored Procedures
-- All financial mutations go through these procedures
-- ============================================================

USE NexBank;
GO

-- ------------------------------------------------------------
-- Authentication Helpers
-- ------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_User_GetByUsername
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, Username, Email, PasswordHash, PasswordSalt, UserType, Status,
           FailedLoginAttempts, LastFailedLoginAt, LastLoginAt, MustChangePassword,
           IsMfaEnabled, MfaSecret, CreatedAt
    FROM dbo.Users
    WHERE Username = @Username;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_User_UpdateLoginSuccess
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Users
    SET FailedLoginAttempts = 0,
        LastFailedLoginAt = NULL,
        LastLoginAt = SYSUTCDATETIME()
    WHERE UserId = @UserId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_User_UpdateLoginFailure
    @UserId INT,
    @MaxAttempts INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Attempts INT;
    UPDATE dbo.Users
    SET FailedLoginAttempts = FailedLoginAttempts + 1,
        LastFailedLoginAt = SYSUTCDATETIME(),
        @Attempts = FailedLoginAttempts + 1
    WHERE UserId = @UserId;

    IF @Attempts >= @MaxAttempts
    BEGIN
        UPDATE dbo.Users SET Status = 3 WHERE UserId = @UserId; -- Locked
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LoginHistory_Insert
    @UserId INT = NULL,
    @UsernameAttempt NVARCHAR(50) = NULL,
    @LoginStatus TINYINT,
    @IpAddress NVARCHAR(45) = NULL,
    @UserAgent NVARCHAR(500) = NULL,
    @FailureReason NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.LoginHistory (UserId, UsernameAttempt, LoginStatus, IpAddress, UserAgent, FailureReason)
    VALUES (@UserId, @UsernameAttempt, @LoginStatus, @IpAddress, @UserAgent, @FailureReason);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_User_GetRolesAndPermissions
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Roles
    SELECT r.RoleId, r.RoleCode, r.RoleName, r.HierarchyLevel
    FROM dbo.UserRoles ur
    INNER JOIN dbo.Roles r ON ur.RoleId = r.RoleId
    WHERE ur.UserId = @UserId AND ur.IsActive = 1 AND r.IsActive = 1
      AND (ur.ExpiresAt IS NULL OR ur.ExpiresAt > SYSUTCDATETIME());

    -- Permissions (distinct)
    SELECT DISTINCT p.PermissionId, p.PermissionCode, p.PermissionName, p.Module
    FROM dbo.UserRoles ur
    INNER JOIN dbo.RolePermissions rp ON ur.RoleId = rp.RoleId
    INNER JOIN dbo.Permissions p ON rp.PermissionId = p.PermissionId
    WHERE ur.UserId = @UserId AND ur.IsActive = 1 AND p.IsActive = 1
      AND (ur.ExpiresAt IS NULL OR ur.ExpiresAt > SYSUTCDATETIME());
END
GO

-- ------------------------------------------------------------
-- Account Balance & Ledger (Core - never update balance directly)
-- ------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Account_GetById
    @AccountId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AccountId, AccountNumber, CustomerId, BranchId, AccountType, CurrencyCode,
           AccountStatus, OpenedDate, ClosedDate, InterestRate, MinimumBalance,
           DailyWithdrawalLimit, DailyTransferLimit, CurrentBalance, AvailableBalance,
           LastTransactionAt, CreatedAt, RowVersion
    FROM dbo.Accounts
    WHERE AccountId = @AccountId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Account_GetByAccountNumber
    @AccountNumber NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AccountId, AccountNumber, CustomerId, BranchId, AccountType, CurrencyCode,
           AccountStatus, OpenedDate, CurrentBalance, AvailableBalance, RowVersion
    FROM dbo.Accounts
    WHERE AccountNumber = @AccountNumber;
END
GO

/*
    Atomic deposit / withdrawal / transfer posting.
    Creates balanced ledger entries and updates running balance under transaction.
*/
CREATE OR ALTER PROCEDURE dbo.usp_Ledger_PostEntry
    @AccountId              INT,
    @TransactionReference   NVARCHAR(40),
    @EntryType              CHAR(1),              -- D or C
    @Amount                 DECIMAL(18,2),
    @TransactionType        NVARCHAR(30),
    @RelatedAccountId       INT = NULL,
    @Narration              NVARCHAR(300) = NULL,
    @ValueDate              DATE = NULL,
    @PostedBy               INT = NULL,
    @IsReversal             BIT = 0,
    @ReversedLedgerId       BIGINT = NULL,
    @JournalEntryId         BIGINT = NULL,
    @NewBalance             DECIMAL(18,2) OUTPUT,
    @LedgerEntryId          BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Amount <= 0
        THROW 50001, 'Amount must be greater than zero.', 1;

    IF @EntryType NOT IN ('D','C')
        THROW 50002, 'EntryType must be D or C.', 1;

    IF @ValueDate IS NULL SET @ValueDate = CAST(SYSUTCDATETIME() AS DATE);

    BEGIN TRANSACTION;

    BEGIN TRY
        -- Lock account row
        DECLARE @CurrentBalance DECIMAL(18,2);
        DECLARE @AccountStatus TINYINT;
        DECLARE @RowVersion BINARY(8);

        SELECT @CurrentBalance = CurrentBalance,
               @AccountStatus = AccountStatus,
               @RowVersion = RowVersion
        FROM dbo.Accounts WITH (UPDLOCK, ROWLOCK)
        WHERE AccountId = @AccountId;

        IF @CurrentBalance IS NULL
            THROW 50003, 'Account not found.', 1;

        IF @AccountStatus NOT IN (1) -- Active only
            THROW 50004, 'Account is not active for posting.', 1;

        -- Calculate new balance
        IF @EntryType = 'C'
            SET @NewBalance = @CurrentBalance + @Amount;
        ELSE
        BEGIN
            IF @CurrentBalance < @Amount
                THROW 50005, 'Insufficient balance.', 1;
            SET @NewBalance = @CurrentBalance - @Amount;
        END

        -- Insert immutable ledger entry
        INSERT INTO dbo.AccountLedger
        (
            AccountId, TransactionReference, EntryType, Amount, BalanceAfter,
            TransactionType, RelatedAccountId, Narration, ValueDate,
            PostedBy, IsReversal, ReversedLedgerId, JournalEntryId
        )
        VALUES
        (
            @AccountId, @TransactionReference, @EntryType, @Amount, @NewBalance,
            @TransactionType, @RelatedAccountId, @Narration, @ValueDate,
            @PostedBy, @IsReversal, @ReversedLedgerId, @JournalEntryId
        );

        SET @LedgerEntryId = SCOPE_IDENTITY();

        -- Update account balance (only place this is allowed)
        UPDATE dbo.Accounts
        SET CurrentBalance = @NewBalance,
            AvailableBalance = @NewBalance,   -- Simplified for demo; real systems have holds
            LastTransactionAt = SYSUTCDATETIME(),
            UpdatedAt = SYSUTCDATETIME(),
            UpdatedBy = @PostedBy
        WHERE AccountId = @AccountId
          AND RowVersion = @RowVersion;       -- Optimistic concurrency

        IF @@ROWCOUNT = 0
            THROW 50006, 'Concurrency conflict on account balance update.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ------------------------------------------------------------
-- Transfer with Idempotency
-- ------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Transfer_Create
    @FromAccountId      INT,
    @ToAccountId        INT = NULL,
    @BeneficiaryId      INT = NULL,
    @Amount             DECIMAL(18,2),
    @TransferType       TINYINT,
    @IdempotencyKey     NVARCHAR(64),
    @Narration          NVARCHAR(300) = NULL,
    @InitiatedBy        INT,
    @TransferReference  NVARCHAR(40) OUTPUT,
    @TransferId         BIGINT OUTPUT,
    @Status             TINYINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Idempotency check
    IF EXISTS (SELECT 1 FROM dbo.Transfers WHERE IdempotencyKey = @IdempotencyKey)
    BEGIN
        SELECT @TransferId = TransferId,
               @TransferReference = TransferReference,
               @Status = Status
        FROM dbo.Transfers
        WHERE IdempotencyKey = @IdempotencyKey;
        RETURN;
    END

    IF @Amount <= 0 THROW 50010, 'Transfer amount must be positive.', 1;

    SET @TransferReference = 'TXN' + FORMAT(SYSUTCDATETIME(), 'yyyyMMddHHmmss') + RIGHT('000000' + CAST(ABS(CHECKSUM(NEWID())) % 1000000 AS VARCHAR(6)), 6);
    SET @Status = 0; -- Initiated

    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO dbo.Transfers
        (
            TransferReference, FromAccountId, ToAccountId, BeneficiaryId,
            Amount, TransferType, Status, IdempotencyKey, Narration, InitiatedBy
        )
        VALUES
        (
            @TransferReference, @FromAccountId, @ToAccountId, @BeneficiaryId,
            @Amount, @TransferType, @Status, @IdempotencyKey, @Narration, @InitiatedBy
        );

        SET @TransferId = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Transfer_CompleteInternal
    @TransferId     BIGINT,
    @PostedBy       INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @FromAccountId INT, @ToAccountId INT, @Amount DECIMAL(18,2);
    DECLARE @TransferReference NVARCHAR(40), @Status TINYINT;
    DECLARE @Narration NVARCHAR(300);
    DECLARE @NewBal1 DECIMAL(18,2), @NewBal2 DECIMAL(18,2);
    DECLARE @LedgerId1 BIGINT, @LedgerId2 BIGINT;

    SELECT @FromAccountId = FromAccountId, @ToAccountId = ToAccountId,
           @Amount = Amount, @TransferReference = TransferReference,
           @Status = Status, @Narration = Narration
    FROM dbo.Transfers WITH (UPDLOCK)
    WHERE TransferId = @TransferId;

    IF @FromAccountId IS NULL THROW 50020, 'Transfer not found.', 1;
    IF @Status NOT IN (0, 2) THROW 50021, 'Transfer is not in a completable state.', 1; -- Initiated or Approved
    IF @ToAccountId IS NULL THROW 50022, 'Internal transfer requires ToAccountId.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        -- Debit from source
        EXEC dbo.usp_Ledger_PostEntry
            @AccountId = @FromAccountId,
            @TransactionReference = @TransferReference,
            @EntryType = 'D',
            @Amount = @Amount,
            @TransactionType = 'TransferOut',
            @RelatedAccountId = @ToAccountId,
            @Narration = @Narration,
            @PostedBy = @PostedBy,
            @NewBalance = @NewBal1 OUTPUT,
            @LedgerEntryId = @LedgerId1 OUTPUT;

        -- Credit to destination
        EXEC dbo.usp_Ledger_PostEntry
            @AccountId = @ToAccountId,
            @TransactionReference = @TransferReference,
            @EntryType = 'C',
            @Amount = @Amount,
            @TransactionType = 'TransferIn',
            @RelatedAccountId = @FromAccountId,
            @Narration = @Narration,
            @PostedBy = @PostedBy,
            @NewBalance = @NewBal2 OUTPUT,
            @LedgerEntryId = @LedgerId2 OUTPUT;

        UPDATE dbo.Transfers
        SET Status = 4, -- Completed
            ProcessedAt = SYSUTCDATETIME()
        WHERE TransferId = @TransferId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        -- Mark as failed
        UPDATE dbo.Transfers
        SET Status = 5, FailureReason = ERROR_MESSAGE()
        WHERE TransferId = @TransferId;
        THROW;
    END CATCH
END
GO

-- ------------------------------------------------------------
-- Approval Workflow
-- ------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Approval_Create
    @RequestType            NVARCHAR(50),
    @EntityType             NVARCHAR(50),
    @EntityId               BIGINT,
    @Amount                 DECIMAL(18,2) = NULL,
    @RequestedBy            INT,
    @BranchId               INT = NULL,
    @RequiredApprovalLevel  TINYINT = 1,
    @Remarks                NVARCHAR(1000) = NULL,
    @RequestReference       NVARCHAR(40) OUTPUT,
    @ApprovalRequestId      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @RequestReference = 'APR' + FORMAT(SYSUTCDATETIME(), 'yyyyMMddHHmmss') + RIGHT('0000' + CAST(ABS(CHECKSUM(NEWID())) % 10000 AS VARCHAR(4)), 4);

    INSERT INTO dbo.ApprovalRequests
    (
        RequestReference, RequestType, EntityType, EntityId, Amount,
        RequestedBy, BranchId, RequiredApprovalLevel, Remarks
    )
    VALUES
    (
        @RequestReference, @RequestType, @EntityType, @EntityId, @Amount,
        @RequestedBy, @BranchId, @RequiredApprovalLevel, @Remarks
    );

    SET @ApprovalRequestId = SCOPE_IDENTITY();

    INSERT INTO dbo.ApprovalHistory (ApprovalRequestId, Action, ActionBy, PreviousStatus, NewStatus, Remarks)
    VALUES (@ApprovalRequestId, 1, @RequestedBy, NULL, 0, 'Request submitted');
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Approval_Decide
    @ApprovalRequestId  INT,
    @Action             TINYINT,              -- 2=Approve, 3=Reject
    @ActionBy           INT,
    @Remarks            NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CurrentStatus TINYINT, @RequestedBy INT, @RequiredLevel TINYINT, @CurrentLevel TINYINT;

    SELECT @CurrentStatus = CurrentStatus, @RequestedBy = RequestedBy,
           @RequiredLevel = RequiredApprovalLevel, @CurrentLevel = CurrentApprovalLevel
    FROM dbo.ApprovalRequests WITH (UPDLOCK)
    WHERE ApprovalRequestId = @ApprovalRequestId;

    IF @CurrentStatus IS NULL THROW 50030, 'Approval request not found.', 1;
    IF @CurrentStatus <> 0 THROW 50031, 'Request is not pending.', 1;
    IF @ActionBy = @RequestedBy THROW 50032, 'Maker cannot approve own request.', 1;
    IF @Action NOT IN (2, 3) THROW 50033, 'Invalid action.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        IF @Action = 3 -- Reject
        BEGIN
            UPDATE dbo.ApprovalRequests
            SET CurrentStatus = 2, Remarks = ISNULL(@Remarks, Remarks)
            WHERE ApprovalRequestId = @ApprovalRequestId;

            INSERT INTO dbo.ApprovalHistory (ApprovalRequestId, Action, ActionBy, PreviousStatus, NewStatus, Remarks)
            VALUES (@ApprovalRequestId, 3, @ActionBy, 0, 2, @Remarks);
        END
        ELSE -- Approve
        BEGIN
            DECLARE @NewLevel TINYINT = @CurrentLevel + 1;
            DECLARE @NewStatus TINYINT = CASE WHEN @NewLevel >= @RequiredLevel THEN 1 ELSE 0 END;

            UPDATE dbo.ApprovalRequests
            SET CurrentApprovalLevel = @NewLevel,
                CurrentStatus = @NewStatus,
                Remarks = ISNULL(@Remarks, Remarks)
            WHERE ApprovalRequestId = @ApprovalRequestId;

            INSERT INTO dbo.ApprovalHistory (ApprovalRequestId, Action, ActionBy, ApprovalLevel, PreviousStatus, NewStatus, Remarks)
            VALUES (@ApprovalRequestId, 2, @ActionBy, @NewLevel, 0, @NewStatus, @Remarks);
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ------------------------------------------------------------
-- Audit Helper
-- ------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Audit_Insert
    @UserId         INT = NULL,
    @Action         NVARCHAR(100),
    @EntityType     NVARCHAR(50) = NULL,
    @EntityId       NVARCHAR(50) = NULL,
    @OldValues      NVARCHAR(MAX) = NULL,
    @NewValues      NVARCHAR(MAX) = NULL,
    @IpAddress      NVARCHAR(45) = NULL,
    @UserAgent      NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.AuditLogs (UserId, Action, EntityType, EntityId, OldValues, NewValues, IpAddress, UserAgent)
    VALUES (@UserId, @Action, @EntityType, @EntityId, @OldValues, @NewValues, @IpAddress, @UserAgent);
END
GO

PRINT 'Core stored procedures created successfully.';
GO
