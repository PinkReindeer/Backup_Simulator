#nullable enable

namespace PgVault.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private SplitContainer splitContainerMain = null!;
    private TabControl tabControlMain = null!;

    // Tab pages
    private TabPage tabConnectionSetup = null!;
    private TabPage tabLiveTraffic = null!;
    private TabPage tabBackupHistory = null!;
    private TabPage tabRecoveryWizard = null!;

    // Tab 1: Connection & Setup
    private GroupBox grpDbConnection = null!;
    private Label lblHost = null!;
    private TextBox txtHost = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblUser = null!;
    private TextBox txtUser = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblDatabase = null!;
    private TextBox txtDatabase = null!;

    private GroupBox grpPaths = null!;
    private Label lblPgBinPath = null!;
    private TextBox txtPgBinPath = null!;
    private Button btnBrowsePgBin = null!;
    private Label lblPgDataPath = null!;
    private TextBox txtPgDataPath = null!;
    private Button btnBrowsePgData = null!;
    private Label lblBackupRoot = null!;
    private TextBox txtBackupRoot = null!;
    private Button btnBrowseBackupRoot = null!;
    private Label lblPathHint = null!;
    private TableLayoutPanel tlpConnectionSetup = null!;
    private TableLayoutPanel dbGrid = null!;
    private TableLayoutPanel pathsGrid = null!;
    private TableLayoutPanel walGrid = null!;

    private Button btnTestConnection = null!;
    private GroupBox grpWalStatus = null!;
    private Label lblConnectionStatusCaption = null!;
    private Label lblConnectionStatus = null!;
    private Label lblPgVersionCaption = null!;
    private Label lblPgVersion = null!;
    private Label lblWalLevelCaption = null!;
    private Label lblWalLevel = null!;
    private Label lblArchiveModeCaption = null!;
    private Label lblArchiveMode = null!;
    private Label lblArchiveCommandCaption = null!;
    private Label lblArchiveCommand = null!;
    private Label lblWalAdvisoryCaption = null!;
    private TextBox txtWalAdvisory = null!;

    // Tab 2: Live Traffic Simulator
    private GroupBox grpTrafficActions = null!;
    private Button btnInitDemoTable = null!;
    private Button btnInsert50 = null!;
    private Button btnRefreshStats = null!;
    private Button btnSimulateDisaster = null!;
    private GroupBox grpLiveTelemetry = null!;
    private Label lblTableStatusCaption = null!;
    private Label lblTableStatus = null!;
    private Label lblRowCountCaption = null!;
    private Label lblRowCount = null!;
    private Label lblLastTxnTimeCaption = null!;
    private Label lblLastTxnTime = null!;
    private TableLayoutPanel trafficLayout = null!;
    private FlowLayoutPanel trafficButtons = null!;
    private TableLayoutPanel telemetryGrid = null!;

    // Tab 3: Backup & History
    private FlowLayoutPanel pnlBackupActions = null!;
    private Button btnPhysicalFull = null!;
    private Button btnIncrementalWal = null!;
    private Button btnRefreshHistory = null!;
    private DataGridView dgvBackupHistory = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colType = null!;
    private DataGridViewTextBoxColumn colTimestamp = null!;
    private DataGridViewTextBoxColumn colSize = null!;
    private DataGridViewTextBoxColumn colTableRowCountSnapshot = null!;
    private DataGridViewTextBoxColumn colWalSegmentName = null!;
    private DataGridViewTextBoxColumn colParentFullBackupId = null!;
    private DataGridViewTextBoxColumn colFilePath = null!;

    // Tab 4: Recovery Wizard
    private GroupBox grpPhysicalPitrRecovery = null!;
    private Label lblFullBackupSelect = null!;
    private ComboBox cmbFullBackups = null!;
    private Label lblIncrementalWalSelect = null!;
    private ComboBox cmbIncrementalWal = null!;
    private Label lblRecoveryTargetTime = null!;
    private DateTimePicker dtpRecoveryTargetTime = null!;
    private Label lblElevationCaption = null!;
    private Label lblElevationStatus = null!;
    private Button btnRelaunchAdmin = null!;
    private Button btnExecutePitr = null!;
    private TableLayoutPanel recoveryLayout = null!;
    private TableLayoutPanel pitrGrid = null!;

    // Bottom Panel: Console Log
    private Panel pnlConsoleHeader = null!;
    private Label lblConsoleTitle = null!;
    private Label lblOperationStatus = null!;
    private Button btnClearLog = null!;
    private RichTextBox rtbConsole = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            DisposeLifecycleResources();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        splitContainerMain = new SplitContainer();
        tabControlMain = new TabControl();

        tabConnectionSetup = new TabPage();
        tabLiveTraffic = new TabPage();
        tabBackupHistory = new TabPage();
        tabRecoveryWizard = new TabPage();
        tlpConnectionSetup = new TableLayoutPanel();
        dbGrid = new TableLayoutPanel();
        pathsGrid = new TableLayoutPanel();
        lblPathHint = new Label();
        walGrid = new TableLayoutPanel();
        trafficLayout = new TableLayoutPanel();
        trafficButtons = new FlowLayoutPanel();
        telemetryGrid = new TableLayoutPanel();
        recoveryLayout = new TableLayoutPanel();
        pitrGrid = new TableLayoutPanel();

        grpDbConnection = new GroupBox();
        lblHost = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblUser = new Label();
        txtUser = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblDatabase = new Label();
        txtDatabase = new TextBox();

        grpPaths = new GroupBox();
        lblPgBinPath = new Label();
        txtPgBinPath = new TextBox();
        btnBrowsePgBin = new Button();
        lblPgDataPath = new Label();
        txtPgDataPath = new TextBox();
        btnBrowsePgData = new Button();
        lblBackupRoot = new Label();
        txtBackupRoot = new TextBox();
        btnBrowseBackupRoot = new Button();

        btnTestConnection = new Button();
        grpWalStatus = new GroupBox();
        lblConnectionStatusCaption = new Label();
        lblConnectionStatus = new Label();
        lblPgVersionCaption = new Label();
        lblPgVersion = new Label();
        lblWalLevelCaption = new Label();
        lblWalLevel = new Label();
        lblArchiveModeCaption = new Label();
        lblArchiveMode = new Label();
        lblArchiveCommandCaption = new Label();
        lblArchiveCommand = new Label();
        lblWalAdvisoryCaption = new Label();
        txtWalAdvisory = new TextBox();

        grpTrafficActions = new GroupBox();
        btnInitDemoTable = new Button();
        btnInsert50 = new Button();
        btnRefreshStats = new Button();
        btnSimulateDisaster = new Button();
        grpLiveTelemetry = new GroupBox();
        lblTableStatusCaption = new Label();
        lblTableStatus = new Label();
        lblRowCountCaption = new Label();
        lblRowCount = new Label();
        lblLastTxnTimeCaption = new Label();
        lblLastTxnTime = new Label();

        pnlBackupActions = new FlowLayoutPanel();
        btnPhysicalFull = new Button();
        btnIncrementalWal = new Button();
        btnRefreshHistory = new Button();
        dgvBackupHistory = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colTimestamp = new DataGridViewTextBoxColumn();
        colSize = new DataGridViewTextBoxColumn();
        colTableRowCountSnapshot = new DataGridViewTextBoxColumn();
        colWalSegmentName = new DataGridViewTextBoxColumn();
        colParentFullBackupId = new DataGridViewTextBoxColumn();
        colFilePath = new DataGridViewTextBoxColumn();

        grpPhysicalPitrRecovery = new GroupBox();
        lblFullBackupSelect = new Label();
        cmbFullBackups = new ComboBox();
        lblIncrementalWalSelect = new Label();
        cmbIncrementalWal = new ComboBox();
        lblRecoveryTargetTime = new Label();
        dtpRecoveryTargetTime = new DateTimePicker();
        lblElevationCaption = new Label();
        lblElevationStatus = new Label();
        btnRelaunchAdmin = new Button();
        btnExecutePitr = new Button();

        pnlConsoleHeader = new Panel();
        lblConsoleTitle = new Label();
        lblOperationStatus = new Label();
        btnClearLog = new Button();
        rtbConsole = new RichTextBox();

        ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
        splitContainerMain.Panel1.SuspendLayout();
        splitContainerMain.Panel2.SuspendLayout();
        splitContainerMain.SuspendLayout();
        tabControlMain.SuspendLayout();
        tabConnectionSetup.SuspendLayout();
        tabLiveTraffic.SuspendLayout();
        tabBackupHistory.SuspendLayout();
        tabRecoveryWizard.SuspendLayout();
        grpDbConnection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        grpPaths.SuspendLayout();
        grpWalStatus.SuspendLayout();
        grpTrafficActions.SuspendLayout();
        grpLiveTelemetry.SuspendLayout();
        pnlBackupActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBackupHistory).BeginInit();
        grpPhysicalPitrRecovery.SuspendLayout();
        pnlConsoleHeader.SuspendLayout();
        tlpConnectionSetup.SuspendLayout();
        dbGrid.SuspendLayout();
        pathsGrid.SuspendLayout();
        walGrid.SuspendLayout();
        trafficLayout.SuspendLayout();
        trafficButtons.SuspendLayout();
        telemetryGrid.SuspendLayout();
        recoveryLayout.SuspendLayout();
        pitrGrid.SuspendLayout();
        SuspendLayout();

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1184, 781);
        MinimumSize = new Size(1080, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PgVault Simulator";

        // splitContainerMain
        splitContainerMain.Dock = DockStyle.Fill;
        splitContainerMain.FixedPanel = FixedPanel.Panel2;
        splitContainerMain.Name = "splitContainerMain";
        splitContainerMain.Orientation = Orientation.Horizontal;
        splitContainerMain.Size = new Size(1184, 781);
        splitContainerMain.Panel1MinSize = 340;
        splitContainerMain.Panel2MinSize = 160;
        splitContainerMain.SplitterDistance = 540;
        splitContainerMain.SplitterWidth = 6;
        splitContainerMain.Panel1.Controls.Add(tabControlMain);
        splitContainerMain.Panel2.Controls.Add(rtbConsole);
        splitContainerMain.Panel2.Controls.Add(pnlConsoleHeader);

        // tabControlMain
        tabControlMain.Dock = DockStyle.Fill;
        tabControlMain.Font = new Font("Segoe UI", 9.5F);
        tabControlMain.Name = "tabControlMain";
        tabControlMain.Padding = new Point(12, 6);
        tabControlMain.Controls.Add(tabConnectionSetup);
        tabControlMain.Controls.Add(tabLiveTraffic);
        tabControlMain.Controls.Add(tabBackupHistory);
        tabControlMain.Controls.Add(tabRecoveryWizard);

        // ============================================================
        // TAB 1: Connection & Setup
        // ============================================================
        tabConnectionSetup.Name = "tabConnectionSetup";
        tabConnectionSetup.Padding = new Padding(12);
        tabConnectionSetup.Text = "Connection & Setup";
        tabConnectionSetup.UseVisualStyleBackColor = true;

        tlpConnectionSetup.ColumnCount = 2;
        tlpConnectionSetup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        tlpConnectionSetup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        tlpConnectionSetup.Dock = DockStyle.Fill;
        tlpConnectionSetup.Name = "tlpConnectionSetup";
        tlpConnectionSetup.RowCount = 2;
        tlpConnectionSetup.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
        tlpConnectionSetup.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // grpDbConnection
        grpDbConnection.Dock = DockStyle.Fill;
        grpDbConnection.Margin = new Padding(4);
        grpDbConnection.Name = "grpDbConnection";
        grpDbConnection.Padding = new Padding(10);
        grpDbConnection.Text = "PostgreSQL 16.15 Connection";

        dbGrid.ColumnCount = 4;
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        dbGrid.Dock = DockStyle.Fill;
        dbGrid.Name = "dbGrid";
        dbGrid.RowCount = 4;
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblHost.AutoSize = true;
        lblHost.Anchor = AnchorStyles.Left;
        lblHost.Text = "Host:";
        txtHost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtHost.Name = "txtHost";
        txtHost.Text = "localhost";

        lblPort.AutoSize = true;
        lblPort.Anchor = AnchorStyles.Left;
        lblPort.Text = "Port:";
        numPort.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        numPort.Maximum = 65535;
        numPort.Minimum = 1;
        numPort.Name = "numPort";
        numPort.Value = 5432;

        lblUser.AutoSize = true;
        lblUser.Anchor = AnchorStyles.Left;
        lblUser.Text = "Username:";
        txtUser.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtUser.Name = "txtUser";
        txtUser.Text = "postgres";

        lblPassword.AutoSize = true;
        lblPassword.Anchor = AnchorStyles.Left;
        lblPassword.Text = "Password:";
        txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "(or PGPASSWORD env)";
        txtPassword.UseSystemPasswordChar = true;

        lblDatabase.AutoSize = true;
        lblDatabase.Anchor = AnchorStyles.Left;
        lblDatabase.Text = "Database:";
        txtDatabase.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtDatabase.Name = "txtDatabase";
        txtDatabase.Text = "pgvault_demo";

        btnTestConnection.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnTestConnection.BackColor = Color.FromArgb(0, 120, 212);
        btnTestConnection.FlatStyle = FlatStyle.Flat;
        btnTestConnection.ForeColor = Color.White;
        btnTestConnection.Height = 36;
        btnTestConnection.Name = "btnTestConnection";
        btnTestConnection.Text = "Test Connection & Check WAL Settings";
        btnTestConnection.UseVisualStyleBackColor = false;

        dbGrid.Controls.Add(lblHost, 0, 0);
        dbGrid.Controls.Add(txtHost, 1, 0);
        dbGrid.Controls.Add(lblPort, 2, 0);
        dbGrid.Controls.Add(numPort, 3, 0);
        dbGrid.Controls.Add(lblUser, 0, 1);
        dbGrid.Controls.Add(txtUser, 1, 1);
        dbGrid.Controls.Add(lblPassword, 2, 1);
        dbGrid.Controls.Add(txtPassword, 3, 1);
        dbGrid.Controls.Add(lblDatabase, 0, 2);
        dbGrid.Controls.Add(txtDatabase, 1, 2);
        dbGrid.SetColumnSpan(txtDatabase, 3);
        dbGrid.Controls.Add(btnTestConnection, 0, 3);
        dbGrid.SetColumnSpan(btnTestConnection, 4);

        grpDbConnection.Controls.Add(dbGrid);

        // grpPaths
        grpPaths.Dock = DockStyle.Fill;
        grpPaths.Margin = new Padding(4);
        grpPaths.Name = "grpPaths";
        grpPaths.Padding = new Padding(10);
        grpPaths.Text = "PostgreSQL & Backup Paths";

        pathsGrid.ColumnCount = 3;
        pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        pathsGrid.Dock = DockStyle.Fill;
        pathsGrid.Name = "pathsGrid";
        pathsGrid.RowCount = 4;
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblPgBinPath.AutoSize = true;
        lblPgBinPath.Anchor = AnchorStyles.Left;
        lblPgBinPath.Text = "PG Bin Path:";
        txtPgBinPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPgBinPath.Name = "txtPgBinPath";
        txtPgBinPath.Text = @"C:\Program Files\PostgreSQL\16\bin";
        btnBrowsePgBin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnBrowsePgBin.Height = 28;
        btnBrowsePgBin.Name = "btnBrowsePgBin";
        btnBrowsePgBin.Text = "Browse...";

        lblPgDataPath.AutoSize = true;
        lblPgDataPath.Anchor = AnchorStyles.Left;
        lblPgDataPath.Text = "PG Data Path:";
        txtPgDataPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPgDataPath.Name = "txtPgDataPath";
        txtPgDataPath.Text = @"C:\Program Files\PostgreSQL\16\data";
        btnBrowsePgData.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnBrowsePgData.Height = 28;
        btnBrowsePgData.Name = "btnBrowsePgData";
        btnBrowsePgData.Text = "Browse...";

        lblBackupRoot.AutoSize = true;
        lblBackupRoot.Anchor = AnchorStyles.Left;
        lblBackupRoot.Text = "Backup Root:";
        txtBackupRoot.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtBackupRoot.Name = "txtBackupRoot";
        txtBackupRoot.Text = @"C:\PgVaultBackups";
        btnBrowseBackupRoot.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnBrowseBackupRoot.Height = 28;
        btnBrowseBackupRoot.Name = "btnBrowseBackupRoot";
        btnBrowseBackupRoot.Text = "Browse...";

        lblPathHint.AutoSize = false;
        lblPathHint.Dock = DockStyle.Fill;
        lblPathHint.ForeColor = SystemColors.GrayText;
        lblPathHint.Name = "lblPathHint";
        lblPathHint.Text = "Subfolders created on backup: full\\, wal_archive\\. Changing Backup Root reloads local backup_metadata.json immediately.";

        pathsGrid.Controls.Add(lblPgBinPath, 0, 0);
        pathsGrid.Controls.Add(txtPgBinPath, 1, 0);
        pathsGrid.Controls.Add(btnBrowsePgBin, 2, 0);
        pathsGrid.Controls.Add(lblPgDataPath, 0, 1);
        pathsGrid.Controls.Add(txtPgDataPath, 1, 1);
        pathsGrid.Controls.Add(btnBrowsePgData, 2, 1);
        pathsGrid.Controls.Add(lblBackupRoot, 0, 2);
        pathsGrid.Controls.Add(txtBackupRoot, 1, 2);
        pathsGrid.Controls.Add(btnBrowseBackupRoot, 2, 2);
        pathsGrid.Controls.Add(lblPathHint, 0, 3);
        pathsGrid.SetColumnSpan(lblPathHint, 3);

        grpPaths.Controls.Add(pathsGrid);

        // grpWalStatus
        grpWalStatus.Dock = DockStyle.Fill;
        grpWalStatus.Margin = new Padding(4);
        grpWalStatus.Name = "grpWalStatus";
        grpWalStatus.Padding = new Padding(10);
        grpWalStatus.Text = "Connection & WAL Diagnostics (Read-Only)";

        walGrid.ColumnCount = 4;
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        walGrid.Dock = DockStyle.Fill;
        walGrid.Name = "walGrid";
        walGrid.RowCount = 4;
        walGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblConnectionStatusCaption.AutoSize = true;
        lblConnectionStatusCaption.Anchor = AnchorStyles.Left;
        lblConnectionStatusCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblConnectionStatusCaption.Text = "Connection:";
        lblConnectionStatus.AutoSize = true;
        lblConnectionStatus.Anchor = AnchorStyles.Left;
        lblConnectionStatus.Name = "lblConnectionStatus";
        lblConnectionStatus.Text = "Not Tested";

        lblPgVersionCaption.AutoSize = true;
        lblPgVersionCaption.Anchor = AnchorStyles.Left;
        lblPgVersionCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPgVersionCaption.Text = "PostgreSQL:";
        lblPgVersion.AutoSize = false;
        lblPgVersion.AutoEllipsis = true;
        lblPgVersion.Dock = DockStyle.Fill;
        lblPgVersion.TextAlign = ContentAlignment.MiddleLeft;
        lblPgVersion.Name = "lblPgVersion";
        lblPgVersion.Text = "—";

        lblWalLevelCaption.AutoSize = true;
        lblWalLevelCaption.Anchor = AnchorStyles.Left;
        lblWalLevelCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblWalLevelCaption.Text = "wal_level:";
        lblWalLevel.AutoSize = true;
        lblWalLevel.Anchor = AnchorStyles.Left;
        lblWalLevel.Name = "lblWalLevel";
        lblWalLevel.Text = "—";

        lblArchiveModeCaption.AutoSize = true;
        lblArchiveModeCaption.Anchor = AnchorStyles.Left;
        lblArchiveModeCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblArchiveModeCaption.Text = "archive_mode:";
        lblArchiveMode.AutoSize = true;
        lblArchiveMode.Anchor = AnchorStyles.Left;
        lblArchiveMode.Name = "lblArchiveMode";
        lblArchiveMode.Text = "—";

        lblArchiveCommandCaption.AutoSize = true;
        lblArchiveCommandCaption.Anchor = AnchorStyles.Left;
        lblArchiveCommandCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblArchiveCommandCaption.Text = "archive_command:";
        lblArchiveCommand.AutoSize = false;
        lblArchiveCommand.AutoEllipsis = true;
        lblArchiveCommand.Dock = DockStyle.Fill;
        lblArchiveCommand.TextAlign = ContentAlignment.MiddleLeft;
        lblArchiveCommand.Name = "lblArchiveCommand";
        lblArchiveCommand.Text = "—";

        lblWalAdvisoryCaption.AutoSize = true;
        lblWalAdvisoryCaption.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblWalAdvisoryCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblWalAdvisoryCaption.Margin = new Padding(3, 6, 3, 3);
        lblWalAdvisoryCaption.Text = "WAL Advisory:";

        txtWalAdvisory.BackColor = SystemColors.Info;
        txtWalAdvisory.Dock = DockStyle.Fill;
        txtWalAdvisory.Font = new Font("Consolas", 9F);
        txtWalAdvisory.Multiline = true;
        txtWalAdvisory.Name = "txtWalAdvisory";
        txtWalAdvisory.ReadOnly = true;
        txtWalAdvisory.ScrollBars = ScrollBars.Vertical;
        txtWalAdvisory.Text = "Run 'Test Connection & Check WAL Settings' to inspect active PostgreSQL WAL configuration. PgVault Simulator never modifies postgresql.conf.";

        walGrid.Controls.Add(lblConnectionStatusCaption, 0, 0);
        walGrid.Controls.Add(lblConnectionStatus, 1, 0);
        walGrid.Controls.Add(lblPgVersionCaption, 2, 0);
        walGrid.Controls.Add(lblPgVersion, 3, 0);
        walGrid.Controls.Add(lblWalLevelCaption, 0, 1);
        walGrid.Controls.Add(lblWalLevel, 1, 1);
        walGrid.Controls.Add(lblArchiveModeCaption, 2, 1);
        walGrid.Controls.Add(lblArchiveMode, 3, 1);
        walGrid.Controls.Add(lblArchiveCommandCaption, 0, 2);
        walGrid.Controls.Add(lblArchiveCommand, 1, 2);
        walGrid.SetColumnSpan(lblArchiveCommand, 3);
        walGrid.Controls.Add(lblWalAdvisoryCaption, 0, 3);
        walGrid.Controls.Add(txtWalAdvisory, 1, 3);
        walGrid.SetColumnSpan(txtWalAdvisory, 3);

        grpWalStatus.Controls.Add(walGrid);

        tlpConnectionSetup.Controls.Add(grpDbConnection, 0, 0);
        tlpConnectionSetup.Controls.Add(grpPaths, 1, 0);
        tlpConnectionSetup.Controls.Add(grpWalStatus, 0, 1);
        tlpConnectionSetup.SetColumnSpan(grpWalStatus, 2);

        tabConnectionSetup.Controls.Add(tlpConnectionSetup);

        // ============================================================
        // TAB 2: Live Traffic Simulator
        // ============================================================
        tabLiveTraffic.Name = "tabLiveTraffic";
        tabLiveTraffic.Padding = new Padding(14);
        tabLiveTraffic.Text = "Live Traffic Simulator";
        tabLiveTraffic.UseVisualStyleBackColor = true;

        trafficLayout.ColumnCount = 1;
        trafficLayout.Dock = DockStyle.Fill;
        trafficLayout.Name = "trafficLayout";
        trafficLayout.RowCount = 2;
        trafficLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        trafficLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        grpTrafficActions.Dock = DockStyle.Fill;
        grpTrafficActions.Name = "grpTrafficActions";
        grpTrafficActions.Padding = new Padding(12);
        grpTrafficActions.Text = "Simulated OLTP Traffic Controls (public.simulated_orders)";

        trafficButtons.Dock = DockStyle.Fill;
        trafficButtons.FlowDirection = FlowDirection.LeftToRight;
        trafficButtons.Name = "trafficButtons";
        trafficButtons.WrapContents = true;

        btnInitDemoTable.FlatStyle = FlatStyle.Flat;
        btnInitDemoTable.Margin = new Padding(4, 8, 10, 4);
        btnInitDemoTable.Name = "btnInitDemoTable";
        btnInitDemoTable.Size = new Size(170, 42);
        btnInitDemoTable.Text = "Init Demo Table";

        btnInsert50.BackColor = Color.FromArgb(16, 124, 16);
        btnInsert50.FlatStyle = FlatStyle.Flat;
        btnInsert50.ForeColor = Color.White;
        btnInsert50.Margin = new Padding(4, 8, 10, 4);
        btnInsert50.Name = "btnInsert50";
        btnInsert50.Size = new Size(200, 42);
        btnInsert50.Text = "Insert 50 Transactions";
        btnInsert50.UseVisualStyleBackColor = false;

        btnRefreshStats.FlatStyle = FlatStyle.Flat;
        btnRefreshStats.Margin = new Padding(4, 8, 10, 4);
        btnRefreshStats.Name = "btnRefreshStats";
        btnRefreshStats.Size = new Size(170, 42);
        btnRefreshStats.Text = "Refresh Live Stats";

        btnSimulateDisaster.BackColor = Color.Firebrick;
        btnSimulateDisaster.FlatStyle = FlatStyle.Flat;
        btnSimulateDisaster.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSimulateDisaster.ForeColor = Color.White;
        btnSimulateDisaster.Margin = new Padding(16, 8, 4, 4);
        btnSimulateDisaster.Name = "btnSimulateDisaster";
        btnSimulateDisaster.Size = new Size(240, 42);
        btnSimulateDisaster.Text = "Simulate Disaster (DROP TABLE)";
        btnSimulateDisaster.UseVisualStyleBackColor = false;

        trafficButtons.Controls.Add(btnInitDemoTable);
        trafficButtons.Controls.Add(btnInsert50);
        trafficButtons.Controls.Add(btnRefreshStats);
        trafficButtons.Controls.Add(btnSimulateDisaster);
        grpTrafficActions.Controls.Add(trafficButtons);

        grpLiveTelemetry.Dock = DockStyle.Fill;
        grpLiveTelemetry.Name = "grpLiveTelemetry";
        grpLiveTelemetry.Padding = new Padding(16);
        grpLiveTelemetry.Text = "Live Database Telemetry";

        telemetryGrid.ColumnCount = 2;
        telemetryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        telemetryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        telemetryGrid.Dock = DockStyle.Fill;
        telemetryGrid.Name = "telemetryGrid";
        telemetryGrid.RowCount = 4;
        telemetryGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        telemetryGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        telemetryGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        telemetryGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblTableStatusCaption.AutoSize = true;
        lblTableStatusCaption.Anchor = AnchorStyles.Left;
        lblTableStatusCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblTableStatusCaption.Text = "Table Status:";
        lblTableStatus.AutoSize = true;
        lblTableStatus.Anchor = AnchorStyles.Left;
        lblTableStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTableStatus.Name = "lblTableStatus";
        lblTableStatus.Text = "Not Checked";

        lblRowCountCaption.AutoSize = true;
        lblRowCountCaption.Anchor = AnchorStyles.Left;
        lblRowCountCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblRowCountCaption.Text = "Live Row Count:";
        lblRowCount.AutoSize = true;
        lblRowCount.Anchor = AnchorStyles.Left;
        lblRowCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblRowCount.ForeColor = Color.FromArgb(0, 90, 158);
        lblRowCount.Name = "lblRowCount";
        lblRowCount.Text = "0";

        lblLastTxnTimeCaption.AutoSize = true;
        lblLastTxnTimeCaption.Anchor = AnchorStyles.Left;
        lblLastTxnTimeCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblLastTxnTimeCaption.Text = "Last Transaction Time:";
        lblLastTxnTime.AutoSize = true;
        lblLastTxnTime.Anchor = AnchorStyles.Left;
        lblLastTxnTime.Font = new Font("Segoe UI", 10.5F);
        lblLastTxnTime.Name = "lblLastTxnTime";
        lblLastTxnTime.Text = "—";

        telemetryGrid.Controls.Add(lblTableStatusCaption, 0, 0);
        telemetryGrid.Controls.Add(lblTableStatus, 1, 0);
        telemetryGrid.Controls.Add(lblRowCountCaption, 0, 1);
        telemetryGrid.Controls.Add(lblRowCount, 1, 1);
        telemetryGrid.Controls.Add(lblLastTxnTimeCaption, 0, 2);
        telemetryGrid.Controls.Add(lblLastTxnTime, 1, 2);
        grpLiveTelemetry.Controls.Add(telemetryGrid);

        trafficLayout.Controls.Add(grpTrafficActions, 0, 0);
        trafficLayout.Controls.Add(grpLiveTelemetry, 0, 1);
        tabLiveTraffic.Controls.Add(trafficLayout);

        // ============================================================
        // TAB 3: Backup & History
        // ============================================================
        tabBackupHistory.Name = "tabBackupHistory";
        tabBackupHistory.Padding = new Padding(12);
        tabBackupHistory.Text = "Backup & History";
        tabBackupHistory.UseVisualStyleBackColor = true;

        pnlBackupActions.Dock = DockStyle.Top;
        pnlBackupActions.Height = 56;
        pnlBackupActions.Name = "pnlBackupActions";
        pnlBackupActions.Padding = new Padding(0, 4, 0, 8);

        btnPhysicalFull.BackColor = Color.FromArgb(0, 120, 212);
        btnPhysicalFull.FlatStyle = FlatStyle.Flat;
        btnPhysicalFull.ForeColor = Color.White;
        btnPhysicalFull.Margin = new Padding(0, 4, 10, 4);
        btnPhysicalFull.Name = "btnPhysicalFull";
        btnPhysicalFull.Size = new Size(205, 38);
        btnPhysicalFull.Text = "Run Physical Full Backup";
        btnPhysicalFull.UseVisualStyleBackColor = false;

        btnIncrementalWal.BackColor = Color.FromArgb(0, 130, 114);
        btnIncrementalWal.FlatStyle = FlatStyle.Flat;
        btnIncrementalWal.ForeColor = Color.White;
        btnIncrementalWal.Margin = new Padding(0, 4, 10, 4);
        btnIncrementalWal.Name = "btnIncrementalWal";
        btnIncrementalWal.Size = new Size(200, 38);
        btnIncrementalWal.Text = "Run Incremental Backup";
        btnIncrementalWal.UseVisualStyleBackColor = false;

        btnRefreshHistory.FlatStyle = FlatStyle.Flat;
        btnRefreshHistory.Margin = new Padding(0, 4, 4, 4);
        btnRefreshHistory.Name = "btnRefreshHistory";
        btnRefreshHistory.Size = new Size(145, 38);
        btnRefreshHistory.Text = "Refresh History";

        pnlBackupActions.Controls.Add(btnPhysicalFull);
        pnlBackupActions.Controls.Add(btnIncrementalWal);
        pnlBackupActions.Controls.Add(btnRefreshHistory);

        dgvBackupHistory.AllowUserToAddRows = false;
        dgvBackupHistory.AllowUserToDeleteRows = false;
        dgvBackupHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBackupHistory.BackgroundColor = SystemColors.Window;
        dgvBackupHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvBackupHistory.Dock = DockStyle.Fill;
        dgvBackupHistory.MultiSelect = false;
        dgvBackupHistory.Name = "dgvBackupHistory";
        dgvBackupHistory.ReadOnly = true;
        dgvBackupHistory.RowHeadersVisible = false;
        dgvBackupHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        colId.FillWeight = 55F;
        colId.HeaderText = "Id";
        colId.Name = "Id";

        colType.FillWeight = 95F;
        colType.HeaderText = "Type";
        colType.Name = "Type";

        colTimestamp.FillWeight = 110F;
        colTimestamp.HeaderText = "Timestamp";
        colTimestamp.Name = "Timestamp";

        colSize.FillWeight = 95F;
        colSize.HeaderText = "Size";
        colSize.Name = "Size";

        colTableRowCountSnapshot.FillWeight = 75F;
        colTableRowCountSnapshot.HeaderText = "Row Snapshot";
        colTableRowCountSnapshot.Name = "TableRowCountSnapshot";

        colWalSegmentName.FillWeight = 135F;
        colWalSegmentName.HeaderText = "WAL Segment";
        colWalSegmentName.Name = "WalSegmentName";

        colParentFullBackupId.FillWeight = 75F;
        colParentFullBackupId.HeaderText = "Parent Full Id";
        colParentFullBackupId.Name = "ParentFullBackupId";

        colFilePath.FillWeight = 200F;
        colFilePath.HeaderText = "File / Directory Path";
        colFilePath.Name = "FilePath";

        dgvBackupHistory.Columns.AddRange(new DataGridViewColumn[]
        {
            colId,
            colType,
            colTimestamp,
            colSize,
            colTableRowCountSnapshot,
            colWalSegmentName,
            colParentFullBackupId,
            colFilePath
        });

        tabBackupHistory.Controls.Add(dgvBackupHistory);
        tabBackupHistory.Controls.Add(pnlBackupActions);

        // ============================================================
        // TAB 4: Recovery Wizard
        // ============================================================
        tabRecoveryWizard.Name = "tabRecoveryWizard";
        tabRecoveryWizard.Padding = new Padding(12);
        tabRecoveryWizard.Text = "Recovery Wizard";
        tabRecoveryWizard.UseVisualStyleBackColor = true;

        recoveryLayout.ColumnCount = 1;
        recoveryLayout.Dock = DockStyle.Fill;
        recoveryLayout.Name = "recoveryLayout";
        recoveryLayout.RowCount = 1;
        recoveryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Physical PITR Recovery GroupBox
        grpPhysicalPitrRecovery.Dock = DockStyle.Fill;
        grpPhysicalPitrRecovery.Margin = new Padding(4);
        grpPhysicalPitrRecovery.Name = "grpPhysicalPitrRecovery";
        grpPhysicalPitrRecovery.Padding = new Padding(12);
        grpPhysicalPitrRecovery.Text = "Physical Point-In-Time Recovery (PITR — Stops & Restarts postgresql-x64-16)";

        pitrGrid.ColumnCount = 3;
        pitrGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185F));
        pitrGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pitrGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 235F));
        pitrGrid.Dock = DockStyle.Fill;
        pitrGrid.Name = "pitrGrid";
        pitrGrid.RowCount = 5;
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblFullBackupSelect.AutoSize = true;
        lblFullBackupSelect.Anchor = AnchorStyles.Left;
        lblFullBackupSelect.Text = "Base Physical Full Backup:";
        cmbFullBackups.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbFullBackups.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFullBackups.Name = "cmbFullBackups";

        lblIncrementalWalSelect.AutoSize = true;
        lblIncrementalWalSelect.Anchor = AnchorStyles.Left;
        lblIncrementalWalSelect.Text = "Incremental WAL Reference:";
        cmbIncrementalWal.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbIncrementalWal.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbIncrementalWal.Name = "cmbIncrementalWal";

        lblRecoveryTargetTime.AutoSize = true;
        lblRecoveryTargetTime.Anchor = AnchorStyles.Left;
        lblRecoveryTargetTime.Text = "Recovery Target Time:";
        dtpRecoveryTargetTime.Anchor = AnchorStyles.Left;
        dtpRecoveryTargetTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        dtpRecoveryTargetTime.Format = DateTimePickerFormat.Custom;
        dtpRecoveryTargetTime.Name = "dtpRecoveryTargetTime";
        dtpRecoveryTargetTime.ShowCheckBox = true;
        dtpRecoveryTargetTime.Checked = false;
        dtpRecoveryTargetTime.Width = 240;

        lblElevationCaption.AutoSize = true;
        lblElevationCaption.Anchor = AnchorStyles.Left;
        lblElevationCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblElevationCaption.Text = "Process Elevation:";
        lblElevationStatus.AutoSize = true;
        lblElevationStatus.Anchor = AnchorStyles.Left;
        lblElevationStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblElevationStatus.Name = "lblElevationStatus";
        lblElevationStatus.Text = "Checking...";

        btnRelaunchAdmin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnRelaunchAdmin.FlatStyle = FlatStyle.Flat;
        btnRelaunchAdmin.Height = 34;
        btnRelaunchAdmin.Name = "btnRelaunchAdmin";
        btnRelaunchAdmin.Text = "Relaunch as Administrator";

        btnExecutePitr.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnExecutePitr.BackColor = Color.DarkRed;
        btnExecutePitr.FlatStyle = FlatStyle.Flat;
        btnExecutePitr.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExecutePitr.ForeColor = Color.White;
        btnExecutePitr.Height = 40;
        btnExecutePitr.Name = "btnExecutePitr";
        btnExecutePitr.Text = "Execute PITR Recovery";
        btnExecutePitr.UseVisualStyleBackColor = false;

        pitrGrid.Controls.Add(lblFullBackupSelect, 0, 0);
        pitrGrid.Controls.Add(cmbFullBackups, 1, 0);
        pitrGrid.SetColumnSpan(cmbFullBackups, 2);
        pitrGrid.Controls.Add(lblIncrementalWalSelect, 0, 1);
        pitrGrid.Controls.Add(cmbIncrementalWal, 1, 1);
        pitrGrid.SetColumnSpan(cmbIncrementalWal, 2);
        pitrGrid.Controls.Add(lblRecoveryTargetTime, 0, 2);
        pitrGrid.Controls.Add(dtpRecoveryTargetTime, 1, 2);
        pitrGrid.Controls.Add(lblElevationCaption, 0, 3);
        pitrGrid.Controls.Add(lblElevationStatus, 1, 3);
        pitrGrid.Controls.Add(btnRelaunchAdmin, 2, 3);
        pitrGrid.Controls.Add(btnExecutePitr, 2, 4);

        grpPhysicalPitrRecovery.Controls.Add(pitrGrid);

        recoveryLayout.Controls.Add(grpPhysicalPitrRecovery, 0, 0);
        tabRecoveryWizard.Controls.Add(recoveryLayout);

        // ============================================================
        // BOTTOM PANEL: Live Console Log
        // ============================================================
        pnlConsoleHeader.BackColor = Color.FromArgb(45, 45, 48);
        pnlConsoleHeader.Dock = DockStyle.Top;
        pnlConsoleHeader.Height = 34;
        pnlConsoleHeader.Name = "pnlConsoleHeader";
        pnlConsoleHeader.Padding = new Padding(10, 4, 10, 4);

        lblConsoleTitle.AutoSize = true;
        lblConsoleTitle.Dock = DockStyle.Left;
        lblConsoleTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblConsoleTitle.ForeColor = Color.Gainsboro;
        lblConsoleTitle.Name = "lblConsoleTitle";
        lblConsoleTitle.Text = "Live Console Log";
        lblConsoleTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblOperationStatus.AutoSize = false;
        lblOperationStatus.Dock = DockStyle.Fill;
        lblOperationStatus.Font = new Font("Segoe UI", 9F);
        lblOperationStatus.ForeColor = Color.LightSkyBlue;
        lblOperationStatus.Name = "lblOperationStatus";
        lblOperationStatus.Padding = new Padding(16, 0, 16, 0);
        lblOperationStatus.Text = "Status: Ready";
        lblOperationStatus.TextAlign = ContentAlignment.MiddleLeft;

        btnClearLog.BackColor = Color.FromArgb(62, 62, 66);
        btnClearLog.Dock = DockStyle.Right;
        btnClearLog.FlatStyle = FlatStyle.Flat;
        btnClearLog.ForeColor = Color.White;
        btnClearLog.Name = "btnClearLog";
        btnClearLog.Text = "Clear Log";
        btnClearLog.UseVisualStyleBackColor = false;
        btnClearLog.Width = 96;

        pnlConsoleHeader.Controls.Add(lblOperationStatus);
        pnlConsoleHeader.Controls.Add(lblConsoleTitle);
        pnlConsoleHeader.Controls.Add(btnClearLog);

        rtbConsole.BackColor = Color.FromArgb(30, 30, 30);
        rtbConsole.BorderStyle = BorderStyle.None;
        rtbConsole.Dock = DockStyle.Fill;
        rtbConsole.Font = new Font("Consolas", 9.5F);
        rtbConsole.ForeColor = Color.LightGreen;
        rtbConsole.Name = "rtbConsole";
        rtbConsole.ReadOnly = true;
        rtbConsole.ScrollBars = RichTextBoxScrollBars.Both;
        rtbConsole.WordWrap = false;

        Controls.Add(splitContainerMain);

        splitContainerMain.Panel1.ResumeLayout(false);
        splitContainerMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
        splitContainerMain.ResumeLayout(false);
        tabControlMain.ResumeLayout(false);
        tabConnectionSetup.ResumeLayout(false);
        tabLiveTraffic.ResumeLayout(false);
        tabBackupHistory.ResumeLayout(false);
        tabRecoveryWizard.ResumeLayout(false);
        grpDbConnection.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        grpPaths.ResumeLayout(false);
        grpWalStatus.ResumeLayout(false);
        grpTrafficActions.ResumeLayout(false);
        grpLiveTelemetry.ResumeLayout(false);
        pnlBackupActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBackupHistory).EndInit();
        grpPhysicalPitrRecovery.ResumeLayout(false);
        pnlConsoleHeader.ResumeLayout(false);
        pnlConsoleHeader.PerformLayout();
        tlpConnectionSetup.ResumeLayout(false);
        dbGrid.ResumeLayout(false);
        dbGrid.PerformLayout();
        pathsGrid.ResumeLayout(false);
        pathsGrid.PerformLayout();
        walGrid.ResumeLayout(false);
        walGrid.PerformLayout();
        trafficLayout.ResumeLayout(false);
        trafficButtons.ResumeLayout(false);
        telemetryGrid.ResumeLayout(false);
        telemetryGrid.PerformLayout();
        recoveryLayout.ResumeLayout(false);
        pitrGrid.ResumeLayout(false);
        pitrGrid.PerformLayout();
        ResumeLayout(false);
    }
}
