using Carelike.DBHelper;
using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class RightsListRepository : IDisposable
    {
        #region Get Rights List
        /// <summary>
        /// Get Rights List
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<RightsListModel> GetRightsList()
        {
            DashboardDAL DAL = new DashboardDAL(); // HL-1049 For Claim parties count display function
            try
            {
                var pageDetails = new List<RightsListModel>();
                var roleId = 0;
                using (var db = new CarelikeThemeEntities())
                {
                    if (HttpContext.Current.Session["RoleId"] != null)
                    {
                        roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"].ToString());
                        var myQuery = db.GetRightsDetail(roleId).ToList();
                        if (myQuery.Any())
                        {
                            pageDetails.AddRange(myQuery.Select(item => new RightsListModel
                            {
                                MenuIcon = item.IconClass,
                                MenuId = item.MenuId,
                                ParentId = item.ParentId,
                                ActionName = item.ActionName,
                                ControllerName = item.ControllerName,
                                MenuName = item.MenuName
                            }));
                        }

                        var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
                        var menuData = db.Tbl_AdminPanelUserMaster.FirstOrDefault(u => u.UserId == userId);
                        if (menuData != null)
                        {
                            if (menuData.ImporterCompanyId != null)
                            {
                                using (var dbCarelike = new CareLikeDbEntities())
                                {
                                    var menuList = dbCarelike.ImporterCompanies.FirstOrDefault(m => m.CompanyId == menuData.ImporterCompanyId);
                                    if (menuList != null)
                                    {
                                        var userMenu = db.GetUserMenuDetail(menuList.MenuIds);
                                        foreach (var item in userMenu)
                                        {
                                            var rightsListModel = new RightsListModel()
                                            {
                                                MenuIcon = item.IconClass,
                                                MenuId = item.MenuId,
                                                ParentId = item.ParentId,
                                                ActionName = item.ActionName,
                                                ControllerName = item.ControllerName,
                                                MenuName = item.MenuName,
                                                DisplayOrder = 5
                                            };
                                            var mdata = pageDetails.Where(p => p.MenuName == item.MenuName).ToList();
                                            if (!mdata.Any())
                                            {
                                                pageDetails.Add(rightsListModel);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        var controller = HttpContext.Current.Request.RequestContext.RouteData.Values["controller"].ToString();
                        var getRoleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"].ToString());
                        var actionName = db.Tbl_MenuMaster.Where(m => m.ControllerName == controller && m.IsActive).ToList().FirstOrDefault();

                        var action = "";
                        if (actionName != null)
                        {
                            action = actionName.ActionName;
                        }

                        var roleQuery = (from r in db.Tbl_RightsMaster
                                         join m in db.Tbl_MenuMaster on r.MenuId equals m.MenuId
                                         where m.ActionName == action && m.ControllerName == controller
                                               && r.RoleId == getRoleId
                                         select new { r.Add, r.Edit, r.Display, r.Delete, r.MenuId, m.ParentId, m.MenuName }).FirstOrDefault();

                        if (roleQuery != null)
                        {
                            HttpContext.Current.Session["RightAdd"] = roleQuery.Add;
                            HttpContext.Current.Session["RightEdit"] = roleQuery.Edit;
                            HttpContext.Current.Session["RightDelete"] = roleQuery.Delete;
                            HttpContext.Current.Session["RightDisplay"] = roleQuery.Display;
                            HttpContext.Current.Session["MenuId"] = roleQuery.MenuId;
                            HttpContext.Current.Session["ParentMenuId"] = roleQuery.ParentId;
                        }
                        pageDetails.DistinctBy(m => m.MenuName).OrderBy(p => p.DisplayOrder);
                    }
                }
                DataTable dt_Cnts = DAL.GetClaimpartiesCount(roleId); // HL-1049 Get claim parties count based on role id 
                if ((roleId == (int)UserRole.MsSociety) && pageDetails.Any())
                {
                    var hasMenu = pageDetails.FirstOrDefault(m => m.ControllerName == "ClaimProvider");
                    if (hasMenu != null)
                    {
                        //using (var _db = new CareLikeDbEntities())  
                        //{                          
                        //var claimData = _db.RegisterProviders.Where(p => p.IsEscalated == true && p.IsApproved == null).Count();

                        int claimData = Convert.ToInt32(dt_Cnts.Rows[0]["Cnts"]); // Hl-1049 
                        if (claimData > 0)
                        {
                            string menuname = hasMenu.MenuName + " (" + claimData + ")";

                            pageDetails.Where(c => c.ControllerName == "ClaimProvider").Select(c => { c.MenuName = menuname; return c; }).ToList();
                        }
                        //}
                    }
                    var haswMenu = pageDetails.FirstOrDefault(m => m.ControllerName == "Whitelist" && m.ActionName == "Continue");
                    if (haswMenu != null)
                    {
                        using (var _db = new CareLikeDbEntities())
                        {
                            var claimData = _db.Tbl_EditedPartyDetails.Where(m => m.IsEscalated == true && m.EditedBy.Contains("@nmss.org") && m.IsRejected == false).Select(p => p.ProviderId).Distinct().Count();
                            if (claimData > 0)
                            {
                                string menuname = haswMenu.MenuName + " (" + claimData + ")";

                                pageDetails.Where(m => m.ControllerName == "Whitelist" && m.ActionName == "Continue").Select(c => { c.MenuName = menuname; return c; }).ToList();
                            }
                        }
                    }
                }
                //Hl-1049 Get claim parties count based on role id Autism Speaks  
                else if ((roleId == (int)UserRole.AutismSpeaks) && pageDetails.Any())
                {
                    var hasMenu = pageDetails.FirstOrDefault(m => m.ControllerName == "ClaimProvider");
                    if (hasMenu != null)
                    {
                        int claimData = Convert.ToInt32(dt_Cnts.Rows[0]["Cnts"]);
                        if (claimData > 0)
                        {
                            string menuname = hasMenu.MenuName + " (" + claimData + ")";

                            pageDetails.Where(c => c.ControllerName == "ClaimProvider").Select(c => { c.MenuName = menuname; return c; }).ToList();
                        }
                    }
                    var haswMenu = pageDetails.FirstOrDefault(m => m.ControllerName == "Whitelist" && m.ActionName == "Continue");
                    if (haswMenu != null)
                    {
                        using (var _db = new CareLikeDbEntities())
                        {
                            var claimData = _db.Tbl_EditedPartyDetails.Where(m => m.IsEscalated == true && m.EditedBy.Contains("@autismspeaks.org") && m.IsRejected == false).Select(p => p.ProviderId).Distinct().Count();
                            if (claimData > 0)
                            {
                                string menuname = haswMenu.MenuName + " (" + claimData + ")";

                                pageDetails.Where(m => m.ControllerName == "Whitelist" && m.ActionName == "Continue").Select(c => { c.MenuName = menuname; return c; }).ToList();
                            }
                        }
                    }
                }

                //End Hl-1049 
                return pageDetails;
            }
            catch (Exception e)
            {
                LogFile.AddException("RightsListRepository GetRightsList", e.Message);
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