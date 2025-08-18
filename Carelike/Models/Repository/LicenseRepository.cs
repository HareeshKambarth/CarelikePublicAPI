using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using Carelike.Models.AdminModel;
using System.Data.Entity;
using Carelike.Helper;


namespace Carelike.Models.Repository
{
    public class LicenseRepository :  IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();

        #region Get Membership List
        /// <summary>
        /// Get Membership List
        /// </summary>
        /// <param name="skipRows"></param>
        /// <param name="perPage"></param>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<LicenseModel> GetLicenseList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                var licenseList = new List<LicenseModel>();

                var query = (from lm in _db.LicenseMasters
                    join cg in _db.CategoryGroups on lm.CategoryGroupId equals cg.CategoryGroupId
                    join pd in _db.ProfileDefinitions on lm.ProfileDefinitionId equals pd.ProfileDefinitionId
                    where lm.IsDeleted == false
                    select new LicenseModel
                    {
                        LicenseId = lm.LicenseId,
                        FirstName = lm.FirstName,
                        LastName = lm.LastName,
                        Address1 = lm.Address1,
                        Address2 = lm.Address2,
                        Pincode = lm.Pincode,
                        State = lm.State,
                        Country = lm.Country,
                        Phone = lm.Phone,
                        Fax = lm.Fax,
                        Email = lm.Email,
                        WebSite = lm.WebSite,
                        CategoryGroupId = cg.CategoryGroupId,
                        CategoryGroupName = cg.CategoryGroupName,
                        ProfileDefinitionId = pd.ProfileDefinitionId,
                        ProfileDefinitionName = pd.ProfileDefinitionName,
                        IsActive = lm.IsActive,
                        CreatedDate = lm.CreatedDate,
                    }).ToList();


                return licenseList = query;
            }
            catch (Exception e)
            {
                LogFile.AddException("LicenseRepository GetLicenseList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit License
        /// <summary>
        /// Add License
        /// </summary>
        /// <param name="license"></param>
        /// <returns></returns>
        public bool SaveLicense(LicenseModel license)
        {
            try
            {
                var lstLicense = _db.LicenseMasters.Find(license.LicenseId);
                var membershipTbl = new LicenseMaster();
                if (lstLicense == null)
                {
                    membershipTbl.LicenseId = license.LicenseId;
                    membershipTbl.FirstName = license.FirstName;
                    membershipTbl.LastName = license.LastName;
                    membershipTbl.Address1 = license.Address1;
                    membershipTbl.Address2 = license.Address2;
                    membershipTbl.Pincode = license.Pincode;
                    membershipTbl.State = license.State;
                    membershipTbl.Country = license.Country;
                    membershipTbl.Phone = license.Phone;
                    membershipTbl.Fax = license.Fax;
                    membershipTbl.Email = license.Email;
                    membershipTbl.WebSite = license.WebSite;
                    membershipTbl.CategoryGroupId = license.CategoryGroupId;
                    membershipTbl.ProfileDefinitionId = license.ProfileDefinitionId;
                    membershipTbl.IsActive = true;
                    membershipTbl.IsDeleted = false;
                    membershipTbl.CreatedDate = DateTime.Now;
                    membershipTbl.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.LicenseMasters.Add(membershipTbl);
                }
                else
                {
                    _db.Entry(lstLicense).State = EntityState.Modified;
                    lstLicense.FirstName = license.FirstName;
                    lstLicense.LastName = license.LastName;
                    lstLicense.Address1 = license.Address1;
                    lstLicense.Address2 = license.Address2;
                    lstLicense.Pincode = license.Pincode;
                    lstLicense.State = license.State;
                    lstLicense.Country = license.Country;
                    lstLicense.Phone = license.Phone;
                    lstLicense.Fax = license.Fax;
                    lstLicense.Email = license.Email;
                    lstLicense.WebSite = license.WebSite;
                    lstLicense.CategoryGroupId = license.CategoryGroupId;
                    lstLicense.ProfileDefinitionId = license.ProfileDefinitionId;
                    lstLicense.ModifiedDate = DateTime.Now;
                    lstLicense.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("LicenseRepository SaveLicense", e.Message);
                return false;
            }
        }
        #endregion

        #region Activate/Deactive License
        /// <summary>
        /// Set Active Deactive License
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int licenseId)
        {
            try
            {
                var data = _db.LicenseMasters.Find(licenseId);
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
                LogFile.AddException("LicenseRepository SetActiveDeactive", e.Message);
                return "";
            }
        }
        #endregion

        #region Delete License
        /// <summary>
        /// Delete License
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns></returns>
        public bool DeleteLicense(int licenseId)
        {
            try
            {
                var licenseData = _db.LicenseMasters.Find(licenseId);
                if (licenseData != null)
                {
                    licenseData.DeletedDate = DateTime.Now;
                    licenseData.IsDeleted = true;
                    _db.Entry(licenseData).CurrentValues.SetValues(licenseData);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("LicenseRepository DeleteLicense", e.Message);
                return false;
            }
        }

        //public bool DeleteAllRole(string roleIds)
        //{
        //    try
        //    {
        //        foreach (var item in roleIds.Split(','))
        //        {
        //            var roleId = Convert.ToInt64(item);
        //            var roleData = _db.Tbl_RoleMaster.Find(roleId);
        //            if (roleData != null)
        //            {
        //                roleData.ModifiedOn = DateTime.Now;
        //                roleData.IsDeleted = true;
        //                roleData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
        //                _db.Entry(roleData).CurrentValues.SetValues(roleData);
        //            }

        //            var rightsData = _db.Tbl_RightsMaster.Where(m => m.RoleId == roleId).ToList();
        //            if (rightsData.Any())
        //            {
        //                foreach (var rightsItem in rightsData)
        //                {
        //                    var rightsDetail = _db.Tbl_RightsMaster.Find(rightsItem.RightsId);
        //                    if (rightsDetail != null)
        //                    {
        //                        _db.Entry(rightsDetail).State = EntityState.Deleted;
        //                    }
        //                }
        //            }
        //        }
        //        _db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        LogFile.AddException("RoleRepository DeleteAllRole", e.Message);
        //        return false;
        //    }
        //}
        #endregion

        #region Get License Data By LicenseId
        /// <summary>
        /// Get License Data By LicenseId
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns></returns>
        public LicenseModel GetLicenseDataById(int licenseId)
        {
            try
            {
                var data = _db.LicenseMasters.FirstOrDefault(x => x.LicenseId== licenseId);
                var licenseData = new LicenseModel();
                if (data != null)
                {

                    licenseData.LicenseId = data.LicenseId;
                    licenseData.FirstName = data.FirstName;
                    licenseData.LastName = data.LastName;
                    licenseData.Address1 = data.Address1;
                    licenseData.Address2 = data.Address2;
                    licenseData.Pincode = data.Pincode;
                    licenseData.State = data.State;
                    licenseData.Country = data.Country;
                    licenseData.Phone = data.Phone;
                    licenseData.Fax = data.Fax;
                    licenseData.Email = data.Email;
                    licenseData.WebSite = data.WebSite;
                    licenseData.CategoryGroupId =Convert.ToInt32(data.CategoryGroupId);
                    licenseData.ProfileDefinitionId = Convert.ToInt32(data.ProfileDefinitionId);
                    licenseData.IsActive = data.IsActive;
                    licenseData.IsDeleted = data.IsDeleted;

                    
                }
                return licenseData;
            }
            catch (Exception e)
            {
                LogFile.AddException("LicenseRepository GetLicenseDataById", e.Message);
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