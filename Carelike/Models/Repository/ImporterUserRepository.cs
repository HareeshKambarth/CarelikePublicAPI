using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class ImporterUserRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region Get ImporterUser List
        public IEnumerable<ImporterUserModel> GetImporterUsersList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<ImporterUserModel> campaignlist = new List<ImporterUserModel>();
                int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var myQuery = (from cm in _db.ImporterUsers
                               where cm.IsDeleted == false && cm.CreatedBy == userId
                               select new { cm }).OrderByDescending(x => x.cm.RegistrationDate).ToList().Distinct();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    myQuery = myQuery.Where(e => (!String.IsNullOrEmpty(e.cm.FirstName) && e.cm.FirstName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.cm.LastName.ToString()) && e.cm.LastName.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.cm.Username.ToString()) && e.cm.Username.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.cm.IsActive.ToString()) && e.cm.IsActive.ToString().ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc
                /*------- First Name-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.FirstName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.FirstName).ToList();
                    }
                }

                /*-------  Last Name -----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.LastName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.LastName).ToList();
                    }
                }

                /*-------  Username -----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.Username).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.Username).ToList();
                    }
                }

                /*-------Active-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.IsActive).ToList();
                    }
                }
                else
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.IsActive).ToList();
                    }
                }
                #endregion

                foreach (var data in myQuery)
                {
                    var companyData = new ImporterUserModel();
                    {
                        companyData.ImporterUserId = data.cm.ImporterUserId;
                        companyData.FirstName = data.cm.FirstName;
                        companyData.LastName = data.cm.LastName;
                        companyData.Username = data.cm.Username;
                        companyData.Password = data.cm.Password;
                        companyData.RegistrationDate = data.cm.RegistrationDate;
                        companyData.IsActive = data.cm.IsActive;
                        companyData.IsDeleted = data.cm.IsDeleted;
                        companyData.LastLoginDate = data.cm.LastLoginDate;
                        companyData.ModifiedDate = data.cm.ModifiedDate;
                        companyData.Email = data.cm.Email;
                        companyData.PhoneNumber = data.cm.PhoneNumber;
                        companyData.UserType = data.cm.UserType;
                        campaignlist.Add(companyData);
                    }
                }
                return campaignlist;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterUserRepository GetImporterUserList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit ImporterUser
        public bool SaveImporterUser(ImporterUserModel importerUser)
        {
            try
            {
                var companyId = importerUser.ImporterUserId;
                var companydata = _db.ImporterUsers.Find(importerUser.ImporterUserId);
                var companyTable = new ImporterUser();
                if (companydata == null)
                {
                    companyTable.Email = importerUser.Email;
                    companyTable.FirstName = importerUser.FirstName;
                    companyTable.LastName = importerUser.LastName;
                    companyTable.Password = importerUser.Password;
                    companyTable.Username = importerUser.Username;
                    companyTable.PhoneNumber = importerUser.PhoneNumber;
                    companyTable.UserType = importerUser.UserType;
                    companyTable.IsActive = true;
                    companyTable.RegistrationDate = DateTime.Now;
                    companyTable.ModifiedDate = DateTime.Now;
                    companyTable.LastLoginDate = DateTime.Now;
                    companyTable.IsDeleted = false;
                    companyTable.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.ImporterUsers.Add(companyTable);
                    _db.SaveChanges();
                    companyId = companyTable.ImporterUserId;
                }
                else
                {
                    _db.Entry(companydata).State = EntityState.Modified;
                    companydata.ModifiedDate = DateTime.Now;
                    companydata.IsActive = true;
                    companydata.IsDeleted = false;
                    companydata.Email = importerUser.Email.Trim();
                    companydata.FirstName = importerUser.FirstName;
                    companydata.LastName = importerUser.LastName;
                    companydata.Password = importerUser.Password;
                    companydata.Username = importerUser.Username;
                    companydata.Email = importerUser.Email;
                    companydata.PhoneNumber = importerUser.PhoneNumber;
                    companydata.UserType = importerUser.UserType;
                    companydata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.SaveChanges();
                }
                var userModel = new AdminPanelUserModel()
                {
                    Username = importerUser.Username,
                    Password = importerUser.Password,
                    Email = importerUser.Email,
                    Name = importerUser.FirstName + " " + importerUser.LastName,
                    RoleId = importerUser.UserType,
                    //RoleId = (int)UserRole.IdentityReviewer,
                    ImporterUserId = companyId
                };
                SaveUser(userModel);
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterUserRepository SaveImporterUser", e.Message);
                return false;
            }
        }

        #region Add/Edit Users
        public bool SaveUser(AdminPanelUserModel users)
        {
            try
            {
                var userdata = _dbTheme.Tbl_AdminPanelUserMaster.FirstOrDefault(u => u.Username == users.Username && u.IsDeleted == false);
                var userTable = new Tbl_AdminPanelUserMaster();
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
                    userTable.ImporterUserId = users.ImporterUserId;
                    userTable.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _dbTheme.Tbl_AdminPanelUserMaster.Add(userTable);
                }
                else
                {
                    _dbTheme.Entry(userdata).State = EntityState.Modified;
                    userdata.ModifiedDate = DateTime.Now;
                    userdata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userdata.Email = users.Email.Trim();
                    userdata.Name = users.Name.Trim();
                    userdata.Password = users.Password;
                    userdata.Username = users.Username;
                    userdata.IsDeleted = false;
                    userdata.IsActive = true;
                    userdata.RoleId = users.RoleId;
                    userdata.ImagePath = users.Image;
                    userdata.ImporterUserId = users.ImporterUserId;
                }
                _dbTheme.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository SaveUser", e.Message);
                return false;
            }
        }
        #endregion
        #endregion

        #region Activate/Deactive ImporterUser
        public string SetActiveDeactive(int userId)
        {
            try
            {
                var data = _db.ImporterUsers.Find(userId);
                var isactiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive)
                {
                    data.IsActive = false;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.IsActive = true;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                _db.SaveChanges();
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterUserRepository SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Get ImporterUser By Id
        public ImporterUserModel GetImporterUserById(int importerUserId)
        {
            try
            {
                var data = (from m in _db.ImporterUsers
                            where m.ImporterUserId == importerUserId
                            select new
                            {
                                m.ImporterUserId,
                                m.Email,
                                m.Username,
                                m.Password,
                                m.IsActive,
                                m.FirstName,
                                m.LastName,
                                m.RegistrationDate,
                                m.PhoneNumber,
                                m.ModifiedDate,
                                m.LastLoginDate,
                                m.UserType
                            }).FirstOrDefault();

                var custData = new ImporterUserModel();
                {
                    if (data != null)
                    {
                        custData.ImporterUserId = data.ImporterUserId;
                        custData.Email = data.Email;
                        custData.IsActive = data.IsActive;
                        custData.FirstName = data.FirstName;
                        custData.LastName = data.LastName;
                        custData.Password = data.Password;
                        custData.Username = data.Username;
                        custData.PhoneNumber = data.PhoneNumber;
                        custData.RegistrationDate = data.RegistrationDate;
                        custData.LastLoginDate = data.LastLoginDate;
                        custData.UserType = data.UserType;
                    }
                }
                return custData;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterUserRepository GetImporterUserById", e.Message);
                return null;
            }
        }
        #endregion

        #region Delete ImporterUser
        public bool DeleteImporterUser(int importerUserId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var userData = db.ImporterUsers.Find(importerUserId);
                if (userData != null)
                {
                    userData.ModifiedDate = DateTime.Now;
                    userData.IsDeleted = true;
                    userData.IsActive = false;
                    userData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    db.Entry(userData).CurrentValues.SetValues(userData);
                    db.SaveChanges();

                    #region Delete from Login
                    try
                    {
                        var adminData = _dbTheme.Tbl_AdminPanelUserMaster.FirstOrDefault(a => a.ImporterUserId == userData.ImporterUserId && a.IsDeleted == false);
                        if (adminData != null)
                        {
                            adminData.ModifiedDate = DateTime.Now;
                            adminData.IsDeleted = true;
                            adminData.IsActive = false;
                            _dbTheme.Entry(adminData).CurrentValues.SetValues(adminData);
                            _dbTheme.SaveChanges();
                        }
                    }
                    catch (Exception e)
                    {
                        LogFile.AddException("DeleteUser", e.Message);
                    }
                    #endregion
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterUserRepository DeleteImporterUser", e.Message);
                return false;
            }
        }

        public bool DeleteAllImporterUsers(string importerUserIds)
        {
            try
            {
                foreach (var item in importerUserIds.Split(','))
                {
                    var userId = Convert.ToInt64(item);
                    var companyData = _db.ImporterUsers.Find(userId);
                    if (companyData != null)
                    {
                        companyData.IsDeleted = true;
                        companyData.ModifiedDate = DateTime.Now;
                        companyData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        _db.Entry(companyData).CurrentValues.SetValues(companyData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterUserRepository DeleteAllImporterUsers", e.Message);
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