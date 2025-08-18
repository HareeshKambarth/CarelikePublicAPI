using System;
using System.Linq;
using Carelike.Models;
using System.Web.Mvc;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class MenuController : SessionController
    {
        private readonly MenuRepository _menuRepo = new MenuRepository();
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        /// <summary>
        /// Get Menu
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public ActionResult Menu(int menuId = 0)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                IconList(null);
                if (menuId == 0)
                {
                    ViewBag.ParentMenuList = _db.Tbl_MenuMaster.Where(m => m.ParentId == null && m.MenuId != 6).ToList().Where(e => e.IsActive && e.IsDeleted == false).Select(e => new SelectListItem { Text = e.MenuName, Value = e.MenuId.ToString() }).ToList();
                    ViewBag.FormType = "";
                    ViewBag.Iconname = null;
                }
                else
                {
                    ViewBag.FormType = "Edit";
                    var menuData = _menuRepo.GetMenuDataById(menuId);
                    var parentMenuList = _db.Tbl_MenuMaster.Where(m => m.ParentId == null && m.MenuId != 6).AsEnumerable().Where(e => e.IsActive && e.IsDeleted == false).Select(e => new SelectListItem { Text = e.MenuName, Value = e.MenuId.ToString(), Selected = e.MenuId.ToString().Contains(menuData.ParentMenuId.ToString()) }).ToList();
                    ViewBag.ParentMenuList = parentMenuList;
                    ViewBag.Iconname = menuData.Iconname;
                    Session["Menuiconid"] = menuData.MenuIcon;
                    return PartialView("P_Main", menuData);
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region Menu Post Data
        /// <summary>
        /// Save Menu
        /// </summary>
        /// <param name="menuData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Menu(MenuModel menuData)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["Menuiconid"])))
                    menuData.MenuIcon = Convert.ToInt32(Session["Menuiconid"]);

                var flag = _menuRepo.SaveMenu(menuData);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Menu saved successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete Menu
        /// <summary>
        /// Delete Menu
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public ActionResult DeleteMenu(int menuId)
        {
            if (!string.IsNullOrEmpty(Session["UserId"].ToString()))
            {
                var flag = _menuRepo.DeleteMenu(menuId);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Menu deleted successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string menuIds)
        {
            var data = _menuRepo.DeleteAllMenus(menuIds.TrimEnd(','));
            if (data)
                ViewBag.SuccessMessage = "All selected menus deleted successfully. :)";
            else
                ViewBag.ErrorMessage = "Please try again. :(";
            return PartialView("P_List");
        }
        #endregion

        #region SetActiveDeactive
        /// <summary>
        /// Set Active Deactive Menu
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int menuId)
        {
            if (!string.IsNullOrEmpty(Session["UserId"].ToString()))
                ViewBag.SuccessMessage = _menuRepo.SetActiveDeactive(menuId);
            return PartialView("P_List");
        }
        #endregion

        #region Custome Paging
        /// <summary>
        /// FnPaging
        /// </summary>
        /// <returns></returns>
        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            var model = _menuRepo.GetMenuList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var count = "0";
            var data = model.ToList();

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                count = data[i].TotalRows.ToString();
                var subaray = new string[7];
                subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].MenuId + "' name='chk_" + data[i].MenuId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[1] = data[i].MenusName;
                subaray[2] = data[i].ControllerName;
                subaray[3] = data[i].ActionName;
                subaray[4] = data[i].OrderBy.ToString();

                if (data[i].IsActive)
                    subaray[5] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].MenuId +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[5] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].MenuId +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[6] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[6] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/Menu/Menu?menuId=" + data[i].MenuId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[6] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteMenu('" + data[i].MenuId + "')></a>";
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region IconList
        /// <summary>
        /// IconList
        /// </summary>
        /// <param name="icon"></param>
        /// <returns></returns>
        public string IconList(string icon)
        {
            using (var db = new CarelikeThemeEntities())
            {
                var iconList = (from rm in db.Tbl_MenuIcon
                                orderby rm.DisplayHTML
                                select new { IconClass = rm.IconClass.Replace("glyphicon glyphicon-", ""), rm.Id }).ToList();
                ViewBag.IconList = !string.IsNullOrEmpty(icon) ? new SelectList(iconList, "Id", "IconClass", icon) : new SelectList(iconList, "Id", "IconClass");
            }
            return "Yes";
        }
        #endregion

        /// <summary>
        /// Menu Icon List
        /// </summary>
        /// <returns></returns>
        public ActionResult MenuIconList()
        {
            var model = new MenuModel();
            using (var db = new CarelikeThemeEntities())
            {
                var iconList = (from rm in db.Tbl_MenuIcon
                                orderby rm.DisplayHTML
                                select new { rm.IconClass, rm.Id }).ToList();
                model.MenuList = (from i in iconList
                                  select new SelectListItem()
                                  {
                                      Text = i.IconClass,
                                      Value = Convert.ToString(i.Id)
                                  }).ToList();
            }
            return PartialView("MenuIcons", model);
        }

        /// <summary>
        /// Click Menu Icons
        /// </summary>
        /// <param name="menuiconid"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ClickMenuIcons(string menuiconid)
        {
            Session["Menuiconid"] = string.Empty;
            Session["Menuiconid"] = menuiconid;
            return Json(new { data = menuiconid }, JsonRequestBehavior.AllowGet);
        }
    }
}