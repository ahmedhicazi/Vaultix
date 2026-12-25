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

namespace A_Presentation_Layer.Login
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtUsername.Text = Properties.Settings.Default.username;
            txtPassword.Text = Properties.Settings.Default.password;
        }

        public void PrintUsernameAndPasswordOnScreen(string username, string password)
        {
            txtUsername.Text = username;
            txtPassword.Text = password;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            byte[] vaultKey;

            User user = User.Login(username, password, out vaultKey);

            if (user != null)
            {
                GlobalData.CurrentUser = user;
                GlobalData.VaultKey = vaultKey;

                frmMain frm = new frmMain();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblCreateAccount_Click(object sender, EventArgs e)
        {
            frmSignUp frm = new frmSignUp(this);
            this.Hide();
            frm.Show();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '●';
        }
    }
}
