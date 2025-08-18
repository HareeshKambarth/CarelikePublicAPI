using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class RightsMasterController : SessionController
    {
        /// <summary>
        /// Get Rights
        /// </summary>
        /// <returns></returns>
        public ActionResult RightsMaster()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                using (new RightsMasterRepository())
                {
                    Session["RightEdit"] = "";
                    var model = RightsMasterRepository.GetRightsDetails();
                    RoleList(null);
                    return View(model);
                }
            }
            return RedirectToAction("Login", "Login");
        }

        /// <summary>
        /// Add Rights
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AddRights(int roleId, string[] menuData)
        {
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    #region Remove rights first from table
                    db.Database.ExecuteSqlCommand("Delete from Tbl_RightsMaster where RoleId = '" + roleId + "'");
                    #endregion

                    #region If rights are not for Super Admin then Update Rights for all users for that particular role

                    foreach (var item in menuData)
                    {
                        var menus = item.Split(',');
                        var menuId = menus[0];
                        bool? add = Convert.ToBoolean(menus[1]);
                        bool? edit = Convert.ToBoolean(menus[2]);
                        bool? delete = Convert.ToBoolean(menus[3]);
                        bool? display = Convert.ToBoolean(menus[4]);

                        var right = new RightsMasterModel
                        {
                            MenuId = int.Parse(menuId),
                            RoleId = roleId,
                            Add = add,
                            Edit = edit,
                            Display = display,
                            Delete = delete,
                            ClientId = null,
                            UserId = null,
                            CreatedBy = Convert.ToInt32(System.Web.HttpContext.Current.Session["UserId"]),
                            CreatedDate = DateTime.Now
                        };
                        using (new RightsMasterRepository())
                        {
                            RightsMasterRepository.AddRights(right);
                        }
                    }
                    #endregion

                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("RightsMasterController AddRights", e.Message);
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Menu List Filter
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public ActionResult MenuListFilter(int roleId)
        {
            var getComData = RightsMasterRepository.GetRightsByRoleId(roleId);
            return Json(getComData, JsonRequestBehavior.AllowGet);
        }

        #region Role List
        /// <summary>
        /// Get Role List
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public string RoleList(string role)
        {
            var roleid = Convert.ToInt32(Session["RoleId"].ToString());
            using (var db = new CarelikeThemeEntities())
            {
                if (roleid == 1)
                {
                    var roleList = (from rm in db.Tbl_RoleMaster
                                    where rm.IsDeleted == false && rm.IsActive && rm.RoleId <= 2
                                    select new { rm.RoleId, rm.RoleName, rm.DisplayOrder }).Distinct().OrderBy(r => r.RoleName).ToList();
                    ViewBag.roleList = !string.IsNullOrEmpty(role) ? new SelectList(roleList, "RoleId", "RoleName", role) : new SelectList(roleList, "RoleId", "RoleName");
                }
                else
                {
                    var roleList = (from rm in db.Tbl_RoleMaster
                                    where rm.IsDeleted == false && rm.IsActive && rm.RoleId >= roleid
                                    select new { rm.RoleId, rm.RoleName, rm.DisplayOrder }).Distinct().OrderBy(r => r.RoleName).ToList();
                    ViewBag.roleList = !string.IsNullOrEmpty(role) ? new SelectList(roleList, "RoleId", "RoleName", roleid) : new SelectList(roleList, "RoleId", "RoleName");
                }
            }
            return "Yes";
        }
        #endregion

        /// <summary>
        /// Manage Root Menu
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public JsonResult ManageRootMenu(int roleId, int menuId)
        {
            using (var db = new CarelikeThemeEntities())
            {
                var getComData = (from c in db.Tbl_MenuMaster where c.MenuId == menuId && c.ParentId != null select c).ToList();
                if (getComData.Any())
                {
                    int? parentId = 0;
                    foreach (var item in getComData)
                        parentId = item.ParentId;
                    getComData = (from c in db.Tbl_MenuMaster where c.IsActive && c.IsDeleted == false && c.ParentId == parentId select c).ToList();
                }
                return Json(getComData, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Get Parent Menu By Child
        /// </summary>
        /// <param name="childMenuId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public ActionResult GetParentMenuByChild(int childMenuId, int roleId)
        {
            int? parentid = 0;
            using (var db1 = new CarelikeThemeEntities())
            {
                var data = db1.Tbl_MenuMaster.Where(m => m.MenuId == childMenuId).ToList();
                if (data.Count > 0)
                {
                    parentid = data.First().ParentId;
                    var menu = db1.Sp_GetParentMenuByChildId(parentid, roleId).ToList();
                    return Json(new { parentid, menu }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { parentid, }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Get Parent Menu By Child Menu
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public ActionResult GetParentMenuByChild_MenuMaster(int parentId)
        {
            var parentid = string.Empty;
            using (var db1 = new CarelikeThemeEntities())
            {
                var menu = db1.Tbl_MenuMaster.Where(m => m.ParentId == parentId && m.IsActive).ToList();
                return Json(new { parentid, menu }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// All Menu List
        /// </summary>
        /// <returns></returns>
        public JsonResult AllMenuList()
        {
            using (var db = new CarelikeThemeEntities())
            {
                var getComData = db.Sp_MenuRightsList().ToList();
                return Json(getComData, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
