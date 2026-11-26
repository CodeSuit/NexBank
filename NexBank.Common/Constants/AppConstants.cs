namespace NexBank.Common.Constants
{
    public static class AppConstants
    {
        public const string ApplicationName = "NexBank";
        public const string DefaultCurrency = "INR";
        public const string ConnectionStringName = "NexBankConnection";

        // Security
        public const int MaxFailedLoginAttempts = 5;
        public const int PasswordMinLength = 8;
        public const int SessionTimeoutMinutes = 30;
        public const int Pbkdf2Iterations = 100000;
        public const int SaltSizeBytes = 32;
        public const int HashSizeBytes = 32;

        // Transfer
        public const decimal HighValueTransferThreshold = 100000m;

        // Account
        public const decimal DefaultMinSavingsBalance = 1000m;

        // Audit / Logging
        public const string AuditActionLogin = "LOGIN";
        public const string AuditActionLogout = "LOGOUT";
        public const string AuditActionLoginFailed = "LOGIN_FAILED";
        public const string AuditActionPasswordChange = "PASSWORD_CHANGE";
        public const string AuditActionRoleChange = "ROLE_CHANGE";
    }

    public static class PermissionCodes
    {
        public const string AuthLogin = "AUTH.LOGIN";
        public const string AuthChangePassword = "AUTH.CHANGE_PASSWORD";

        public const string CustViewOwn = "CUST.VIEW_OWN";
        public const string CustViewBranch = "CUST.VIEW_BRANCH";
        public const string CustCreate = "CUST.CREATE";
        public const string CustEdit = "CUST.EDIT";
        public const string CustKycVerify = "CUST.KYC_VERIFY";

        public const string AcctViewOwn = "ACCT.VIEW_OWN";
        public const string AcctViewBranch = "ACCT.VIEW_BRANCH";
        public const string AcctOpen = "ACCT.OPEN";
        public const string AcctActivate = "ACCT.ACTIVATE";
        public const string AcctDeposit = "ACCT.DEPOSIT";
        public const string AcctWithdraw = "ACCT.WITHDRAW";

        public const string XferInitiate = "XFER.INITIATE";
        public const string XferViewOwn = "XFER.VIEW_OWN";
        public const string XferApprove = "XFER.APPROVE";
        public const string XferBeneficiaryManage = "XFER.BENEFICIARY_MANAGE";

        public const string ApprView = "APPR.VIEW";
        public const string ApprDecide = "APPR.DECIDE";

        public const string LoanApply = "LOAN.APPLY";
        public const string LoanReview = "LOAN.REVIEW";
        public const string LoanApprove = "LOAN.APPROVE";
        public const string LoanEmiPay = "LOAN.EMI_PAY";
        public const string LoanViewPortfolio = "LOAN.VIEW_PORTFOLIO";

        public const string ReportBranch = "REPORT.BRANCH";
        public const string ReportBankWide = "REPORT.BANK_WIDE";
        public const string ReportAudit = "REPORT.AUDIT";

        public const string AdminUsers = "ADMIN.USERS";
        public const string AdminRoles = "ADMIN.ROLES";
        public const string AdminBranches = "ADMIN.BRANCHES";
        public const string AdminDepartments = "ADMIN.DEPARTMENTS";
        public const string AdminSettings = "ADMIN.SETTINGS";
        public const string AdminAuditView = "ADMIN.AUDIT_VIEW";

        public const string DashCeo = "DASH.CEO";
        public const string DashCfo = "DASH.CFO";
        public const string DashBranch = "DASH.BRANCH";
        public const string DashCustomer = "DASH.CUSTOMER";
    }

    public static class StoredProcedures
    {
        public const string UserGetByUsername = "usp_User_GetByUsername";
        public const string UserUpdateLoginSuccess = "usp_User_UpdateLoginSuccess";
        public const string UserUpdateLoginFailure = "usp_User_UpdateLoginFailure";
        public const string LoginHistoryInsert = "usp_LoginHistory_Insert";
        public const string UserGetRolesAndPermissions = "usp_User_GetRolesAndPermissions";
        public const string AccountGetById = "usp_Account_GetById";
        public const string AccountGetByAccountNumber = "usp_Account_GetByAccountNumber";
        public const string LedgerPostEntry = "usp_Ledger_PostEntry";
        public const string TransferCreate = "usp_Transfer_Create";
        public const string TransferCompleteInternal = "usp_Transfer_CompleteInternal";
        public const string ApprovalCreate = "usp_Approval_Create";
        public const string ApprovalDecide = "usp_Approval_Decide";
        public const string AuditInsert = "usp_Audit_Insert";
    }
}
