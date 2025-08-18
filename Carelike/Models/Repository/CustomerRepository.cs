using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class CustomerRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region Get Customers List
        public IEnumerable<CustomerModel> GetCustomersList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<CustomerModel> campaignlist = new List<CustomerModel>();
                int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var myQuery = (from cm in _db.Customers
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
                    var customerData = new CustomerModel();
                    {
                        customerData.CustomerId = data.cm.CustomerId;
                        customerData.CompanyName = data.cm.CompanyName;
                        customerData.FirstName = data.cm.FirstName;
                        customerData.LastName = data.cm.LastName;
                        customerData.Username = data.cm.Username;
                        customerData.Password = data.cm.Password;
                        customerData.RegistrationDate = data.cm.RegistrationDate;
                        customerData.Active = data.cm.Active;
                        customerData.IsDeleted = data.cm.IsDeleted;
                        customerData.LastLoginDate = data.cm.LastLoginDate;
                        customerData.ModifiedDate = data.cm.ModifiedDate;
                        customerData.Email = data.cm.Email;
                        customerData.PhoneNumber = data.cm.PhoneNumber;
                        customerData.FromDate = data.cm.FromDate;
                        customerData.ToDate = data.cm.ToDate;
                        campaignlist.Add(customerData);
                    }
                }

                return campaignlist;
            }
            catch (Exception e)
            {
                LogFile.AddException("CustomerRepository GetCampaignDetails", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Customer
        public bool SaveCustomer(CustomerModel customer, string selectedStates, string selectedCategories, string selectedAddresses, string selectedEmailTypes, string selectedMembershipTypes, string selectedPhoneTypes, string selectedPlanTypes)
        {
            try
            {
                var customerId = customer.CustomerId;
                var customerdata = _db.Customers.Find(customer.CustomerId);
                var customerTable = new Customer();
                if (customerdata == null)
                {
                    customerTable.Email = customer.Email;
                    customerTable.CompanyName = customer.CompanyName;
                    customerTable.FirstName = customer.FirstName;
                    customerTable.LastName = customer.LastName;
                    customerTable.Password = customer.Password;
                    customerTable.Username = customer.Username;
                    customerTable.PhoneNumber = customer.PhoneNumber;
                    customerTable.Active = true;
                    customerTable.RegistrationDate = DateTime.Now;
                    customerTable.ModifiedDate = DateTime.Now;
                    customerTable.LastLoginDate = DateTime.Now;
                    customerTable.FromDate = customer.FromDate;
                    customerTable.ToDate = customer.ToDate;
                    customerTable.IsDeleted = false;
                    customerTable.ShowEAFNumber = customer.ShowEAFNumber;
                    customerTable.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Customers.Add(customerTable);
                    _db.SaveChanges();
                    customerId = customerTable.CustomerId;
                }
                else
                {
                    _db.Entry(customerdata).State = EntityState.Modified;
                    customerdata.ModifiedDate = DateTime.Now;
                    customerdata.Active = true;
                    customerdata.IsDeleted = false;
                    customerdata.Email = customer.Email.Trim();
                    customerdata.CompanyName = customer.CompanyName;
                    customerdata.FirstName = customer.FirstName;
                    customerdata.LastName = customer.LastName;
                    customerdata.Password = customer.Password;
                    customerdata.Username = customer.Username;
                    customerdata.Email = customer.Email;
                    customerdata.PhoneNumber = customer.PhoneNumber;
                    customerdata.FromDate = customer.FromDate;
                    customerdata.ToDate = customer.ToDate;
                    customerdata.ShowEAFNumber = customer.ShowEAFNumber;
                    customerTable.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.SaveChanges();

                    var cusotmerApiData = _db.CustomerAPIs.Where(c => c.CustomerId == customerId).ToList();
                    if (cusotmerApiData.Any())
                    {
                        foreach (var item in cusotmerApiData)
                        {
                            var apiData = _db.CustomerAPIs.Find(item.APIId);
                            if (apiData != null)
                            {
                                apiData.ToDate = customer.ToDate;
                                apiData.ModifiedDate = DateTime.Now;
                                apiData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                                _db.Entry(apiData).CurrentValues.SetValues(apiData);
                            }
                        }
                        _db.SaveChanges();
                    }
                }

                var userModel = new AdminPanelUserModel()
                {
                    Username = customer.Username,
                    Password = customer.Password,
                    Email = customer.Email,
                    Name = customer.FirstName + " " + customer.LastName,
                    RoleId = 5,
                    CustomerId = customerId
                };
                SaveUser(userModel);
                SaveCustomerStates(customerId, selectedStates);
                SaveCustomerCategories(customerId, selectedCategories);
                SaveCompanyAddresses(customerId, selectedAddresses);
                SaveCompanyMemberships(customerId, selectedMembershipTypes);
                SaveCompanyPhones(customerId, selectedPhoneTypes);
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("CustomerRepository SaveCustomer", e.Message);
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
                    userTable.CustomerId = users.CustomerId;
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
                    userTable.IsDeleted = false;
                    userTable.IsActive = true;
                    userdata.RoleId = users.RoleId;
                    userdata.ImagePath = users.Image;
                    userdata.CustomerId = users.CustomerId;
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

        public bool SaveCustomerStates(int customerId, string selectedStates)
        {
            try
            {
                #region Remove CustomerStateMapping from table
                _db.Database.ExecuteSqlCommand("Delete from CustomerStateMapping where CustomerId = '" + customerId + "'");
                _db.Database.ExecuteSqlCommand("Delete ac from APIState ac join CustomerAPI ca on ac.APIId = ca.APIId join CustomerStateMapping ccm on ca.CustomerId = ccm.CustomerId and ac.RegionDefinitionId != ccm.RegionDefinitionId where ccm.CustomerId = '" + customerId + "'");
                #endregion

                selectedStates = selectedStates.TrimStart(',').Trim();
                if (!string.IsNullOrEmpty(selectedStates))
                {
                    var selectedList = selectedStates.Split(',');
                    foreach (var item in selectedList)
                    {
                        var customerStateMapping = new CustomerStateMapping()
                        {
                            CustomerId = customerId,
                            CreatedDate = DateTime.Now,
                            RegionDefinitionId = Convert.ToInt32(item)
                        };
                        _db.CustomerStateMappings.Add(customerStateMapping);
                    }
                    if (selectedList.Length > 0)
                    {
                        _db.SaveChanges();
                        return true;
                    }
                }
                
            }
            catch (Exception ex)
            {
                LogFile.AddException("CustomerRepository SaveCustomerStates", ex.Message);
                return false;
            }
            return false;
        }

        public bool SaveCustomerCategories(int customerId, string selectedCategories)
        {
            try
            {
                #region Remove CustomerCategoryMapping from table
                _db.Database.ExecuteSqlCommand("Delete from CustomerCategoryMappings where CustomerId = '" + customerId + "'");
                _db.Database.ExecuteSqlCommand("Delete ac from APICategory ac join CustomerAPI ca on ac.APIId = ca.APIId join CustomerCategoryMappings ccm on ca.CustomerId = ccm.CustomerId and ac.ProfileDefinitionId != ccm.ProfileDefinitionId where ccm.CustomerId = '" + customerId + "'");
                #endregion
                
                selectedCategories = selectedCategories.TrimStart(',').Trim();
                if (!string.IsNullOrEmpty(selectedCategories))
                {
                    var selectedList = selectedCategories.Split(',');
                    foreach (var item in selectedList)
                    {
                        var customerCategoryMapping = new CustomerCategoryMapping()
                        {
                            CustomerId = customerId,
                            CreatedDate = DateTime.Now,
                            ProfileDefinitionId = Convert.ToInt32(item)
                        };
                        _db.CustomerCategoryMappings.Add(customerCategoryMapping);
                    }
                    if (selectedList.Length > 0)
                    {
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CustomerRepository SaveCustomerCategories", ex.Message);
                return false;
            }
            return false;
        }

        public bool SaveCompanyAddresses(int companyId, string selectedAddresses)
        {
            try
            {
                #region Remove CompanyAddressMapping from table
                _db.Database.ExecuteSqlCommand("Delete from CompanyAddressMapping where CompanyId = '" + companyId + "'");
                _db.Database.ExecuteSqlCommand("Delete ac from APIAddressMapping ac join CustomerAPI ca on ac.APIId = ca.APIId join CompanyAddressMapping ccm on ca.CustomerId = ccm.CompanyId and ac.AddressTypeID != ccm.AddressTypeId where ccm.CompanyId = '" + companyId + "'");
                #endregion

                selectedAddresses = selectedAddresses.TrimStart(',').Trim();
                if (!string.IsNullOrEmpty(selectedAddresses))
                {
                    var selectedList = selectedAddresses.Split(',');
                    foreach (var item in selectedList)
                    {
                        var companyAddressMapping = new CompanyAddressMapping()
                        {
                            CompanyId = companyId,
                            CreatedDate = DateTime.Now,
                            AddressTypeId = Convert.ToInt32(item)
                        };
                        _db.CompanyAddressMappings.Add(companyAddressMapping);
                    }
                    if (selectedList.Length > 0)
                    {
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CustomerRepository SaveCompanyAddresses", ex.Message);
                return false;
            }
            return false;
        }
        
        public bool SaveCompanyMemberships(int companyId, string selectedMembershipTypes)
        {
            try
            {
                #region Remove CompanyMembershipMapping from table
                _db.Database.ExecuteSqlCommand("Delete from CompanyMembershipMapping where CompanyId = '" + companyId + "'");
                _db.Database.ExecuteSqlCommand("Delete ac from APIMembershipMapping ac join CustomerAPI ca on ac.APIId = ca.APIId join CompanyMembershipMapping ccm on ca.CustomerId = ccm.CompanyId and ac.MembershipTypeID != ccm.MembershipTypeId where ccm.CompanyId = '" + companyId + "'");
                #endregion

                selectedMembershipTypes = selectedMembershipTypes.TrimStart(',').Trim();
                if (!string.IsNullOrEmpty(selectedMembershipTypes))
                {
                    var selectedList = selectedMembershipTypes.Split(',');
                    foreach (var item in selectedList)
                    {
                        var companyMembershipMapping = new CompanyMembershipMapping()
                        {
                            CompanyId = companyId,
                            CreatedDate = DateTime.Now,
                            MembershipTypeId = Convert.ToInt32(item)
                        };
                        _db.CompanyMembershipMappings.Add(companyMembershipMapping);
                    }
                    if (selectedList.Length > 0)
                    {
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CustomerRepository SaveCompanyMemberships", ex.Message);
                return false;
            }
            return false;
        }

        public bool SaveCompanyPhones(int companyId, string selectedPhoneTypes)
        {
            try
            {
                #region Remove CompanyPhoneMapping from table
                _db.Database.ExecuteSqlCommand("Delete from CompanyPhoneMapping where CompanyId = '" + companyId + "'");
                _db.Database.ExecuteSqlCommand("Delete ac from APIPhoneMapping ac join CustomerAPI ca on ac.APIId = ca.APIId join CompanyPhoneMapping ccm on ca.CustomerId = ccm.CompanyId and ac.PhoneTypeID != ccm.PhoneTypeId where ccm.CompanyId = '" + companyId + "'");
                #endregion

                selectedPhoneTypes = selectedPhoneTypes.TrimStart(',').Trim();
                if (!string.IsNullOrEmpty(selectedPhoneTypes))
                {
                    var selectedList = selectedPhoneTypes.Split(',');
                    foreach (var item in selectedList)
                    {
                        var companyPhoneMapping = new CompanyPhoneMapping()
                        {
                            CompanyId = companyId,
                            CreatedDate = DateTime.Now,
                            PhoneTypeId = Convert.ToInt32(item)
                        };
                        _db.CompanyPhoneMappings.Add(companyPhoneMapping);
                    }
                    if (selectedList.Length > 0)
                    {
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CustomerRepository SaveCompanyPhones", ex.Message);
                return false;
            }
            return false;
        }
        #endregion

        #region Activate/Deactive Customer
        public string SetActiveDeactive(int userId)
        {
            try
            {
                var data = _db.Customers.Find(userId);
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
                LogFile.AddException("CustomerRepository SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Get Customer By Id
        public CustomerModel GetCustomerById(int customerId)
        {
            try
            {
                var data = (from m in _db.Customers
                            where m.CustomerId == customerId
                            select new
                            {
                                m.CustomerId,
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
                                m.ShowEAFNumber,
                            }).FirstOrDefault();

                var custData = new CustomerModel();
                {
                    if (data != null)
                    {
                        custData.CustomerId = data.CustomerId;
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
                        custData.ShowEAFNumber = data.ShowEAFNumber;
                        custData.RegionDefinitionId = _db.CustomerStateMappings.Where(e => e.CustomerId == data.CustomerId).Select(e => e.RegionDefinitionId).ToList();
                        custData.ProfileDefinitionId = _db.CustomerCategoryMappings.Where(e => e.CustomerId == data.CustomerId).Select(e => e.ProfileDefinitionId).ToList();
                        custData.AddressTypeId = _db.CompanyAddressMappings.Where(e => e.CompanyId == data.CustomerId).Select(e => e.AddressTypeId).ToList();
                        custData.MembershipTypeId = _db.CompanyMembershipMappings.Where(e => e.CompanyId == data.CustomerId).Select(e => e.MembershipTypeId).ToList();
                        custData.PhoneTypeId = _db.CompanyPhoneMappings.Where(e => e.CompanyId == data.CustomerId).Select(e => e.PhoneTypeId).ToList();
                    }
                }
                return custData;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository GetCustomerById", e.Message);
                return null;
            }
        }
        #endregion

        #region Delete Customer
        public bool DeleteCustomer(int customerId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var userData = db.Customers.Find(customerId);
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
                        var adminData = _dbTheme.Tbl_AdminPanelUserMaster.FirstOrDefault(a => a.CustomerId == userData.CustomerId && a.IsDeleted == false);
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
                LogFile.AddException("CustomerRepository DeleteCustomer", e.Message);
                return false;
            }
        }

        public bool DeleteAllCustomers(string customerIds)
        {
            try
            {
                foreach (var item in customerIds.Split(','))
                {
                    var userId = Convert.ToInt64(item);
                    var customerData = _db.Customers.Find(userId);
                    if (customerData != null)
                    {
                        customerData.IsDeleted = true;
                        customerData.ModifiedDate = DateTime.Now;
                        customerData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        _db.Entry(customerData).CurrentValues.SetValues(customerData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("CustomerRepository DeleteAllRole", e.Message);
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