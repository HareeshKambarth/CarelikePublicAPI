using System;
using System.Collections.Generic;
using System.Linq;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class ManageLicenceRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        #region Get Provider List
        public IEnumerable<ManageLicenceModel> GetList(string searchfilter, string sortCol, string sortOrder)
        {
            var list = new List<ManageLicenceModel>();
            try
            {
                var data = _db.GetProviderLicenceCount().ToList();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    data = data.Where(e => (!String.IsNullOrEmpty(e.DBAName) && e.DBAName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.UntilDate.ToString()) && e.UntilDate.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.Status) && e.Status.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.LastAction) && e.LastAction.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.LicenceCount.ToString()) && e.LicenceCount.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.MembershipNumber) && e.MembershipNumber.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        data = data.OrderBy(e => e.DBAName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        data = data.OrderByDescending(e => e.DBAName).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        data = data.OrderBy(e => e.Status).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        data = data.OrderByDescending(e => e.Status).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        data = data.OrderBy(e => e.MembershipNumber).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        data = data.OrderByDescending(e => e.MembershipNumber).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        data = data.OrderBy(e => e.UntilDate).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        data = data.OrderByDescending(e => e.UntilDate).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "4")
                    {
                        data = data.OrderBy(e => e.LicenceCount).ToList();
                    }
                }
                else
                {
                    if (sortCol == "4")
                    {
                        data = data.OrderByDescending(e => e.LicenceCount).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "5")
                    {
                        data = data.OrderBy(e => e.LastAction).ToList();
                    }
                }
                else
                {
                    if (sortCol == "5")
                    {
                        data = data.OrderByDescending(e => e.LastAction).ToList();
                    }
                }
                #endregion

                var resultdata = data.Select(item => new ManageLicenceModel
                {
                    ProviderId = item.ProviderId,
                    Provider = item.DBAName,
                    Status = item.Status,
                    LicenceNumber = item.MembershipNumber,
                    ExpiryDate = !string.IsNullOrEmpty(item.UntilDate.ToString()) ? Convert.ToDateTime(item.UntilDate).ToString("MM-dd-yyyy") : "",
                    LicenceCount = item.LicenceCount,
                    LastAction = item.LastAction
                }).ToList();

                list = resultdata;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository GetList", ex.Message);
            }
            return list;
        }
        #endregion

        #region Get ProviderDetails
        public ProviderDetail ProviderData(string providerId, string membershipNumber)
        {
            var data = new ProviderDetail();
            try
            {
                var searchedList = (from p in _db.Providers
                                    join a in _db.ProviderAddresses on p.ProviderId equals a.ProviderId into addressData
                                    from a1 in addressData.DefaultIfEmpty()
                                    where a1.AddressTypeId == 1 && p.ProviderId == providerId && a1.IsSecondary == false
                                    select new { p.ProviderId, p.DBAName, p.FKAName, p.LAName, a1.Address, a1.AptOrSuite, a1.City, a1.PostalCode, a1.State }).FirstOrDefault();
                if (searchedList != null)
                {
                    data.ProviderId = searchedList.ProviderId;
                    data.Provider = searchedList.DBAName;
                    data.Attention = searchedList.FKAName + " " + searchedList.LAName;
                    data.Address = searchedList.Address;
                    data.AptOrSuite = searchedList.AptOrSuite;
                    data.City = searchedList.City;
                    data.State = searchedList.State;
                    data.PostalCode = searchedList.PostalCode;

                    var lData = _db.GetProviderMembershipList(providerId, membershipNumber).ToList();
                    var licenceList = lData.Select(lItem => new LicenceData
                    {
                        EpmtId = lItem.EMPTId,
                        Issuer = lItem.Issuer,
                        Membsership = lItem.Membership,
                        MembsershipNumber = lItem.MembershipNumber
                    }).ToList();
                    data.LicenceDataList = licenceList;

                    var userActions = _db.Log_ProviderLicence.Where(m => m.ProviderId == providerId).OrderBy(m => m.CreatedDate).ToList();
                    var userActionList = userActions.Select(lItem => new UserActions
                    {
                        ActionBy = GetNameFromId(lItem.UserId),
                        Comment = lItem.Comment,
                        Action = lItem.Action,
                        ActionDate = Convert.ToDateTime(lItem.CreatedDate).ToString("MM-dd-yyyy hh:mm:ss tt")
                    }).ToList();
                    data.UserActionsList = userActionList;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository ProviderData", ex.Message);
            }
            return data;
        }

        public string GetNameFromId(int? userId)
        {
            var name = "";
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    var data = db.Tbl_AdminPanelUserMaster.FirstOrDefault(m => m.UserId == userId);
                    if (data != null)
                    {
                        name = data.Name;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository GetNameFromId", ex.Message);
            }
            return name;
        }
        #endregion

        #region Actions
        public bool Extend(string providerId, string comment, int userId, string categoryIds = "", string epmtIds = "")
        {
            try
            {
                _db.ManageLicenceAction((int)Enum.LicenceAction.Extend, providerId, comment, userId, categoryIds, epmtIds);
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository Extend", ex.Message);
                return false;
            }
        }

        public bool Remove(string providerId, string comment, int userId, string categoryIds = "", string epmtIds = "")
        {
            try
            {
                _db.ManageLicenceAction((int)Enum.LicenceAction.Remove, providerId, comment, userId, categoryIds, epmtIds);
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository Remove", ex.Message);
                return false;
            }
        }

        public bool RemoveEmpt(string providerId, string comment, int userId, string categoryIds = "", string epmtIds = "")
        {
            try
            {
                _db.ManageLicenceAction((int)Enum.LicenceAction.RemoveFromEmpt, providerId, comment, userId, categoryIds, epmtIds);
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository RemoveEmpt", ex.Message);
                return false;
            }
        }

        public bool Expire(string providerId, string comment, int userId, string categoryIds = "", string epmtIds = "")
        {
            try
            {
                _db.ManageLicenceAction((int)Enum.LicenceAction.Expire, providerId, comment, userId, categoryIds, epmtIds);
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository Expire", ex.Message);
                return false;
            }
        }

        public bool Commit(string providerId, int actionId, int userId, string categoryIds = "", string epmtIds = "")
        {
            try
            {
                _db.ManageLicenceCommitAction(actionId, providerId, userId, categoryIds, epmtIds);
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ManageLicenceRepository Commit", ex.Message);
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