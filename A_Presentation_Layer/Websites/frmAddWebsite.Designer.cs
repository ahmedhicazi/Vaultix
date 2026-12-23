namespace A_Presentation_Layer.Websites
{
    partial class frmAddWebsite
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlWebsite = new System.Windows.Forms.Panel();
            this.btnChooseIcon = new Guna.UI2.WinForms.Guna2Button();
            this.picWebsiteIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            this.txtWebsiteURL = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtWebsiteName = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.pnlWebsite.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWebsiteIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(192, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add Website";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(149)))), ((int)(((byte)(170)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 60);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(191, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Add a website to your vault";
            // 
            // pnlWebsite
            // 
            this.pnlWebsite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(40)))));
            this.pnlWebsite.Controls.Add(this.btnChooseIcon);
            this.pnlWebsite.Controls.Add(this.picWebsiteIcon);
            this.pnlWebsite.Controls.Add(this.txtWebsiteURL);
            this.pnlWebsite.Controls.Add(this.txtWebsiteName);
            this.pnlWebsite.Location = new System.Drawing.Point(15, 105);
            this.pnlWebsite.Name = "pnlWebsite";
            this.pnlWebsite.Size = new System.Drawing.Size(480, 280);
            this.pnlWebsite.TabIndex = 2;
            // 
            // btnChooseIcon
            // 
            this.btnChooseIcon.BorderRadius = 8;
            this.btnChooseIcon.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChooseIcon.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChooseIcon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChooseIcon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChooseIcon.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(69)))));
            this.btnChooseIcon.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChooseIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(252)))));
            this.btnChooseIcon.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(47)))), ((int)(((byte)(91)))));
            this.btnChooseIcon.Location = new System.Drawing.Point(105, 180);
            this.btnChooseIcon.Name = "btnChooseIcon";
            this.btnChooseIcon.Size = new System.Drawing.Size(130, 38);
            this.btnChooseIcon.TabIndex = 4;
            this.btnChooseIcon.Text = "Choose Icon";
            this.btnChooseIcon.Click += new System.EventHandler(this.btnChooseIcon_Click);
            // 
            // picWebsiteIcon
            // 
            this.picWebsiteIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(48)))));
            this.picWebsiteIcon.BorderRadius = 8;
            this.picWebsiteIcon.Image = global::A_Presentation_Layer.Properties.Resources.WebsiteDefaultIcon;
            this.picWebsiteIcon.ImageRotate = 0F;
            this.picWebsiteIcon.Location = new System.Drawing.Point(20, 165);
            this.picWebsiteIcon.Name = "picWebsiteIcon";
            this.picWebsiteIcon.Size = new System.Drawing.Size(65, 65);
            this.picWebsiteIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picWebsiteIcon.TabIndex = 3;
            this.picWebsiteIcon.TabStop = false;
            // 
            // txtWebsiteURL
            // 
            this.txtWebsiteURL.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.txtWebsiteURL.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.txtWebsiteURL.BorderRadius = 8;
            this.txtWebsiteURL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtWebsiteURL.DefaultText = "";
            this.txtWebsiteURL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtWebsiteURL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtWebsiteURL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtWebsiteURL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtWebsiteURL.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(48)))));
            this.txtWebsiteURL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtWebsiteURL.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWebsiteURL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtWebsiteURL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtWebsiteURL.Location = new System.Drawing.Point(20, 90);
            this.txtWebsiteURL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtWebsiteURL.MaxLength = 2048;
            this.txtWebsiteURL.Name = "txtWebsiteURL";
            this.txtWebsiteURL.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtWebsiteURL.PlaceholderText = "Website URL (e.g. https://google.com)";
            this.txtWebsiteURL.SelectedText = "";
            this.txtWebsiteURL.Size = new System.Drawing.Size(440, 42);
            this.txtWebsiteURL.TabIndex = 2;
            this.txtWebsiteURL.Validating += new System.ComponentModel.CancelEventHandler(this.txtWebsiteURL_Validating);
            // 
            // txtWebsiteName
            // 
            this.txtWebsiteName.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.txtWebsiteName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.txtWebsiteName.BorderRadius = 8;
            this.txtWebsiteName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtWebsiteName.DefaultText = "";
            this.txtWebsiteName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtWebsiteName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtWebsiteName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtWebsiteName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtWebsiteName.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(48)))));
            this.txtWebsiteName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtWebsiteName.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWebsiteName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtWebsiteName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtWebsiteName.Location = new System.Drawing.Point(20, 25);
            this.txtWebsiteName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtWebsiteName.MaxLength = 200;
            this.txtWebsiteName.Name = "txtWebsiteName";
            this.txtWebsiteName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtWebsiteName.PlaceholderText = "Website name (e.g. Google)";
            this.txtWebsiteName.SelectedText = "";
            this.txtWebsiteName.Size = new System.Drawing.Size(440, 42);
            this.txtWebsiteName.TabIndex = 1;
            this.txtWebsiteName.Validating += new System.ComponentModel.CancelEventHandler(this.txtWebsiteName_Validating);
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancel.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.Location = new System.Drawing.Point(199, 410);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnCancel.Size = new System.Drawing.Size(115, 42);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 8;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnSave.Location = new System.Drawing.Point(341, 410);
            this.btnSave.Name = "btnSave";
            this.btnSave.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnSave.Size = new System.Drawing.Size(145, 42);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save Website";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmAddWebsite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(511, 477);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlWebsite);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddWebsite";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Website";
            this.Load += new System.EventHandler(this.frmAddWebsite_Load);
            this.pnlWebsite.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picWebsiteIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlWebsite;
        private Guna.UI2.WinForms.Guna2TextBox txtWebsiteURL;
        private Guna.UI2.WinForms.Guna2TextBox txtWebsiteName;
        private Guna.UI2.WinForms.Guna2Button btnChooseIcon;
        private Guna.UI2.WinForms.Guna2PictureBox picWebsiteIcon;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}