using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class MailSettingRepository : IDisposable
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Update Mail Settings
        /// <summary>
        /// Update Mail Settings
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool UpdateMailSettings(MailSettingModel model)
        {
            try
            {
                var mailTbl = _db.Tbl_MailSettings.FirstOrDefault(e => e.Id == "1");
                if (mailTbl == null)
                {
                    var appData = new Tbl_MailSettings();
                    {
                        appData.FromName = model.FromName;
                        appData.UserName = model.UserName;
                        appData.Password = model.Password;
                        appData.ServerHost = model.ServerHost;
                        appData.ServerPort = model.ServerPort;
                        appData.SSL = model.Ssl;
                        appData.SRA = model.Sra;
                        _db.Tbl_MailSettings.Add(appData);
                        _db.SaveChanges();
                    }
                }
                else
                {
                    mailTbl.FromName = model.FromName;
                    mailTbl.UserName = model.UserName;
                    mailTbl.Password = model.Password;
                    mailTbl.ServerHost = model.ServerHost;
                    mailTbl.ServerPort = model.ServerPort;
                    mailTbl.SSL = model.Ssl;
                    mailTbl.SRA = model.Sra;
                    _db.Entry(mailTbl).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("MailSettingRepository UpdateMailSettings", e.Message);
                return false;
            }
        }
        #endregion

        #region Dispose
        private bool _disposed;
        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    using (var db = new CarelikeThemeEntities())
                    {
                        db.Dispose();
                    }
                }
            }
            _disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}