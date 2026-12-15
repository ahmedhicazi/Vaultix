using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;

namespace C_DataAccess_Layer
{
    public static class UserData
    {

        public static bool FindByUsername(string Username,ref int UserID,ref string Email,
            ref byte[] EncryptedVaultKey, ref byte[] Salt, ref byte[] Nonce, ref byte[] AuthTag,ref DateTime UpdatedDate,ref DateTime CreatedDate)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                string query = @"SELECT * FROM Users WHERE Username = @Username";


                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Username", Username);

                try
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            UserID = Convert.ToInt32(reader["UserID"]);
                            Email = reader["Email"].ToString();
                            EncryptedVaultKey = (byte[])reader["EncryptedVaultKey"];
                            Salt = (byte[])reader["Salt"];
                            Nonce = (byte[])reader["Nonce"];
                            AuthTag = (byte[])reader["AuthTag"];
                            UpdatedDate = Convert.ToDateTime(reader["UpdatedDate"]);
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
                        }
                    }
                }
                catch
                {
                    return false;
                }
            }
            return isFound;
        }

        public static int AddNewUser(string Username, string Email, byte[] EncryptedVaultKey, byte[] Salt, byte[] Nonce, byte[] AuthTag)
        {
            int newID = -1;

            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                string query = @"INSERT INTO [dbo].[Users]
                                  (
                                     [Username],
                                     [Email],
                                     [EncryptedVaultKey],
                                     [Salt],
                                     [Nonce],
                                     [AuthTag]
                                  )
                                  VALUES
                                  (
                                     @Username,
                                     @Email,
                                     @EncryptedVaultKey,
                                     @Salt,
                                     @Nonce,
                                     @AuthTag
                                  );
                                 
                                  SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@EncryptedVaultKey", EncryptedVaultKey);
                cmd.Parameters.AddWithValue("@Salt", Salt);
                cmd.Parameters.AddWithValue("@Nonce",Nonce);
                cmd.Parameters.AddWithValue("@AuthTag", AuthTag);
                
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if(int.TryParse(result.ToString(),out int insertedID))
                    {
                        newID = insertedID;
                    }
                }
                catch
                {
                    return -1;
                }
            }
            return newID;
        }

        public static bool UpdateUser(int UserID, string Username, string Email, string Password)
        {
            int rowsAffected = 0;
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                string query = @"UPDATE Users(Username,Email,Password) set Username = @Username, Email = @Email, Password = @Password WHERE UserID = @UserID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Password", Password);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch
                {
                    return false;
                }
            }
            return rowsAffected > 0;
        }

        public static bool IsUserExistByUsername(string Username)
        {
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("IsUserExistByUsername", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username",Username);

                    try
                    {
                        conn.Open();

                        object isExist = cmd.ExecuteScalar();

                        return (isExist != null && isExist != DBNull.Value);
                    }
                    catch
                    { 
                        return false; 
                    }
                }
            }
        }

    }
}
