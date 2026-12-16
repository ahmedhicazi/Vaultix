namespace A_Presentation_Layer
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.SideBarPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.SideBarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.LogoPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnToggleSidebar = new Guna.UI2.WinForms.Guna2Button();
            this.lblAppName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.LogoPictureBox = new Guna.UI2.WinForms.Guna2PictureBox();
            this.NavigationPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.NavigationFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.btnPasswords = new Guna.UI2.WinForms.Guna2Button();
            this.btnBankCards = new Guna.UI2.WinForms.Guna2Button();
            this.btnSecureNotes = new Guna.UI2.WinForms.Guna2Button();
            this.SecurityToolsPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.SecurityToolsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPasswordGenerator = new Guna.UI2.WinForms.Guna2Button();
            this.btnPasswordHealth = new Guna.UI2.WinForms.Guna2Button();
            this.btnTextEncryption = new Guna.UI2.WinForms.Guna2Button();
            this.BottomPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.BottomFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnProfile = new Guna.UI2.WinForms.Guna2Button();
            this.btnSettings = new Guna.UI2.WinForms.Guna2Button();
            this.SidebarImageList = new System.Windows.Forms.ImageList(this.components);
            this.ContentPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.PageContainerPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.HeaderPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPageTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.SidebarAnimationTimer = new System.Windows.Forms.Timer(this.components);
            this.SideBarPanel.SuspendLayout();
            this.SideBarLayout.SuspendLayout();
            this.LogoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPictureBox)).BeginInit();
            this.NavigationPanel.SuspendLayout();
            this.NavigationFlowPanel.SuspendLayout();
            this.SecurityToolsPanel.SuspendLayout();
            this.SecurityToolsFlowPanel.SuspendLayout();
            this.BottomPanel.SuspendLayout();
            this.BottomFlowPanel.SuspendLayout();
            this.ContentPanel.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // SideBarPanel
            // 
            this.SideBarPanel.Controls.Add(this.SideBarLayout);
            this.SideBarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.SideBarPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.SideBarPanel.Location = new System.Drawing.Point(0, 0);
            this.SideBarPanel.Name = "SideBarPanel";
            this.SideBarPanel.Size = new System.Drawing.Size(240, 753);
            this.SideBarPanel.TabIndex = 0;
            // 
            // SideBarLayout
            // 
            this.SideBarLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.SideBarLayout.ColumnCount = 1;
            this.SideBarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.SideBarLayout.Controls.Add(this.LogoPanel, 0, 0);
            this.SideBarLayout.Controls.Add(this.NavigationPanel, 0, 1);
            this.SideBarLayout.Controls.Add(this.SecurityToolsPanel, 0, 2);
            this.SideBarLayout.Controls.Add(this.BottomPanel, 0, 3);
            this.SideBarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SideBarLayout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.SideBarLayout.Location = new System.Drawing.Point(0, 0);
            this.SideBarLayout.Name = "SideBarLayout";
            this.SideBarLayout.Padding = new System.Windows.Forms.Padding(10);
            this.SideBarLayout.RowCount = 4;
            this.SideBarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.SideBarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.SideBarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.SideBarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.SideBarLayout.Size = new System.Drawing.Size(240, 753);
            this.SideBarLayout.TabIndex = 0;
            // 
            // LogoPanel
            // 
            this.LogoPanel.Controls.Add(this.btnToggleSidebar);
            this.LogoPanel.Controls.Add(this.lblAppName);
            this.LogoPanel.Controls.Add(this.LogoPictureBox);
            this.LogoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogoPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.LogoPanel.Location = new System.Drawing.Point(10, 10);
            this.LogoPanel.Margin = new System.Windows.Forms.Padding(0);
            this.LogoPanel.Name = "LogoPanel";
            this.LogoPanel.Size = new System.Drawing.Size(220, 80);
            this.LogoPanel.TabIndex = 0;
            // 
            // btnToggleSidebar
            // 
            this.btnToggleSidebar.BackColor = System.Drawing.Color.Transparent;
            this.btnToggleSidebar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnToggleSidebar.BorderRadius = 6;
            this.btnToggleSidebar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnToggleSidebar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnToggleSidebar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnToggleSidebar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnToggleSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnToggleSidebar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleSidebar.ForeColor = System.Drawing.Color.Silver;
            this.btnToggleSidebar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnToggleSidebar.ImageSize = new System.Drawing.Size(0, 0);
            this.btnToggleSidebar.Location = new System.Drawing.Point(178, 17);
            this.btnToggleSidebar.Name = "btnToggleSidebar";
            this.btnToggleSidebar.Size = new System.Drawing.Size(40, 40);
            this.btnToggleSidebar.TabIndex = 2;
            this.btnToggleSidebar.Text = "<";
            this.btnToggleSidebar.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.btnToggleSidebar.Click += new System.EventHandler(this.btnToggleSidebar_Click);
            // 
            // lblAppName
            // 
            this.lblAppName.BackColor = System.Drawing.Color.Transparent;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(58, 25);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(59, 25);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "Vaultix";
            // 
            // LogoPictureBox
            // 
            this.LogoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.LogoPictureBox.ImageRotate = 0F;
            this.LogoPictureBox.Location = new System.Drawing.Point(12, 22);
            this.LogoPictureBox.Name = "LogoPictureBox";
            this.LogoPictureBox.Size = new System.Drawing.Size(36, 36);
            this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LogoPictureBox.TabIndex = 0;
            this.LogoPictureBox.TabStop = false;
            // 
            // NavigationPanel
            // 
            this.NavigationPanel.Controls.Add(this.NavigationFlowPanel);
            this.NavigationPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NavigationPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.NavigationPanel.Location = new System.Drawing.Point(10, 90);
            this.NavigationPanel.Margin = new System.Windows.Forms.Padding(0);
            this.NavigationPanel.Name = "NavigationPanel";
            this.NavigationPanel.Size = new System.Drawing.Size(220, 220);
            this.NavigationPanel.TabIndex = 1;
            // 
            // NavigationFlowPanel
            // 
            this.NavigationFlowPanel.Controls.Add(this.btnDashboard);
            this.NavigationFlowPanel.Controls.Add(this.btnPasswords);
            this.NavigationFlowPanel.Controls.Add(this.btnBankCards);
            this.NavigationFlowPanel.Controls.Add(this.btnSecureNotes);
            this.NavigationFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NavigationFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.NavigationFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.NavigationFlowPanel.Margin = new System.Windows.Forms.Padding(0);
            this.NavigationFlowPanel.Name = "NavigationFlowPanel";
            this.NavigationFlowPanel.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.NavigationFlowPanel.Size = new System.Drawing.Size(220, 220);
            this.NavigationFlowPanel.TabIndex = 0;
            this.NavigationFlowPanel.WrapContents = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BorderRadius = 8;
            this.btnDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(41)))), ((int)(((byte)(68)))));
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnDashboard.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDashboard.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnDashboard.ImageSize = new System.Drawing.Size(24, 24);
            this.btnDashboard.Location = new System.Drawing.Point(0, 10);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(210, 42);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // btnPasswords
            // 
            this.btnPasswords.BorderRadius = 8;
            this.btnPasswords.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPasswords.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPasswords.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPasswords.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPasswords.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnPasswords.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPasswords.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnPasswords.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnPasswords.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnPasswords.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPasswords.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnPasswords.ImageSize = new System.Drawing.Size(24, 24);
            this.btnPasswords.Location = new System.Drawing.Point(0, 62);
            this.btnPasswords.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnPasswords.Name = "btnPasswords";
            this.btnPasswords.Size = new System.Drawing.Size(210, 42);
            this.btnPasswords.TabIndex = 1;
            this.btnPasswords.Text = "Passwords";
            this.btnPasswords.TextOffset = new System.Drawing.Point(10, 0);
            this.btnPasswords.Click += new System.EventHandler(this.btnPasswords_Click);
            // 
            // btnBankCards
            // 
            this.btnBankCards.BorderRadius = 8;
            this.btnBankCards.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBankCards.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBankCards.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBankCards.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBankCards.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnBankCards.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBankCards.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnBankCards.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnBankCards.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnBankCards.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBankCards.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnBankCards.ImageSize = new System.Drawing.Size(24, 24);
            this.btnBankCards.Location = new System.Drawing.Point(0, 114);
            this.btnBankCards.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnBankCards.Name = "btnBankCards";
            this.btnBankCards.Size = new System.Drawing.Size(210, 42);
            this.btnBankCards.TabIndex = 2;
            this.btnBankCards.Text = "Bank Cards";
            this.btnBankCards.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // btnSecureNotes
            // 
            this.btnSecureNotes.BorderRadius = 8;
            this.btnSecureNotes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSecureNotes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSecureNotes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSecureNotes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSecureNotes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnSecureNotes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSecureNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnSecureNotes.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnSecureNotes.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnSecureNotes.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSecureNotes.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnSecureNotes.ImageSize = new System.Drawing.Size(24, 24);
            this.btnSecureNotes.Location = new System.Drawing.Point(0, 166);
            this.btnSecureNotes.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnSecureNotes.Name = "btnSecureNotes";
            this.btnSecureNotes.Size = new System.Drawing.Size(210, 42);
            this.btnSecureNotes.TabIndex = 3;
            this.btnSecureNotes.Text = "Secure Notes";
            this.btnSecureNotes.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // SecurityToolsPanel
            // 
            this.SecurityToolsPanel.Controls.Add(this.SecurityToolsFlowPanel);
            this.SecurityToolsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SecurityToolsPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.SecurityToolsPanel.Location = new System.Drawing.Point(10, 310);
            this.SecurityToolsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.SecurityToolsPanel.Name = "SecurityToolsPanel";
            this.SecurityToolsPanel.Size = new System.Drawing.Size(220, 165);
            this.SecurityToolsPanel.TabIndex = 2;
            // 
            // SecurityToolsFlowPanel
            // 
            this.SecurityToolsFlowPanel.Controls.Add(this.btnPasswordGenerator);
            this.SecurityToolsFlowPanel.Controls.Add(this.btnPasswordHealth);
            this.SecurityToolsFlowPanel.Controls.Add(this.btnTextEncryption);
            this.SecurityToolsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SecurityToolsFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.SecurityToolsFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.SecurityToolsFlowPanel.Margin = new System.Windows.Forms.Padding(0);
            this.SecurityToolsFlowPanel.Name = "SecurityToolsFlowPanel";
            this.SecurityToolsFlowPanel.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.SecurityToolsFlowPanel.Size = new System.Drawing.Size(220, 165);
            this.SecurityToolsFlowPanel.TabIndex = 0;
            this.SecurityToolsFlowPanel.WrapContents = false;
            // 
            // btnPasswordGenerator
            // 
            this.btnPasswordGenerator.BorderRadius = 8;
            this.btnPasswordGenerator.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPasswordGenerator.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPasswordGenerator.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPasswordGenerator.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPasswordGenerator.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnPasswordGenerator.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPasswordGenerator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnPasswordGenerator.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnPasswordGenerator.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnPasswordGenerator.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPasswordGenerator.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnPasswordGenerator.ImageSize = new System.Drawing.Size(24, 24);
            this.btnPasswordGenerator.Location = new System.Drawing.Point(0, 10);
            this.btnPasswordGenerator.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnPasswordGenerator.Name = "btnPasswordGenerator";
            this.btnPasswordGenerator.Size = new System.Drawing.Size(210, 42);
            this.btnPasswordGenerator.TabIndex = 4;
            this.btnPasswordGenerator.Text = "Password Generator";
            this.btnPasswordGenerator.TextOffset = new System.Drawing.Point(20, 0);
            // 
            // btnPasswordHealth
            // 
            this.btnPasswordHealth.BorderRadius = 8;
            this.btnPasswordHealth.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPasswordHealth.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPasswordHealth.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPasswordHealth.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPasswordHealth.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnPasswordHealth.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPasswordHealth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnPasswordHealth.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnPasswordHealth.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnPasswordHealth.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPasswordHealth.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnPasswordHealth.ImageSize = new System.Drawing.Size(24, 24);
            this.btnPasswordHealth.Location = new System.Drawing.Point(0, 62);
            this.btnPasswordHealth.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnPasswordHealth.Name = "btnPasswordHealth";
            this.btnPasswordHealth.Size = new System.Drawing.Size(210, 42);
            this.btnPasswordHealth.TabIndex = 5;
            this.btnPasswordHealth.Text = "Password Health";
            this.btnPasswordHealth.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // btnTextEncryption
            // 
            this.btnTextEncryption.BorderRadius = 8;
            this.btnTextEncryption.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTextEncryption.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTextEncryption.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTextEncryption.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTextEncryption.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnTextEncryption.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTextEncryption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnTextEncryption.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnTextEncryption.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnTextEncryption.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTextEncryption.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnTextEncryption.ImageSize = new System.Drawing.Size(24, 24);
            this.btnTextEncryption.Location = new System.Drawing.Point(0, 114);
            this.btnTextEncryption.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnTextEncryption.Name = "btnTextEncryption";
            this.btnTextEncryption.Size = new System.Drawing.Size(210, 42);
            this.btnTextEncryption.TabIndex = 6;
            this.btnTextEncryption.Text = "Text Encryption";
            this.btnTextEncryption.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // BottomPanel
            // 
            this.BottomPanel.Controls.Add(this.BottomFlowPanel);
            this.BottomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BottomPanel.Location = new System.Drawing.Point(10, 475);
            this.BottomPanel.Margin = new System.Windows.Forms.Padding(0);
            this.BottomPanel.Name = "BottomPanel";
            this.BottomPanel.Size = new System.Drawing.Size(220, 268);
            this.BottomPanel.TabIndex = 3;
            // 
            // BottomFlowPanel
            // 
            this.BottomFlowPanel.Controls.Add(this.btnProfile);
            this.BottomFlowPanel.Controls.Add(this.btnSettings);
            this.BottomFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BottomFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.BottomFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.BottomFlowPanel.Margin = new System.Windows.Forms.Padding(0);
            this.BottomFlowPanel.Name = "BottomFlowPanel";
            this.BottomFlowPanel.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.BottomFlowPanel.Size = new System.Drawing.Size(220, 268);
            this.BottomFlowPanel.TabIndex = 0;
            this.BottomFlowPanel.WrapContents = false;
            // 
            // btnProfile
            // 
            this.btnProfile.BorderRadius = 8;
            this.btnProfile.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnProfile.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnProfile.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnProfile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnProfile.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnProfile.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnProfile.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnProfile.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnProfile.ImageSize = new System.Drawing.Size(24, 24);
            this.btnProfile.Location = new System.Drawing.Point(0, 10);
            this.btnProfile.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(210, 42);
            this.btnProfile.TabIndex = 7;
            this.btnProfile.Text = "Profile";
            this.btnProfile.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // btnSettings
            // 
            this.btnSettings.BorderRadius = 8;
            this.btnSettings.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSettings.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSettings.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSettings.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.btnSettings.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(49)))), ((int)(((byte)(79)))));
            this.btnSettings.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnSettings.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSettings.ImageOffset = new System.Drawing.Point(8, 0);
            this.btnSettings.ImageSize = new System.Drawing.Size(24, 24);
            this.btnSettings.Location = new System.Drawing.Point(0, 62);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(210, 42);
            this.btnSettings.TabIndex = 8;
            this.btnSettings.Text = "Settings";
            this.btnSettings.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // SidebarImageList
            // 
            this.SidebarImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("SidebarImageList.ImageStream")));
            this.SidebarImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.SidebarImageList.Images.SetKeyName(0, "layout-dashboard.png");
            this.SidebarImageList.Images.SetKeyName(1, "key-round.png");
            this.SidebarImageList.Images.SetKeyName(2, "credit-card.png");
            this.SidebarImageList.Images.SetKeyName(3, "notebook-pen.png");
            this.SidebarImageList.Images.SetKeyName(4, "wand-sparkles.png");
            this.SidebarImageList.Images.SetKeyName(5, "shield-check (1).png");
            this.SidebarImageList.Images.SetKeyName(6, "lock-keyhole.png");
            this.SidebarImageList.Images.SetKeyName(7, "user-round.png");
            this.SidebarImageList.Images.SetKeyName(8, "settings.png");
            // 
            // ContentPanel
            // 
            this.ContentPanel.Controls.Add(this.PageContainerPanel);
            this.ContentPanel.Controls.Add(this.HeaderPanel);
            this.ContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(32)))));
            this.ContentPanel.Location = new System.Drawing.Point(240, 0);
            this.ContentPanel.Name = "ContentPanel";
            this.ContentPanel.Size = new System.Drawing.Size(1022, 753);
            this.ContentPanel.TabIndex = 1;
            // 
            // PageContainerPanel
            // 
            this.PageContainerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PageContainerPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(32)))));
            this.PageContainerPanel.Location = new System.Drawing.Point(0, 70);
            this.PageContainerPanel.Name = "PageContainerPanel";
            this.PageContainerPanel.Size = new System.Drawing.Size(1022, 683);
            this.PageContainerPanel.TabIndex = 1;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.Controls.Add(this.lblPageTitle);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(32)))));
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1022, 70);
            this.HeaderPanel.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(25, 20);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(143, 39);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // SidebarAnimationTimer
            // 
            this.SidebarAnimationTimer.Interval = 10;
            this.SidebarAnimationTimer.Tick += new System.EventHandler(this.SidebarAnimationTimer_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1262, 753);
            this.Controls.Add(this.ContentPanel);
            this.Controls.Add(this.SideBarPanel);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Vaultix";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.SideBarPanel.ResumeLayout(false);
            this.SideBarLayout.ResumeLayout(false);
            this.LogoPanel.ResumeLayout(false);
            this.LogoPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPictureBox)).EndInit();
            this.NavigationPanel.ResumeLayout(false);
            this.NavigationFlowPanel.ResumeLayout(false);
            this.SecurityToolsPanel.ResumeLayout(false);
            this.SecurityToolsFlowPanel.ResumeLayout(false);
            this.BottomPanel.ResumeLayout(false);
            this.BottomFlowPanel.ResumeLayout(false);
            this.ContentPanel.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.HeaderPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel SideBarPanel;
        private System.Windows.Forms.TableLayoutPanel SideBarLayout;
        private Guna.UI2.WinForms.Guna2Panel LogoPanel;
        private Guna.UI2.WinForms.Guna2PictureBox LogoPictureBox;
        private Guna.UI2.WinForms.Guna2Button btnToggleSidebar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAppName;
        private Guna.UI2.WinForms.Guna2Panel NavigationPanel;
        private System.Windows.Forms.FlowLayoutPanel NavigationFlowPanel;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private Guna.UI2.WinForms.Guna2Button btnPasswords;
        private Guna.UI2.WinForms.Guna2Button btnBankCards;
        private Guna.UI2.WinForms.Guna2Button btnSecureNotes;
        private Guna.UI2.WinForms.Guna2Panel SecurityToolsPanel;
        private System.Windows.Forms.FlowLayoutPanel SecurityToolsFlowPanel;
        private Guna.UI2.WinForms.Guna2Button btnPasswordGenerator;
        private Guna.UI2.WinForms.Guna2Button btnPasswordHealth;
        private Guna.UI2.WinForms.Guna2Button btnTextEncryption;
        private Guna.UI2.WinForms.Guna2Panel BottomPanel;
        private System.Windows.Forms.FlowLayoutPanel BottomFlowPanel;
        private Guna.UI2.WinForms.Guna2Button btnProfile;
        private Guna.UI2.WinForms.Guna2Button btnSettings;
        private System.Windows.Forms.ImageList SidebarImageList;
        private Guna.UI2.WinForms.Guna2Panel ContentPanel;
        private Guna.UI2.WinForms.Guna2Panel PageContainerPanel;
        private Guna.UI2.WinForms.Guna2Panel HeaderPanel;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPageTitle;
        private System.Windows.Forms.Timer SidebarAnimationTimer;
    }
}

