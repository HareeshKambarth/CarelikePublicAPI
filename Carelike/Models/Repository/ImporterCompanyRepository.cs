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
    public class ImporterCompanyRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region Get ImporterCompany List
        public IEnumerable<ImporterCompanyModel> GetImporterCompaniesList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<ImporterCompanyModel> campaignlist = new List<ImporterCompanyModel>();
                int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var myQuery = (from cm in _db.ImporterCompanies
                               where cm.IsDeleted == false
                               select new { cm }).OrderByDescending(x => x.cm.RegistrationDate).ToList().Distinct();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    myQuery = myQuery.Where(e => (!String.IsNullOrEmpty(e.cm.FirstName) && e.cm.FirstName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.cm.LastName.ToString()) && e.cm.LastName.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.cm.Username.ToString()) && e.cm.Username.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.cm.Active.ToString()) && e.cm.Active.ToString().ToUpper().Contains(searchfilter.ToUpper()))).ToList();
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
                        myQuery = myQuery.OrderBy(e => e.cm.Active).ToList();
                    }
                }
                else
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.Active).ToList();
                    }
                }
                #endregion

                foreach (var data in myQuery)
                {
                    var companyData = new ImporterCompanyModel();
                    {
                        companyData.CompanyId = data.cm.CompanyId;
                        companyData.CompanyName = data.cm.CompanyName;
                        companyData.FirstName = data.cm.FirstName;
                        companyData.LastName = data.cm.LastName;
                        companyData.Username = data.cm.Username;
                        companyData.Password = data.cm.Password;
                        companyData.RegistrationDate = data.cm.RegistrationDate;
                        companyData.Active = data.cm.Active;
                        companyData.IsDeleted = data.cm.IsDeleted;
                        companyData.LastLoginDate = data.cm.LastLoginDate;
                        companyData.ModifiedDate = data.cm.ModifiedDate;
                        companyData.Email = data.cm.Email;
                        companyData.PhoneNumber = data.cm.PhoneNumber;
                        companyData.FromDate = data.cm.FromDate;
                        companyData.ToDate = data.cm.ToDate;
                        companyData.MenuIds = data.cm.MenuIds;
                        campaignlist.Add(companyData);
                    }
                }
                return campaignlist;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterCompanyRepository GetImporterCompaniesList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit ImporterCompany
        public bool SaveImporterCompany(ImporterCompanyModel importerCompany, string[] menuGroup)
        {
            try
            {
                string menuIds = string.Empty;
                foreach (var ids in menuGroup)
                {
                    if (!string.IsNullOrEmpty(menuIds))
                    {
                        menuIds += "," + ids;

                    }
                    else
                    {
                        menuIds += ids;
                    }

                }

                var companyId = importerCompany.CompanyId;
                var companydata = _db.ImporterCompanies.Find(importerCompany.CompanyId);
                var companyTable = new ImporterCompany();
                if (companydata == null)
                {
                    companyTable.Email = importerCompany.Email;
                    companyTable.CompanyName = importerCompany.CompanyName;
                    companyTable.FirstName = importerCompany.FirstName;
                    companyTable.LastName = importerCompany.LastName;
                    companyTable.Password = importerCompany.Password;
                    companyTable.Username = importerCompany.Username;
                    companyTable.PhoneNumber = importerCompany.PhoneNumber;
                    companyTable.Active = true;
                    companyTable.RegistrationDate = DateTime.Now;
                    companyTable.ModifiedDate = DateTime.Now;
                    companyTable.LastLoginDate = DateTime.Now;
                    companyTable.FromDate = importerCompany.FromDate;
                    companyTable.ToDate = importerCompany.ToDate;
                    companyTable.IsDeleted = false;
                    companyTable.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    companyTable.MenuIds = menuIds;
                    _db.ImporterCompanies.Add(companyTable);
                    _db.SaveChanges();
                    companyId = companyTable.CompanyId;

                }
                else
                {
                    _db.Entry(companydata).State = EntityState.Modified;
                    companydata.ModifiedDate = DateTime.Now;
                    companydata.Active = true;
                    companydata.IsDeleted = false;
                    companydata.Email = importerCompany.Email.Trim();
                    companydata.CompanyName = importerCompany.CompanyName;
                    companydata.FirstName = importerCompany.FirstName;
                    companydata.LastName = importerCompany.LastName;
                    companydata.Password = importerCompany.Password;
                    companydata.Username = importerCompany.Username;
                    companydata.Email = importerCompany.Email;
                    companydata.PhoneNumber = importerCompany.PhoneNumber;
                    companydata.FromDate = importerCompany.FromDate;
                    companydata.ToDate = importerCompany.ToDate;
                    companydata.MenuIds = menuIds;
                    companydata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.SaveChanges();
                }
                var userModel = new AdminPanelUserModel()
                {
                    Username = importerCompany.Username,
                    Password = importerCompany.Password,
                    Email = importerCompany.Email,
                    Name = importerCompany.FirstName + " " + importerCompany.LastName,
                    RoleId = (int)UserRole.ImporterCompany,
                    ImporterCompanyId = companyId
                };
                SaveUser(userModel);
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterCompanyRepository SaveImporterCompany", e.Message);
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
                    userTable.ImporterCompanyId = users.ImporterCompanyId;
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
                    userdata.ImporterCompanyId = users.ImporterCompanyId;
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

        #region Activate/Deactive ImporterCompany
        public string SetActiveDeactive(int userId)
        {
            try
            {
                var data = _db.ImporterCompanies.Find(userId);
                var isactiveMsg = (data.Active ? "deactivated" : "activated");
                if (data.Active)
                {
                    data.Active = false;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.Active = true;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                _db.SaveChanges();
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterCompanyRepository SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Get ImporterCompany By Id
        public ImporterCompanyModel GetImporterCompanyById(int importerCompanyId)
        {
            try
            {
                var data = (from m in _db.ImporterCompanies
                            where m.CompanyId == importerCompanyId
                            select new
                            {
                                m.CompanyId,
                                m.CompanyName,
                                m.Email,
                                m.Username,
                                m.Password,
                                m.Active,
                                m.FirstName,
                                m.LastName,
                                m.RegistrationDate,
                                m.PhoneNumber,
                                m.ModifiedDate,
                                m.FromDate,
                                m.ToDate,
                                m.MenuIds
                            }).FirstOrDefault();

                var custData = new ImporterCompanyModel();
                {
                    if (data != null)
                    {
                        custData.CompanyId = data.CompanyId;
                        custData.Email = data.Email;
                        custData.Active = data.Active;
                        custData.CompanyName = data.CompanyName;
                        custData.FirstName = data.FirstName;
                        custData.LastName = data.LastName;
                        custData.Password = data.Password;
                        custData.Username = data.Username;
                        custData.PhoneNumber = data.PhoneNumber;
                        custData.RegistrationDate = data.RegistrationDate;
                        custData.FromDate = data.FromDate;
                        custData.ToDate = data.ToDate;
                        custData.MenuIds = data.MenuIds;
                    }
                }
                return custData;
            }
            catch (Exception e)
            {
                LogFile.AddException("ImporterCompanyRepository GetImporterCompanyById", e.Message);
                return null;
            }
        }
        #endregion

        #region Delete ImporterCompany
        public bool DeleteImporterCompany(int importerCompanyId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var userData = db.ImporterCompanies.Find(importerCompanyId);
                if (userData != null)
                {
                    userData.ModifiedDate = DateTime.Now;
                    userData.IsDeleted = true;
                    userData.Active = false;
                    userData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    db.Entry(userData).CurrentValues.SetValues(userData);
                    db.SaveChanges();

                    #region Delete from Login
                    try
                    {
                        var adminData = _dbTheme.Tbl_AdminPanelUserMaster.FirstOrDefault(a => a.ImporterCompanyId == userData.CompanyId && a.IsDeleted == false);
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
                LogFile.AddException("ImporterCompanyRepository DeleteImporterCompany", e.Message);
                return false;
            }
        }

        public bool DeleteAllImporterCompanies(string importerCompanyIds)
        {
            try
            {
                foreach (var item in importerCompanyIds.Split(','))
                {
                    var userId = Convert.ToInt64(item);
                    var companyData = _db.ImporterCompanies.Find(userId);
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
                LogFile.AddException("ImporterCompanyRepository DeleteAllImporterCompanies", e.Message);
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