using System;

namespace NexBank.Common.Exceptions
{
    public class NexBankException : Exception
    {
        public string ErrorCode { get; private set; }

        public NexBankException(string message) : base(message)
        {
            ErrorCode = "NEXBANK_ERROR";
        }

        public NexBankException(string errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        public NexBankException(string message, Exception innerException) : base(message, innerException)
        {
            ErrorCode = "NEXBANK_ERROR";
        }
    }

    public class AuthenticationException : NexBankException
    {
        public AuthenticationException(string message) : base("AUTH_ERROR", message) { }
        public AuthenticationException(string errorCode, string message) : base(errorCode, message) { }
    }

    public class AuthorizationException : NexBankException
    {
        public AuthorizationException(string message) : base("AUTHZ_ERROR", message) { }
    }

    public class BusinessRuleException : NexBankException
    {
        public BusinessRuleException(string message) : base("BUSINESS_RULE", message) { }
        public BusinessRuleException(string errorCode, string message) : base(errorCode, message) { }
    }

    public class ConcurrencyException : NexBankException
    {
        public ConcurrencyException(string message) : base("CONCURRENCY", message) { }
    }

    public class InsufficientBalanceException : BusinessRuleException
    {
        public InsufficientBalanceException() : base("INSUFFICIENT_BALANCE", "Insufficient account balance.") { }
    }
}
