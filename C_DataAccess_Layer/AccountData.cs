using System;
using System.Data;
using System.Data.SqlClient;

namespace C_DataAccess_Layer
{
    public static class AccountData
    {
  
        public static bool FindAccountByID(int AccountID,int UserID, out int? WebsiteID
            , out string AccountUsername, out byte[] EncryptedPassword, out byte[] PasswordNonce, out byte[] PasswordAuthTag
            , out DateTime UpdatedDate, out DateTime CreatedDate, out string Notes)
        {
            WebsiteID = null;
            AccountUsername = string.Empty;
            EncryptedPassword = null;
            PasswordNonce = null;
            PasswordAuthTag = null;
            UpdatedDate = new DateTime();
            CreatedDate = new DateTime();
            Notes = null;

            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"SELECT WebsiteID, AccountUsername,EncryptedPassword, PasswordNonce, PasswordAuthTag,UpdatedDate, CreatedDate, Notes
                                FROM Accounts
                             WHERE AccountID = @AccountID AND UserID = @UserID";

                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", AccountID);
                    cmd.Parameters.AddWithValue("@UserID", UserID);

                    try
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                AccountUsername = reader["AccountUsername"].ToString();
                                EncryptedPassword = (byte[])reader["EncryptedPassword"];
                                PasswordNonce = (byte[])reader["PasswordNonce"];
                                PasswordAuthTag = (byte[])reader["PasswordAuthTag"];
                                UpdatedDate = Convert.ToDateTime(reader["UpdatedDate"]);
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);

                                WebsiteID = !Convert.IsDBNull(reader["WebsiteID"]) ? (int?)reader["WebsiteID"] : null;
                                Notes = !Convert.IsDBNull(reader["Notes"]) ? reader["Notes"].ToString() : null;
                                return true;
                            }
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
            return false;
        }
       
        public static int AddNewAccount(int UserID,int? WebsiteID,string AccountUsername, byte[] EncryptedPassword
            ,byte[] PasswordNonce,byte[] PasswordAuthTag,string Notes)
        {

            using(SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"INSERT INTO Accounts (UserID,WebsiteID,AccountUsername,EncryptedPassword,PasswordNonce,PasswordAuthTag,Notes)
                      VALUES (@UserID,@WebsiteID,@AccountUsername,@EncryptedPassword,@PasswordNonce,@PasswordAuthTag,@Notes);
                     SELECT SCOPE_IDENTITY();";

                using(SqlCommand cmd = new SqlCommand(query, conn)) 
                {
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@AccountUsername", AccountUsername);
                    cmd.Parameters.AddWithValue("@EncryptedPassword", EncryptedPassword);
                    cmd.Parameters.AddWithValue("@PasswordNonce", PasswordNonce);
                    cmd.Parameters.AddWithValue("@PasswordAuthTag", PasswordAuthTag);

                    if (WebsiteID != null)
                        cmd.Parameters.AddWithValue("@WebsiteID", WebsiteID.Value);
                    else
                        cmd.Parameters.AddWithValue("@WebsiteID", DBNull.Value);

                    if (!string.IsNullOrEmpty(Notes))
                        cmd.Parameters.AddWithValue("@Notes", Notes);
                    else
                        cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
                    
                    try
                    {
                        conn.Open();

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch
                    {
                        return -1;
                    }
                }
            }
        }

        public static bool UpdateAccount(int AccountID, int UserID, int? WebsiteID, string AccountUsername, string Notes)
        {
            int rowAffected = 0;

            using(SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"UPDATE [dbo].[Accounts]
                                     SET [WebsiteID] = @WebsiteID
                                   ,[AccountUsername] = @AccountUsername
                                   ,[UpdatedDate] = GETDATE()
                                   ,[Notes] = @Notes
                                  WHERE AccountID = @AccountID AND UserID = @UserID";

                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", AccountID);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@AccountUsername", AccountUsername);

                    if(WebsiteID != null)
                        cmd.Parameters.AddWithValue("@WebsiteID",WebsiteID.Value);
                    else
                        cmd.Parameters.AddWithValue("@WebsiteID", DBNull.Value);

                    if (!string.IsNullOrEmpty(Notes))
                        cmd.Parameters.AddWithValue("@Notes", Notes);
                    else
                        cmd.Parameters.AddWithValue("@Notes", DBNull.Value);

                    try
                    {
                        conn.Open();

                        rowAffected = cmd.ExecuteNonQuery();

                        return rowAffected > 0;
                    }
                    catch
                    {
                        return false;
                    }

                }
            }
        }

        public static bool UpdateAccountPassword(int AccountID,int UserID, byte[] EncryptedPassword, byte[] PasswordNonce,byte[] PasswordAuthTag)
        {
            int rowAffected = 0;
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"UPDATE [dbo].[Accounts]
                              SET [EncryptedPassword] = @EncryptedPassword
                                 ,[PasswordNonce] = @PasswordNonce
                                 ,[PasswordAuthTag] = @PasswordAuthTag
                                 ,[UpdatedDate] = GETDATE()
                             WHERE AccountID = @AccountID AND UserID = @UserID";

                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", AccountID);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@EncryptedPassword", EncryptedPassword);
                    cmd.Parameters.AddWithValue("@PasswordNonce", PasswordNonce);
                    cmd.Parameters.AddWithValue("@PasswordAuthTag", PasswordAuthTag);

                    try
                    {
                        conn.Open();

                        rowAffected = cmd.ExecuteNonQuery();

                        return rowAffected > 0;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public static DataTable GetAllAccountsByUserID(int UserID)
        {
            using(SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"SELECT * FROM vwAccounts WHERE UserID = @UserID;";

                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserID);

                    try
                    {
                        conn.Open();

                        using(SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            return dt;
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
        }

        public static bool DeleteAccount(int AccountID,int UserID)
        {
            int rowAffected = 0;

            using(SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                string query = @"DELETE FROM Accounts WHERE AccountID = @AccountID AND UserID = @UserID";

                using(SqlCommand cmd =new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", AccountID);
                    cmd.Parameters.AddWithValue("@UserID", UserID);

                    try
                    {
                        conn.Open();
                        rowAffected = cmd.ExecuteNonQuery();
                        return rowAffected > 0;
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
