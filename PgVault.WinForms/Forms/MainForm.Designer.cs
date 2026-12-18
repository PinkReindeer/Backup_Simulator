#nullable enable
using PgVault.WinForms.UI;

namespace PgVault.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    // Shell & Sidebar
    private Panel pnlSidebar = null!;
    private Panel pnlBrand = null!;
    private IconBox iconBrand = null!;
    private Label lblBrandTitle = null!;
    private TableLayoutPanel tlpNav = null!;
    private RoundedButton btnNavConnection = null!;
    private RoundedButton btnNavTraffic = null!;
    private RoundedButton btnNavBackup = null!;
    private RoundedButton btnNavRecovery = null!;
    private Panel pnlSidebarFooter = null!;
    private IconBox iconSidebarFooter = null!;
    private Label lblSidebarSubtitle = null!;
    private RoundedPanel pnlVersionBadge = null!;
    private Label lblVersionBadge = null!;

    // Right shell: Header, Page Host, Console, Status Bar
    private Panel pnlRightShell = null!;
    private SplitContainer splitContainerMain = null!;
    private Panel pnlPageHeader = null!;
    private IconBox iconPageHeader = null!;
    private Label lblPageTitle = null!;
    private Label lblPageSubtitle = null!;
    private Panel pnlPageHost = null!;

    // 4 Views
    private Panel pnlViewConnection = null!;
    private Panel pnlViewTraffic = null!;
    private Panel pnlViewBackup = null!;
    private Panel pnlViewRecovery = null!;

    // View 1: Connection & Setup
    private TableLayoutPanel tlpConnectionSetup = null!;
    private RoundedPanel cardDbConnection = null!;
    private TableLayoutPanel dbGrid = null!;
    private Label lblHost = null!;
    private TextBox txtHost = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblUser = null!;
    private TextBox txtUser = null!;
    private Label lblPassword = null!;
    private TableLayoutPanel pnlPasswordRow = null!;
    private TextBox txtPassword = null!;
    private RoundedButton btnTogglePassword = null!;
    private Label lblDatabase = null!;
    private TextBox txtDatabase = null!;
    private TableLayoutPanel tlpConnButtons = null!;
    private RoundedButton btnTestConnection = null!;
    private RoundedButton btnCheckWalSettings = null!;

    private RoundedPanel cardPaths = null!;
    private TableLayoutPanel pathsGrid = null!;
    private Label lblPgBinPath = null!;
    private TextBox txtPgBinPath = null!;
    private RoundedButton btnBrowsePgBin = null!;
    private Label lblPgDataPath = null!;
    private TextBox txtPgDataPath = null!;
    private RoundedButton btnBrowsePgData = null!;
    private Label lblBackupRoot = null!;
    private TextBox txtBackupRoot = null!;
    private RoundedButton btnBrowseBackupRoot = null!;
    private Label lblServiceName = null!;
    private TextBox txtServiceName = null!;
    private RoundedPanel pnlPathHintBox = null!;
    private Label lblPathHint = null!;

    private RoundedPanel cardWalStatus = null!;
    private TableLayoutPanel walGrid = null!;
    private Label lblConnectionStatusCaption = null!;
    private RoundedPanel pnlConnectionBadge = null!;
    private Label lblConnectionStatus = null!;
    private Label lblPgVersionCaption = null!;
    private Label lblPgVersion = null!;
    private Label lblWalLevelCaption = null!;
    private Label lblWalLevel = null!;
    private Label lblArchiveModeCaption = null!;
    private Label lblArchiveMode = null!;
    private Label lblArchiveCommandCaption = null!;
    private Label lblArchiveCommand = null!;
    private RoundedPanel pnlWalAdvisory = null!;
    private TextBox txtWalAdvisory = null!;

    // View 2: Live Traffic Simulator
    private TableLayoutPanel trafficLayout = null!;
    private RoundedPanel cardTrafficActions = null!;
    private TableLayoutPanel tlpTrafficButtons = null!;
    private RoundedButton btnInitDemoTable = null!;
    private RoundedButton btnInsert50 = null!;
    private RoundedButton btnRefreshStats = null!;
    private RoundedButton btnSimulateDisaster = null!;
    private RoundedPanel cardLiveTelemetry = null!;
    private TableLayoutPanel tlpKpiRow = null!;
    private Label lblTableStatus = null!;
    private Label lblRowCount = null!;
    private Label lblLastTxnTime = null!;

    // View 3: Backup & History
    private TableLayoutPanel backupLayout = null!;
    private RoundedPanel cardBackupActions = null!;
    private TableLayoutPanel tlpBackupButtons = null!;
    private RoundedButton btnPhysicalFull = null!;
    private RoundedButton btnIncrementalWal = null!;
    private RoundedButton btnRefreshHistory = null!;
    private RoundedPanel cardBackupHistory = null!;
    private DataGridView dgvBackupHistory = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colType = null!;
    private DataGridViewTextBoxColumn colTimestamp = null!;
    private DataGridViewTextBoxColumn colSize = null!;
    private DataGridViewTextBoxColumn colTableRowCountSnapshot = null!;
    private DataGridViewTextBoxColumn colWalSegmentName = null!;
    private DataGridViewTextBoxColumn colParentFullBackupId = null!;
    private DataGridViewTextBoxColumn colFilePath = null!;

    // View 4: Recovery Wizard
    private TableLayoutPanel recoveryLayout = null!;
    private RoundedPanel cardElevation = null!;
    private RoundedPanel pnlElevationBadge = null!;
    private Label lblElevationStatus = null!;
    private RoundedButton btnRelaunchAdmin = null!;
    private RoundedPanel cardPitrRecovery = null!;
    private TableLayoutPanel pitrGrid = null!;
    private ComboBox cmbFullBackups = null!;
    private ComboBox cmbIncrementalWal = null!;
    private DateTimePicker dtpRecoveryTargetTime = null!;
    private CheckBox chkStayOnBackupTimeline = null!;
    private RoundedButton btnExecutePitr = null!;

    // Bottom Console & Status Bar
    private RoundedPanel cardConsole = null!;
    private Panel pnlConsoleHeader = null!;
    private RoundedButton btnClearLog = null!;
    private RoundedPanel pnlConsoleBody = null!;
    private RichTextBox rtbConsole = null!;

    private Panel pnlStatusBar = null!;
    private RoundedPanel pnlStatusDot = null!;
    private Label lblOperationStatus = null!;
    private Label lblStatusRight = null!;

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
        SuspendLayout();

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiPalette.CanvasBg;
        ClientSize = new Size(1240, 820);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F);
        ForeColor = UiPalette.TextPrimary;
        MinimumSize = new Size(1100, 740);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PgVault Simulator";

        BuildSidebar();
        BuildRightShell();

        Controls.Add(pnlRightShell);
        Controls.Add(pnlSidebar);

        ResumeLayout(false);
    }

    private void BuildSidebar()
    {
        pnlSidebar = new Panel
        {
            BackColor = UiPalette.SidebarBg,
            Dock = DockStyle.Left,
            Name = "pnlSidebar",
            Width = 224
        };

        // Brand header
        pnlBrand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            Padding = new Padding(18, 18, 12, 8)
        };
        iconBrand = new IconBox
        {
            IconKind = UiIconKind.Database,
            IconColor = Color.White,
            Location = new Point(18, 22),
            Size = new Size(20, 20)
        };
        lblBrandTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(46, 20),
            Text = "PgVault Simulator"
        };
        pnlBrand.Controls.Add(iconBrand);
        pnlBrand.Controls.Add(lblBrandTitle);

        // Navigation buttons
        tlpNav = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Top,
            Height = 204,
            Padding = new Padding(12, 8, 12, 8),
            RowCount = 4
        };
        for (int i = 0; i < 4; i++)
        {
            tlpNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        }

        btnNavConnection = CreateNavButton("btnNavConnection", "Connection & Setup", UiIconKind.Link);
        btnNavTraffic = CreateNavButton("btnNavTraffic", "Live Traffic Simulator", UiIconKind.Play);
        btnNavBackup = CreateNavButton("btnNavBackup", "Backup & History", UiIconKind.Database);
        btnNavRecovery = CreateNavButton("btnNavRecovery", "Recovery Wizard", UiIconKind.History);

        tlpNav.Controls.Add(btnNavConnection, 0, 0);
        tlpNav.Controls.Add(btnNavTraffic, 0, 1);
        tlpNav.Controls.Add(btnNavBackup, 0, 2);
        tlpNav.Controls.Add(btnNavRecovery, 0, 3);

        // Footer
        pnlSidebarFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 128
        };
        iconSidebarFooter = new IconBox
        {
            IconKind = UiIconKind.Database,
            IconColor = UiPalette.SidebarMuted,
            Location = new Point(95, 6),
            Size = new Size(34, 34)
        };
        lblSidebarSubtitle = new Label
        {
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiPalette.SidebarMuted,
            Location = new Point(12, 44),
            Size = new Size(200, 34),
            Text = "PostgreSQL\nTransaction Sandbox",
            TextAlign = ContentAlignment.TopCenter
        };
        pnlVersionBadge = new RoundedPanel
        {
            BorderColor = Color.Transparent,
            CornerRadius = 10,
            FillColor = UiPalette.SidebarBadgeBg,
            Location = new Point(84, 84),
            Size = new Size(56, 22)
        };
        lblVersionBadge = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = UiPalette.SidebarText,
            Text = "v1.0",
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlVersionBadge.Controls.Add(lblVersionBadge);

        pnlSidebarFooter.Controls.Add(iconSidebarFooter);
        pnlSidebarFooter.Controls.Add(lblSidebarSubtitle);
        pnlSidebarFooter.Controls.Add(pnlVersionBadge);

        pnlSidebar.Controls.Add(pnlSidebarFooter);
        pnlSidebar.Controls.Add(tlpNav);
        pnlSidebar.Controls.Add(pnlBrand);
    }

    private void BuildRightShell()
    {
        pnlRightShell = new Panel
        {
            BackColor = UiPalette.CanvasBg,
            Dock = DockStyle.Fill,
            Name = "pnlRightShell"
        };

        // Status bar
        pnlStatusBar = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Bottom,
            Height = 32,
            Padding = new Padding(16, 0, 16, 0)
        };
        var statusTopBorder = new Panel
        {
            BackColor = UiPalette.Border,
            Dock = DockStyle.Top,
            Height = 1
        };
        pnlStatusDot = new RoundedPanel
        {
            BorderColor = Color.Transparent,
            CornerRadius = 4,
            FillColor = Color.FromArgb(34, 197, 94),
            Location = new Point(16, 12),
            Size = new Size(8, 8)
        };
        lblOperationStatus = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiPalette.TextSecondary,
            Location = new Point(30, 8),
            Name = "lblOperationStatus",
            Text = "Status: Ready"
        };
        lblStatusRight = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Right,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiPalette.TextSecondary,
            Name = "lblStatusRight",
            Text = "PostgreSQL 16  |  Database: pgvault_demo",
            TextAlign = ContentAlignment.MiddleRight,
            Width = 380
        };
        pnlStatusBar.Controls.Add(lblStatusRight);
        pnlStatusBar.Controls.Add(lblOperationStatus);
        pnlStatusBar.Controls.Add(pnlStatusDot);
        pnlStatusBar.Controls.Add(statusTopBorder);

        // Split container (Top: Page Header + Views | Bottom: Live Console Log)
        splitContainerMain = new SplitContainer
        {
            BackColor = UiPalette.CanvasBg,
            Dock = DockStyle.Fill,
            FixedPanel = FixedPanel.Panel2,
            Name = "splitContainerMain",
            Orientation = Orientation.Horizontal,
            Panel1MinSize = 380,
            Panel2MinSize = 140,
            Size = new Size(1016, 788),
            SplitterDistance = 590,
            SplitterWidth = 6
        };
        splitContainerMain.Panel1.BackColor = UiPalette.CanvasBg;
        splitContainerMain.Panel1.Padding = new Padding(20, 14, 20, 6);
        splitContainerMain.Panel2.BackColor = UiPalette.CanvasBg;
        splitContainerMain.Panel2.Padding = new Padding(20, 4, 20, 12);

        // Shared Page Header
        pnlPageHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58
        };
        iconPageHeader = new IconBox
        {
            IconKind = UiIconKind.Link,
            IconColor = UiPalette.Primary,
            Location = new Point(0, 6),
            Size = new Size(28, 28)
        };
        lblPageTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = UiPalette.TextPrimary,
            Location = new Point(36, 2),
            Text = "Connection & Setup",
            UseMnemonic = false
        };
        lblPageSubtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = UiPalette.TextSecondary,
            Location = new Point(38, 32),
            Text = "Configure PostgreSQL connection, backup paths, and verify WAL settings."
        };
        pnlPageHeader.Controls.Add(iconPageHeader);
        pnlPageHeader.Controls.Add(lblPageTitle);
        pnlPageHeader.Controls.Add(lblPageSubtitle);

        pnlPageHost = new Panel
        {
            BackColor = UiPalette.CanvasBg,
            Dock = DockStyle.Fill
        };

        BuildConnectionView();
        BuildTrafficView();
        BuildBackupView();
        BuildRecoveryView();

        pnlPageHost.Controls.Add(pnlViewRecovery);
        pnlPageHost.Controls.Add(pnlViewBackup);
        pnlPageHost.Controls.Add(pnlViewTraffic);
        pnlPageHost.Controls.Add(pnlViewConnection);

        splitContainerMain.Panel1.Controls.Add(pnlPageHost);
        splitContainerMain.Panel1.Controls.Add(pnlPageHeader);

        BuildConsoleCard();
        splitContainerMain.Panel2.Controls.Add(cardConsole);

        pnlRightShell.Controls.Add(splitContainerMain);
        pnlRightShell.Controls.Add(pnlStatusBar);
    }

    private void BuildConnectionView()
    {
        pnlViewConnection = new Panel { Dock = DockStyle.Fill, BackColor = UiPalette.CanvasBg };

        tlpConnectionSetup = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        tlpConnectionSetup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        tlpConnectionSetup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        tlpConnectionSetup.RowStyles.Add(new RowStyle(SizeType.Absolute, 232F));
        tlpConnectionSetup.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Left Card: PostgreSQL Connection
        cardDbConnection = CreateCard(new Padding(0, 0, 8, 8));
        var connHeader = CreateCardHeader("PostgreSQL Connection", UiIconKind.Database);

        dbGrid = new TableLayoutPanel
        {
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            RowCount = 4
        };
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
        dbGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        dbGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblHost = CreateFieldLabel("Host");
        txtHost = CreateInputTextBox("txtHost", "localhost");
        lblPort = CreateFieldLabel("Port");
        var pnlPort = new Panel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Height = 26,
            Margin = new Padding(3, 5, 3, 5)
        };
        numPort = new NumericUpDown();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        numPort.BorderStyle = BorderStyle.FixedSingle;
        numPort.Dock = DockStyle.Fill;
        numPort.Maximum = 65535;
        numPort.Minimum = 1;
        numPort.Name = "numPort";
        numPort.Value = 5432;
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        pnlPort.Controls.Add(numPort);

        lblUser = CreateFieldLabel("Username");
        txtUser = CreateInputTextBox("txtUser", "postgres");
        lblPassword = CreateFieldLabel("Password");

        pnlPasswordRow = new TableLayoutPanel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            ColumnCount = 2,
            Height = 26,
            Margin = new Padding(3, 4, 3, 4),
            RowCount = 1
        };
        pnlPasswordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlPasswordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30F));
        pnlPasswordRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        txtPassword = new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 4, 0),
            Name = "txtPassword",
            PlaceholderText = "(or PGPASSWORD env)",
            UseSystemPasswordChar = true
        };
        btnTogglePassword = new RoundedButton
        {
            CornerRadius = 6,
            Dock = DockStyle.Fill,
            IconKind = UiIconKind.Eye,
            Margin = new Padding(0),
            Name = "btnTogglePassword",
            AccessibleName = "Show or hide password",
            NormalBackColor = UiPalette.SubtleCardBg,
            HoverBackColor = UiPalette.NeutralBadgeBg,
            BorderColor = UiPalette.InputBorder,
            NormalForeColor = UiPalette.TextSecondary
        };
        pnlPasswordRow.Controls.Add(txtPassword, 0, 0);
        pnlPasswordRow.Controls.Add(btnTogglePassword, 1, 0);

        lblDatabase = CreateFieldLabel("Database");
        txtDatabase = CreateInputTextBox("txtDatabase", "pgvault_demo");

        tlpConnButtons = new TableLayoutPanel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            ColumnCount = 2,
            Height = 38,
            Margin = new Padding(0, 8, 0, 0),
            RowCount = 1
        };
        tlpConnButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpConnButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpConnButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        btnTestConnection = CreatePrimaryButton("btnTestConnection", "Test Connection", UiIconKind.Play);
        btnTestConnection.Margin = new Padding(0, 2, 6, 2);

        btnCheckWalSettings = CreateOutlineButton("btnCheckWalSettings", "Check WAL Settings", UiIconKind.Settings);
        btnCheckWalSettings.Margin = new Padding(6, 2, 0, 2);

        tlpConnButtons.Controls.Add(btnTestConnection, 0, 0);
        tlpConnButtons.Controls.Add(btnCheckWalSettings, 1, 0);

        dbGrid.Controls.Add(lblHost, 0, 0);
        dbGrid.Controls.Add(txtHost, 1, 0);
        dbGrid.Controls.Add(lblPort, 2, 0);
        dbGrid.Controls.Add(pnlPort, 3, 0);
        dbGrid.Controls.Add(lblUser, 0, 1);
        dbGrid.Controls.Add(txtUser, 1, 1);
        dbGrid.Controls.Add(lblPassword, 2, 1);
        dbGrid.Controls.Add(pnlPasswordRow, 3, 1);
        dbGrid.Controls.Add(lblDatabase, 0, 2);
        dbGrid.Controls.Add(txtDatabase, 1, 2);
        dbGrid.SetColumnSpan(txtDatabase, 3);
        dbGrid.Controls.Add(tlpConnButtons, 0, 3);
        dbGrid.SetColumnSpan(tlpConnButtons, 4);

        cardDbConnection.Controls.Add(dbGrid);
        cardDbConnection.Controls.Add(connHeader);

        // Right Card: PostgreSQL Backup Paths
        cardPaths = CreateCard(new Padding(8, 0, 0, 8));
        var pathsHeader = CreateCardHeader("PostgreSQL Backup Paths", UiIconKind.Folder);

        pathsGrid = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            RowCount = 5
        };
        pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        pathsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblPgBinPath = CreateFieldLabel("PG Bin Path");
        txtPgBinPath = CreateInputTextBox("txtPgBinPath", @"C:\Program Files\PostgreSQL\16\bin");
        btnBrowsePgBin = CreateBrowseButton("btnBrowsePgBin");

        lblPgDataPath = CreateFieldLabel("PG Data Path");
        txtPgDataPath = CreateInputTextBox("txtPgDataPath", @"C:\Program Files\PostgreSQL\16\data");
        btnBrowsePgData = CreateBrowseButton("btnBrowsePgData");

        lblBackupRoot = CreateFieldLabel("Backup Root");
        lblBackupRoot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        txtBackupRoot = CreateInputTextBox("txtBackupRoot", @"C:\PgVaultBackups");
        btnBrowseBackupRoot = CreateBrowseButton("btnBrowseBackupRoot");

        lblServiceName = CreateFieldLabel("PG Service");
        txtServiceName = CreateInputTextBox("txtServiceName", "postgresql-x64-16");

        pnlPathHintBox = new RoundedPanel
        {
            BorderColor = UiPalette.Border,
            CornerRadius = 8,
            Dock = DockStyle.Fill,
            FillColor = UiPalette.SubtleCardBg,
            Margin = new Padding(0, 6, 0, 0),
            Padding = new Padding(10, 6, 10, 6)
        };
        var iconPathHint = new IconBox
        {
            IconKind = UiIconKind.Info,
            IconColor = UiPalette.Primary,
            Dock = DockStyle.Left,
            Width = 22
        };
        lblPathHint = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.25F),
            ForeColor = UiPalette.TextSecondary,
            Padding = new Padding(6, 0, 0, 0),
            Text = "Subfolders created on backup: full\\, wal_archive\\. Press Enter or leave Backup Root to reload local backup_metadata.json.",
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlPathHintBox.Controls.Add(lblPathHint);
        pnlPathHintBox.Controls.Add(iconPathHint);

        pathsGrid.Controls.Add(lblPgBinPath, 0, 0);
        pathsGrid.Controls.Add(txtPgBinPath, 1, 0);
        pathsGrid.Controls.Add(btnBrowsePgBin, 2, 0);
        pathsGrid.Controls.Add(lblPgDataPath, 0, 1);
        pathsGrid.Controls.Add(txtPgDataPath, 1, 1);
        pathsGrid.Controls.Add(btnBrowsePgData, 2, 1);
        pathsGrid.Controls.Add(lblBackupRoot, 0, 2);
        pathsGrid.Controls.Add(txtBackupRoot, 1, 2);
        pathsGrid.Controls.Add(btnBrowseBackupRoot, 2, 2);
        pathsGrid.Controls.Add(lblServiceName, 0, 3);
        pathsGrid.Controls.Add(txtServiceName, 1, 3);
        pathsGrid.SetColumnSpan(txtServiceName, 2);
        pathsGrid.Controls.Add(pnlPathHintBox, 0, 4);
        pathsGrid.SetColumnSpan(pnlPathHintBox, 3);

        cardPaths.Controls.Add(pathsGrid);
        cardPaths.Controls.Add(pathsHeader);

        // Bottom Card: WAL Diagnostics (Read-Only)
        cardWalStatus = CreateCard(new Padding(0, 6, 0, 0));
        var walHeader = CreateCardHeader("WAL Diagnostics (Read-Only)", UiIconKind.Chart);

        walGrid = new TableLayoutPanel
        {
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            RowCount = 4
        };
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        walGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        walGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblConnectionStatusCaption = CreateBoldCaption("Connection:");
        pnlConnectionBadge = new RoundedPanel
        {
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BorderColor = Color.Transparent,
            CornerRadius = 6,
            FillColor = UiPalette.NeutralBadgeBg,
            Padding = new Padding(8, 2, 8, 2)
        };
        lblConnectionStatus = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = UiPalette.NeutralBadgeText,
            Name = "lblConnectionStatus",
            Text = "Not Tested"
        };
        pnlConnectionBadge.Controls.Add(lblConnectionStatus);

        lblPgVersionCaption = CreateBoldCaption("PostgreSQL:");
        lblPgVersion = new Label
        {
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            ForeColor = UiPalette.TextPrimary,
            Name = "lblPgVersion",
            Text = "—",
            TextAlign = ContentAlignment.MiddleLeft
        };

        lblWalLevelCaption = CreateBoldCaption("wal_level:");
        lblWalLevel = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Name = "lblWalLevel",
            Text = "—"
        };

        lblArchiveModeCaption = CreateBoldCaption("archive_mode:");
        lblArchiveMode = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Name = "lblArchiveMode",
            Text = "—"
        };

        lblArchiveCommandCaption = CreateBoldCaption("archive_command:");
        lblArchiveCommand = new Label
        {
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Name = "lblArchiveCommand",
            Text = "—",
            TextAlign = ContentAlignment.MiddleLeft
        };

        pnlWalAdvisory = new RoundedPanel
        {
            BorderColor = UiPalette.WarningSoftBorder,
            CornerRadius = 8,
            Dock = DockStyle.Fill,
            FillColor = UiPalette.WarningSoftBg,
            Margin = new Padding(0, 6, 0, 0),
            Padding = new Padding(10, 6, 10, 6)
        };
        txtWalAdvisory = new TextBox
        {
            BackColor = UiPalette.WarningSoftBg,
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = UiPalette.WarningText,
            Multiline = true,
            Name = "txtWalAdvisory",
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Text = "WAL Advisory: Run \"Test Connection\" or \"Check WAL Settings\" to inspect active PostgreSQL WAL configuration. PgVault Simulator never modifies postgresql.conf."
        };
        pnlWalAdvisory.Controls.Add(txtWalAdvisory);

        walGrid.Controls.Add(lblConnectionStatusCaption, 0, 0);
        walGrid.Controls.Add(pnlConnectionBadge, 1, 0);
        walGrid.Controls.Add(lblPgVersionCaption, 2, 0);
        walGrid.Controls.Add(lblPgVersion, 3, 0);
        walGrid.Controls.Add(lblWalLevelCaption, 0, 1);
        walGrid.Controls.Add(lblWalLevel, 1, 1);
        walGrid.Controls.Add(lblArchiveModeCaption, 2, 1);
        walGrid.Controls.Add(lblArchiveMode, 3, 1);
        walGrid.Controls.Add(lblArchiveCommandCaption, 0, 2);
        walGrid.Controls.Add(lblArchiveCommand, 1, 2);
        walGrid.SetColumnSpan(lblArchiveCommand, 3);
        walGrid.Controls.Add(pnlWalAdvisory, 0, 3);
        walGrid.SetColumnSpan(pnlWalAdvisory, 4);

        cardWalStatus.Controls.Add(walGrid);
        cardWalStatus.Controls.Add(walHeader);

        tlpConnectionSetup.Controls.Add(cardDbConnection, 0, 0);
        tlpConnectionSetup.Controls.Add(cardPaths, 1, 0);
        tlpConnectionSetup.Controls.Add(cardWalStatus, 0, 1);
        tlpConnectionSetup.SetColumnSpan(cardWalStatus, 2);

        pnlViewConnection.Controls.Add(tlpConnectionSetup);
    }

    private void BuildTrafficView()
    {
        pnlViewTraffic = new Panel { Dock = DockStyle.Fill, BackColor = UiPalette.CanvasBg, Visible = false };

        trafficLayout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        trafficLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        trafficLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Top Action Strip Card
        cardTrafficActions = CreateCard(new Padding(0, 0, 0, 12));
        cardTrafficActions.Padding = new Padding(12, 12, 12, 12);

        tlpTrafficButtons = new TableLayoutPanel
        {
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            RowCount = 1
        };
        for (int i = 0; i < 4; i++)
        {
            tlpTrafficButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }
        tlpTrafficButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        btnInitDemoTable = CreateOutlineButton("btnInitDemoTable", "Init Demo Table", UiIconKind.Database);
        btnInitDemoTable.Margin = new Padding(0, 0, 6, 0);

        btnInsert50 = CreateSolidButton("btnInsert50", "Insert 50 Transactions", UiIconKind.Plus, UiPalette.Success, UiPalette.SuccessHover);
        btnInsert50.Margin = new Padding(6, 0, 6, 0);

        btnRefreshStats = CreateOutlineButton("btnRefreshStats", "Refresh Live Stats", UiIconKind.Chart);
        btnRefreshStats.Margin = new Padding(6, 0, 6, 0);

        btnSimulateDisaster = CreateSolidButton("btnSimulateDisaster", "Simulate Disaster (DROP TABLE)", UiIconKind.Trash, UiPalette.Danger, UiPalette.DangerHover);
        btnSimulateDisaster.Margin = new Padding(6, 0, 0, 0);

        tlpTrafficButtons.Controls.Add(btnInitDemoTable, 0, 0);
        tlpTrafficButtons.Controls.Add(btnInsert50, 1, 0);
        tlpTrafficButtons.Controls.Add(btnRefreshStats, 2, 0);
        tlpTrafficButtons.Controls.Add(btnSimulateDisaster, 3, 0);
        cardTrafficActions.Controls.Add(tlpTrafficButtons);

        // Telemetry Card with 3 KPI Tiles
        cardLiveTelemetry = CreateCard(new Padding(0));
        var telemetryHeader = CreateCardHeader("Live Database Telemetry", UiIconKind.Chart);

        tlpKpiRow = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Top,
            Height = 112,
            Margin = new Padding(0, 8, 0, 0),
            RowCount = 1
        };
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        tlpKpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblTableStatus = new Label
        {
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = UiPalette.TextPrimary,
            Name = "lblTableStatus",
            Text = "Not Checked",
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblRowCount = new Label
        {
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = UiPalette.Primary,
            Name = "lblRowCount",
            Text = "0",
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblLastTxnTime = new Label
        {
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = UiPalette.TextPrimary,
            Name = "lblLastTxnTime",
            Text = "—",
            TextAlign = ContentAlignment.MiddleLeft
        };

        tlpKpiRow.Controls.Add(CreateKpiTile("Table Status", UiIconKind.Database, UiPalette.TextSecondary, lblTableStatus, new Padding(0, 4, 8, 4)), 0, 0);
        tlpKpiRow.Controls.Add(CreateKpiTile("Live Row Count", UiIconKind.Layers, UiPalette.Primary, lblRowCount, new Padding(8, 4, 8, 4)), 1, 0);
        tlpKpiRow.Controls.Add(CreateKpiTile("Last Transaction Time", UiIconKind.Clock, UiPalette.TextSecondary, lblLastTxnTime, new Padding(8, 4, 0, 4)), 2, 0);

        var telemetryHint = new Label
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = UiPalette.TextSecondary,
            Height = 32,
            Padding = new Padding(2, 10, 0, 0),
            Text = "Target table: public.simulated_orders. Insert batches, run a backup, then drop the table to practice PITR recovery."
        };

        cardLiveTelemetry.Controls.Add(telemetryHint);
        cardLiveTelemetry.Controls.Add(tlpKpiRow);
        cardLiveTelemetry.Controls.Add(telemetryHeader);

        trafficLayout.Controls.Add(cardTrafficActions, 0, 0);
        trafficLayout.Controls.Add(cardLiveTelemetry, 0, 1);
        pnlViewTraffic.Controls.Add(trafficLayout);
    }

    private void BuildBackupView()
    {
        pnlViewBackup = new Panel { Dock = DockStyle.Fill, BackColor = UiPalette.CanvasBg, Visible = false };

        backupLayout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        cardBackupActions = CreateCard(new Padding(0, 0, 0, 12));
        cardBackupActions.Padding = new Padding(12, 12, 12, 12);

        tlpBackupButtons = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            RowCount = 1
        };
        tlpBackupButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpBackupButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpBackupButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        tlpBackupButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        btnPhysicalFull = CreatePrimaryButton("btnPhysicalFull", "Run Physical Full Backup", UiIconKind.Database);
        btnPhysicalFull.Margin = new Padding(0, 0, 8, 0);

        btnIncrementalWal = CreateSolidButton("btnIncrementalWal", "Run Incremental WAL Backup", UiIconKind.History, UiPalette.Teal, UiPalette.TealHover);
        btnIncrementalWal.Margin = new Padding(8, 0, 8, 0);

        btnRefreshHistory = CreateOutlineButton("btnRefreshHistory", "Refresh History", UiIconKind.Chart);
        btnRefreshHistory.Margin = new Padding(8, 0, 0, 0);

        tlpBackupButtons.Controls.Add(btnPhysicalFull, 0, 0);
        tlpBackupButtons.Controls.Add(btnIncrementalWal, 1, 0);
        tlpBackupButtons.Controls.Add(btnRefreshHistory, 2, 0);
        cardBackupActions.Controls.Add(tlpBackupButtons);

        // History Card
        cardBackupHistory = CreateCard(new Padding(0));
        var historyHeader = CreateCardHeader("Backup History", UiIconKind.History);

        dgvBackupHistory = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 36,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            Dock = DockStyle.Fill,
            EnableHeadersVisualStyles = false,
            GridColor = UiPalette.Border,
            MultiSelect = false,
            Name = "dgvBackupHistory",
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        dgvBackupHistory.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = UiPalette.SubtleCardBg,
            ForeColor = UiPalette.TextSecondary,
            Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
            Padding = new Padding(8, 0, 8, 0),
            SelectionBackColor = UiPalette.SubtleCardBg,
            SelectionForeColor = UiPalette.TextSecondary
        };
        dgvBackupHistory.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = UiPalette.TextPrimary,
            Font = new Font("Segoe UI", 9F),
            Padding = new Padding(8, 4, 8, 4),
            SelectionBackColor = Color.FromArgb(239, 246, 255),
            SelectionForeColor = Color.FromArgb(30, 58, 138)
        };
        dgvBackupHistory.RowTemplate.Height = 32;

        colId = new DataGridViewTextBoxColumn { FillWeight = 55F, HeaderText = "ID", Name = "Id" };
        colType = new DataGridViewTextBoxColumn { FillWeight = 95F, HeaderText = "Type", Name = "Type" };
        colTimestamp = new DataGridViewTextBoxColumn { FillWeight = 110F, HeaderText = "Timestamp", Name = "Timestamp" };
        colSize = new DataGridViewTextBoxColumn { FillWeight = 95F, HeaderText = "Size", Name = "Size" };
        colTableRowCountSnapshot = new DataGridViewTextBoxColumn { FillWeight = 75F, HeaderText = "Rows", Name = "TableRowCountSnapshot" };
        colWalSegmentName = new DataGridViewTextBoxColumn { FillWeight = 135F, HeaderText = "WAL Segment", Name = "WalSegmentName" };
        colParentFullBackupId = new DataGridViewTextBoxColumn { FillWeight = 75F, HeaderText = "Parent ID", Name = "ParentFullBackupId" };
        colFilePath = new DataGridViewTextBoxColumn { FillWeight = 200F, HeaderText = "Path", Name = "FilePath" };

        dgvBackupHistory.Columns.AddRange(
            colId, colType, colTimestamp, colSize,
            colTableRowCountSnapshot, colWalSegmentName, colParentFullBackupId, colFilePath);

        cardBackupHistory.Controls.Add(dgvBackupHistory);
        cardBackupHistory.Controls.Add(historyHeader);

        backupLayout.Controls.Add(cardBackupActions, 0, 0);
        backupLayout.Controls.Add(cardBackupHistory, 0, 1);
        pnlViewBackup.Controls.Add(backupLayout);
    }

    private void BuildRecoveryView()
    {
        pnlViewRecovery = new Panel { Dock = DockStyle.Fill, BackColor = UiPalette.CanvasBg, Visible = false };

        recoveryLayout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        recoveryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
        recoveryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Top Elevation Status Card
        cardElevation = CreateCard(new Padding(0, 0, 0, 12));
        cardElevation.Padding = new Padding(16, 12, 16, 12);

        var tlpElevation = new TableLayoutPanel
        {
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            RowCount = 1
        };
        tlpElevation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
        tlpElevation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpElevation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpElevation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 225F));
        tlpElevation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var iconShield = new IconBox
        {
            Anchor = AnchorStyles.Left,
            IconKind = UiIconKind.Shield,
            IconColor = UiPalette.Primary,
            Size = new Size(20, 20)
        };
        var lblElevCaption = CreateBoldCaption("Process Elevation:");

        pnlElevationBadge = new RoundedPanel
        {
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BorderColor = Color.Transparent,
            CornerRadius = 6,
            FillColor = UiPalette.NeutralBadgeBg,
            Padding = new Padding(10, 4, 10, 4)
        };
        lblElevationStatus = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
            ForeColor = UiPalette.NeutralBadgeText,
            Name = "lblElevationStatus",
            Text = "Checking..."
        };
        pnlElevationBadge.Controls.Add(lblElevationStatus);

        btnRelaunchAdmin = CreateOutlineButton("btnRelaunchAdmin", "Relaunch as Administrator", UiIconKind.Shield);
        btnRelaunchAdmin.Margin = new Padding(8, 0, 0, 0);

        tlpElevation.Controls.Add(iconShield, 0, 0);
        tlpElevation.Controls.Add(lblElevCaption, 1, 0);
        tlpElevation.Controls.Add(pnlElevationBadge, 2, 0);
        tlpElevation.Controls.Add(btnRelaunchAdmin, 3, 0);
        cardElevation.Controls.Add(tlpElevation);

        // Main PITR Configuration Card
        cardPitrRecovery = CreateCard(new Padding(0));
        var pitrHeader = CreateCardHeader("Physical Point-In-Time Recovery (PITR)", UiIconKind.History);

        pitrGrid = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            RowCount = 4
        };
        pitrGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
        pitrGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        pitrGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblFullBackupSelect = CreateFieldLabel("Base Physical Full Backup");
        cmbFullBackups = new ComboBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Name = "cmbFullBackups"
        };

        var lblIncrementalWalSelect = CreateFieldLabel("Incremental WAL Reference");
        cmbIncrementalWal = new ComboBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Name = "cmbIncrementalWal"
        };

        var lblRecoveryTargetTime = CreateFieldLabel("Recovery Target Time");
        var pnlTargetRow = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 6, 0, 0),
            WrapContents = false
        };
        dtpRecoveryTargetTime = new DateTimePicker
        {
            Checked = false,
            CustomFormat = "yyyy-MM-dd HH:mm:ss",
            Format = DateTimePickerFormat.Custom,
            Name = "dtpRecoveryTargetTime",
            ShowCheckBox = true,
            Width = 230
        };
        var lblTargetHint = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiPalette.TextSecondary,
            Margin = new Padding(12, 6, 0, 0),
            Text = "Unchecked = recover to latest available WAL"
        };
        pnlTargetRow.Controls.Add(dtpRecoveryTargetTime);
        pnlTargetRow.Controls.Add(lblTargetHint);
        chkStayOnBackupTimeline = new CheckBox
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left,
            AutoSize = true,
            Name = "chkStayOnBackupTimeline",
            Text = "Stay on backup's timeline (redo a recovery past an earlier one)"
        };

        // Footer bar docked cleanly at bottom of PITR card
        var tlpPitrFooter = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Bottom,
            Height = 52,
            Margin = new Padding(0),
            Padding = new Padding(0, 4, 0, 0),
            RowCount = 1
        };
        tlpPitrFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPitrFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 225F));
        tlpPitrFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var pnlSafetyNote = new RoundedPanel
        {
            BorderColor = UiPalette.Border,
            CornerRadius = 8,
            Dock = DockStyle.Fill,
            FillColor = UiPalette.SubtleCardBg,
            Margin = new Padding(0, 2, 12, 2),
            Padding = new Padding(10, 4, 10, 4)
        };
        var iconSafety = new IconBox
        {
            Dock = DockStyle.Left,
            IconKind = UiIconKind.Info,
            IconColor = UiPalette.Primary,
            Width = 20
        };
        var lblSafetyNote = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.25F),
            ForeColor = UiPalette.TextSecondary,
            Padding = new Padding(6, 0, 0, 0),
            Text = "Stops & restarts the configured PostgreSQL service. A pre-recovery copy of PG Data Path is saved first, and rolls back automatically on failure.",
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };
        pnlSafetyNote.Controls.Add(lblSafetyNote);
        pnlSafetyNote.Controls.Add(iconSafety);

        btnExecutePitr = CreateSolidButton("btnExecutePitr", "Execute PITR Recovery", UiIconKind.History, UiPalette.Danger, UiPalette.DangerHover);
        btnExecutePitr.Margin = new Padding(0, 2, 0, 2);

        tlpPitrFooter.Controls.Add(pnlSafetyNote, 0, 0);
        tlpPitrFooter.Controls.Add(btnExecutePitr, 1, 0);

        pitrGrid.Controls.Add(lblFullBackupSelect, 0, 0);
        pitrGrid.Controls.Add(cmbFullBackups, 1, 0);
        pitrGrid.Controls.Add(lblIncrementalWalSelect, 0, 1);
        pitrGrid.Controls.Add(cmbIncrementalWal, 1, 1);
        pitrGrid.Controls.Add(lblRecoveryTargetTime, 0, 2);
        pitrGrid.Controls.Add(pnlTargetRow, 1, 2);
        pitrGrid.Controls.Add(chkStayOnBackupTimeline, 1, 3);

        cardPitrRecovery.Controls.Add(pitrGrid);
        cardPitrRecovery.Controls.Add(tlpPitrFooter);
        cardPitrRecovery.Controls.Add(pitrHeader);

        recoveryLayout.Controls.Add(cardElevation, 0, 0);
        recoveryLayout.Controls.Add(cardPitrRecovery, 0, 1);
        pnlViewRecovery.Controls.Add(recoveryLayout);
    }

    private void BuildConsoleCard()
    {
        cardConsole = CreateCard(new Padding(0));
        cardConsole.Padding = new Padding(14, 10, 14, 12);

        pnlConsoleHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 32,
            Padding = new Padding(0, 0, 0, 4)
        };
        var iconConsole = new IconBox
        {
            IconKind = UiIconKind.Terminal,
            IconColor = UiPalette.TextPrimary,
            Location = new Point(0, 4),
            Size = new Size(18, 18)
        };
        var lblConsoleTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiPalette.TextPrimary,
            Location = new Point(24, 4),
            Text = "Live Console Log"
        };
        btnClearLog = CreateOutlineButton("btnClearLog", "Clear Log", UiIconKind.Trash);
        btnClearLog.Dock = DockStyle.Right;
        btnClearLog.Font = new Font("Segoe UI", 8.5F);
        btnClearLog.Width = 104;

        pnlConsoleHeader.Controls.Add(btnClearLog);
        pnlConsoleHeader.Controls.Add(lblConsoleTitle);
        pnlConsoleHeader.Controls.Add(iconConsole);

        pnlConsoleBody = new RoundedPanel
        {
            BorderColor = Color.Transparent,
            CornerRadius = 8,
            Dock = DockStyle.Fill,
            FillColor = UiPalette.ConsoleBg,
            Padding = new Padding(10, 8, 10, 8)
        };
        rtbConsole = new RichTextBox
        {
            BackColor = UiPalette.ConsoleBg,
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9.25F),
            ForeColor = UiPalette.ConsoleText,
            Name = "rtbConsole",
            ReadOnly = true,
            ScrollBars = RichTextBoxScrollBars.Both,
            WordWrap = false
        };
        pnlConsoleBody.Controls.Add(rtbConsole);

        cardConsole.Controls.Add(pnlConsoleBody);
        cardConsole.Controls.Add(pnlConsoleHeader);
    }

    private static RoundedPanel CreateCard(Padding margin) => new()
    {
        BorderColor = UiPalette.Border,
        CornerRadius = 10,
        Dock = DockStyle.Fill,
        FillColor = UiPalette.CardBg,
        Margin = margin,
        Padding = new Padding(16, 12, 16, 14)
    };

    private static Panel CreateCardHeader(string title, UiIconKind icon)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 30 };
        var iconBox = new IconBox
        {
            IconKind = icon,
            IconColor = UiPalette.Primary,
            Location = new Point(0, 2),
            Size = new Size(18, 18)
        };
        var label = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = UiPalette.TextPrimary,
            Location = new Point(24, 1),
            Text = title
        };
        panel.Controls.Add(iconBox);
        panel.Controls.Add(label);
        return panel;
    }

    private static RoundedPanel CreateKpiTile(
        string caption,
        UiIconKind icon,
        Color iconColor,
        Label valueLabel,
        Padding margin)
    {
        var tile = new RoundedPanel
        {
            BorderColor = UiPalette.Border,
            CornerRadius = 10,
            Dock = DockStyle.Fill,
            FillColor = UiPalette.SubtleCardBg,
            Margin = margin,
            Padding = new Padding(16, 14, 16, 14)
        };

        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var iconBox = new IconBox
        {
            Anchor = AnchorStyles.Left,
            IconKind = icon,
            IconColor = iconColor,
            Size = new Size(28, 28)
        };
        var lblCaption = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = UiPalette.TextSecondary,
            Text = caption
        };

        layout.Controls.Add(iconBox, 0, 0);
        layout.SetRowSpan(iconBox, 2);
        layout.Controls.Add(lblCaption, 1, 0);
        layout.Controls.Add(valueLabel, 1, 1);

        tile.Controls.Add(layout);
        return tile;
    }

    private static RoundedButton CreateNavButton(string name, string text, UiIconKind icon) => new()
    {
        AlignLeft = true,
        ActiveBackColor = UiPalette.Primary,
        ActiveForeColor = Color.White,
        BorderColor = Color.Transparent,
        CornerRadius = 8,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
        HoverBackColor = UiPalette.SidebarHover,
        IconKind = icon,
        Margin = new Padding(0, 3, 0, 3),
        Name = name,
        NormalBackColor = UiPalette.SidebarBg,
        NormalForeColor = UiPalette.SidebarText,
        Text = text
    };

    private static RoundedButton CreatePrimaryButton(string name, string text, UiIconKind icon) =>
        CreateSolidButton(name, text, icon, UiPalette.Primary, UiPalette.PrimaryHover);

    private static RoundedButton CreateSolidButton(string name, string text, UiIconKind icon, Color bg, Color hover) => new()
    {
        BorderColor = Color.Transparent,
        CornerRadius = 8,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
        HoverBackColor = hover,
        IconKind = icon,
        Name = name,
        NormalBackColor = bg,
        NormalForeColor = Color.White,
        Text = text
    };

    private static RoundedButton CreateOutlineButton(string name, string text, UiIconKind icon) => new()
    {
        BorderColor = UiPalette.InputBorder,
        CornerRadius = 8,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
        HoverBackColor = Color.FromArgb(241, 245, 249),
        IconKind = icon,
        Name = name,
        NormalBackColor = UiPalette.SubtleCardBg,
        NormalForeColor = UiPalette.TextPrimary,
        Text = text
    };

    private static RoundedButton CreateBrowseButton(string name) => new()
    {
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
        BorderColor = UiPalette.InputBorder,
        CornerRadius = 6,
        Height = 26,
        HoverBackColor = Color.FromArgb(241, 245, 249),
        IconKind = UiIconKind.Folder,
        Margin = new Padding(4, 2, 0, 2),
        Name = name,
        AccessibleName = "Browse for folder",
        NormalBackColor = UiPalette.SubtleCardBg,
        NormalForeColor = UiPalette.TextSecondary
    };

    private static Label CreateFieldLabel(string text) => new()
    {
        Anchor = AnchorStyles.Left,
        AutoSize = true,
        Font = new Font("Segoe UI", 9F),
        ForeColor = UiPalette.TextPrimary,
        Text = text
    };

    private static Label CreateBoldCaption(string text) => new()
    {
        Anchor = AnchorStyles.Left,
        AutoSize = true,
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = UiPalette.TextPrimary,
        Text = text
    };

    private static TextBox CreateInputTextBox(string name, string text) => new()
    {
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
        BorderStyle = BorderStyle.FixedSingle,
        Name = name,
        Text = text
    };
}
