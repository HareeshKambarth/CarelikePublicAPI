using System;
using System.Collections.Generic;
using System.IO;

namespace Carelike.Helper
{
    public static class LogFile
    {
        public static List<ProviderData> _providerData;
        public static List<AnalyticsData> _providerIdList;
        public static void AddException(string methodName, string sExceptionName)
        {
            var filename = string.Format("{0:yyyy-MM-dd}__{1}", DateTime.Now, "LogFile.txt");
            var path = General.ImagePath() + "/Logs/" + filename;
            if (!File.Exists(path))
            {
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine(DateTime.Now + ": Method: " + methodName + ", Exception: " + sExceptionName + Environment.NewLine);
                }
            }
            else
            {
                File.AppendAllText(path, DateTime.Now + ": Method: " + methodName + ", Exception: " + sExceptionName + Environment.NewLine);
            }
        }

        public static void FileLog(string methodName, string sExceptionName)
        {
            var filename = string.Format("{0:yyyy-MM-dd}__{1}", DateTime.Now, "TextLogFile.txt");
            var path = General.ImagePath() + "/Logs/" + filename;
            if (!File.Exists(path))
            {
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine(DateTime.Now + ": Method: " + methodName + ", Exception: " + sExceptionName + Environment.NewLine);
                }
            }
            else
            {
                File.AppendAllText(path, DateTime.Now + ": Method: " + methodName + ", Exception: " + sExceptionName + Environment.NewLine);
            }
        }

        public static void MsFileLog(string methodName, string sExceptionName)
        {
            var filename = string.Format("{0:yyyy-MM-dd}_{1}", DateTime.Now, "MsLogFile.txt");
            var path = General.ImagePath() + "/Logs/" + filename;
            if (!File.Exists(path))
            {
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine(DateTime.Now + ": Message: " + methodName + ", Log For: " + sExceptionName + Environment.NewLine);
                }
            }
            else
            {
                File.AppendAllText(path, DateTime.Now + ": Message: " + methodName + ", Log For: " + sExceptionName + Environment.NewLine);
            }
        }

        public static void PrintLog(string message)
        {
            var filename = string.Format("{0:yyyy-MM-dd}_{1}", DateTime.Now, "ApiLogFile.txt");
            var path = General.ImagePath() + "/Logs/" + filename;
            if (!File.Exists(path))
            {
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine(DateTime.Now + ": Message: " + message + Environment.NewLine);
                }
            }
            else
            {
                File.AppendAllText(path, DateTime.Now + ": Message: " + message + Environment.NewLine);
            }
        }

        public static void PrintXmlOrJsonFile(string message, string type)
        {
            string prefixName = "";
            if (type.ToLower() == "xml")
                prefixName = "XmlOrJsonLogFile.xml";
             else
                prefixName = "XmlOrJsonLogFile.json";

            var filename = string.Format("{0:yyyy-MM-dd}_{1}", DateTime.Now, prefixName);
            var path = General.ImagePath() + "/Logs/" + filename;
            if (!File.Exists(path))
            {
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine(message + Environment.NewLine);
                }
            }
            else
            {
                File.AppendAllText(path, message + Environment.NewLine);
            }
        }
    }
    public class ProviderData
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public string FKAName { get; set; }
        public string IsLegacyPlan { get; set; }
    }

    public class AnalyticsData
    {
        public string ID { get; set; }
        public string ProfileName { get; set; }
        public int ProfileId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

