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
    public class RoleRepository : IDisposable
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Get Role List
        /// <summary>
        /// Get Role List
        /// </summary>
        /// <param name="skipRows"></param>
        /// <param name="perPage"></param>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<RoleModel> GetRoleList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                var roleList = new List<RoleModel>();
                var roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"].ToString());

                var query = _db.GetRoleList(searchfilter, sortCol, sortOrder, skipRows, perPage, roleId).ToList();
                if (roleId == 1)
                {
                    query = query.Where(m => m.RoleId == 1 || m.RoleId == 2).ToList();
                }
                foreach (var pageData in query)
                {
                    var pageModel = new RoleModel();
                    {
                        pageModel.RoleId = pageData.RoleId;
                        pageModel.RoleName = pageData.RoleName;
                        pageModel.RoleDesc = pageData.RoleDesc;
                        pageModel.IsActive = pageData.IsActive;
                        pageModel.CreatedOn = pageData.CreatedOn;
                        pageModel.IsDeleted = pageData.IsDeleted;
                        pageModel.TotalRows = pageData.TotalRows;
                        roleList.Add(pageModel);
                    }
                }
                return roleList;
            }
            catch (Exception e)
            {
                LogFile.AddException("RoleRepository GetRoleList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Role
        /// <summary>
        /// Save Role
        /// </summary>
        /// <param name="roles"></param>
        /// <returns></returns>
        public bool SaveRole(RoleModel roles)
        {
            try
            {
                var role = _db.Tbl_RoleMaster.Find(roles.RoleId);
                var roleTbl = new Tbl_RoleMaster();
                if (role == null)
                {
                    roleTbl.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    roleTbl.CreatedOn = DateTime.Now;
                    roleTbl.RoleName = roles.RoleName;
                    roleTbl.RoleDesc = roles.RoleDesc.Trim();
                    roleTbl.IsDeleted = false;
                    roleTbl.IsActive = true;
                    roleTbl.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Tbl_RoleMaster.Add(roleTbl);
                }
                else
                {
                    _db.Entry(role).State = EntityState.Modified;
                    role.ModifiedOn = DateTime.Now;
                    role.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    role.RoleName = roles.RoleName.Trim();
                    role.RoleDesc = roles.RoleDesc.Trim();
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("RoleRepository SaveRole", e.Message);
                return false;
            }
        }
        #endregion

        #region Activate/Deactive Role
        /// <summary>
        /// Set Active Deactive Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int roleId)
        {
            try
            {
                var data = _db.Tbl_RoleMaster.Find(roleId);
                var isActiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive)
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
                return isActiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("RoleRepository SetActiveDeactive", e.Message);
                return "";
            }
        }
        #endregion

        #region Delete role
        /// <summary>
        /// Delete Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public bool DeleteRole(int roleId)
        {
            try
            {
                var roleData = _db.Tbl_RoleMaster.Find(roleId);
                if (roleData != null)
                {
                    roleData.ModifiedOn = DateTime.Now;
                    roleData.IsDeleted = true;
                    roleData.DeletedOn = DateTime.Now;
                    _db.Entry(roleData).CurrentValues.SetValues(roleData);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("RoleRepository DeleteRole", e.Message);
                return false;
            }
        }

        public bool DeleteAllRole(string roleIds)
        {
            try
            {
                foreach (var item in roleIds.Split(','))
                {
                    var roleId = Convert.ToInt64(item);
                    var roleData = _db.Tbl_RoleMaster.Find(roleId);
                    if (roleData != null)
                    {
                        roleData.ModifiedOn = DateTime.Now;
                        roleData.IsDeleted = true;
                        roleData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        _db.Entry(roleData).CurrentValues.SetValues(roleData);
                    }

                    var rightsData = _db.Tbl_RightsMaster.Where(m => m.RoleId == roleId).ToList();
                    if (rightsData.Any())
                    {
                        foreach (var rightsItem in rightsData)
                        {
                            var rightsDetail = _db.Tbl_RightsMaster.Find(rightsItem.RightsId);
                            if (rightsDetail != null)
                            {
                                _db.Entry(rightsDetail).State = EntityState.Deleted;
                            }
                        }
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("RoleRepository DeleteAllRole", e.Message);
                return false;
            }
        }
        #endregion

        #region Get RoleData By Id
        /// <summary>
        /// Get Role Data By Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public RoleModel GetRoleDataById(int roleId)
        {
            try
            {
                var data = _db.Tbl_RoleMaster.FirstOrDefault(x => x.RoleId == roleId);
                var roleData = new RoleModel();
                if (data != null)
                {
                    roleData.RoleId = data.RoleId;
                    roleData.RoleName = data.RoleName;
                    roleData.RoleDesc = data.RoleDesc;
                    roleData.CreatedOn = data.CreatedOn;
                    roleData.ModifiedOn = data.ModifiedOn;
                    roleData.CreatedBy = data.CreatedBy;
                    roleData.ModifiedBy = data.ModifiedBy;
                    roleData.IsDeleted = data.IsDeleted;
                    roleData.IsActive = data.IsActive;
                    roleData.DeletedOn = data.DeletedOn;
                }
                return roleData;
            }
            catch (Exception e)
            {
                LogFile.AddException("RoleRepository GetRoleDataById", e.Message);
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