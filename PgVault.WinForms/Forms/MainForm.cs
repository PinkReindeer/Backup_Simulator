using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using PgVault.Core.Helpers;
using PgVault.Core.Models;
using PgVault.Core.Services;
using PgVault.WinForms.UI;

namespace PgVault.WinForms.Forms;

public partial class MainForm : Form
{
    public const string IncrementalSentinelText = "(None — use latest / manual time)";

    private readonly DataSimulatorService _dataSimulatorService = new();
    private readonly BackupService _backupService = new();
    private readonly CancellationTokenSource _lifetimeCts = new();

    private JsonMetadataService? _metadataService;
    private string _loadedBackupRoot = string.Empty;
    private string _detectedPgLabel = "PostgreSQL 16";
    private bool _isBusy;

    public MainForm(string? relaunchState = null)
    {
        InitializeComponent();
        WireEventHandlers();
        InitializeStaticState();
        if (relaunchState is not null)
        {
            ApplyRelaunchState(relaunchState);
        }
    }

    private void ApplyRelaunchState(string state)
    {
        try
        {
            var c = JsonSerializer.Deserialize<AppConfig>(Convert.FromBase64String(state))!;
            txtHost.Text = c.Host;
            numPort.Value = c.Port;
            txtUser.Text = c.Username;
            txtDatabase.Text = c.Database;
            txtPgBinPath.Text = c.PgBinPath;
            txtPgDataPath.Text = c.PgDataPath;
            txtBackupRoot.Text = c.BackupStorageRoot;
            txtServiceName.Text = c.ServiceName;
            AppendLog("[INFO] Settings restored. Re-enter the password: it is never passed to the new window.");
            Shown += (_, _) => txtPassword.Focus();
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentException)
        {
            AppendLog($"[WARN] Could not restore settings from the previous window: {ex.Message}");
        }
    }

    public void AppendLog(string message)
    {
        if (message is null || IsDisposed || Disposing || rtbConsole.IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action<string>(AppendLog), message);
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }

