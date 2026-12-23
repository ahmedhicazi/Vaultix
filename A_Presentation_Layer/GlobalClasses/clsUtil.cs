using System;
using System.IO;
using System.Drawing;

namespace A_Presentation_Layer
{
    internal class clsUtil
    {
        public static readonly string VaultixDirectoryName = @"Vaultix";

        private static readonly string _WebsiteIconDirectoryName = @"WebsiteIcons";
        public  static string WebsiteIconsPath
        {
            get
            {
                string localPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(localPath, VaultixDirectoryName, _WebsiteIconDirectoryName);
            }
        }

        public static string GenerateGUID()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }

        public static bool CreateDirectoryIfDoesNotExist(string path)
        {
            if (Directory.Exists(path)) return true;

            try
            {
                Directory.CreateDirectory(path);
                return true;
            }
            catch
            { 
                return false;
            }
        }

        public static string ReplaceFileNameWithGUID(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            string extn = fileInfo.Extension;
            return GenerateGUID() + extn;
        }

        public static string CopyIconToWebsiteIconsDirectory(string sourcePath)
        {
            if (!File.Exists(sourcePath))
                return null;

            if (!CreateDirectoryIfDoesNotExist(WebsiteIconsPath))
                return null;

            try
            {
                using (Image image = Image.FromFile(sourcePath))
                {
                    string newFileName = ReplaceFileNameWithGUID(sourcePath);
                    string destPath = Path.Combine(WebsiteIconsPath, newFileName);

                    File.Copy(sourcePath, destPath);

                    return destPath;
                }
            }
            catch
            {
                return null;
            }
        }

        public static void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);   
        }

    }
}
