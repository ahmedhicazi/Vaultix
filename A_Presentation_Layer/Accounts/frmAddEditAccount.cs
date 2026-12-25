using A_Presentation_Layer.GlobalClasses;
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
        public delegate void AccountCreated(int accountID);

        public event AccountCreated OnAccountCreated;

        protected virtual void RaiseAccountCreatedEvent(int accountID)
        {
            if(_Mode == enMode.AddNew)
            {
                OnAccountCreated?.Invoke(accountID);
            }
        }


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
            txtPassword.Text = _Account.GetPassword();
            txtNotes.Text = !string.IsNullOrEmpty(_Account.Notes) ? _Account.Notes : string.Empty;

            cmbWebsite.SelectedValue = _Account.WebsiteID;
        }

        private void Save()
        {
            if(!clsValidate.IsValidText(txtUsername.Text))
            {
                MessageBox.Show("Username is required!","Wrong",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(clsValidate.IsNullOrEmptyAndHasWhitespace(txtPassword.Text))
            {
                MessageBox.Show("Password is required mustn't to be empty or has whitespces!", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
          
            _Account.UserID=GlobalData.CurrentUser.UserID;
            _Account.AccountUsername = txtUsername.Text;
            _Account.WebsiteID = ((int?)cmbWebsite.SelectedValue != -1) ? (int?)cmbWebsite.SelectedValue : null;
            _Account.Password = txtPassword.Text;
            _Account.Notes = txtNotes.Text;

            try
            {

                if (_Account.Save())
                {
                    RaiseAccountCreatedEvent(_Account.AccountID);
                    _Mode = enMode.Update;
                    this.Text = "Update";
                    MessageBox.Show($"Account Saved Successfully with Id = {_Account.AccountID}", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }


        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtNotes.Focus();
            }
        }

        private void txtNotes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSave.PerformClick();
            }
        }
    }
}
