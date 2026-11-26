namespace NexBank.Common.Enums
{
    public enum UserType : byte
    {
        Employee = 1,
        Customer = 2,
        System = 3
    }

    public enum UserStatus : byte
    {
        Active = 1,
        Inactive = 2,
        Locked = 3,
        Suspended = 4
    }

    public enum LoginStatus : byte
    {
        Success = 1,
        Failed = 2,
        Locked = 3,
        Suspended = 4
    }

    public enum AccountStatus : byte
    {
        Pending = 0,
        Active = 1,
        Suspended = 2,
        Closed = 3,
        Dormant = 4
    }

    public enum AccountType : byte
    {
        Savings = 1,
        Current = 2,
        FixedDeposit = 3
    }

    public enum TransferStatus : byte
    {
        Initiated = 0,
        PendingApproval = 1,
        Approved = 2,
        Processing = 3,
        Completed = 4,
        Failed = 5,
        Reversed = 6,
        Cancelled = 7
    }

    public enum TransferType : byte
    {
        OwnAccount = 1,
        Internal = 2,
        Beneficiary = 3
    }

    public enum ApprovalStatus : byte
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Cancelled = 3,
        Expired = 4
    }

    public enum ApprovalAction : byte
    {
        Submitted = 1,
        Approved = 2,
        Rejected = 3,
        Returned = 4,
        Cancelled = 5
    }

    public enum CustomerType : byte
    {
        Individual = 1,
        Business = 2
    }

    public enum KYCStatus : byte
    {
        Pending = 0,
        InProgress = 1,
        Verified = 2,
        Rejected = 3,
        Expired = 4
    }

    public enum CustomerStatus : byte
    {
        Active = 1,
        Inactive = 2,
        Blocked = 3,
        Closed = 4
    }

    public enum EmploymentStatus : byte
    {
        Active = 1,
        OnLeave = 2,
        Terminated = 3,
        Resigned = 4
    }

    public enum LedgerEntryType
    {
        Debit = 'D',
        Credit = 'C'
    }
}
