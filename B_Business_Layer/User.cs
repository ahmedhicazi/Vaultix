using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

using C_DataAccess_Layer;
using Microsoft.SqlServer.Server;
using System.Runtime.CompilerServices;

namespace B_Business_Layer
{
    public class User
    {
        private GlobalEnums.enMode _Mode;

        public int UserID { get; private set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public byte[] EncryptedVaultKey { get; private set; }

        public byte[] Salt { get; private set; }

        public byte[] Nonce { get; private set; }

        public byte[] AuthTag { get; private set; }

        public DateTime UpdatedDate { get; private set; }

        public DateTime CreatedDate { get; }


        public User()
        {
            this.UserID = -1;
            this.Username = string.Empty;
            this.Email = string.Empty;
            this.EncryptedVaultKey = new byte[32];
            this.Salt = new byte[16];
            this.Nonce = new byte[12];
            this.AuthTag = new byte[16];
            this.UpdatedDate = DateTime.Now;
            this.CreatedDate = DateTime.Now;

            this._Mode = GlobalEnums.enMode.AddNew;
        }


        private User(int UserID, string Username, string Email, byte[] EncryptedVaultKey, byte[] Salt, byte[] Nonce, byte[] AuthTag, DateTime UpdatedDate, DateTime CreatedDate)
        {
            this.UserID = UserID;
            this.Username = Username;
            this.Email = Email;
            this.EncryptedVaultKey = EncryptedVaultKey;
            this.Salt = Salt;
            this.Nonce = Nonce;
            this.AuthTag = AuthTag;
            this.UpdatedDate = UpdatedDate;
            this.CreatedDate = CreatedDate;

            _Mode = GlobalEnums.enMode.Update;
        }


        public static User Find(string Username)
        {
            int UserID = -1;
            string Email = string.Empty;
            byte[] EncryptedVaultKey = new byte[32];
            byte[] Salt = new byte[16];
            byte[] Nonce = new byte[12];
            byte[] AuthTag = new byte[16];
            DateTime UpdatedDate = DateTime.Now;
            DateTime CreatedDate = DateTime.Now;

            bool isFound = UserData.FindByUsername(Username, ref UserID, ref Email, ref EncryptedVaultKey, ref Salt, ref Nonce, ref AuthTag, ref UpdatedDate, ref CreatedDate);

            if (isFound)
                return new User(UserID, Username, Email, EncryptedVaultKey, Salt, Nonce, AuthTag, UpdatedDate, CreatedDate);
            return null;
        }

        public static bool IsUserExistByUsername(string Username)
        {
            return UserData.IsUserExistByUsername(Username);
        }

        public static User Login(string Username, string Password, out byte[] vaultKey)
        {
            User user = Find(Username);
            vaultKey = null;

            if (user == null) return null;

            byte[] masterKey = clsSecurity.ComputeArgon2id(Password, user.Salt);

            try
            {
                vaultKey = clsSecurity.Decrypt_AES_GCM_256(user.EncryptedVaultKey, masterKey, user.Nonce, user.AuthTag);
                return user;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (masterKey != null)
                    Array.Clear(masterKey, 0, masterKey.Length);
            }
        }

        public static User CreateUser(string username, string email, string password)
        {

            if(IsUserExistByUsername(username))
            {
                return null;
            }

            User user = new User();

            user.Username = username;
            user.Email = email;

            user.Salt = clsSecurity.GenerateKey(16);

            byte[] masterKey = clsSecurity.ComputeArgon2id(password, user.Salt);

            byte[] vaultKey = clsSecurity.GenerateKey(32);

            user.Nonce = clsSecurity.GenerateKey(12);

            user.EncryptedVaultKey = clsSecurity.Encrypt_AES_GCM_256(vaultKey, masterKey, user.Nonce, user.AuthTag);

           if(user.Save())
                return user;
           return null;
        }


        private bool _AddNew()
        {
            this.UserID = UserData.AddNewUser(this.Username, this.Email, this.EncryptedVaultKey, this.Salt, this.Nonce, this.AuthTag);
            return (this.UserID != -1);
        }

        public bool Save()
        {
            switch(this._Mode)
            {
                case GlobalEnums.enMode.AddNew:
                    if(_AddNew())
                    {
                        _Mode = GlobalEnums.enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                   // case GlobalEnums.enMode.Update:
                   // return _Update();
            }
            return false;
        }


    }
}
