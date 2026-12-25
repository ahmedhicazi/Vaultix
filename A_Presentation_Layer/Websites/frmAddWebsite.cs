using A_Presentation_Layer.GlobalClasses;
using A_Presentation_Layer.Properties;
using B_Business_Layer;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace A_Presentation_Layer.Websites
{

    public partial class frmAddWebsite : Form
    {
        public class WebsiteEventArgs : EventArgs
        {
            public int WebsiteID { get; }

            public string URL { get; }

            public WebsiteEventArgs(int websiteID, string URL)
            {
                this.WebsiteID = websiteID;
                this.URL = URL;
            }
        }

        public event EventHandler<WebsiteEventArgs> WebsiteCreated;

        protected virtual void OnWebsiteCreated(WebsiteEventArgs e)
        {
            if (_Mode == enMode.Update) return;
            WebsiteCreated?.Invoke(this, e);
        }

        private int _WebsiteID = -1;

        private Website _Website;
        private enum enMode { AddNew = 0, Update = 1 }

        private enMode _Mode = enMode.AddNew;

        private string _SelectedIconPath = null;

        private void _LoadWebsiteData()
        {
            if(_Mode == enMode.Update)
            {
                _Website = Website.Find(_WebsiteID);

                if (_Website != null)
                {
                    _FillWebsiteData();
                    _TitleInUpdateMode();
                }
                else
                {
                    MessageBox.Show($"Website Not Found With ID = {_WebsiteID} !", "Error",
                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            else
                _Website = new Website();

        }

        private void _TitleInUpdateMode()
        {
            this.Text = "Update";
            lblTitle.Text = "Update Website";
            lblSubtitle.Text = "Update a website to your vault";
        }

        private void _FillWebsiteData()
        {
            txtWebsiteName.Text = _Website.WebsiteName;
            txtWebsiteURL.Text = _Website.URL;
            _SelectedIconPath = _Website.IconPath;
            _LoadImage();
        }

        private void _UpdateIcon()
        {
            if (string.IsNullOrEmpty(_SelectedIconPath))
                return;

            if (_Mode == enMode.Update && _Website.IconPath == _SelectedIconPath)
                return;

            string oldPath = _Mode == enMode.Update ? _Website.IconPath : null;

            string newPath = clsUtil.CopyIconToWebsiteIconsDirectory(_SelectedIconPath);

            if (string.IsNullOrEmpty(newPath))
                return;

            _Website.IconPath = newPath;

            if (!string.IsNullOrEmpty(oldPath))
            {
                try
                {
                    clsUtil.DeleteFile(oldPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void _LoadImage()
        {
            if (!string.IsNullOrEmpty(_Website.IconPath))
                picWebsiteIcon.Image = Image.FromFile(_Website.IconPath);
            else
                picWebsiteIcon.Image = Resources.WebsiteDefaultIcon;
        }

        private void Save()
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Feilds are Invalid!","Validation Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Website.WebsiteName = txtWebsiteName.Text;
            _Website.URL = txtWebsiteURL.Text;
            _UpdateIcon();

            if (_Website.Save())
            {
                MessageBox.Show("Website Saved Successfully!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnWebsiteCreated(new WebsiteEventArgs(_Website.WebsiteID, _Website.URL));
                _Mode = enMode.Update;
                _TitleInUpdateMode();
            }
            else
            {
                MessageBox.Show("Website Saved Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }


        }

        public frmAddWebsite()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddWebsite(int websiteID)
        {
            InitializeComponent();
            _WebsiteID = websiteID;
            _Mode = enMode.Update;
            this.Text = "Update";
        }

        private void btnChooseIcon_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Choose Website Icon";

            openFileDialog1.Filter =
                "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.ico";

            openFileDialog1.Multiselect = false;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                _SelectedIconPath = openFileDialog1.FileName;

                picWebsiteIcon.Image = Image.FromFile(_SelectedIconPath);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddWebsite_Load(object sender, EventArgs e)
        {
            _LoadWebsiteData();
        }

        private void txtWebsiteName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !clsValidate.IsValidText(txtWebsiteName.Text);            
        }

        private void txtWebsiteURL_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = clsValidate.IsNullOrEmptyAndHasWhitespace(txtWebsiteURL.Text);         
        }

    }
}
