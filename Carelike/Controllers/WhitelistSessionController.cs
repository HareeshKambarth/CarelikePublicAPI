using Carelike.Models;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class WhitelistSessionController : Controller
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["WhitelistUserId"] != null)
            {
                if (Session["WhitelistRoleId"] != null)
                {
                    ViewBag.UserId = Session["WhitelistUserId"].ToString();
                    ViewBag.EncUserId = Session["WhitelistUserId"].ToString();
                    ViewBag.Role = Session["WhitelistRole"].ToString();
                    ViewBag.Name = Session["WhitelistName"].ToString();

                    Session["MenuRightsList"] = RightsListRepository.GetRightsList();

                    ViewBag.MenuRightsList = Session["MenuRightsList"];
                    ViewBag.RightAdd = Session["RightAdd"]?.ToString();
                    ViewBag.RightEdit = Session["RightEdit"]?.ToString();
                    ViewBag.RightDelete = Session["RightDelete"]?.ToString();
                    ViewBag.RightDisplay = Session["RightDisplay"]?.ToString();

                    ViewBag.MenuId = Session["MenuId"]?.ToString();

                    if (Session["ParentMenuId"] != null)
                    {
                        var parentMenuId = Convert.ToInt32(Session["ParentMenuId"]);
                        var firstOrDefault = _db.Tbl_MenuMaster.FirstOrDefault(x => x.MenuId == parentMenuId);
                        if (firstOrDefault != null)
                        {
                            var mainParentMenuId = Convert.ToInt32(firstOrDefault.ParentId);
                            ViewBag.ParentMenuId = Session["ParentMenuId"].ToString();
                            if (mainParentMenuId != 0)
                            {
                                ViewBag.MainParentMenuId = mainParentMenuId;
                            }
                        }
                    }

                    var appName = _db.Tbl_Param.FirstOrDefault(p => p.RefType == "AppName");
                    ViewBag.AppName = appName != null ? appName.Description : "";
                }
            }
        }
	}
}