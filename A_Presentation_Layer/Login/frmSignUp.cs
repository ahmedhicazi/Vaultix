using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using B_Business_Layer;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace A_Presentation_Layer.Login
{
    public partial class frmSignUp : Form
    {
        public frmSignUp()
        {
            InitializeComponent();
        }

        public LoginForm _frmLogin;

        public Action<string, string> CreatedAccount;

        public frmSignUp(LoginForm frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            CreatedAccount += _frmLogin.PrintUsernameAndPasswordOnScreen;
        }

        protected virtual void OnAccountCreated(string username,string password)
        {
            CreatedAccount?.Invoke(username, password);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Field are Invalid!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string email = txtEmail.Text;
            if (User.IsUserExistByUsername(username)) 
            {
                MessageBox.Show("User Already Exits Choose another username!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = User.CreateUser(username, email, password);

            if (user != null)
            {
                MessageBox.Show($"User Created Successfully! with ID {user.UserID}",
                    "Success Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnAccountCreated(username, password);
                this.Close();
                _frmLogin.Show();
            }
            else
                MessageBox.Show($"User Created Faild",
                    "Faild Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ValidateText(object sender, CancelEventArgs e)
        {
           
            Guna.UI2.WinForms.Guna2TextBox textBox = (Guna2TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text) || textBox.Text.Contains(" "))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBox, "Field must not empty or have a white space!");
            }
            else
                errorProvider1.SetError(textBox, null);
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            ValidateText(sender, e);

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Does not Match with Password!");
            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);
        }

        private void llLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            _frmLogin.Show();
        }

        private void frmSignUp_Load(object sender, EventArgs e)
        {
        }

        private void frmSignUp_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.OpenForms["LoginForm"].Show();
        }

        private void txtConfirmPassword_Validated(object sender, EventArgs e)
        {
            MessageBox.Show("this Validate text function");

        }
    }
}
