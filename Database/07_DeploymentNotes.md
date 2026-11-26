# NexBank Database Deployment Guide

## Prerequisites
- Microsoft SQL Server 2016 or later (Express, Standard, or Enterprise)
- SQL Server Management Studio (SSMS) or Azure Data Studio
- Sufficient disk space (recommended 1 GB+ for demo)
- sysadmin or dbcreator privileges for initial creation

## Deployment Order

Execute the scripts **in this exact order**:

1. `01_CreateDatabase.sql`  
   - Creates the `NexBank` database.  
   - **Important**: Update the file paths in the `CREATE DATABASE` statement to match your SQL Server data directory (especially on non-default installations or Linux containers).

2. `02_Tables.sql`  
   - Creates all tables with primary keys, foreign keys, and check constraints.

3. `03_Constraints_Indexes.sql`  
   - Adds performance indexes.

4. `04_StoredProcedures.sql`  
   - Creates core stored procedures for authentication, ledger posting, transfers, and approvals.

5. `05_Views.sql`  
   - Creates reporting views.

6. `06_SeedData.sql`  
   - Loads synthetic reference data, roles, permissions, demo users, one sample customer, and one savings account.
7. `08_AdditionalSeedData.sql` (optional) adds a second synthetic customer and account.
8. `09_AdminCustomerAccess.sql` grants APP_ADMIN the explicit CUST.VIEW_ALL permission (run on existing installations).
9. `10_DemoLoanApplications.sql` adds synthetic pending loan applications for the existing demo customers, so Loan Review has sample rows.
10. After building the application, run `11_InitializeDemoCredentials.ps1` only on a demo database to replace placeholder hashes for the named demo users. It uses the documented temporary password and forces a change at sign-in. Never run it in production.

## Connection String (for Web.config)

```xml
<connectionStrings>
  <add name="NexBankConnection"
       connectionString="Data Source=localhost;Initial Catalog=NexBank;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

For SQL Authentication:
```
Data Source=localhost;Initial Catalog=NexBank;User ID=nexbank_app;Password=********;MultipleActiveResultSets=True;TrustServerCertificate=True;
```

## Demo Login Credentials

| Username     | Role                        | Password (plain – hash in app) |
|--------------|-----------------------------|--------------------------------|
| admin        | Application Administrator   | NexBank@2026                   |
| bm.pune      | Branch Manager (Pune Main)  | NexBank@2026                   |
| teller01     | Teller                      | NexBank@2026                   |
| cse01        | Customer Service Executive  | NexBank@2026                   |
| ceo          | Chief Executive Officer     | NexBank@2026                   |
| cust.rahul   | Individual Customer         | NexBank@2026                   |

**Critical**: The `PasswordHash` and `PasswordSalt` columns contain placeholders.  
The ASP.NET application **must** generate real PBKDF2 (or equivalent supported) hashes on first login/reset or during seed execution via application code. Never store or transmit plaintext passwords.

## Sample Data Highlights
- 4 Regions, 5 Branches (Pune ×2, Mumbai, Delhi, Bengaluru)
- Customer: Rahul Sharma (CUST000001)
- Savings Account: **100000000001** with opening balance ₹50,000
- Loan products: Home, Personal, Vehicle

## Security Notes
- All financial mutations go through stored procedures (`usp_Ledger_PostEntry`, `usp_Transfer_CompleteInternal`, etc.).
- Direct `UPDATE` on `Accounts.CurrentBalance` is forbidden by design.
- Maker-checker is enforced in `usp_Approval_Decide` (self-approval blocked).
- Use least-privilege SQL login for the application (SELECT/INSERT/UPDATE/EXECUTE only on required objects).

## Backup Recommendation
```sql
BACKUP DATABASE NexBank
TO DISK = 'C:\Backup\NexBank_Full.bak'
WITH FORMAT, INIT, NAME = 'NexBank Full Backup', COMPRESSION;
```

## Next Development Step
After successful database deployment, implement:
1. `NexBank.Common` – PasswordHasher, constants, enums
2. `NexBank.DAL` – ADO.NET helpers + repository pattern calling these stored procedures
3. `NexBank.BLL` – AuthService, AccountService, TransferService
4. Authentication module (Login.aspx + Web API `/api/auth/login`)

---
**NexBank** – Simulated banking system for learning and demonstration only.  
No real money movement is performed. The applications inserted by script 10 are synthetic demonstration data.


### Separate account activation workflow

After deploying the updated Web Forms project, run `Database/16_AccountActivationWorkflow.sql` against the database configured in the IIS site's `NexBankConnection` connection string. This migration grants `ACCT.ACTIVATE` to the `BRANCH_MGR` role and adds queue-supporting indexes; it does not automatically activate existing accounts.

The workflow is intentionally separate: CSE creates the customer and pending account, an authorized KYC reviewer verifies all submitted documents, then a Branch Manager assigned to the same branch approves the account from `Employee/AccountActivation.aspx`. The approval transaction re-checks KYC and branch ownership, sets `Accounts.AccountStatus = 1` and `OpenedDate`, and writes an `ACCOUNT_ACTIVATED` audit record. Customer login credentials are not activated by this operation.


## Migration 17 — Opening deposit and account closure

Before deploying this build, execute `17_OpeningDepositAndAccountDeactivation.sql` against the exact SQL Server database configured in IIS. New account applications store the opening deposit as a pending amount; the Branch Manager's separate account approval posts one immutable `OpeningDeposit` credit to `AccountLedger` and initializes the account balances in the same transaction. Existing pending accounts receive `InitialDepositAmount = 0`; their old textbox values were never saved, so re-enter/collect the amount through an authorized deposit workflow rather than guessing it.

Branch Managers can close accounts from `Employee/AccountDeactivation.aspx`. Closure is allowed only for accounts with zero current and available balances. The account and ledger are retained; this is not a physical delete. Once every linked account is Closed and has zero balances, the BM can deactivate the customer from the customer directory; the linked customer login is disabled and audit history is retained.
