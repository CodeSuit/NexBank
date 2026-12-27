# NexBank
## Prerequisites

Before running **NexBank** locally, ensure you have the following installed:

- **Visual Studio 2022** (or 2019) with the **ASP.NET and web development** workload
- **.NET Framework 4.8.1 Developer Pack / Targeting Pack**
- **Microsoft SQL Server** (Express, Developer, or LocalDB)
- **SQL Server Management Studio (SSMS)**
- **Git**

---

## Installation & Setup

### 1. Clone the Repository

Open a terminal or command prompt and clone the repository:

```bash
git clone [https://github.com/CodeSuit/NexBank.git](https://github.com/CodeSuit/NexBank.git)
cd NexBank
```

### 2. Set Up the SQL Server Database

1. Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance (e.g., `.\SQLEXPRESS`, `localhost`, or `(localdb)\MSSQLLocalDB`).
2. Create a new database named `NexBank`:
   ```sql
   CREATE DATABASE NexBank;
   GO
   USE NexBank;
   GO
   ```
3. Run the database initialization and stored procedure scripts from the repository in order:
   - Tables & schema script: `<Database/01_Schema.sql>`
   - Stored procedures script: `<Database/02_StoredProcedures.sql>`
   - Seed / sample data script (if applicable): `<Database/03_SeedData.sql>`

### 3. Configure Connection Strings & App Settings

Update the database connection string in the `Web.config` files of both the **Web API** project and the **Web Forms** project (if both access the database directly).

Open `Web.config` and update the `<connectionStrings>` section with your SQL Server instance details:

```xml
<connectionStrings>
  <!-- Windows Authentication -->
  <add name="<NexBankConnectionString>"
       connectionString="Data Source=<YOUR_SERVER_NAME>;Initial Catalog=NexBank;Integrated Security=True;TrustServerCertificate=True;"
       providerName="System.Data.SqlClient" />

  <!-- Or SQL Server Authentication
  <add name="<NexBankConnectionString>"
       connectionString="Data Source=<YOUR_SERVER_NAME>;Initial Catalog=NexBank;User ID=<YOUR_USER>;Password=<YOUR_PASSWORD>;TrustServerCertificate=True;"
       providerName="System.Data.SqlClient" />
  -->
</connectionStrings>
```

If the Web Forms front end communicates with the Web API layer, verify the API base URL inside `<appSettings>` in the Web Forms `Web.config`:

```xml
<appSettings>
  <add key="<ApiBaseUrl>" value="https://localhost:<API_PORT>/api/" />
</appSettings>
```

### 4. Open the Solution & Restore NuGet Packages

1. Open `<NexBank.sln>` in **Visual Studio**.
2. In **Solution Explorer**, right-click the solution and select **Restore NuGet Packages**.
3. Build the solution (`Ctrl + Shift + B`) and verify that all layers (**Web**, **API**, **BLL**, **DAL**, and **Common**) compile without errors.

### 5. Configure Startup Projects

Since NexBank uses separate projects for the Web Forms UI and the Web API:

1. Right-click the solution in **Solution Explorer** and select **Properties**.
2. Navigate to **Common Properties** → **Startup Project**.
3. Select **Multiple startup projects**.
4. Set the **Action** to **Start** for both the **Web API** project and the **Web Forms** project (leave class library projects such as BLL, DAL, and Common set to **None**).
5. Click **Apply** and **OK**.

### 6. Run the Application

1. Press **F5** (Run with Debugging) or **Ctrl + F5** (Run without Debugging) in Visual Studio.
2. IIS Express will launch both the Web API and the Web Forms application in your default browser.
3. Verify the API endpoints respond at `https://localhost:<API_PORT>/api/<endpoint>` and test logging in through the Web Forms UI using the default/seeded credentials.

---

## Troubleshooting

| Issue | Fix |
| :--- | :--- |
| **.NET Framework 4.8.1 not found** | Open **Visual Studio Installer** → **Modify** → **Individual components** and install **.NET Framework 4.8.1 targeting pack**. |
| **SQL Server login / connection failed** | Confirm the SQL Server service is running in `services.msc`, verify your `Data Source` name, and ensure `TrustServerCertificate=True` is present if using newer SQL drivers. |
| **NuGet package restore errors** | Run `Update-Package -reinstall` in the **Package Manager Console**, then clean and rebuild the solution. |
| **API requests failing from Web Forms** | Check that both startup projects are running and that the port number in the Web Forms `Web.config` matches the Web API's IIS Express port in **Project Properties → Web**. |
[![Architecture diagram of codesuit/nexbank](https://gitdiagram.com/codesuit/nexbank/diagram.png)](https://gitdiagram.com/codesuit/nexbank?utm_source=readme&utm_medium=picture)
