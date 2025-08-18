using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using Carelike.Models;

namespace Carelike.Helper
{
    public static class General
    {
        private static readonly Random Random = new Random();
        public static List<SP_GetProviderRatings_Result> _providerData;
        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcdefghijklmnopqrstuvwxyz-";
            return new string(Enumerable.Repeat(chars, length).Select(s => s[Random.Next(s.Length)]).ToArray());
        }

        public static string ConvertImageToBase64(string imagePath)
        {
            string base64String;
            using (var image = Image.FromFile(imagePath))
            {
                using (var m = new MemoryStream())
                {
                    image.Save(m, image.RawFormat);
                    var imageBytes = m.ToArray();
                    base64String = "data:image/" + Path.GetExtension(imagePath) + ";base64," + Convert.ToBase64String(imageBytes);
                }
            }
            return base64String;
        }

        public static string Sitename()
        {
            //var url = ConfigurationManager.AppSettings["SiteName"];
            var url = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
            return url;
        }

        public static string ImagePath()
        {
            var path = AppDomain.CurrentDomain.BaseDirectory;
            return path;
        }

        public static class RoleId
        {
            public static int SuperAdmin { get { return 1; } }
            public static int Admin { get { return 2; } }
            public static int Company { get { return 5; } }
            public static int Client { get { return 6; } }
            public static int ImporterCompany { get { return 7; } }
        }

        public static int GetRandomNumber(int min, int max)
        {
            var random = new Random();
            return random.Next(min, max);
        }

        private static string FileZillaPath()
        {
            return @"C:\Program Files (x86)\FileZilla Server";
        }

        public static void CreateFtpUser(string userName, string password, int userId)
        {
            try
            {
                var fileZillaPath = FileZillaPath();
                var originalDirectory = new DirectoryInfo(string.Format("{0}Upload", ImagePath()));
                var pathString = Path.Combine(originalDirectory.ToString(), "Ftp");
                var folderPath = string.Format("{0}\\{1}", pathString, userId);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var xmlPath = fileZillaPath + "/FileZilla Server.xml";
                var wr = new StreamWriter(xmlPath, false);
                wr.WriteLine("<FileZillaServer>");
                wr.WriteLine("<Settings>");
                wr.WriteLine("<Item name=\"Admin port\" type=\"numeric\">14147</Item>");
                wr.WriteLine("</Settings>");
                wr.WriteLine("<Groups />");
                wr.WriteLine("Users>");
                wr.WriteLine("<User Name=\"" + userName + "\">");
                wr.WriteLine("<Option Name=\"Pass\">" + password + "</Option>");
                wr.WriteLine("<Option Name=\"Group\"></Option>");
                wr.WriteLine("<Option Name=\"Bypass server userlimit\">0</Option>");
                wr.WriteLine("<Option Name=\"User Limit\">0</Option>");
                wr.WriteLine("<Option Name=\"IP Limit\">0</Option>");
                wr.WriteLine("<Option Name=\"Enabled\">1</Option>");
                wr.WriteLine("<Option Name=\"Comments\">Carelike Ftp User</Option>");
                wr.WriteLine("<Option Name=\"ForceSsl\">0</Option>");
                wr.WriteLine("<IpFilter>");
                wr.WriteLine("<Disallowed />");
                wr.WriteLine("<Allowed />");
                wr.WriteLine("</IpFilter>");
                wr.WriteLine("<Permissions>");
                wr.WriteLine("<Permission Dir=\"" + folderPath + "\">");
                wr.WriteLine("<Option Name=\"FileRead\">1</Option>");
                wr.WriteLine("<Option Name=\"FileWrite\">1</Option>");
                wr.WriteLine("<Option Name=\"FileDelete\">1</Option>");
                wr.WriteLine("<Option Name=\"FileAppend\">1</Option>");
                wr.WriteLine("<Option Name=\"DirCreate\">1</Option>");
                wr.WriteLine("<Option Name=\"DirDelete\">1</Option>");
                wr.WriteLine("<Option Name=\"DirList\">0</Option>");
                wr.WriteLine("<Option Name=\"DirSubdirs\">1</Option>");
                wr.WriteLine("<Option Name=\"IsHome\">1</Option>");
                wr.WriteLine("<Option Name=\"AutoCreate\">0</Option>");
                wr.WriteLine("</Permission>");
                wr.WriteLine("</Permissions>");
                wr.WriteLine("<SpeedLimits DlType=\"0\" DlLimit=\"10\" ServerDlLimitBypass=\"0\" UlType=\"0\" UlLimit=\"10\" ServerUlLimitBypass=\"0\">");
                wr.WriteLine("<Download />");
                wr.WriteLine("<Upload />");
                wr.WriteLine("</SpeedLimits>");
                wr.WriteLine("</User>");
                wr.WriteLine("</Users>");
                wr.WriteLine("</FileZillaServer>");
                wr.Close();
                Process.Start("CMD.exe", "/C \"" + fileZillaPath + "\\FileZilla Server.exe\" /reload-config");
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController CreateFtpUser", ex.Message);
            }
        }

        public static string FormatPhoneNumber(string number)
        {
            string phone = String.Empty;
            if (!String.IsNullOrEmpty(number))
                phone = (number.Length >= 10) ? String.Format("({0}){1}-{2}", number.Substring(0, 3), number.Substring(3, 3), number.Substring(6, 4)) : number;
            return phone;
        }

        public static string FormatAddress(string line1, string line2)
        {
            string address = String.Empty;
            if (!String.IsNullOrEmpty(line1))
                address = line1;
            if (!String.IsNullOrEmpty(line2))
                address += String.Format(", {0}", line2);
            return address;
        }

        public static string FormatCityState(string city, string state, string zip)
        {
            string address = String.Empty;
            if (!(String.IsNullOrEmpty(city)) && !(String.IsNullOrEmpty(state) && String.IsNullOrEmpty(zip)))
                address = String.Format("{0}, {1} {2}", city, state, zip);
            else if ((String.IsNullOrEmpty(city)) && !(String.IsNullOrEmpty(state) && String.IsNullOrEmpty(zip)))
                address = String.Format("{0} {1}", state, zip);
            return address;
        }
    }
}