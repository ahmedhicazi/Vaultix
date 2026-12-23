using A_Presentation_Layer.Websites;
using B_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Presentation_Layer.Accounts
{
    public partial class frmAddEditAccount : Form
    {
        private static DataTable _dtWebsites =_GetWebistes();

        private int _AccontID = -1;

        private Account _Account;

        private enum enMode { AddNew = 0, Update =1 }

        private enMode _Mode;
        private static DataTable _GetWebistes()
        {
            DataTable dt = Website.GetAllWebsitesIDAndURL();
            DataRow row = dt.NewRow();
            row["WebsiteID"] = -1;
            row["URL"] = "None";

            dt.Rows.InsertAt(row, 0);
            return dt;
        }

        public frmAddEditAccount()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddEditAccount(int AccountID)
        {
            InitializeComponent();
            _AccontID = AccountID;
            _Mode = enMode.Update;
        }
        private void OnWebsiteCreated(object sender, frmAddWebsite.WebsiteEventArgs e)
        {
            ((Form)sender).Close();
            DataRow row = _dtWebsites.NewRow();
            row["WebsiteID"] = e.WebsiteID;
            row["URL"] = e.URL;
            _dtWebsites.Rows.InsertAt(row, 0);
            cmbWebsite.SelectedIndex = 0;
        }

        private void _LoadData()
        {
            if(_Mode == enMode.Update)
            {
                _Account = Account.Find(_AccontID, GlobalData.CurrentUser.UserID, GlobalData.VaultKey);

                if( _Account == null )
                {
                    MessageBox.Show("Cannot Access to this Account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _FillData();
            }
            else
                _Account = new Account(GlobalData.VaultKey);
        }

        private void _FillData()
        {
            txtUsername.Text = _Account.AccountUsername;
            txtPassword.Text = "$$$$$$$$$$$$$$$$$";
            txtNotes.Text = !string.IsNullOrEmpty(_Account.Notes) ? _Account.Notes : string.Empty;

            cmbWebsite.SelectedValue = _Account.WebsiteID;
        }

        private void Save()
        {
            _Account.UserID=GlobalData.CurrentUser.UserID;
            _Account.AccountUsername = txtUsername.Text;
            _Account.WebsiteID = ((int?)cmbWebsite.SelectedValue != -1) ? (int?)cmbWebsite.SelectedValue : null;
            _Account.Password = txtPassword.Text;
            _Account.Notes = txtNotes.Text;

            try
            {

                if (_Account.Save())
                {
                    _Mode = enMode.Update;
                    this.Text = "Update";
                    MessageBox.Show("Account Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Account Saved Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();

                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString(),"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnAddWebsite_Click(object sender, EventArgs e)
        {
            frmAddWebsite frm = new frmAddWebsite();
            frm.WebsiteCreated += OnWebsiteCreated;
            frm.ShowDialog();
        }


        private void _FillURLsInComboBox()
        {   
            cmbWebsite.DataSource = _dtWebsites;
            cmbWebsite.DisplayMember = "URL";
            cmbWebsite.ValueMember = "WebsiteID";
        }

        private void frmAddEditAccount_Load(object sender, EventArgs e)
        {
            _FillURLsInComboBox();
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
