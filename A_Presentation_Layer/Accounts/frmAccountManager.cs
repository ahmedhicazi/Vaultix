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
        private void LoadTestData()
        {
            DataTable dt = Account.GetAllAccountsByUserID(GlobalData.CurrentUser.UserID);

            coUsername.DataPropertyName = "AccountUsername";
            coWebsite.DataPropertyName = "WebsiteName";

            dt.Columns.Add("Password", typeof(string));
            dt.Columns.Add("Icon", typeof(Image));

            foreach (DataRow row in dt.Rows)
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
                    row["Icon"] = Resources.WebsiteDefaultIcon;
                }
            }

            coIcon.DataPropertyName = "Icon";

            dgvAccounts.DataSource = dt;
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
