using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Carelike.Helper
{
    public static class ConnectionSetting
    {
        public static Dictionary<string, string> AppSettings { get; set; }

        private static ConnectionStringSettings clikeDb;

        static ConnectionSetting()
        {
            //System.Configuration.Configuration config = null;
            //if (System.Web.HttpContext.Current != null)
            //{
            //    config = System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration("~");
            //}
            //else
            //{
            //    config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //}
            //AppSettings = new Dictionary<string, string>();
            //var appSettings = config.GetSection("appSettings") as AppSettingsSection;
            //foreach (var key in appSettings.Settings.AllKeys)
            //{
            //    AppSettings.Add(key, appSettings.Settings[key].Value);
            //}

            clikeDb = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"];
        }

        public static string ClDbContext
        {
            get
            {
                if (clikeDb != null && !string.IsNullOrWhiteSpace(clikeDb.ConnectionString))
                    return clikeDb.ConnectionString;
                else
                    throw new ApplicationException("ScrapperDbContext not found");
            }
        }
    }
}