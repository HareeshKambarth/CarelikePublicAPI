using System.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using Carelike.Models.AdminModel;
using Carelike.Helper;

namespace Carelike.Models.Repository
{
    public class RightsMasterRepository : IDisposable
    {
        #region Get Rights Details
        /// <summary>
        /// GetRightsDetails
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<RightsMasterModel> GetRightsDetails()
        {
            try
            {
                IList<RightsMasterModel> pageDetails = new List<RightsMasterModel>();
                using (var db = new CarelikeThemeEntities())
                {
                    var myQuery = db.Sp_MenuRightsList().ToList();
                    foreach (var item in myQuery)
                    {
                        var pageModel = new RightsMasterModel();
                        {
                            pageModel.MenuId = item.MenuId;
                            pageModel.MenuName = item.MenuName;
                            pageModel.MenuType = item.MenuType;
                            pageDetails.Add(pageModel);
                        }
                    }

                }
                return pageDetails;
            }
            catch (Exception e)
            {
                LogFile.AddException("RightsMasterRepository GetRightsDetails", e.Message);
                return null;
            }
        }
        #endregion

        #region Get Rights By Role Id
        /// <summary>
        /// Get Rights By Role Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public static IEnumerable<RightsMasterModel> GetRightsByRoleId(int roleId)
        {
            using (var db = new CarelikeThemeEntities())
            {
                IList<RightsMasterModel> details = new List<RightsMasterModel>();
                try
                {
                    var data = (from mm in db.Tbl_MenuMaster
                                join rm in db.Tbl_RightsMaster on mm.MenuId equals rm.MenuId into rights
                                from right in rights.DefaultIfEmpty()
                                where right.RoleId == roleId && mm.IsDeleted == false && mm.IsActive
                                select new
                                {
                                    right.Display,
                                    right.MenuId,
                                    right.Add,
                                    right.Delete,
                                    right.Edit,
                                    right.RightsId,
                                    right.RoleId,
                                    mm.MenuName
                                }).ToList();

                    if (data.Any())
                    {
                        foreach (var item in data)
                        {
                            var rights = new RightsMasterModel();
                            {
                                rights.MenuId = item.MenuId;
                                rights.MenuName = item.MenuName;
                                rights.Add = item.Add;
                                rights.Edit = item.Edit;
                                rights.Delete = item.Delete;
                                rights.Display = item.Display;
                                rights.RoleId = item.RoleId;
                                details.Add(rights);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    LogFile.AddException("RightsMasterRepository GetRightsByRoleId", e.Message);
                }
                return details;
            }
        }
        #endregion

        #region Add Rights
        /// <summary>
        /// Add Rights
        /// </summary>
        /// <param name="rights"></param>
        public static void AddRights(RightsMasterModel rights)
        {
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    var pageData = new Tbl_RightsMaster();
                    {
                        pageData.RoleId = rights.RoleId;
                        pageData.MenuId = rights.MenuId;
                        pageData.Add = Convert.ToBoolean(rights.Add);
                        pageData.Edit = Convert.ToBoolean(rights.Edit);
                        pageData.Delete = Convert.ToBoolean(rights.Delete);
                        pageData.Display = Convert.ToBoolean(rights.Display);
                        pageData.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
                        pageData.CreatedDate = DateTime.Now;
                        pageData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
                        pageData.ModifiedDate = DateTime.Now;
                        db.Tbl_RightsMaster.Add(pageData);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("RightsMasterRepository AddRights", e.Message);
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