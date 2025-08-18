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
    public class MembershipRepository : IDisposable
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
        public IEnumerable<MembershipModel> GetmembershipList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                var membershipList = new List<MembershipModel>();

                var query = (from c in _db.Memberships
                    join d in _db.MembershipTypes on c.MembershipTypeId equals d.MembershipTypeId
                    where c.IsDeleted == false
                    select new MembershipModel
                    {
                        MembershipId = c.MembershipId,
                        MembershipTypeId=d.MembershipTypeId,
                        MembershipType = d.MembershipType1,
                        Issuer = c.Issuer,
                        FullName = c.FullName,
                        Abbreviation = c.Abbreviation,
                        LogoPath = c.LogoPath,
                        MoreInfoURL = c.MoreInfoURL,
                        Description = c.Description,
                        IsActive = c.IsActive
                    }
                    ).ToList();


                return membershipList = query;
            }
            catch (Exception e)
            {
                LogFile.AddException("MembershipRepository GetmembershipList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Membership
        /// <summary>
        /// Save Memberships
        /// </summary>
        /// <param name="memberships"></param>
        /// <returns></returns>
        public bool SaveMembership(MembershipModel memberships)
        {
            try
            {
                var membership = _db.Memberships.Find(memberships.MembershipId);
                var membershipTbl = new Membership();
                if (membership == null)
                {
                    membershipTbl.MembershipTypeId = memberships.MembershipTypeId;
                    membershipTbl.Issuer = memberships.Issuer;
                    membershipTbl.FullName = memberships.FullName;
                    membershipTbl.Abbreviation = memberships.Abbreviation;
                    membershipTbl.LogoPath = memberships.LogoPath;
                    membershipTbl.MoreInfoURL = memberships.MoreInfoURL;
                    membershipTbl.IsActive = true;
                    membershipTbl.IsDeleted = false;
                    membershipTbl.CreatedDate = DateTime.Now;
                    membershipTbl.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    //membershipTbl.ModifiedDate = DateTime.Now;
                    membershipTbl.Description = memberships.Description;
                    _db.Memberships.Add(membershipTbl);
                }
                else
                {
                    _db.Entry(membership).State = EntityState.Modified;
                    membership.MembershipTypeId = memberships.MembershipTypeId;
                    membership.Issuer = memberships.Issuer;
                    membership.FullName = memberships.FullName;
                    membership.Abbreviation = memberships.Abbreviation;
                    membership.LogoPath = memberships.LogoPath;
                    membership.MoreInfoURL = memberships.MoreInfoURL;
                    membershipTbl.ModifiedDate = DateTime.Now;
                    membershipTbl.ModifiedBy= Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    
                    membership.Description = memberships.Description;
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("MembershipRepository SaveMembership", e.Message);
                return false;
            }
        }
        #endregion

        #region Activate/Deactive Membership
        /// <summary>
        /// Set Active Deactive Membership
        /// </summary>
        /// <param name="membershipId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int membershipId)
        {
            try
            {
                var data = _db.Memberships.Find(membershipId);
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
                LogFile.AddException("MembershipRepository SetActiveDeactive", e.Message);
                return "";
            }
        }
        #endregion

        #region Delete Membership
        /// <summary>
        /// Delete Membership
        /// </summary>
        /// <param name="membershipId"></param>
        /// <returns></returns>
        public bool DeleteMembership(int membershipId)
        {
            try
            {
                var membershipData = _db.Memberships.Find(membershipId);
                if (membershipData != null)
                {
                    membershipData.DeletedDate = DateTime.Now;
                    membershipData.IsDeleted = true;
                    _db.Entry(membershipData).CurrentValues.SetValues(membershipData);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("MembershipRepository DeleteRole", e.Message);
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

        #region Get MembershipData By Id
        /// <summary>
        /// Get Membership Data By Id
        /// </summary>
        /// <param name="membershipId"></param>
        /// <returns></returns>
        public MembershipModel GetMembershipDataById(int membershipId)
        {
            try
            {
                var data = _db.Memberships.FirstOrDefault(x => x.MembershipId== membershipId);
                var membershipData = new MembershipModel();
                if (data != null)
                {

                    membershipData.MembershipTypeId = data.MembershipTypeId;
                    membershipData.Issuer = data.Issuer;
                    membershipData.FullName = data.FullName;
                    membershipData.Abbreviation = data.Abbreviation;
                    membershipData.LogoPath = data.LogoPath;
                    membershipData.MoreInfoURL = data.MoreInfoURL;
                    membershipData.IsActive = data.IsActive;
                    membershipData.IsDeleted = data.IsDeleted;
                    membershipData.Description = data.Description;
                }
                return membershipData;
            }
            catch (Exception e)
            {
                LogFile.AddException("MembershipRepository GetMembershipDataById", e.Message);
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