            return;
        }

        string timestamped = $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}";
        rtbConsole.AppendText(timestamped);
        rtbConsole.SelectionStart = rtbConsole.TextLength;
        rtbConsole.ScrollToCaret();
    }

    public AppConfig BuildAppConfig()
    {
        return new AppConfig
        {
            Host = txtHost.Text.Trim(),
            Port = (int)numPort.Value,
            Username = txtUser.Text.Trim(),
            Password = txtPassword.Text,
            Database = txtDatabase.Text.Trim(),
            PgBinPath = txtPgBinPath.Text.Trim(),
            PgDataPath = txtPgDataPath.Text.Trim(),
            BackupStorageRoot = txtBackupRoot.Text.Trim(),
            ServiceName = string.IsNullOrWhiteSpace(txtServiceName.Text)
                ? "postgresql-x64-16"
                : txtServiceName.Text.Trim()
        };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        UpdateElevationStatus();
        RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);
        AppendLog("PgVault Simulator initialized. Configure connection settings or inspect local backup history.");
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_isBusy)
        {
            MessageBox.Show(
                this,
                "An operation is currently running. Please wait until it finishes before closing PgVault Simulator.",
                "Operation In Progress",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            e.Cancel = true;
            return;
        }

        if (!_lifetimeCts.IsCancellationRequested)
        {
            _lifetimeCts.Cancel();
        }

        base.OnFormClosing(e);
    }

    private void DisposeLifecycleResources()
    {
        _lifetimeCts.Dispose();
    }

    private void InitializeStaticState()
    {
        cmbIncrementalWal.Items.Clear();
        cmbIncrementalWal.Items.Add(new BackupComboItem(null, IncrementalSentinelText));
        cmbIncrementalWal.SelectedIndex = 0;
        UpdateTimelineCheckboxState();
        SelectSection(0);
        UpdateElevationStatus();
        UpdateFooterDatabaseLabel();
    }

    private void SelectSection(int index)
    {
        pnlViewConnection.Visible = index == 0;
        pnlViewTraffic.Visible = index == 1;
        pnlViewBackup.Visible = index == 2;
        pnlViewRecovery.Visible = index == 3;

        btnNavConnection.IsActive = index == 0;
        btnNavTraffic.IsActive = index == 1;
        btnNavBackup.IsActive = index == 2;
        btnNavRecovery.IsActive = index == 3;

        (iconPageHeader.IconKind, lblPageTitle.Text, lblPageSubtitle.Text) = index switch
        {
            1 => (UiIconKind.Play, "Live Traffic Simulator", "Generate transaction workload, monitor live database telemetry, and test disaster scenarios."),
            2 => (UiIconKind.Database, "Backup & History", "Run physical full and incremental WAL backups, and inspect recorded recovery points."),
            3 => (UiIconKind.History, "Recovery Wizard", "Restore PostgreSQL to a base backup or point-in-time target using archived WAL segments."),
            _ => (UiIconKind.Link, "Connection & Setup", "Configure PostgreSQL connection, backup paths, and verify WAL settings.")
        };
        iconPageHeader.Invalidate();
    }

    private void UpdateFooterDatabaseLabel()
    {
        string db = string.IsNullOrWhiteSpace(txtDatabase.Text) ? "(none)" : txtDatabase.Text.Trim();
        lblStatusRight.Text = $"{_detectedPgLabel}  |  Database: {db}";
    }

    private void WireEventHandlers()
    {
        btnNavConnection.Click += (_, _) => SelectSection(0);
        btnNavTraffic.Click += (_, _) => SelectSection(1);
        btnNavBackup.Click += (_, _) => SelectSection(2);
        btnNavRecovery.Click += (_, _) => SelectSection(3);

        btnTogglePassword.Click += (_, _) => txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        txtDatabase.TextChanged += (_, _) => UpdateFooterDatabaseLabel();

        btnBrowsePgBin.Click += (_, _) => BrowseForFolder(txtPgBinPath, "Select PostgreSQL bin directory");
        btnBrowsePgData.Click += (_, _) => BrowseForFolder(txtPgDataPath, "Select PostgreSQL data directory");
        btnBrowseBackupRoot.Click += (_, _) =>
        {
            if (BrowseForFolder(txtBackupRoot, "Select Backup Storage Root directory"))
            {
                RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);
            }
        };

        txtBackupRoot.Leave += (_, _) => OnBackupRootChanged();
        txtBackupRoot.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                OnBackupRootChanged();
            }
        };

        btnTestConnection.Click += BtnTestConnection_Click;
        btnCheckWalSettings.Click += BtnTestConnection_Click;
        btnInitDemoTable.Click += BtnInitDemoTable_Click;
        btnInsert50.Click += BtnInsert50_Click;
        btnRefreshStats.Click += BtnRefreshStats_Click;
        btnSimulateDisaster.Click += BtnSimulateDisaster_Click;

        btnPhysicalFull.Click += BtnPhysicalFull_Click;
        btnIncrementalWal.Click += BtnIncrementalWal_Click;
        btnRefreshHistory.Click += (_, _) => RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);

        cmbIncrementalWal.SelectedIndexChanged += CmbIncrementalWal_SelectedIndexChanged;
        dtpRecoveryTargetTime.ValueChanged += (_, _) => UpdateTimelineCheckboxState();
        btnRelaunchAdmin.Click += BtnRelaunchAdmin_Click;
        btnExecutePitr.Click += BtnExecutePitr_Click;

        btnClearLog.Click += (_, _) => rtbConsole.Clear();
    }

    private bool BrowseForFolder(TextBox targetBox, string description)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = description,
            UseDescriptionForTitle = true,
            InitialDirectory = Directory.Exists(targetBox.Text.Trim()) ? targetBox.Text.Trim() : string.Empty
        };

        if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
        {
            targetBox.Text = dialog.SelectedPath;
            return true;
        }

        return false;
    }

    private void OnBackupRootChanged()
    {
        if (_isBusy || IsDisposed || Disposing)
        {
            return;
        }

        RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);
    }

    private JsonMetadataService? TryResolveMetadataService(string backupRoot, bool createIfMissing)
    {
        if (string.IsNullOrWhiteSpace(backupRoot))
        {
            return null;
        }

        if (backupRoot.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            return null;
        }

        try
        {
            if (!createIfMissing && !Directory.Exists(backupRoot))
            {
                return null;
            }

            if (_metadataService is null ||
                !string.Equals(_loadedBackupRoot, backupRoot, StringComparison.OrdinalIgnoreCase))
            {
                _metadataService = new JsonMetadataService(backupRoot);
                _loadedBackupRoot = backupRoot;
            }

            return _metadataService;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private void RefreshHistoryAndWizardDropdowns(bool createRootIfMissing)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        string root = txtBackupRoot.Text.Trim();
        List<BackupRecord> records = [];

        var metadataService = TryResolveMetadataService(root, createRootIfMissing);
        if (metadataService is not null)
        {
            try
            {
                if (File.Exists(metadataService.MetadataFilePath))
                {
                    records = metadataService.LoadAll();
                }
            }
            catch (Exception ex)
            {
                AppendLog($"[WARN] Failed to load metadata from '{metadataService.MetadataFilePath}': {ex.Message}");
            }
        }

        var ordered = records
            .OrderByDescending(r => r.Timestamp)
            .ToList();

        dgvBackupHistory.SuspendLayout();
        try
        {
            dgvBackupHistory.Rows.Clear();
            foreach (var r in ordered)
            {
                dgvBackupHistory.Rows.Add(
                    r.Id,
                    r.Type.ToString(),
                    r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    $"{FileSystemHelper.FormatBytes(r.SizeBytes)} ({r.SizeBytes:N0} B)",
                    r.TableRowCountSnapshot,
                    string.IsNullOrWhiteSpace(r.WalSegmentName) ? "—" : r.WalSegmentName,
                    string.IsNullOrWhiteSpace(r.ParentFullBackupId) ? "—" : r.ParentFullBackupId,
                    r.FilePath);
            }
        }
        finally
        {
            dgvBackupHistory.ResumeLayout();
        }

        PopulateComboBoxes(ordered);
    }

    private void PopulateComboBoxes(List<BackupRecord> orderedRecords)
    {
        string? selectedFullId = (cmbFullBackups.SelectedItem as BackupComboItem)?.Record?.Id;
        string? selectedIncrId = (cmbIncrementalWal.SelectedItem as BackupComboItem)?.Record?.Id;

        cmbFullBackups.BeginUpdate();
        try
        {
            cmbFullBackups.Items.Clear();
            foreach (var r in orderedRecords.Where(r => r.Type == BackupType.PhysicalFull))
            {
                string folderName = Path.GetFileName(r.FilePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                string label = $"[{r.Id}] {r.Timestamp:yyyy-MM-dd HH:mm:ss} | Rows: {r.TableRowCountSnapshot} | {FileSystemHelper.FormatBytes(r.SizeBytes)} | {folderName}";
                cmbFullBackups.Items.Add(new BackupComboItem(r, label));
            }

            SelectItemByIdOrFirst(cmbFullBackups, selectedFullId);
        }
        finally
        {
            cmbFullBackups.EndUpdate();
        }

        // Repopulating must not look like a user choice: the handler rewrites target time and full backup.
        cmbIncrementalWal.SelectedIndexChanged -= CmbIncrementalWal_SelectedIndexChanged;
        cmbIncrementalWal.BeginUpdate();
        try
        {
            cmbIncrementalWal.Items.Clear();
            cmbIncrementalWal.Items.Add(new BackupComboItem(null, IncrementalSentinelText));

            foreach (var r in orderedRecords.Where(r => r.Type == BackupType.PhysicalIncremental))
            {
                string walName = string.IsNullOrWhiteSpace(r.WalSegmentName) ? "(no WAL name)" : r.WalSegmentName;
                string label = $"[{r.Id}] {r.Timestamp:yyyy-MM-dd HH:mm:ss} | WAL: {walName} | Rows: {r.TableRowCountSnapshot} | Parent: {(string.IsNullOrWhiteSpace(r.ParentFullBackupId) ? "—" : r.ParentFullBackupId)}";
                cmbIncrementalWal.Items.Add(new BackupComboItem(r, label));
            }

            SelectItemByIdOrFirst(cmbIncrementalWal, selectedIncrId);
        }
        finally
        {
            cmbIncrementalWal.EndUpdate();
            cmbIncrementalWal.SelectedIndexChanged += CmbIncrementalWal_SelectedIndexChanged;
        }

        UpdateTimelineCheckboxState();
    }

    private static bool TrySelectItemById(ComboBox combo, string? targetId)
    {
        if (string.IsNullOrEmpty(targetId))
        {
            return false;
        }

        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is BackupComboItem item &&
                string.Equals(item.Record?.Id, targetId, StringComparison.Ordinal))
            {
                combo.SelectedIndex = i;
                return true;
            }
        }

        return false;
    }

    private static void SelectItemByIdOrFirst(ComboBox combo, string? targetId)
    {
        if (combo.Items.Count == 0)
        {
            return;
        }

        if (!TrySelectItemById(combo, targetId))
        {
            combo.SelectedIndex = 0;
        }
    }

    private void UpdateElevationStatus()
    {
        bool isElevated = false;
        try
        {
            isElevated = WindowsServiceManager.IsProcessElevated();
        }
        catch
        {
            isElevated = false;
        }

        if (isElevated)
        {
            lblElevationStatus.Text = "Elevated (Administrator)";
            lblElevationStatus.ForeColor = UiPalette.SuccessText;
            pnlElevationBadge.FillColor = UiPalette.SuccessSoftBg;
            btnRelaunchAdmin.Enabled = false;
        }
        else
        {
            lblElevationStatus.Text = "Standard User — PITR service control requires Admin";
            lblElevationStatus.ForeColor = UiPalette.WarningText;
            pnlElevationBadge.FillColor = UiPalette.WarningSoftBg;
            btnRelaunchAdmin.Enabled = true;
        }
    }

    private void SetBusyState(bool busy, string? statusText = null)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        _isBusy = busy;
        bool enabled = !busy;

        btnTestConnection.Enabled = enabled;
        btnCheckWalSettings.Enabled = enabled;
        btnBrowsePgBin.Enabled = enabled;
        btnBrowsePgData.Enabled = enabled;
        btnBrowseBackupRoot.Enabled = enabled;
        txtBackupRoot.ReadOnly = busy;
        txtServiceName.ReadOnly = busy;

        btnInitDemoTable.Enabled = enabled;
        btnInsert50.Enabled = enabled;
        btnRefreshStats.Enabled = enabled;
        btnSimulateDisaster.Enabled = enabled;

        btnPhysicalFull.Enabled = enabled;
        btnIncrementalWal.Enabled = enabled;
        btnRefreshHistory.Enabled = enabled;

        btnExecutePitr.Enabled = enabled;

        if (!busy)
        {
            UpdateElevationStatus();
        }
        else
        {
            btnRelaunchAdmin.Enabled = false;
        }

        pnlStatusDot.FillColor = busy ? UiPalette.Primary : Color.FromArgb(34, 197, 94);
        lblOperationStatus.Text = string.IsNullOrWhiteSpace(statusText)
            ? (busy ? "Status: Running..." : "Status: Ready")
            : $"Status: {statusText}";

        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void UpdateTelemetryLabels(TableStats stats)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        if (stats.TableExists)
        {
            lblTableStatus.Text = "Present (public.simulated_orders)";
            lblTableStatus.ForeColor = UiPalette.SuccessText;
        }
        else
        {
            lblTableStatus.Text = "MISSING (Dropped / Not Init)";
            lblTableStatus.ForeColor = UiPalette.Danger;
        }

        lblRowCount.Text = stats.RowCount.ToString(CultureInfo.InvariantCulture);
        lblLastTxnTime.Text = stats.LastTransactionAt.HasValue
            ? stats.LastTransactionAt.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            : "—";
    }

    private async Task<int> TryCaptureRowCountSnapshotAsync(AppConfig config, CancellationToken ct)
    {
        try
        {
            var stats = await _dataSimulatorService.GetTableStatsAsync(config.BuildConnectionString(), ct);
            if (!IsDisposed && !Disposing)
            {
                UpdateTelemetryLabels(stats);
            }

            return stats.RowCount;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            AppendLog($"[WARN] Could not query row count snapshot from '{config.Database}': {ex.Message} (recording 0).");
            return 0;
        }
    }

    private async void BtnTestConnection_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        SetBusyState(true, "Testing PostgreSQL connection & WAL settings...");
        AppendLog($"Testing connection to {config.Host}:{config.Port} (user '{config.Username}', target db '{config.Database}')...");

        try
        {
            var status = await _dataSimulatorService.TestConnectionAndWalAsync(config, _lifetimeCts.Token);
            if (IsDisposed || Disposing)
            {
                return;
            }

            lblConnectionStatus.Text = status.DatabaseExists
                ? $"Connected (DB '{config.Database}' ready)"
                : $"Connected (DB '{config.Database}' not created yet)";
            lblConnectionStatus.ForeColor = UiPalette.SuccessText;
            pnlConnectionBadge.FillColor = UiPalette.SuccessSoftBg;
            lblPgVersion.Text = status.ServerVersion;
            string[] verParts = status.ServerVersion.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (verParts.Length >= 2)
            {
                _detectedPgLabel = $"{verParts[0]} {verParts[1].TrimEnd(',')}";
                UpdateFooterDatabaseLabel();
            }

            lblWalLevel.Text = status.WalLevel;
            lblArchiveMode.Text = status.ArchiveMode;
            lblArchiveCommand.Text = string.IsNullOrWhiteSpace(status.ArchiveCommand) ? "(empty)" : status.ArchiveCommand;

            if (status.IsReadyFor(config.WalArchiveRoot))
            {
                lblArchiveMode.ForeColor = UiPalette.SuccessText;
                pnlWalAdvisory.FillColor = UiPalette.SuccessSoftBg;
                pnlWalAdvisory.BorderColor = UiPalette.SuccessSoftBorder;
                txtWalAdvisory.BackColor = UiPalette.SuccessSoftBg;
                txtWalAdvisory.ForeColor = UiPalette.SuccessText;
                txtWalAdvisory.Text =
                    "WAL archiving is ACTIVE (wal_level = " + status.WalLevel + ", archive_mode = " + status.ArchiveMode + ")." + Environment.NewLine +
                    "Physical full backups and WAL-based PITR archiving are ready.";
            }
            else
            {
                lblArchiveMode.ForeColor = UiPalette.WarningText;
                string escapedWalDir = config.WalArchiveRoot
                    .TrimEnd('\\', '/')
                    .Replace("\\", "\\\\")
                    .Replace("'", "''");
                pnlWalAdvisory.FillColor = UiPalette.WarningSoftBg;
                pnlWalAdvisory.BorderColor = UiPalette.WarningSoftBorder;
                txtWalAdvisory.BackColor = UiPalette.WarningSoftBg;
                txtWalAdvisory.ForeColor = UiPalette.WarningText;
                txtWalAdvisory.Text =
                    $"Advisory: WAL is not confirmed to reach '{config.WalArchiveRoot}' (archive_mode='{status.ArchiveMode}', wal_level='{status.WalLevel}').{Environment.NewLine}" +
                    $"PgVault Simulator does NOT modify postgresql.conf automatically.{Environment.NewLine}" +
                    $"Connection, Traffic Simulator, Physical Full, and pg_switch_wal() still work.{Environment.NewLine}" +
                    $"To enable full WAL file archiving for PITR, add these lines to postgresql.conf and restart {config.ServiceName}:{Environment.NewLine}" +
                    $"  wal_level = replica{Environment.NewLine}" +
                    $"  archive_mode = on{Environment.NewLine}" +
                    $"  archive_command = 'copy \"%p\" \"{escapedWalDir}\\\\%f\"'{Environment.NewLine}" +
                    $"  max_wal_senders = 3";
            }

            AppendLog($"Connected: {status.ServerVersion}");
            AppendLog($"WAL settings -> wal_level={status.WalLevel}, archive_mode={status.ArchiveMode}, archive_command='{status.ArchiveCommand}'");
            if (!status.IsReadyFor(config.WalArchiveRoot))
            {
                AppendLog($"[WARN] WAL archiving to '{config.WalArchiveRoot}' is not confirmed; PITR may lose changes made after the last full backup.");
            }
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Connection test cancelled.");
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                lblConnectionStatus.Text = "Connection Failed";
                lblConnectionStatus.ForeColor = UiPalette.DangerText;
                pnlConnectionBadge.FillColor = UiPalette.DangerSoftBg;
            }

            AppendLog($"[ERROR] Connection test failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnInitDemoTable_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        var ct = _lifetimeCts.Token;
        SetBusyState(true, "Initializing demo database & table...");

        try
        {
            await _dataSimulatorService.InitDemoTableAsync(config, AppendLog, ct);
            var stats = await _dataSimulatorService.GetTableStatsAsync(config.BuildConnectionString(), ct);
            if (!IsDisposed && !Disposing)
            {
                UpdateTelemetryLabels(stats);
            }
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Init Demo Table cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Init Demo Table failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnInsert50_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        SetBusyState(true, "Inserting 50 simulated transactions...");
        AppendLog($"Inserting 50 simulated orders into '{config.Database}.public.simulated_orders'...");

        try
        {
            var stats = await _dataSimulatorService.InsertTransactionsAsync(
                config.BuildConnectionString(),
                count: 50,
                _lifetimeCts.Token);

            if (!IsDisposed && !Disposing)
            {
                UpdateTelemetryLabels(stats);
            }

            AppendLog($"Inserted 50 rows. Live RowCount = {stats.RowCount}.");
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Insert 50 Transactions cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Insert transactions failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnRefreshStats_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        SetBusyState(true, "Refreshing live table telemetry...");

        try
        {
            var stats = await _dataSimulatorService.GetTableStatsAsync(config.BuildConnectionString(), _lifetimeCts.Token);
            if (!IsDisposed && !Disposing)
            {
                UpdateTelemetryLabels(stats);
            }

            AppendLog($"Live stats -> TableExists={stats.TableExists}, RowCount={stats.RowCount}, LastTxn={stats.LastTransactionAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? "N/A"}");
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Refresh stats cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Refresh stats failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnSimulateDisaster_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        var confirm = MessageBox.Show(
            this,
            $"This will execute 'DROP TABLE IF EXISTS public.simulated_orders;' on database '{config.Database}'.\n\nAre you sure you want to simulate a data loss disaster?",
            "Confirm Disaster Simulation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        var ct = _lifetimeCts.Token;
        SetBusyState(true, "Simulating disaster (DROP TABLE)...");
        AppendLog($"[DISASTER] Executing DROP TABLE IF EXISTS public.simulated_orders on '{config.Database}'...");

        try
        {
            await _dataSimulatorService.SimulateDisasterDropTableAsync(config.BuildConnectionString(), ct);
            var stats = await _dataSimulatorService.GetTableStatsAsync(config.BuildConnectionString(), ct);
            if (!IsDisposed && !Disposing)
            {
                UpdateTelemetryLabels(stats);
            }

            AppendLog("[DISASTER] Table 'simulated_orders' dropped! Use the Recovery Wizard to restore.");
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Disaster simulation cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Disaster simulation failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnPhysicalFull_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        try
        {
            config.ValidatePgPaths();
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] {ex.Message}");
            return;
        }

        var ct = _lifetimeCts.Token;
        SetBusyState(true, "Running Physical Full Backup (pg_basebackup)...");

        try
        {
            FileSystemHelper.EnsureBackupDirectories(config.BackupStorageRoot, config.ServiceName);
            int rowSnapshot = await TryCaptureRowCountSnapshotAsync(config, ct);
            var metadata = TryResolveMetadataService(config.BackupStorageRoot, createIfMissing: true)
                ?? new JsonMetadataService(config.BackupStorageRoot);

            var record = await _backupService.RunPhysicalFullBackupAsync(
                config,
                metadata,
                rowSnapshot,
                AppendLog,
                ct);

            if (record is not null && !IsDisposed && !Disposing)
            {
                RefreshHistoryAndWizardDropdowns(createRootIfMissing: true);
            }
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Physical Full Backup cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Physical Full Backup failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnIncrementalWal_Click(object? sender, EventArgs e)
    {
        var config = BuildAppConfig();
        try
        {
            config.ValidatePgPaths();
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] {ex.Message}");
            return;
        }

        var ct = _lifetimeCts.Token;
        SetBusyState(true, "Triggering WAL switch (pg_switch_wal)...");

        try
        {
            FileSystemHelper.EnsureBackupDirectories(config.BackupStorageRoot, config.ServiceName);
            int rowSnapshot = await TryCaptureRowCountSnapshotAsync(config, ct);
            var metadata = TryResolveMetadataService(config.BackupStorageRoot, createIfMissing: true)
                ?? new JsonMetadataService(config.BackupStorageRoot);

            await _backupService.RunIncrementalWalBackupAsync(
                config,
                metadata,
                rowSnapshot,
                AppendLog,
                ct);

            if (!IsDisposed && !Disposing)
            {
                RefreshHistoryAndWizardDropdowns(createRootIfMissing: true);
            }
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Incremental WAL backup cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Incremental WAL backup failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void CmbIncrementalWal_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbIncrementalWal.SelectedItem is BackupComboItem item && item.Record is not null)
        {
            if (item.Record.SizeBytes == 0)
            {
                AppendLog($"[WARN] The WAL of incremental '{item.Record.Id}' was not archived; recovery to this point may fail.");
            }

            if (!string.IsNullOrWhiteSpace(item.Record.ParentFullBackupId) &&
                !TrySelectItemById(cmbFullBackups, item.Record.ParentFullBackupId))
            {
                AppendLog($"[WARN] Parent full backup '{item.Record.ParentFullBackupId}' for incremental '{item.Record.Id}' was not found in the full backups list.");
            }

            DateTime clamped = item.Record.Timestamp;
            if (clamped < dtpRecoveryTargetTime.MinDate)
            {
                clamped = dtpRecoveryTargetTime.MinDate;
            }
            else if (clamped > dtpRecoveryTargetTime.MaxDate)
            {
                clamped = dtpRecoveryTargetTime.MaxDate;
            }

            dtpRecoveryTargetTime.Value = clamped;
            dtpRecoveryTargetTime.Checked = true;
        }
        else
        {
            dtpRecoveryTargetTime.Checked = false;
        }

        UpdateTimelineCheckboxState();
    }

    private (BackupRecord? Record, uint? Timeline) GetSelectedIncrementalTarget()
    {
        if (!dtpRecoveryTargetTime.Checked ||
            cmbIncrementalWal.SelectedItem is not BackupComboItem item ||
            item.Record is null)
        {
            return (null, null);
        }

        return (item.Record, RecoveryService.TryParseTimelineFromWalSegment(item.Record.WalSegmentName));
    }

    private void UpdateTimelineCheckboxState()
    {
        if (chkStayOnBackupTimeline.IsDisposed)
        {
            return;
        }

        chkStayOnBackupTimeline.Enabled = !GetSelectedIncrementalTarget().Timeline.HasValue;
    }

    private void BtnRelaunchAdmin_Click(object? sender, EventArgs e)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                UseShellExecute = true,
                Verb = "runas"
            };

            var config = BuildAppConfig();
            config.Password = string.Empty; // a command line is visible to other processes
            psi.Arguments = Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(config));
            Process.Start(psi);
            Close();
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            AppendLog("[WARN] Administrator elevation prompt was cancelled by user.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Failed to relaunch as Administrator: {ex.Message}");
        }
    }

    private async Task<string?> GetWalArchivingWarningAsync(AppConfig config)
    {
        try
        {
            var wal = await _dataSimulatorService.TestConnectionAndWalAsync(config, _lifetimeCts.Token);
            return wal.IsReadyFor(config.WalArchiveRoot)
                ? null
                : $"WAL archiving to '{config.WalArchiveRoot}' is not confirmed.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return $"WAL archiving cannot be checked: {ex.Message}";
        }
    }

    private async void BtnExecutePitr_Click(object? sender, EventArgs e)
    {
        if (cmbFullBackups.SelectedItem is not BackupComboItem fullItem || fullItem.Record is null)
        {
            MessageBox.Show(
                this,
                "Please select a Physical Full backup before executing PITR recovery.",
                "No Physical Full Backup Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var config = BuildAppConfig();
        if (!WindowsServiceManager.IsProcessElevated())
        {
            AppendLog($"[ERROR] Administrator privileges are required to control '{config.ServiceName}' and perform PITR recovery. Click 'Relaunch as Administrator'.");
            MessageBox.Show(
                this,
                $"Physical PITR recovery stops and restarts the Windows service '{config.ServiceName}' and replaces files in '{config.PgDataPath}'.\n\nPlease click 'Relaunch as Administrator' first.",
                "Administrator Privileges Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DateTime? targetTime = dtpRecoveryTargetTime.Checked ? dtpRecoveryTargetTime.Value : null;
        string targetSummary = targetTime.HasValue
            ? targetTime.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            : "Latest available WAL";
        var (incrementalRecord, incrementalTimeline) = GetSelectedIncrementalTarget();
        string timelineSummary = incrementalTimeline.HasValue
            ? $"{incrementalTimeline.Value} (from incremental WAL '{incrementalRecord!.WalSegmentName}')"
            : (chkStayOnBackupTimeline.Checked ? "backup's own" : "latest reachable");

        SetBusyState(true, "Checking WAL archiving...");
        string? walWarning = await GetWalArchivingWarningAsync(config);
        SetBusyState(false);

        var confirm = MessageBox.Show(
            this,
            $"Execute Physical PITR Recovery?\n\n" +
            $"Base Full Backup: [{fullItem.Record.Id}] {fullItem.Record.FilePath}\n" +
            $"Target Time: {targetSummary}\n" +
            $"Timeline: {timelineSummary}\n" +
            $"Service: {config.ServiceName}\n" +
            $"Data Directory: {config.PgDataPath}\n\n" +
            $"A safety copy of the current data directory will be saved before extraction." +
            (walWarning is null ? string.Empty : $"\n\nWARNING: {walWarning} Changes made after the backup may be lost."),
            "Confirm Physical PITR Recovery",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        var ct = _lifetimeCts.Token;
        SetBusyState(true, "Executing Physical PITR Recovery...");
        try
        {
            var serviceManager = new WindowsServiceManager(config.ServiceName);
            var recoveryService = new RecoveryService(serviceManager)
            {
                StayOnBackupTimeline = chkStayOnBackupTimeline.Checked,
                TargetTimeline = incrementalTimeline
            };

            bool success = await Task.Run(
                () => recoveryService.ExecutePitrRecoveryAsync(
                    config,
                    fullItem.Record,
                    targetTime,
                    AppendLog,
                    ct),
                ct);

            if (success)
            {
                AppendLog("Physical PITR Recovery completed successfully.");
                Npgsql.NpgsqlConnection.ClearAllPools();
                if (await GetWalArchivingWarningAsync(config) is { } afterRestore)
                {
                    AppendLog($"[WARN] Check the restored postgresql.conf. {afterRestore}");
                }

                await TryCaptureRowCountSnapshotAsync(config, ct);
            }
            else if (recoveryService.CompletionUnconfirmed)
            {
                Npgsql.NpgsqlConnection.ClearAllPools();
                AppendLog("[WARN] Physical PITR Recovery is NOT CONFIRMED (not necessarily failed). Check the PostgreSQL log before restoring the safety copy or running PITR again.");
            }
            else
            {
                AppendLog("[ERROR] Physical PITR Recovery failed. Check console log above.");
            }
        }
        catch (OperationCanceledException)
        {
            AppendLog("[WARN] Physical PITR Recovery cancelled.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Physical PITR Recovery failed: {ex.Message}");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private sealed class BackupComboItem(BackupRecord? record, string displayText)
    {
        public BackupRecord? Record { get; } = record;
        public string DisplayText { get; } = displayText;

        public override string ToString() => DisplayText;
    }
}
