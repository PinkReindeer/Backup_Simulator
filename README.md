# PgVault Simulator

A Windows desktop simulator built with C# (.NET 10 WinForms) for practicing and demonstrating PostgreSQL physical backups, Write-Ahead Log (WAL) archiving, simulated OLTP workloads, disaster scenarios, and Point-In-Time Recovery (PITR).

## Features

- **Connection & WAL Diagnostics**: Connects to PostgreSQL via Npgsql to inspect the server version, `wal_level`, `archive_mode`, `archive_command`, and target database status without modifying `postgresql.conf`.
- **Live Traffic Simulator**: Creates a demo database (default `pgvault_demo`) and `public.simulated_orders` table, inserts batches of 50 randomized order transactions, displays live row counts and last transaction timestamps, and simulates a data-loss event (`DROP TABLE IF EXISTS simulated_orders`).
- **Physical Backups & Metadata Tracking**:
  - **Physical Full Backup**: Runs `pg_basebackup.exe` (`-F tar -z -P -v -X fetch`) into timestamped folders under your configured backup root.
  - **Incremental WAL Backup**: Triggers a WAL switch (`SELECT pg_walfile_name(pg_switch_wal());`), links the segment to the latest full backup, and records row-count snapshots in `backup_metadata.json`.
- **Physical PITR Recovery Wizard**:
  - Stops the PostgreSQL Windows service (`postgresql-x64-16`), saves a pre-recovery copy of the existing data directory, extracts `base.tar.gz` (and `pg_wal.tar.gz` if present), writes `recovery.signal` and PITR settings in `postgresql.auto.conf`, and restarts the service.
  - Automatically rolls back to the pre-recovery copy if staging fails.
  - Includes elevation detection and a **Relaunch as Administrator** action for service control and data directory replacement.
- **Live Console Log**: Displays timestamped output from `pg_basebackup`, SQL operations, and recovery steps in real time.

## Prerequisites

- **OS**: Windows 10 or Windows 11
- **SDK**: [.NET 10 SDK](https://dotnet.microsoft.com/) (targeting `net10.0-windows`)
- **Database**: Local PostgreSQL installation (default configuration expects PostgreSQL 16 at `C:\Program Files\PostgreSQL\16\bin`, data directory `C:\Program Files\PostgreSQL\16\data`, and Windows service `postgresql-x64-16`)
- **Privileges**: Standard user privileges are sufficient for diagnostics, traffic simulation, and backups. **Administrator privileges** are required to execute PITR recovery (stopping/starting the Windows service and replacing the PostgreSQL data directory).

## Enabling WAL Archiving (Recommended for PITR)

PgVault Simulator never modifies your PostgreSQL configuration automatically. Connection checks, the traffic simulator, physical full backups, and `pg_switch_wal()` work even when `archive_mode` is off, but full WAL-based PITR requires WAL archiving to be enabled in `postgresql.conf`:

```ini
wal_level = replica
archive_mode = on
archive_command = 'copy "%p" "C:\\PgVaultBackups\\wal_archive\\%f"'
max_wal_senders = 3
```

Update the destination path in `archive_command` to match your chosen **Backup Root**, then restart the PostgreSQL Windows service (`postgresql-x64-16`).

## Getting Started

1. Clone or download the repository.
2. Build and run the desktop application from the repository root:

   ```powershell
   dotnet run --project PgVault.WinForms\PgVault.WinForms.csproj
   ```

   Or open `PgVault.sln` in Visual Studio and run the `PgVault.WinForms` startup project.

## Usage Walkthrough

1. **Connection & Setup**
   - Enter your PostgreSQL host, port, username, password (or leave the password blank to use the `PGPASSWORD` environment variable), and target database name.
   - Verify **PG Bin Path**, **PG Data Path**, and **Backup Root** (default `C:\PgVaultBackups`).
   - Click **Test Connection & Check WAL Settings** to verify connectivity and inspect active WAL settings.

2. **Live Traffic Simulator**
   - Click **Init Demo Table** to create the database (if needed) and `public.simulated_orders`.
   - Click **Insert 50 Transactions** to generate sample OLTP rows and observe the live telemetry counters.

3. **Backup & History**
   - Click **Run Physical Full Backup** to create a compressed tar base backup via `pg_basebackup.exe`.
   - Optionally insert more transactions, then click **Run Incremental Backup** to trigger `pg_switch_wal()` and record a recovery point timestamp.

4. **Disaster Simulation & PITR Recovery**
   - Return to **Live Traffic Simulator** and click **Simulate Disaster (DROP TABLE)** (confirmed via prompt).
   - Open the **Recovery Wizard** tab. If running as a standard user, click **Relaunch as Administrator**.
   - Select a **Base Physical Full Backup**, optionally choose an **Incremental WAL Reference** (or check and set **Recovery Target Time** manually), and click **Execute PITR Recovery**.
   - Once recovery completes and the service restarts, refresh live stats to verify that `public.simulated_orders` has been restored to the target point in time.

## Safety Notes

- **Simulate Disaster** executes `DROP TABLE IF EXISTS simulated_orders;` against the configured database (with a confirmation dialog).
- **Execute PITR Recovery** clears and replaces the contents of the configured **PG Data Path** while preserving the root folder and ACLs. A timestamped safety copy (`pre_recovery_data_yyyyMMdd_HHmmss`) is saved under your **Backup Root** before extraction begins.
- The Recovery Wizard targets the `postgresql-x64-16` Windows service name by default.
- The Recovery Wizard only works on a local cluster whose service `-D` path matches **PG Data Path**. Clusters with tablespaces are refused.
- A newly created Backup Root is limited to Administrators, SYSTEM and you, plus the PostgreSQL service account on `wal_archive`. If the service cannot be found, permissions are left unchanged.
- An existing Backup Root keeps its old permissions. To tighten it (check the service account with `sc qc postgresql-x64-16`):

  ```powershell
  icacls C:\PgVaultBackups /inheritance:r /grant:r "Administrators:(OI)(CI)F" "SYSTEM:(OI)(CI)F" "$($env:USERNAME):(OI)(CI)F"
  icacls C:\PgVaultBackups\wal_archive /grant "NT AUTHORITY\NetworkService:(OI)(CI)M"
  ```
