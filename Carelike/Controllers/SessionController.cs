using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class SessionController : Controller
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["UserId"] != null)
            {
                if (Session["RoleId"] != null)
                {
                    ViewBag.UserId = Session["UserId"].ToString();
                    ViewBag.EncUserId = Session["UserId"].ToString();
                    ViewBag.Role = Session["Role"].ToString();
                    ViewBag.Name = Session["Name"].ToString();

                    Session["MenuRightsList"] = RightsListRepository.GetRightsList();

                    if (Session["Role"] != null && Session["Role"].ToString() == "User")
                    {
                        ViewBag.ApiGenerator = "";
                    }
                    else if (Session["Role"] != null && Session["Role"].ToString() == "Company")
                    {
                        ViewBag.ApiGenerator = "API Generator";
                    }
                    else if (Session["Role"] != null && Session["Role"].ToString() == "DataImporter")
                    {
                        ViewBag.ApiGenerator = "Data Importer";
                    }
                    else if (Session["Role"] != null && Session["Role"].ToString() == "Data Importer")
                    {
                        ViewBag.ApiGenerator = "Data Importer";
                    }
                    else
                    {
                        ViewBag.ApiGenerator = "";
                    }

                    ViewBag.MenuRightsList = Session["MenuRightsList"];
                    ViewBag.RightAdd = Session["RightAdd"] != null ? Session["RightAdd"].ToString() : null;
                    ViewBag.RightEdit = Session["RightEdit"] != null ? Session["RightEdit"].ToString() : null;
                    ViewBag.RightDelete = Session["RightDelete"] != null ? Session["RightDelete"].ToString() : null;
                    ViewBag.RightDisplay = Session["RightDisplay"] != null ? Session["RightDisplay"].ToString() : null;
                    ViewBag.MenuId = Session["MenuId"] != null ? Session["MenuId"].ToString() : null;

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