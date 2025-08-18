using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class RoleController : SessionController
    {
        private readonly RoleRepository _roleRepo = new RoleRepository();

        /// <summary>
        /// Get Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public ActionResult Role(int? roleId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (string.IsNullOrEmpty(roleId.ToString()))
                    ViewBag.FormType = "";
                else
                {
                    ViewBag.FormType = "Edit";
                    var roleData = _roleRepo.GetRoleDataById(Convert.ToInt32(roleId));
                    return PartialView("P_Main", roleData);
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region Role Post Data
        /// <summary>
        /// Save Role
        /// </summary>
        /// <param name="roleData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Role(RoleModel roleData)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _roleRepo.SaveRole(roleData);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Role saved successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete Role
        /// <summary>
        /// Delete Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public ActionResult DeleteRole(int? roleId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _roleRepo.DeleteRole(Convert.ToInt32(roleId));
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Record deleted successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string roleIds)
        {
            var data = _roleRepo.DeleteAllRole(roleIds.TrimEnd(','));
            if (data)
                ViewBag.SuccessMessage = "All selected roles deleted successfully. :)";
            else
                ViewBag.ErrorMessage = "Please try again. :(";
            return PartialView("P_List");
        }
        #endregion

        #region SetActiveDeactive
        /// <summary>
        /// Set Active Deactive Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int? roleId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                ViewBag.SuccessMessage = _roleRepo.SetActiveDeactive(Convert.ToInt32(roleId));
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

            var model = _roleRepo.GetRoleList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.ToList();
            var count = "0";
            var roleId = Convert.ToInt32(System.Web.HttpContext.Current.Session["RoleId"].ToString());
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                count = data[i].TotalRows.ToString();
                var subaray = new string[5];
                subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].RoleId + "' name='chk_" + data[i].RoleId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[1] = data[i].RoleName;
                subaray[2] = data[i].RoleDesc;

                if (roleId == 1)
                {
                    if (data[i].IsActive)
                        subaray[3] = "Yes";
                    else
                        subaray[3] = "No";
                }
                else
                {
                    if (data[i].IsActive)
                        subaray[3] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].RoleId +
                                     "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                    else
                        subaray[3] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].RoleId +
                                     "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                }
                
                subaray[4] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[4] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/Role/Role?roleId=" + data[i].RoleId + "' title='Edit'></a>";
                //if (ViewBag.RightDelete == "True")
                //    subaray[4] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteRole('" + data[i].RoleId + "')></a>";
                strarr[i] = subaray;
            }

            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);

        }
        #endregion
    }
}