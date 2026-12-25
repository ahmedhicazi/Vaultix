using A_Presentation_Layer.Properties;
using B_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace A_Presentation_Layer.Accounts
{
    public partial class frmAccountManager : Form
    {
        private static DataTable _dtAccounts = Account.GetAllAccountsByUserID(GlobalData.CurrentUser.UserID);

        private static bool _isDataLoaded = false;

        private Image LoadWebsiteIcon(string iconPath)
        {
            if (!string.IsNullOrEmpty(iconPath) && File.Exists(iconPath))
            {
                using (Image img = Image.FromFile(iconPath))
                {
                    return new Bitmap(img);
                }
            }

            return new Bitmap(Resources.WebsiteDefaultIcon);
        }

        private void InitializeColumns()
        {
            _dtAccounts.Columns.Add("Password", typeof(string));
            _dtAccounts.Columns.Add("Icon", typeof(Image));
        }

        private void PrepareAccountsData()
        {
            foreach (DataRow row in _dtAccounts.Rows)
            {
                row["Password"] = "••••••••";

                string iconPath = row["IconPath"]?.ToString();

                if (!string.IsNullOrEmpty(iconPath) && File.Exists(iconPath))
                {
                    using (Image img = Image.FromFile(iconPath))
                    {
                        row["Icon"] = new Bitmap(img);
                    }
                }
                else
                {
                    row["Icon"] = new Bitmap(Resources.WebsiteDefaultIcon);
                }
            }
        }

        private void BindAccountsData()
        {
            dgvAccounts.AutoGenerateColumns = false;

            coUsername.DataPropertyName = "AccountUsername";
            coWebsite.DataPropertyName = "WebsiteName";
            coIcon.DataPropertyName = "Icon";
            coPassword.DataPropertyName = "Password";

            dgvAccounts.DataSource = null;
            dgvAccounts.DataSource = _dtAccounts;
        }

        private void LoadAccountsData()
        {
            if (!_isDataLoaded)
            {
                InitializeColumns();
                PrepareAccountsData();

                _isDataLoaded = true;
            }

            BindAccountsData();
        }

        private void AddAccountToDataTable(Account account)
        {
            if (account == null)
            {
                MessageBox.Show("Account Not Found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow row = _dtAccounts.NewRow();

            row["AccountID"] = account.AccountID;
            row["UserID"] = account.UserID;
            row["AccountUsername"] = account.AccountUsername;
            row["Password"] = "••••••••";

            if (account.WebsiteInfo != null)
            {
                row["WebsiteName"] = account.WebsiteInfo.WebsiteName;
                row["IconPath"] = account.WebsiteInfo.IconPath;
                row["Icon"] = LoadWebsiteIcon(account.WebsiteInfo.IconPath);
            }
            else
            {
                row["Icon"] = LoadWebsiteIcon(null);
            }
            _dtAccounts.Rows.Add(row);
        }

        private void OnAccountCreated(int AccountID)
        {
            Account newAccount = Account.Find(AccountID, GlobalData.CurrentUser.UserID, GlobalData.VaultKey);
            AddAccountToDataTable(newAccount);
        }

        public frmAccountManager()
        {
            InitializeComponent();
        }

        private void frmAccountManager_Load(object sender, EventArgs e)
        {
            LoadAccountsData();
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            frmAddEditAccount frm = new frmAddEditAccount();
            frm.OnAccountCreated += OnAccountCreated;
            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
