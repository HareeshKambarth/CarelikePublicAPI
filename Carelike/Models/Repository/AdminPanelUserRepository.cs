using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Carelike.Models.AdminModel;
using Carelike.Helper;
using Microsoft.AspNet.Identity;


namespace Carelike.Models.Repository
{
    public class AdminPanelUserRepository : IDisposable
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Get Users List
        /// <summary>
        /// Get Users List
        /// </summary>
        /// <param name="skipRows"></param>
        /// <param name="perPage"></param>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<AdminPanelUserModel> GetUsersList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<AdminPanelUserModel> usersList = new List<AdminPanelUserModel>();
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    var id = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    var roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"].ToString());

                    var query = _db.GetUserList(searchfilter, sortCol, sortOrder, skipRows, perPage, roleId, id).ToList();
                    if (roleId == 1)
                    {
                        query = query.Where(m => m.RoleId == 1 || m.RoleId == 2).ToList();
                    }
                    foreach (var pageData in query)
                    {
                        var pageModel = new AdminPanelUserModel();
                        {
                            pageModel.UserId = pageData.UserId;
                            pageModel.Username = pageData.Username;
                            pageModel.Name = pageData.Name;
                            pageModel.RoleName = pageData.RoleName;
                            pageModel.Password = pageData.Password;
                            pageModel.Email = pageData.Email;
                            pageModel.IsActive = pageData.IsActive;
                            pageModel.RoleId = pageData.RoleId;
                            pageModel.TotalRows = pageData.TotalRows;
                            usersList.Add(pageModel);
                        }
                    }
                }
                return usersList;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository GetUsersList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Users
        /// <summary>
        /// Save User
        /// </summary>
        /// <param name="users"></param>
        /// <returns></returns>
        public bool SaveUser(AdminPanelUserModel users)
        {
            try
            {
                var userdata = _db.Tbl_AdminPanelUserMaster.Find(users.UserId);
                var userTable = new Tbl_AdminPanelUserMaster();                
                var hasher = new PasswordHasher(); 
                string hashedPassword = hasher.HashPassword(users.Password);
                if (userdata == null)
                {
                    userTable.ImagePath = users.Image;
                    userTable.Email = users.Email;
                    userTable.Name = users.Name;
                    userTable.Password = users.Password;
                    userTable.Username = users.Username;
                    userTable.RoleId = users.RoleId;
                    userTable.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userTable.CreatedOn = DateTime.Now;
                    userTable.IsDeleted = false;
                    userTable.IsActive = true;
                    userTable.ModifiedDate = DateTime.Now;
                    userTable.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userTable.PasswordHash = hashedPassword;
                    _db.Tbl_AdminPanelUserMaster.Add(userTable);
                }
                else
                {
                    _db.Entry(userdata).State = EntityState.Modified;
                    userdata.ModifiedDate = DateTime.Now;
                    userdata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userdata.Email = users.Email.Trim();
                    userdata.Name = users.Name.Trim();
                    userdata.Password = users.Password;
                    userdata.Username = users.Username;
                    userdata.RoleId = users.RoleId;
                    userdata.ImagePath = users.Image;
                    userdata.PasswordHash = hashedPassword;
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository SaveUser", e.Message);
                return false;
            }
        }
        #endregion

        #region Activate/Deactive User
        /// <summary>
        /// Set Active Deactive User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int userId)
        {
            try
            {
                var data = _db.Tbl_AdminPanelUserMaster.Find(userId);
                var isactiveMsg = (data.IsActive ? "deactivated" : "activated");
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
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Delete User
        /// <summary>
        /// Delete User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool DeleteUser(int userId)
        {
            try
            {
                var db = new CarelikeThemeEntities();
                var userData = db.Tbl_AdminPanelUserMaster.Find(userId);
                if (userData != null)
                {
                    userData.ModifiedDate = DateTime.Now;
                    userData.IsDeleted = true;
                    userData.IsActive = false;
                    userData.DeletedDate = DateTime.Now;
                    userData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    db.Entry(userData).CurrentValues.SetValues(userData);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository DeleteUser", e.Message);
                return false;
            }
        }

        /// <summary>
        /// Delete All Users
        /// </summary>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public bool DeleteAllUsers(string userIds)
        {
            try
            {
                foreach (var item in userIds.Split(','))
                {
                    var userId = Convert.ToInt64(item);
                    var roleData = _db.Tbl_AdminPanelUserMaster.Find(userId);
                    if (roleData != null)
                    {
                        roleData.IsDeleted = true;
                        roleData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        _db.Entry(roleData).CurrentValues.SetValues(roleData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository DeleteAllRole", e.Message);
                return false;
            }
        }
        #endregion

        #region Get User By Id
        /// <summary>
        /// Get User By Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public AdminPanelUserModel GetUserById(int userId)
        {
            try
            {
                var db = new CarelikeThemeEntities();
                var data = (from m in db.Tbl_AdminPanelUserMaster
                            where m.UserId == userId
                            select new
                            {
                                m.Email,
                                m.UserId,
                                m.IsActive,
                                m.Name,
                                m.Password,
                                m.Username,
                                m.CreatedOn,
                                m.RoleId,
                                m.ImagePath
                            }).FirstOrDefault();

                var userData = new AdminPanelUserModel();
                {
                    if (data != null)
                    {
                        userData.UserId = data.UserId;
                        userData.Email = data.Email;
                        userData.IsActive = data.IsActive;
                        userData.Name = data.Name;
                        userData.Password = data.Password;
                        userData.Username = data.Username;
                        userData.RoleId = data.RoleId;
                        userData.Image = data.ImagePath;
                    }
                }
                return userData;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository GetUserById", e.Message);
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