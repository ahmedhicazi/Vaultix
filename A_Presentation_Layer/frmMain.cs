using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using A_Presentation_Layer.Accounts;
namespace A_Presentation_Layer
{
    public partial class frmMain : Form
    {
        private bool isSidebarCollapsed = false;

        private int sidebarExpandedWidth = 240;
        private int sidebarCollapsedWidth = 75;

        private int sidebarAnimationStep = 15;


        private void SidebarAnimationTimer_Tick(object sender, EventArgs e)
        {
            int targetWidth = isSidebarCollapsed ? sidebarCollapsedWidth : sidebarExpandedWidth;

            if (isSidebarCollapsed)
            {
                SideBarPanel.Width -= sidebarAnimationStep;
            }
            else
            {
                SideBarPanel.Width += sidebarAnimationStep;
            }

            if (Math.Abs(SideBarPanel.Width - targetWidth) <= sidebarAnimationStep)
            {
                SideBarPanel.Width = targetWidth;
                UpdateSidebarLayout();
                SidebarAnimationTimer.Stop();
            }
        }


        private void UpdateSidebarLayout()
        {
            if (isSidebarCollapsed)
            {
                // إخفاء شعار واسم البرنامج
                lblAppName.Visible = false;
                LogoPictureBox.Visible = false;

                btnToggleSidebar.Location = new Point(7, 20);

                btnDashboard.Width = 42;
                btnPasswords.Width = 42;
                btnBankCards.Width = 42;
                btnSecureNotes.Width = 42;

                btnPasswordGenerator.Width = 42;
                btnPasswordHealth.Width = 42;
                btnTextEncryption.Width = 42;

                btnProfile.Width = 42;
                btnSettings.Width = 42;

                btnDashboard.Text = "";
                btnPasswords.Text = "";
                btnBankCards.Text = "";
                btnSecureNotes.Text = "";

                btnPasswordGenerator.Text = "";
                btnPasswordHealth.Text = "";
                btnTextEncryption.Text = "";

                btnProfile.Text = "";
                btnSettings.Text = "";

                btnDashboard.ImageAlign = HorizontalAlignment.Center;
                btnPasswords.ImageAlign = HorizontalAlignment.Center;
                btnBankCards.ImageAlign = HorizontalAlignment.Center;
                btnSecureNotes.ImageAlign =     HorizontalAlignment.Center;

                btnPasswordGenerator.ImageAlign =HorizontalAlignment.Center;
                btnPasswordHealth.ImageAlign = HorizontalAlignment.Center;
                btnTextEncryption.ImageAlign = HorizontalAlignment.Center;

                btnProfile.ImageAlign =  HorizontalAlignment.Center;
                btnSettings.ImageAlign = HorizontalAlignment.Center;

                // إزالة إزاحة الأيقونات والنصوص
                btnDashboard.ImageOffset = new Point(0, 0);
                btnPasswords.ImageOffset = new Point(0, 0);
                btnBankCards.ImageOffset = new Point(0, 0);
                btnSecureNotes.ImageOffset = new Point(0, 0);

                btnPasswordGenerator.ImageOffset = new Point(0, 0);
                btnPasswordHealth.ImageOffset = new Point(0, 0);
                btnTextEncryption.ImageOffset = new Point(0, 0);

                btnProfile.ImageOffset = new Point(0, 0);
                btnSettings.ImageOffset = new Point(0, 0);

                btnDashboard.TextOffset = new Point(0, 0);
                btnPasswords.TextOffset = new Point(0, 0);
                btnBankCards.TextOffset = new Point(0, 0);
                btnSecureNotes.TextOffset = new Point(0, 0);

                btnPasswordGenerator.TextOffset = new Point(0, 0);
                btnPasswordHealth.TextOffset = new Point(0, 0);
                btnTextEncryption.TextOffset = new Point(0, 0);

                btnProfile.TextOffset = new Point(0, 0);
                btnSettings.TextOffset = new Point(0, 0);
            }
            else
            {
                lblAppName.Visible = true;
                LogoPictureBox.Visible = true;

                btnToggleSidebar.Location = new Point(182, 26);

                btnDashboard.Width = 210;
                btnPasswords.Width = 210;
                btnBankCards.Width = 210;
                btnSecureNotes.Width = 210;

                btnPasswordGenerator.Width = 210;
                btnPasswordHealth.Width = 210;
                btnTextEncryption.Width = 210;

                btnProfile.Width = 210;
                btnSettings.Width = 210;

                // إعادة النصوص
                btnDashboard.Text = "Dashboard";
                btnPasswords.Text = "Passwords";
                btnBankCards.Text = "Bank Cards";
                btnSecureNotes.Text = "Secure Notes";

                btnPasswordGenerator.Text = "Password Generator";
                btnPasswordHealth.Text = "Password Health";
                btnTextEncryption.Text = "Text Encryption";

                btnProfile.Text = "Profile";
                btnSettings.Text = "Settings";

                // إعادة محاذاة الأيقونات لليسار
                btnDashboard.ImageAlign = HorizontalAlignment.Left;
                btnPasswords.ImageAlign = HorizontalAlignment.Left;
                btnBankCards.ImageAlign = HorizontalAlignment.Left;
                btnSecureNotes.ImageAlign = HorizontalAlignment.Left;

                btnPasswordGenerator.ImageAlign = HorizontalAlignment.Left;
                btnPasswordHealth.ImageAlign = HorizontalAlignment.Left;
                btnTextEncryption.ImageAlign = HorizontalAlignment.Left;

                btnProfile.ImageAlign = HorizontalAlignment.Left;
                btnSettings.ImageAlign = HorizontalAlignment.Left;

                // إعادة إزاحة النصوص كما كانت
                btnDashboard.TextOffset = new Point(10, 0);
                btnPasswords.TextOffset = new Point(10, 0);
                btnBankCards.TextOffset = new Point(10, 0);
                btnSecureNotes.TextOffset = new Point(10, 0);

                btnPasswordGenerator.TextOffset = new Point(10, 0);
                btnPasswordHealth.TextOffset = new Point(10, 0);
                btnTextEncryption.TextOffset = new Point(10, 0);

                btnProfile.TextOffset = new Point(10, 0);
                btnSettings.TextOffset = new Point(10, 0);
            }
        }

        public frmMain()
        {
            InitializeComponent();

        }

        private void _LoadSideBarImages()
        {
            btnDashboard.Image = SidebarImageList.Images[0];
            btnPasswords.Image = SidebarImageList.Images[1];
            btnBankCards.Image = SidebarImageList.Images[2];
            btnSecureNotes.Image = SidebarImageList.Images[3];

            btnPasswordGenerator.Image = SidebarImageList.Images[4];
            btnPasswordHealth.Image = SidebarImageList.Images[5];
            btnTextEncryption.Image = SidebarImageList.Images[6];

            btnProfile.Image = SidebarImageList.Images[7];
            btnSettings.Image = SidebarImageList.Images[8];
        }

        private void _LoadFormIntoPanel(Form frm)
        {
            PageContainerPanel.Controls.Clear();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            PageContainerPanel.Controls.Add(frm);
            frm.Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _LoadSideBarImages();
        }

        private void btnToggleSidebar_Click(object sender, EventArgs e)
        {
            isSidebarCollapsed = !isSidebarCollapsed;

            SidebarAnimationTimer.Start();
        }

        private void btnPasswords_Click(object sender, EventArgs e)
        {
            lblPageTitle.Text = "Accounts";
           
            frmAccountManager frm = new frmAccountManager();

            _LoadFormIntoPanel(frm);
        }
    }
}
