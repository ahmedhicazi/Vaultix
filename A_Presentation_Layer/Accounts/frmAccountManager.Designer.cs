using System.Drawing;
using System.Windows.Forms;

namespace A_Presentation_Layer.Accounts
{
    partial class frmAccountManager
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.plActions = new System.Windows.Forms.Panel();
            this.txtSearchAccountUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAddAccount = new Guna.UI2.WinForms.Guna2Button();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.coIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.coWebsite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coPassword = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coShowPassword = new System.Windows.Forms.DataGridViewButtonColumn();
            this.plActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.SuspendLayout();
            // 
            // plActions
            // 
            this.plActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(32)))));
            this.plActions.Controls.Add(this.txtSearchAccountUsername);
            this.plActions.Controls.Add(this.btnAddAccount);
            this.plActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.plActions.Location = new System.Drawing.Point(0, 0);
            this.plActions.Name = "plActions";
            this.plActions.Size = new System.Drawing.Size(967, 65);
            this.plActions.TabIndex = 0;
            // 
            // txtSearchAccountUsername
            // 
            this.txtSearchAccountUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(48)))));
            this.txtSearchAccountUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.txtSearchAccountUsername.BorderRadius = 8;
            this.txtSearchAccountUsername.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            this.txtSearchAccountUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchAccountUsername.DefaultText = "";
            this.txtSearchAccountUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(48)))));
            this.txtSearchAccountUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchAccountUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchAccountUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchAccountUsername.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(48)))));
            this.txtSearchAccountUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtSearchAccountUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchAccountUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtSearchAccountUsername.Location = new System.Drawing.Point(62, 15);
            this.txtSearchAccountUsername.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtSearchAccountUsername.Name = "txtSearchAccountUsername";
            this.txtSearchAccountUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtSearchAccountUsername.PlaceholderText = "search username";
            this.txtSearchAccountUsername.SelectedText = "";
            this.txtSearchAccountUsername.Size = new System.Drawing.Size(293, 35);
            this.txtSearchAccountUsername.TabIndex = 1;
            // 
            // btnAddAccount
            // 
            this.btnAddAccount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddAccount.BorderRadius = 8;
            this.btnAddAccount.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddAccount.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddAccount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(59)))), ((int)(((byte)(112)))));
            this.btnAddAccount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddAccount.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnAddAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddAccount.ForeColor = System.Drawing.Color.White;
            this.btnAddAccount.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnAddAccount.Location = new System.Drawing.Point(833, 12);
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnAddAccount.Size = new System.Drawing.Size(122, 38);
            this.btnAddAccount.TabIndex = 0;
            this.btnAddAccount.Text = "Add";
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // dgvAccounts
            // 
            // General
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.AllowUserToResizeRows = false;
            this.dgvAccounts.AllowUserToResizeColumns = false;

            this.dgvAccounts.AutoGenerateColumns = false;
            this.dgvAccounts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvAccounts.BackgroundColor =
                Color.FromArgb(8, 13, 32);

            this.dgvAccounts.BorderStyle = BorderStyle.None;
            this.dgvAccounts.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvAccounts.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            this.dgvAccounts.EnableHeadersVisualStyles = false;
            this.dgvAccounts.GridColor =
                Color.FromArgb(30, 41, 59);

            this.dgvAccounts.MultiSelect = false;
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.RowHeadersVisible = false;

            this.dgvAccounts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvAccounts.ScrollBars = ScrollBars.Vertical;


            // Header Style
            this.dgvAccounts.ColumnHeadersHeight = 48;

            this.dgvAccounts.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(13, 21, 40);

            this.dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(165, 180, 252);

            this.dgvAccounts.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 9.5F);

            this.dgvAccounts.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvAccounts.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(12, 0, 5, 0);

            this.dgvAccounts.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(13, 21, 40);


            // Default Cell Style
            this.dgvAccounts.DefaultCellStyle.BackColor =
                Color.FromArgb(17, 27, 48);

            this.dgvAccounts.DefaultCellStyle.ForeColor =
                Color.FromArgb(226, 232, 240);

            this.dgvAccounts.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            this.dgvAccounts.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvAccounts.DefaultCellStyle.Padding =
                new Padding(12, 0, 8, 0);

            this.dgvAccounts.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(37, 43, 80);

            this.dgvAccounts.DefaultCellStyle.SelectionForeColor =
                Color.White;

            this.dgvAccounts.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;


            // Alternating Rows
            this.dgvAccounts.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(13, 21, 40);

            this.dgvAccounts.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(226, 232, 240);


            // Row Settings
            this.dgvAccounts.RowTemplate.Height = 58;

            this.dgvAccounts.RowTemplate.Resizable =
                DataGridViewTriState.False;


            // Columns
            this.dgvAccounts.Columns.AddRange(
                new DataGridViewColumn[]
                {
        this.coIcon,
        this.coWebsite,
        this.coUsername,
        this.coPassword,
        this.coShowPassword
                });


            // Column Alignment
            this.coIcon.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            this.coWebsite.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.coUsername.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.coPassword.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.coShowPassword.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // Column Widths
            this.coIcon.FillWeight = 9;
            this.coWebsite.FillWeight = 24;
            this.coUsername.FillWeight = 27;
            this.coPassword.FillWeight = 25;
            this.coShowPassword.FillWeight = 15;


            // Other
            this.dgvAccounts.Dock = DockStyle.Fill;
            this.dgvAccounts.Location = new Point(0, 65);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.Size = new Size(967, 500);
            this.dgvAccounts.TabIndex = 1;
            // 
            // coIcon
            // 
            this.coIcon.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            this.coIcon.Width = 55;
            this.coIcon.HeaderText = "Ico";
            this.coIcon.MinimumWidth = 6;
            this.coIcon.Name = "coIcon";
            this.coIcon.ReadOnly = true;
            this.coIcon.ImageLayout = DataGridViewImageCellLayout.Zoom;
            // 
            // coWebsite
            // 
            this.coWebsite.FillWeight = 152.5142F;
            this.coWebsite.HeaderText = "Website";
            this.coWebsite.MinimumWidth = 6;
            this.coWebsite.Name = "coWebsite";
            this.coWebsite.ReadOnly = true;
            // 
            // coUsername
            // 
            this.coUsername.FillWeight = 185.32F;
            this.coUsername.HeaderText = "Username";
            this.coUsername.MinimumWidth = 6;
            this.coUsername.Name = "coUsername";
            this.coUsername.ReadOnly = true;
            // 
            // coPassword
            // 
            this.coPassword.FillWeight = 66.6032F;
            this.coPassword.HeaderText = "Password";
            this.coPassword.MinimumWidth = 6;
            this.coPassword.Name = "coPassword";
            this.coPassword.ReadOnly = true;
            // 
            // coShowPassword
            // 
            this.coShowPassword.FillWeight = 66.84492F;
            this.coShowPassword.HeaderText = "Show";
            this.coShowPassword.MinimumWidth = 6;
            this.coShowPassword.Name = "coShowPassword";
            this.coShowPassword.ReadOnly = true;
            // 
            // frmAccountManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 565);
            this.Controls.Add(this.dgvAccounts);
            this.Controls.Add(this.plActions);
            this.Name = "frmAccountManager";
            this.Text = "frmAccountManager";
            this.Load += new System.EventHandler(this.frmAccountManager_Load);
            this.plActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel plActions;
        private Guna.UI2.WinForms.Guna2Button btnAddAccount;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchAccountUsername;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.DataGridViewImageColumn coIcon;
        private System.Windows.Forms.DataGridViewTextBoxColumn coWebsite;
        private System.Windows.Forms.DataGridViewTextBoxColumn coUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn coPassword;
        private System.Windows.Forms.DataGridViewButtonColumn coShowPassword;
    }
}