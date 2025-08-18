using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Carelike.Models.AdminModel;
using System.Data.Entity;
using Carelike.Helper;


namespace Carelike.Models.Repository
{
    public class ContentTagRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        int _loginUser = Convert.ToInt32(HttpContext.Current.Session["UserId"]);

        #region Content Tag Listing
        /// <summary>
        /// Content Tag Listing
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ContentTagModel> GetContentTagList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<ContentTagModel> modelData = new List<ContentTagModel>();

                var myQuery = (from m in _db.ContentTagMasters
                    where m.IsDeleted == false
                    select new
                    {
                        ContentTagId = m.ContentTagId,
                        ContentTagName = m.ContentTagName,
                        ContentTagDesc = m.ContentTagDesc,
                        IsActive = m.IsActive,
                        CreatedBy = m.CreatedBy,
                        CreatedDate = m.CreatedDate,
                    }).OrderByDescending(x => x.ContentTagName).ToList();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    myQuery = myQuery.Where(e => (!String.IsNullOrEmpty(e.ContentTagName) && e.ContentTagName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.ContentTagDesc.ToString()) && e.ContentTagDesc.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.IsActive.ToString()) && e.IsActive.ToString().ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc

                /*------- First Name-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderBy(e => e.ContentTagName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.ContentTagName).ToList();
                    }
                }

                /*-------  Last Name -----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderBy(e => e.ContentTagDesc).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.ContentTagDesc).ToList();
                    }
                }


                /*-------Active-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderBy(e => e.IsActive).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.IsActive).ToList();
                    }
                }
                #endregion

                foreach (var data in myQuery)
                {
                    var customerData = new ContentTagModel();
                    {
                        customerData.ContentTagId = data.ContentTagId;
                        customerData.ContentTagName = data.ContentTagName;
                        customerData.ContentTagDesc = data.ContentTagDesc;
                        customerData.IsActive = data.IsActive;
                        customerData.CreatedBy = data.CreatedBy;
                        customerData.CreatedDate = data.CreatedDate;
                        modelData.Add(customerData);
                    }
                }
                return modelData;
            }
            catch (Exception e)
            {
                LogFile.AddException("ContentTagRepository GetContentTagList", e.Message);
                return null;
            }
        }

        #endregion

        #region Add/Edit ContentTag
        /// <summary>
        /// Add Edit Content Tag
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool AddEditContentTag(ContentTagModel obj)
        {
            try
            {
                var findRecord = _db.ContentTagMasters.Find(obj.ContentTagId);
                var tblObj = new ContentTagMaster();
                if (findRecord == null)
                {
                    tblObj.ContentTagName = obj.ContentTagName.Trim();
                    tblObj.ContentTagDesc = obj.ContentTagDesc;
                    tblObj.CreatedBy = _loginUser;
                    tblObj.CreatedDate = DateTime.Now;
                    tblObj.IsActive = true;
                    tblObj.IsDeleted = false;
                    _db.ContentTagMasters.Add(tblObj);
                }
                else
                {
                    _db.Entry(findRecord).State = EntityState.Modified;
                    findRecord.ContentTagName = obj.ContentTagName.Trim();
                    findRecord.ContentTagDesc = obj.ContentTagDesc;
                    findRecord.ModifiedBy = _loginUser;
                    findRecord.ModifiedDate = DateTime.Now;
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ContentTagRepository AddEditContentTag", e.Message);
                return false;
            }
        }
        #endregion

        #region Activate/Deactive Content Tag
        /// <summary>
        /// Active Deactive Content Tag
        /// </summary>
        /// <param name="contentTagId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int contentTagId)
        {
            try
            {
                var findRecord = _db.ContentTagMasters.Find(contentTagId);
                var isActiveMsg = (Convert.ToBoolean(findRecord.IsActive) ? "deactivated" : "activated");
                if (Convert.ToBoolean(findRecord.IsActive))
                {
                    findRecord.IsActive = false;
                    _db.Entry(findRecord).CurrentValues.SetValues(findRecord);
                }
                else
                {
                    findRecord.IsActive = true;
                    _db.Entry(findRecord).CurrentValues.SetValues(findRecord);
                }
                _db.SaveChanges();
                return isActiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("ContentTagRepository SetActiveDeactive", e.Message);
                return "";
            }
        }
        #endregion

        #region Delete Content Tag
        /// <summary>
        /// Delete Content Tag
        /// </summary>
        /// <param name="contentTagId"></param>
        /// <returns></returns>
        public bool DeleteContentTag(int contentTagId)
        {
            try
            {
                var findRecord = _db.ContentTagMasters.Find(contentTagId);
                if (findRecord != null)
                {
                    findRecord.ModifiedBy = _loginUser;
                    findRecord.IsDeleted = true;
                    findRecord.DeletedDate = DateTime.Now;
                    _db.Entry(findRecord).CurrentValues.SetValues(findRecord);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ContentTagRepository DeleteContentTag", e.Message);
                return false;
            }
        }

        #endregion

        #region Delete All ContentTag
        /// <summary>
        /// Delete All ContentTag
        /// </summary>
        /// <param name="contentTagId"></param>
        /// <returns></returns>
        public bool DeleteAllContentTag(string contentTagId)
        {
            try
            {
                if (!string.IsNullOrEmpty(contentTagId))
                {
                    foreach (var item in contentTagId.Split(','))
                    {
                        var id = Convert.ToInt64(item);
                        var findRecord = _db.ContentTagMasters.Find(id);
                        if (findRecord != null)
                        {
                            findRecord.IsDeleted = true;
                            findRecord.DeletedDate = DateTime.Now;
                            _db.Entry(findRecord).CurrentValues.SetValues(findRecord);
                        }
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ContentTagRepository DeleteAllContentTag", e.Message);
                return false;
            }
        }
        #endregion

        #region Get Content Tag Data By UniqId
        /// <summary>
        /// Get Content Tag Data By UniqId
        /// </summary>
        /// <param name="contentTagId"></param>
        /// <returns></returns>
        public ContentTagModel GetDataById(int contentTagId)
        {
            try
            {
                var findRecord = _db.ContentTagMasters.FirstOrDefault(x => x.ContentTagId == contentTagId);
                var modelObj = new ContentTagModel();
                if (findRecord != null)
                {
                    modelObj.ContentTagName = findRecord.ContentTagName;
                    modelObj.ContentTagDesc = findRecord.ContentTagDesc;
                    modelObj.IsActive = findRecord.IsActive;
                    modelObj.CreatedDate = DateTime.Now;
                }
                return modelObj;
            }
            catch (Exception e)
            {
                LogFile.AddException("ContentTagRepository GetDataById", e.Message);
                return null;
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