using A_Presentation_Layer.Websites;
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

namespace A_Presentation_Layer.Accounts
{
    public partial class frmAddEditAccount : Form
    {
        public frmAddEditAccount()
        {
            InitializeComponent();
        }

        private void btnAddWebsite_Click(object sender, EventArgs e)
        {
            frmAddWebsite frm = new frmAddWebsite();
            frm.ShowDialog();
        }

        private void _FillURLsInComboBox()
        {
            DataTable dt = Website.GetAllWebsitesIDAndURL();

            DataRow row = dt.NewRow();
            row["WebsiteID"] = -1;
            row["URL"] = "None";

            dt.Rows.InsertAt(row, 0);

            cmbWebsite.DataSource = dt;
            cmbWebsite.DisplayMember = "URL";
            cmbWebsite.ValueMember = "WebsiteID";

        }

        private void frmAddEditAccount_Load(object sender, EventArgs e)
        {
            _FillURLsInComboBox();
        }
    }
}
