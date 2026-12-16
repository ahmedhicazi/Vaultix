using A_Presentation_Layer.Websites;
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
    }
}
