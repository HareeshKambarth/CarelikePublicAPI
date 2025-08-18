using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class ApplicationRepository : IDisposable
    {
        readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Get Applications List
        /// <summary>
        /// Get Applications List
        /// </summary>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<ApplicationModel> GetApplicationsList(string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<ApplicationModel> applicationsList = new List<ApplicationModel>();
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    var query = (from m in _db.Tbl_Application
                                 where m.IsDeleted == false
                                 select new { m.AppId, m.AppName, m.Description, m.CreatedDate, m.ModifiedDate, m.IsActive, m.IsDeleted, m.Url, m.DirectLoginUrl, m.Logo }).OrderByDescending(x => x.ModifiedDate).ToList();

                    #region Searching
                    if (!string.IsNullOrEmpty(searchfilter))
                        query = query.Where(e => (!String.IsNullOrEmpty(e.AppName) && e.AppName.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                    #endregion

                    #region Sorting Acs/Desc

                    /*-------ApplicationName-----------*/
                    if (sortOrder == "asc")
                    {
                        if (sortCol == "1")
                        {
                            query = query.OrderBy(e => e.AppName).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "1")
                        {
                            query = query.OrderByDescending(e => e.AppName).ToList();
                        }
                    }
                    #endregion

                    foreach (var applicationData in query)
                    {
                        var appModel = new ApplicationModel();
                        {
                            appModel.AppId = applicationData.AppId;
                            appModel.AppName = applicationData.AppName;
                            appModel.Description = applicationData.Description;
                            appModel.CreatedDate = applicationData.CreatedDate;
                            appModel.ModifiedDate = applicationData.ModifiedDate;
                            appModel.IsActive = applicationData.IsActive;
                            appModel.IsDeleted = applicationData.IsDeleted;
                            appModel.Url = applicationData.Url;
                            appModel.Logo = applicationData.Logo;
                            appModel.DirectLoginUrl = applicationData.DirectLoginUrl;
                            applicationsList.Add(appModel);
                        };
                    }
                }
                return applicationsList;
            }
            catch (Exception e)
            {
                LogFile.AddException("GetApplicationsList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Applications
        /// <summary>
        /// Save Application
        /// </summary>
        /// <param name="applications"></param>
        /// <returns></returns>
        public bool SaveApplication(ApplicationModel applications)
        {
            try
            {
                var aApplicationdata = _db.Tbl_Application.Find(applications.AppId);
                var aApplicationTable = new Tbl_Application();
                if (aApplicationdata == null)
                {
                    aApplicationTable.AppName = applications.AppName;
                    aApplicationTable.Url = applications.Url;
                    aApplicationTable.Description = applications.Description;
                    aApplicationTable.CreatedDate = DateTime.Now;
                    aApplicationTable.ModifiedDate = DateTime.Now;
                    aApplicationTable.IsActive = true;
                    aApplicationTable.IsDeleted = false;
                    aApplicationTable.DirectLoginUrl = applications.DirectLoginUrl;
                    aApplicationTable.Logo = applications.Logo;
                    _db.Tbl_Application.Add(aApplicationTable);
                }
                else
                {
                    aApplicationdata.AppName = applications.AppName;
                    aApplicationdata.Url = applications.Url;
                    aApplicationdata.Description = applications.Description;
                    aApplicationdata.ModifiedDate = DateTime.Now;
                    aApplicationdata.DirectLoginUrl = applications.DirectLoginUrl;
                    aApplicationdata.Logo = applications.Logo;
                    _db.Entry(aApplicationdata).State = EntityState.Modified;
                }
                _db.SaveChanges();

                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("SaveApplication", e.Message);
                return false;
            }
        }
        #endregion

        #region GetApplicationById
        /// <summary>
        /// Get Application By Id
        /// </summary>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public ApplicationModel GetApplicationById(int applicationId)
        {
            try
            {
                var data = (from m in _db.Tbl_Application
                            where m.AppId == applicationId
                            select new
                            {
                                m.AppId,
                                m.AppName,
                                m.Description,
                                m.CreatedDate,
                                m.ModifiedDate,
                                m.IsDeleted,
                                m.IsActive,
                                m.Url,
                                m.DirectLoginUrl,
                                m.Logo
                            }).FirstOrDefault();

                var applicationData = new ApplicationModel();
                {
                    if (data != null)
                    {
                        applicationData.AppId = data.AppId;
                        applicationData.AppName = data.AppName;
                        applicationData.Description = data.Description;
                        applicationData.IsActive = data.IsActive;
                        applicationData.IsDeleted = data.IsDeleted;
                        applicationData.CreatedDate = data.CreatedDate;
                        applicationData.ModifiedDate = data.ModifiedDate;
                        applicationData.Url = data.Url;
                        applicationData.DirectLoginUrl = data.DirectLoginUrl;
                        applicationData.Logo = data.Logo;
                    }
                }
                return applicationData;
            }
            catch (Exception e)
            {
                LogFile.AddException("GetApplicationById", e.Message);
                return null;
            }
        }
        #endregion

        #region Activate/Deactive Application
        /// <summary>
        /// Set Active Deactive Application
        /// </summary>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int applicationId)
        {
            try
            {
                var data = _db.Tbl_Application.Find(applicationId);
                string isactiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive == true)
                {
                    data.IsActive = false;
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.IsActive = true;
                    _db.Entry(data).CurrentValues.SetValues(data);

                }
                _db.SaveChanges();
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Delete Application
        /// <summary>
        /// Delete Application
        /// </summary>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public bool DeleteApplication(int applicationId)
        {
            try
            {
                var applicationData = _db.Tbl_Application.Find(applicationId);
                if (applicationData != null)
                {
                    applicationData.ModifiedDate = DateTime.Now;
                    applicationData.IsDeleted = true;
                    applicationData.IsActive = false;
                    _db.Entry(applicationData).CurrentValues.SetValues(applicationData);
                    _db.SaveChanges();

                    #region Delete Icon
                    try
                    {
                        var fullPath = (General.ImagePath() + applicationData.Logo) ;
                        if (System.IO.File.Exists(fullPath))
                        {
                            System.IO.File.Delete(fullPath);
                        }

                        var ThumbPath = (General.ImagePath() + applicationData.Logo).Replace("/Application/", "/Application/Thumb_");
                        if (System.IO.File.Exists(ThumbPath))
                        {
                            System.IO.File.Delete(ThumbPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Application DeleteApplication", ex.Message);
                    }
                    #endregion

                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("DeleteApplication", e.Message);
                return false;
            }
        }
        #endregion

        #region Delete All Applications
        /// <summary>
        /// Delete All Application
        /// </summary>
        /// <param name="applicationIds"></param>
        /// <returns></returns>
        public bool DeleteAllApplication(string applicationIds)
        {
            try
            {
                foreach (var item in applicationIds.Split(','))
                {
                    var applicationId = Convert.ToInt64(item);
                    var applicationData = _db.Tbl_Application.Find(applicationId);
                    if (applicationData != null)
                    {
                        applicationData.ModifiedDate = DateTime.Now;
                        applicationData.IsDeleted = true;
                        applicationData.IsActive = false;
                        _db.Entry(applicationData).CurrentValues.SetValues(applicationData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("DeleteAllApplication", e.Message);
                return false;
            }
        }
        #endregion

        #region Dispose
        private bool _disposed = false;

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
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