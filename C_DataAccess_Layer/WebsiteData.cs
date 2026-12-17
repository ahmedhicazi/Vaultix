using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_DataAccess_Layer
{
    public static class WebsiteData
    {

        public static int AddNewWebsite(string WebsiteName,string URL,string IconPath)
        {
            int newId = -1;
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"INSERT INTO Websites(WebsiteName,URL,IconPath) VALUES(@WebsiteName,@URL,@IconPath);
                                SELECT SCOPE_IDENTITY();";

                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@WebsiteName", WebsiteName);
                    cmd.Parameters.AddWithValue("@URL", URL);

                    if (!string.IsNullOrEmpty(IconPath))
                        cmd.Parameters.AddWithValue("@IconPath", IconPath);
                    else
                        cmd.Parameters.AddWithValue("@IconPath",DBNull.Value);

                    try
                    {
                        conn.Open();

                        object result = cmd.ExecuteScalar();

                        newId = Convert.ToInt32(result);
                        return newId;
                    }
                    catch
                    {
                        return newId;
                    }
                }

            }
        }

        public static bool UpdateWebsite(int WebsiteID, string WebsiteName, string URL, string IconPath)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"UPDATE [dbo].[Websites] 
                                         SET [WebsiteName] = @WebsiteName
                                           ,[URL] = @URL
                                           ,[IconPath] = @IconPath
                                          WHERE WebsiteID = @WebsiteID";

                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@WebsiteID", WebsiteID);
                    cmd.Parameters.AddWithValue("@WebsiteName", WebsiteName);
                    cmd.Parameters.AddWithValue("@URL", URL);

                    if(!string.IsNullOrEmpty(IconPath))
                        cmd.Parameters.AddWithValue("@IconPath",IconPath);
                    else
                        cmd.Parameters.AddWithValue("@IconPath",DBNull.Value);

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

        public static bool IsWebsiteExist(string URL)
        {
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"SELECT 1 FROM Websites WHERE URL = @URL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@URL",URL);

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

        public static bool FindWebsiteByID(int WebsiteID,ref string WebsiteName,ref string URL,ref string IconPath,ref DateTime CreatedDate)
        {
            bool isFound = false;
            using(SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"SELECT * FROM Websites WHERE WebsiteID = @WebsiteID";

                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@WebsiteID",WebsiteID);
                   
                    try
                    {
                        conn.Open();

                        using(SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                WebsiteName = reader["WebsiteName"].ToString();
                                URL = reader["URL"].ToString();
                                IconPath = reader["IconPath"] == DBNull.Value ? null : reader["IconPath"].ToString();
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
                                isFound = true; 
                            }
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
            return isFound;
        }

        public static DataTable GetAllWebsits()
        {
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"SELECT * FROM Websites";

                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    try
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if(reader.HasRows)
                            {
                                DataTable dt = new DataTable();
                                dt.Load(reader);
                                return dt;
                            }
                            else
                                return null;
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
        }

        public static DataTable GetAllWebsitesIDAndURL()
        {
            using (SqlConnection conn = new SqlConnection(DataAccessSettings.connectionString))
            {
                const string query = @"SELECT WebsiteID,URL FROM Websites";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                DataTable dt = new DataTable();
                                dt.Load(reader);
                                return dt;
                            }
                            else
                                return null;
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
        }



        //   public static bool UpdateWebsite(string WebsiteName, string URL, string IconPath)

    }
}
