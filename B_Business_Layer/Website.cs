using C_DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B_Business_Layer
{
    public class Website
    {

        private GlobalEnums.enMode _Mode;

        public int WebsiteID { get; private set; }

        public string WebsiteName { get; set; }

        public string URL { get; set; }

        public string IconPath { get; set; }

        public DateTime CreatedDate { get; }

        public Website()
        {
            this.WebsiteID = -1;
            this.WebsiteName = string.Empty;
            this.URL = string.Empty;
            this.IconPath = null;
            this.CreatedDate = DateTime.Now;

            this._Mode = GlobalEnums.enMode.AddNew;
        }

        private Website(int WebsiteID, string WebsiteName, string URL, string IconPath, DateTime CreatedDate)
        {
            this.WebsiteID = WebsiteID;
            this.WebsiteName = WebsiteName;
            this.URL = URL;
            this.IconPath = IconPath;
            this.CreatedDate = CreatedDate;

            this._Mode = GlobalEnums.enMode.Update;
        }

        public static Website Find(int  WebsiteID)
        {
            string WebsiteName = string.Empty, URL = string.Empty, IconPath = null; 
            DateTime CreatedDate = DateTime.Now;

            bool isFound = WebsiteData.FindWebsiteByID(WebsiteID, ref WebsiteName, ref URL, ref IconPath, ref CreatedDate);

            if (isFound)
                return new Website(WebsiteID, WebsiteName, URL, IconPath, CreatedDate);
            return null;
        }

        public static DataTable GetAllWebsites()
        {
            return WebsiteData.GetAllWebsits();
        }

        public static DataTable GetAllWebsitesIDAndURL()
        {
            return WebsiteData.GetAllWebsitesIDAndURL();
        }

        private bool _AddNew()
        {
            this.WebsiteID = WebsiteData.AddNewWebsite(this.WebsiteName,this.URL,this.IconPath);
            return (this.WebsiteID != -1);
        }

        private bool _Update()
        {
            return WebsiteData.UpdateWebsite(this.WebsiteID, this.WebsiteName, this.URL, this.IconPath);
        }

        public bool Save()
        {
            switch(this._Mode)
            {
                case GlobalEnums.enMode.AddNew:
                    if (_AddNew())
                    {
                        this._Mode = GlobalEnums.enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case GlobalEnums.enMode.Update:
                    return _Update();

                default:
                    return false;
            }
        }

    }
}
