using Carelike.Helper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class SearchUserRepository : IDisposable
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
        public IEnumerable<SearchUserModel> GetUsersList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<SearchUserModel> usersList = new List<SearchUserModel>();
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    var id = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    var roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"].ToString());
                    var query = _db.Tbl_SearchUsers.Where(m => m.IsDeleted == false).ToList();
                    foreach (var pageData in query)
                    {
                        var pageModel = new SearchUserModel();
                        {
                            pageModel.Id = pageData.Id;
                            pageModel.Domain = pageData.Name;
                            pageModel.IsActive = Convert.ToBoolean(pageData.IsActive);
                            pageModel.RoleId = 99;
                            usersList.Add(pageModel);
                        }
                    }
                }
                return usersList;
            }
            catch (Exception e)
            {
                LogFile.AddException("SearchUserRepository GetUsersList", e.Message);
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
        public bool SaveUser(SearchUserModel users)
        {
            try
            {
                var userdata = _db.Tbl_SearchUsers.Find(users.Id);
                var userTable = new Tbl_SearchUsers();
                if (userdata == null)
                {
                    userTable.Name = users.Domain;
                    userTable.IsDeleted = false;
                    userTable.IsActive = true;
                    _db.Tbl_SearchUsers.Add(userTable);
                }
                else
                {
                    _db.Entry(userdata).State = EntityState.Modified;
                    userdata.Name = users.Domain.Trim();
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("SearchUserRepository SaveUser", e.Message);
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
                var data = _db.Tbl_SearchUsers.Find(userId);
                var isactiveMsg = ((bool)data.IsActive ? "deactivated" : "activated");
                if ((bool)data.IsActive)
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
                LogFile.AddException("SearchUserRepository SetActiveDeactive", e.Message);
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
                var userData = db.Tbl_SearchUsers.Find(userId);
                if (userData != null)
                {
                    userData.IsDeleted = true;
                    userData.IsActive = false;
                    db.Entry(userData).CurrentValues.SetValues(userData);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("SearchUserRepository DeleteUser", e.Message);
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
                    var roleData = _db.Tbl_SearchUsers.Find(userId);
                    if (roleData != null)
                    {
                        roleData.IsDeleted = true;
                        _db.Entry(roleData).CurrentValues.SetValues(roleData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("SearchUserRepository DeleteAllRole", e.Message);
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
        public SearchUserModel GetUserById(int userId)
        {
            try
            {
                var db = new CarelikeThemeEntities();
                var data = (from m in db.Tbl_SearchUsers
                            where m.Id == userId
                            select new
                            {
                                m.Id,
                                m.IsActive,
                                m.Name
                            }).FirstOrDefault();

                var userData = new SearchUserModel();
                {
                    if (data != null)
                    {
                        userData.Id = data.Id;
                        userData.IsActive = Convert.ToBoolean(data.IsActive);
                        userData.Domain = data.Name;
                        userData.RoleId = 99;
                    }
                }
                return userData;
            }
            catch (Exception e)
            {
                LogFile.AddException("SearchUserRepository GetUserById", e.Message);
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