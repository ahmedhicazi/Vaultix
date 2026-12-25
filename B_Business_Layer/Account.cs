using C_DataAccess_Layer;
using System;
using System.Data;
using System.Text;

namespace B_Business_Layer
{
    public class Account
    {

        private GlobalEnums.enMode _Mode;

        public int AccountID { get; private set; }

        public int UserID { get; set; }

        public int? WebsiteID { get; set; }

        public Website WebsiteInfo { get; }

        private string _Password = string.Empty;

        public string Password
        { 
            private get
            {
                return _Password;
            }

            set
            {
                if (_Password != value)
                {
                    _IsPasswordChanged = true;
                    _Password = value;
                }            
            }
        }

        public string AccountUsername { get; set; }

        private byte[] EncryptedPassword { get;  set; }

        private byte[] PasswordNonce { get;  set; }

        private byte[] PasswordAuthTag { get;  set; }

        public DateTime UpdatedDate { get; }

        public DateTime CreatedDate { get; }

        public string Notes { get; set; }

        private byte[] _VaultKey;

        private bool _IsPasswordChanged = false;

        public Account(byte[] vaultKey)
        {
            if (vaultKey == null)
                throw new ArgumentNullException(nameof(vaultKey));

            if (vaultKey.Length != 32)
                throw new ArgumentException("Vault key must be 32 bytes.", nameof(vaultKey));

            this.AccountID = -1;
            this.UserID = -1;
            this.WebsiteID = null;
            this.AccountUsername = string.Empty;
            this.EncryptedPassword = null;
            this.PasswordNonce = new byte[12];
            this.PasswordAuthTag = new byte[16]; 
            this.UpdatedDate = new DateTime();
            this.CreatedDate = new DateTime();
            this.Notes = string.Empty;

            this._VaultKey = vaultKey ;
            this._Mode = GlobalEnums.enMode.AddNew;
        }

        private Account(int AccountID, int UserID, int? WebsiteID
            , string AccountUsername, byte[] EncryptedPassword, byte[] PasswordNonce, byte[] PasswordAuthTag
            , DateTime UpdatedDate, DateTime CreatedDate, string Notes, byte[] vaultKey)
        {

            if (vaultKey == null)
                throw new ArgumentNullException(nameof(vaultKey));

            if (vaultKey.Length != 32)
                throw new ArgumentException("Vault key must be 32 bytes.", nameof(vaultKey));

            this.AccountID = AccountID;
            this.UserID = UserID;
            this.WebsiteID = WebsiteID;
            this.WebsiteInfo = (WebsiteID != null) ? Website.Find(WebsiteID.Value) : null;
            this.AccountUsername= AccountUsername;
            this.EncryptedPassword = EncryptedPassword;
            this.PasswordNonce = PasswordNonce;
            this.PasswordAuthTag = PasswordAuthTag;
            this.UpdatedDate = UpdatedDate;
            this.CreatedDate = CreatedDate;
            this.Notes = Notes;

            this._VaultKey = vaultKey;
            this._Mode = GlobalEnums.enMode.Update;
        }


        public static Account Find(int AccountID,int UserID, byte[] vaultKey)
        {
            int? WebsiteID;
            string AccountUsername;
            byte[] EncryptedPassword;
            byte[] PasswordNonce;
            byte[] PasswordAuthTag;
            DateTime UpdatedDate;
            DateTime CreatedDate;
            string Notes;
            bool isFound = AccountData.FindAccountByID(AccountID, UserID, out WebsiteID, out AccountUsername, out EncryptedPassword
                , out PasswordNonce, out PasswordAuthTag, out UpdatedDate, out CreatedDate, out Notes);

            if (isFound)
                return new Account(AccountID, UserID, WebsiteID, AccountUsername, EncryptedPassword, PasswordNonce, PasswordAuthTag, UpdatedDate, CreatedDate, Notes, vaultKey);
            return null;
        }

        public static bool DeleteAccount(int AccountID,int UserID)
        {
            return AccountData.DeleteAccount(AccountID, UserID);
        }

        public static DataTable GetAllAccountsByUserID(int UserID)
        {
            return AccountData.GetAllAccountsByUserID(UserID);
        }

        private void _EncryptPassword()
        {
            if (string.IsNullOrEmpty(this.Password))
                throw new ArgumentException("Passowrd cannot be null or empty",nameof(this.Password));

            this.PasswordNonce = clsSecurity.GenerateKey(12);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(this.Password);
            this.EncryptedPassword = clsSecurity.Encrypt_AES_GCM_256(passwordBytes, this._VaultKey, this.PasswordNonce, this.PasswordAuthTag);         
        }

        private string _DecryptPassword()
        {
            byte[] passwordBytes = clsSecurity.Decrypt_AES_GCM_256(this.EncryptedPassword, this._VaultKey, this.PasswordNonce, this.PasswordAuthTag);
            return Encoding.UTF8.GetString(passwordBytes);      
        }

        private bool _AddNew()
        {
            _EncryptPassword();

            this.AccountID = AccountData.AddNewAccount(this.UserID, this.WebsiteID, this.AccountUsername,
                this.EncryptedPassword, this.PasswordNonce, this.PasswordAuthTag, this.Notes);
            _IsPasswordChanged = (this.AccountID != -1) ? false : true;
            return (this.AccountID != -1);
        }

        private bool _UpdatePassword()
        {

            if (_IsPasswordChanged)
            {
                _EncryptPassword();
                bool isUpdated = AccountData.UpdateAccountPassword(this.AccountID, this.UserID, this.EncryptedPassword,
                    this.PasswordNonce, this.PasswordAuthTag);
                if(isUpdated)
                    _IsPasswordChanged = false;
                return isUpdated;
            }
            return true;
        }

        private bool _Update()
        {
            if (!_UpdatePassword())
                return false;

            return AccountData.UpdateAccount(this.AccountID, this.UserID, this.WebsiteID, this.AccountUsername, this.Notes);
        }

        public bool Save()
        {
            switch (this._Mode)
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

        public string GetPassword()
        {
            if (this._Mode == GlobalEnums.enMode.AddNew)
                throw new Exception("Cannot get Password in Add Mode");

           return _DecryptPassword();
        }

    }
}
