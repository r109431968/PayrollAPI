# Payroll Run Module

## Setup

### Step 1 — Database
Open SSMS and run these scripts in order:
Database/01_schema.sql
Database/02_seed.sql

Database/01_schema.sql
Database/02_seed.sql
Database/03_stored_procedure.sql

### Step 2 — Connection String
Open `PayrollAPI/appsettings.json` and set your SQL Server name:
```json
"Default": "Server=YOUR_SERVER_NAME;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Step 3 — Run the API
Open `PayrollAPI/PayrollAPI.csproj` in Visual Studio and press `Ctrl+F5`.

---

## URLs

| What | URL |
|------|-----|
| Swagger UI | https://localhost:53390/swagger |
| HR Portal (Frontend) | https://localhost:53390/index.html |

---

## Test Payroll

1. Open `https://localhost:53390/index.html`
2. Select **June** and year **2025** (seed data is for this month)
3. Click **Run Payroll**
4. Results table dikhega with all 5 employees
5. **Slip** button se individual payslip dekh sakte hain

> For other months, insert attendance records in `AttendanceRecords` table first.

---

## Run Tests
```bash
cd PayrollAPI.Tests
dotnet test
```

---

## Assumptions
- PF is 12% of Basic Salary (not Gross Pay)
- Professional Tax is flat ₹200
- Once a payroll run is finalized it cannot be edited or deleted
- Seed data is for June 2025 only
