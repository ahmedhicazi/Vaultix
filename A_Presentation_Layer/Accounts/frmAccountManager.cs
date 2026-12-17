using A_Presentation_Layer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Presentation_Layer.Accounts
{
    public partial class frmAccountManager : Form
    {
        private void LoadTestData()
        {
            dgvAccounts.Rows.Add(
                Resources.WebsiteDefaultIcon,
                "Google",
                "ahmed@gmail.com",
                "••••••••",
                "Show"
            );

            dgvAccounts.Rows.Add(
                Resources.WebsiteDefaultIcon,
                "GitHub",
                "ahmed123",
                "••••••••",
                "Show"
            );

            dgvAccounts.Rows.Add(
                Resources.WebsiteDefaultIcon,
                "Discord",
                "ahmed01",
                "••••••••",
                "Show"
            );
        }
        public frmAccountManager()
        {
            InitializeComponent();
        }

        private void frmAccountManager_Load(object sender, EventArgs e)
        {
            LoadTestData();
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            frmAddEditAccount frm = new frmAddEditAccount();
            frm.ShowDialog();
        }
    }
}
