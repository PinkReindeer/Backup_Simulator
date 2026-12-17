using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using PgVault.Core.Helpers;
using PgVault.Core.Models;
using PgVault.Core.Services;

namespace PgVault.WinForms.Forms;

public partial class MainForm : Form
{
    public const string IncrementalSentinelText = "(None — use latest / manual time)";

    private readonly WalArchiveService _walArchiveService = new();
    private readonly DataSimulatorService _dataSimulatorService;
    private readonly IWindowsServiceManager _serviceManager = new WindowsServiceManager();
    private readonly CancellationTokenSource _lifetimeCts = new();

    private JsonMetadataService? _metadataService;
    private string _loadedBackupRoot = string.Empty;
    private bool _isBusy;

    public MainForm()
    {
        _dataSimulatorService = new DataSimulatorService(_walArchiveService);
        InitializeComponent();
        WireEventHandlers();
        InitializeStaticState();
    }

    // Public accessors for smoke testing and automation
    public TabControl MainTabControl => tabControlMain;
    public RichTextBox ConsoleLogBox => rtbConsole;
    public DataGridView BackupHistoryGrid => dgvBackupHistory;
    public ComboBox FullBackupsCombo => cmbFullBackups;
    public ComboBox IncrementalWalCombo => cmbIncrementalWal;
    public TextBox BackupRootTextBox => txtBackupRoot;
    public Label ElevationStatusLabel => lblElevationStatus;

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
            ServiceName = "postgresql-x64-16"
        };
    }

    public void RefreshBackupHistory()
    {
        RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);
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
        UpdateElevationStatus();
    }

    private void WireEventHandlers()
    {
        btnBrowsePgBin.Click += (_, _) => BrowseForFolder(txtPgBinPath, "Select PostgreSQL bin directory");
        btnBrowsePgData.Click += (_, _) => BrowseForFolder(txtPgDataPath, "Select PostgreSQL data directory");
        btnBrowseBackupRoot.Click += (_, _) =>
        {
            if (BrowseForFolder(txtBackupRoot, "Select Backup Storage Root directory"))
            {
                RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);
            }
        };

        txtBackupRoot.TextChanged += (_, _) => OnBackupRootChanged();
        txtBackupRoot.Leave += (_, _) => OnBackupRootChanged();

        btnTestConnection.Click += BtnTestConnection_Click;
        btnInitDemoTable.Click += BtnInitDemoTable_Click;
        btnInsert50.Click += BtnInsert50_Click;
        btnRefreshStats.Click += BtnRefreshStats_Click;
        btnSimulateDisaster.Click += BtnSimulateDisaster_Click;

        btnPhysicalFull.Click += BtnPhysicalFull_Click;
        btnIncrementalWal.Click += BtnIncrementalWal_Click;
        btnRefreshHistory.Click += (_, _) => RefreshHistoryAndWizardDropdowns(createRootIfMissing: false);

        cmbIncrementalWal.SelectedIndexChanged += CmbIncrementalWal_SelectedIndexChanged;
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
        }
    }

    private static void SelectItemByIdOrFirst(ComboBox combo, string? targetId)
    {
        if (combo.Items.Count == 0)
        {
            return;
        }

        if (!string.IsNullOrEmpty(targetId))
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is BackupComboItem item &&
                    string.Equals(item.Record?.Id, targetId, StringComparison.Ordinal))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        combo.SelectedIndex = 0;
    }

    private void UpdateElevationStatus()
    {
        bool isElevated = false;
        try
        {
            isElevated = _serviceManager.IsCurrentProcessElevated();
        }
        catch
        {
            isElevated = false;
        }

        if (isElevated)
        {
            lblElevationStatus.Text = "Elevated (Administrator)";
            lblElevationStatus.ForeColor = Color.DarkGreen;
            btnRelaunchAdmin.Enabled = false;
        }
        else
        {
            lblElevationStatus.Text = "Standard User — PITR service control requires Admin";
            lblElevationStatus.ForeColor = Color.DarkOrange;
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
        btnBrowsePgBin.Enabled = enabled;
        btnBrowsePgData.Enabled = enabled;
        btnBrowseBackupRoot.Enabled = enabled;
        txtBackupRoot.ReadOnly = busy;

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
            lblTableStatus.ForeColor = Color.DarkGreen;
        }
        else
        {
            lblTableStatus.Text = "MISSING (Dropped or Not Initialized)";
            lblTableStatus.ForeColor = Color.Firebrick;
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
            lblConnectionStatus.ForeColor = Color.DarkGreen;
            lblPgVersion.Text = status.ServerVersion;
            lblWalLevel.Text = status.WalLevel;
            lblArchiveMode.Text = status.ArchiveMode;
            lblArchiveCommand.Text = string.IsNullOrWhiteSpace(status.ArchiveCommand) ? "(empty)" : status.ArchiveCommand;

            if (status.IsWalArchivingReady)
            {
                lblArchiveMode.ForeColor = Color.DarkGreen;
                txtWalAdvisory.BackColor = Color.FromArgb(232, 248, 236);
                txtWalAdvisory.Text =
                    "WAL archiving is ACTIVE (wal_level = " + status.WalLevel + ", archive_mode = " + status.ArchiveMode + ")." + Environment.NewLine +
                    "Physical full backups and WAL-based PITR archiving are ready.";
            }
            else
            {
                lblArchiveMode.ForeColor = Color.DarkOrange;
                string escapedWalDir = config.WalArchiveRoot.TrimEnd('\\', '/').Replace("\\", "\\\\");
                txtWalAdvisory.BackColor = SystemColors.Info;
                txtWalAdvisory.Text =
                    $"Advisory: archive_mode is currently '{status.ArchiveMode}' (wal_level='{status.WalLevel}').{Environment.NewLine}" +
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
            if (!status.IsWalArchivingReady)
            {
                AppendLog("[WARN] archive_mode is not 'on'. WAL switch will still run, but archived segments will not be copied to wal_archive unless configured in postgresql.conf.");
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
                lblConnectionStatus.ForeColor = Color.Firebrick;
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
        SetBusyState(true, "Initializing demo database & table...");

        try
        {
            await _dataSimulatorService.InitDemoTableAsync(config, AppendLog, _lifetimeCts.Token);
            var stats = await _dataSimulatorService.GetTableStatsAsync(config.BuildConnectionString(), _lifetimeCts.Token);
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

            AppendLog($"Live stats -> TableExists={stats.TableExists}, RowCount={stats.RowCount}, LastTxn={stats.LastTransactionAt?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? "N/A"}");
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
            $"This will execute 'DROP TABLE IF EXISTS simulated_orders;' on database '{config.Database}'.\n\nAre you sure you want to simulate a data loss disaster?",
            "Confirm Disaster Simulation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        SetBusyState(true, "Simulating disaster (DROP TABLE)...");
        AppendLog($"[DISASTER] Executing DROP TABLE IF EXISTS simulated_orders on '{config.Database}'...");

        try
        {
            await _dataSimulatorService.SimulateDisasterDropTableAsync(config.BuildConnectionString(), _lifetimeCts.Token);
            var stats = await _dataSimulatorService.GetTableStatsAsync(config.BuildConnectionString(), _lifetimeCts.Token);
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

        SetBusyState(true, "Running Physical Full Backup (pg_basebackup)...");
        var record = new BackupRecord
        {
            Type = BackupType.PhysicalFull,
            Timestamp = DateTime.Now
        };
        string outputDir = Path.Combine(config.FullBackupRoot, $"full_{record.Timestamp:yyyyMMdd_HHmmss}_{record.Id}");
        bool outputDirPreExisted = Directory.Exists(outputDir);

        try
        {
            FileSystemHelper.EnsureBackupDirectories(config.BackupStorageRoot);
            int rowSnapshot = await TryCaptureRowCountSnapshotAsync(config, _lifetimeCts.Token);

            var cliService = new PostgresCliService(config.PgBinPath);
            AppendLog($"Starting Physical Full Backup [{record.Id}] -> '{outputDir}'");

            bool success = await cliService.RunPhysicalFullBackupAsync(
                config.Host,
                config.Port,
                config.Username,
                config.ResolvePassword(),
                outputDir,
                AppendLog,
                _lifetimeCts.Token);

            if (!success)
            {
                CleanupPartialDirectory(outputDir, outputDirPreExisted);
                AppendLog($"[ERROR] Physical Full Backup [{record.Id}] failed. Metadata record was NOT saved.");
                return;
            }

            record.FilePath = outputDir;
            record.SizeBytes = FileSystemHelper.GetDirectorySizeBytes(outputDir);
            record.TableRowCountSnapshot = rowSnapshot;
            record.Notes = "pg_basebackup (-F tar -z -X fetch)";

            var metadata = TryResolveMetadataService(config.BackupStorageRoot, createIfMissing: true)
                ?? new JsonMetadataService(config.BackupStorageRoot);
            metadata.SaveRecord(record);

            AppendLog($"Physical Full Backup [{record.Id}] completed ({FileSystemHelper.FormatBytes(record.SizeBytes)}).");
            if (!IsDisposed && !Disposing)
            {
                RefreshHistoryAndWizardDropdowns(createRootIfMissing: true);
            }
        }
        catch (OperationCanceledException)
        {
            CleanupPartialDirectory(outputDir, outputDirPreExisted);
            AppendLog($"[WARN] Physical Full Backup [{record.Id}] cancelled.");
        }
        catch (Exception ex)
        {
            CleanupPartialDirectory(outputDir, outputDirPreExisted);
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

        SetBusyState(true, "Triggering WAL switch (pg_switch_wal)...");
        var record = new BackupRecord
        {
            Type = BackupType.PhysicalIncremental,
            Timestamp = DateTime.Now
        };

        try
        {
            FileSystemHelper.EnsureBackupDirectories(config.BackupStorageRoot);
            var metadata = TryResolveMetadataService(config.BackupStorageRoot, createIfMissing: true)
                ?? new JsonMetadataService(config.BackupStorageRoot);

            var latestFull = metadata.GetLatestByType(BackupType.PhysicalFull);
            if (latestFull is null)
            {
                AppendLog("[WARN] No prior PhysicalFull backup found in metadata; linking ParentFullBackupId as empty.");
                record.ParentFullBackupId = string.Empty;
            }
            else
            {
                record.ParentFullBackupId = latestFull.Id;
            }

            int rowSnapshot = await TryCaptureRowCountSnapshotAsync(config, _lifetimeCts.Token);
            string walSegment = await WalArchiveService.TriggerWalSwitchAsync(
                config.BuildConnectionString("postgres"),
                _lifetimeCts.Token);

            long archivedSize = WalArchiveService.GetArchivedWalSegmentSize(config.WalArchiveRoot, walSegment);
            string walPath = Path.Combine(config.WalArchiveRoot, walSegment);

            if (archivedSize == 0)
            {
                AppendLog($"[WARN] WAL switched to segment '{walSegment}', but archived file was not found in '{config.WalArchiveRoot}' (Size = 0 B; expected if archive_mode = off).");
                record.FilePath = config.WalArchiveRoot;
                record.Notes = "pg_switch_wal() (WAL file not archived; archive_mode may be off)";
            }
            else
            {
                AppendLog($"Incremental WAL segment '{walSegment}' archived ({FileSystemHelper.FormatBytes(archivedSize)}).");
                record.FilePath = walPath;
                record.Notes = "pg_switch_wal()";
            }

            record.WalSegmentName = walSegment;
            record.SizeBytes = archivedSize;
            record.TableRowCountSnapshot = rowSnapshot;

            metadata.SaveRecord(record);
            AppendLog($"Incremental WAL record [{record.Id}] saved (WAL: '{walSegment}', Parent: '{(string.IsNullOrEmpty(record.ParentFullBackupId) ? "none" : record.ParentFullBackupId)}').");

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
            dtpRecoveryTargetTime.Value = item.Record.Timestamp;
            dtpRecoveryTargetTime.Checked = true;
        }
        else
        {
            dtpRecoveryTargetTime.Checked = false;
        }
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
        if (!_serviceManager.IsCurrentProcessElevated())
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

        var confirm = MessageBox.Show(
            this,
            $"Execute Physical PITR Recovery?\n\n" +
            $"Base Full Backup: [{fullItem.Record.Id}] {fullItem.Record.FilePath}\n" +
            $"Target Time: {targetSummary}\n" +
            $"Service: {config.ServiceName}\n" +
            $"Data Directory: {config.PgDataPath}\n\n" +
            $"A safety copy of the current data directory will be saved before extraction.",
            "Confirm Physical PITR Recovery",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        SetBusyState(true, "Executing Physical PITR Recovery...");
        try
        {
            var recoveryService = new RecoveryService(_serviceManager);

            bool success = await Task.Run(
                () => recoveryService.ExecutePitrRecoveryAsync(
                    config,
                    fullItem.Record,
                    targetTime,
                    AppendLog,
                    _lifetimeCts.Token),
                _lifetimeCts.Token);

            if (success)
            {
                AppendLog("Physical PITR Recovery completed successfully.");
                await TryCaptureRowCountSnapshotAsync(config, _lifetimeCts.Token);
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

    private void CleanupPartialDirectory(string directoryPath, bool preExisted)
    {
        if (preExisted || string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return;
        }

        try
        {
            Directory.Delete(directoryPath, recursive: true);
            AppendLog($"Cleaned up partial backup directory: '{directoryPath}'.");
        }
        catch (Exception ex)
        {
            AppendLog($"[WARN] Could not clean up partial directory '{directoryPath}': {ex.Message}");
        }
    }

    private sealed class BackupComboItem(BackupRecord? record, string displayText)
    {
        public BackupRecord? Record { get; } = record;
        public string DisplayText { get; } = displayText;

        public override string ToString() => DisplayText;
    }
}
