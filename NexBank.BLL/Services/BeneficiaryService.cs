using System.Collections.Generic;
using NexBank.BLL.Models;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.Common.Exceptions;
using NexBank.DAL.Repositories;

namespace NexBank.BLL.Services
{
    public class BeneficiaryService
    {
        private readonly BeneficiaryRepository _repo = new BeneficiaryRepository();
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly CustomerRepository _customerRepo = new CustomerRepository();

        public List<BeneficiaryInfo> GetMyBeneficiaries(int customerId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission(PermissionCodes.XferBeneficiaryManage) &&
                !currentUser.HasPermission(PermissionCodes.XferInitiate))
            {
                throw new AuthorizationException("You do not have permission to manage beneficiaries.");
            }

            return _repo.GetByCustomerId(ResolveCustomerId(customerId, currentUser));
        }

        public List<BeneficiaryInfo> GetMyBeneficiaries(AuthenticatedUser currentUser)
        {
            return GetMyBeneficiaries(0, currentUser);
        }

        public int AddBeneficiary(int customerId, string name, string accountNumber, string ifsc,
            string bankName, string branchName, string nickname, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission(PermissionCodes.XferBeneficiaryManage) &&
                currentUser.UserType != UserType.Customer)
            {
                throw new AuthorizationException("You do not have permission to add beneficiaries.");
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(accountNumber))
                throw new BusinessRuleException("Beneficiary name and account number are required.");

            customerId = ResolveCustomerId(customerId, currentUser);
            int id = _repo.Add(customerId, name.Trim(), accountNumber.Trim(), ifsc, bankName, branchName, nickname, currentUser.UserId);

            _userRepo.InsertAudit(currentUser.UserId, "BENEFICIARY_ADD", "Beneficiary", id.ToString(),
                null, string.Format("Name={0}, Account={1}", name, accountNumber));

            return id;
        }

        public int AddBeneficiary(string name, string accountNumber, string ifsc,
            string bankName, string branchName, string nickname, AuthenticatedUser currentUser)
        {
            return AddBeneficiary(0, name, accountNumber, ifsc, bankName, branchName, nickname, currentUser);
        }

        public void RemoveBeneficiary(int beneficiaryId, int customerId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            _repo.Deactivate(beneficiaryId, ResolveCustomerId(customerId, currentUser));
            _userRepo.InsertAudit(currentUser.UserId, "BENEFICIARY_REMOVE", "Beneficiary", beneficiaryId.ToString(), null, null);
        }

        public void RemoveBeneficiary(int beneficiaryId, AuthenticatedUser currentUser)
        {
            RemoveBeneficiary(beneficiaryId, 0, currentUser);
        }

        private int ResolveCustomerId(int requestedCustomerId, AuthenticatedUser currentUser)
        {
            if (currentUser.UserType != UserType.Customer)
                return requestedCustomerId;

            var customer = _customerRepo.GetByUserId(currentUser.UserId);
            if (customer == null)
                throw new BusinessRuleException("Customer profile not found.");
            return customer.CustomerId;
        }
    }
}
