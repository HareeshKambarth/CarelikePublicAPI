using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class SearchUserController : SessionController
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();
        private readonly SearchUserRepository _userRepo = new SearchUserRepository();

        public ActionResult SearchUser(int? userId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.LoginLink = General.Sitename() + "/Search";
                if (userId == null || userId == 0)
                    return View();
                ViewBag.Edit = "Edit";
                var data = _userRepo.GetUserById(Convert.ToInt32(userId));
                return PartialView("P_Main", data);
            }
            return RedirectToAction("Login", "SearchLogin");
        }

        [ValidateInput(false)]
        [HttpPost]
        public ActionResult SearchUser(SearchUserModel users)
        {
            ViewBag.SelectedRole = "User";
            var status = _userRepo.SaveUser(users);
            if (status)
                ViewBag.SuccessMessage = "User saved successfully. :)";
            else
                ViewBag.ErrorMessage = "Please try again. :(";
            return PartialView("P_List");
        }

        #region Delete User
        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>List of users</returns>
        public ActionResult Delete(int userId)
        {
            var data = _userRepo.DeleteUser(userId);
            if (data)
                ViewBag.SuccessMessage = "User deleted successfully. :)";
            else
                ViewBag.ErrorMessage = "Please try again. :(";
            return PartialView("P_List");
        }

        /// <summary>
        /// Delete All
        /// </summary>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public ActionResult DeleteAll(string userIds)
        {
            var data = _userRepo.DeleteAllUsers(userIds.TrimEnd(','));
            if (data)
                ViewBag.SuccessMessage = "All selected users deleted successfully. :)";
            else
                ViewBag.ErrorMessage = "Please try again. :(";
            return PartialView("P_List");
        }
        #endregion

        #region Set Active Deactive
        /// <summary>
        /// Set Active Deactive
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int userId)
        {
            var model = _userRepo.SetActiveDeactive(userId);
            ViewBag.SuccessMessage = "User " + model + " successfully. :)";
            return PartialView("P_List");
        }
        #endregion

        #region Domain Pagination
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

            var model = _userRepo.GetUsersList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var roleId = Convert.ToInt32(Session["RoleId"]);
            var userId = Convert.ToInt32(Session["UserId"]);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[4];
                if (roleId != data[i].RoleId)
                    subaray[0] =
                        "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].Id +
                        "' name='chk_" + data[i].Id + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                else
                    subaray[0] = "<span>&nbsp;</span>";

                subaray[1] = data[i].Domain;

                if (roleId != data[i].RoleId)
                {
                    if (data[i].IsActive)
                        subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].Id +
                                     "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                    else
                        subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].Id +
                                     "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                    subaray[3] = "";
                    if (ViewBag.RightEdit == "True")
                        subaray[3] =
                            "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/SearchUser/SearchUser?userId=" +
                            data[i].Id + "' title='Edit'></a>";
                    if (ViewBag.RightDelete == "True")
                        subaray[3] +=
                            "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" +
                            data[i].Id + "')></a>";
                }
                else
                {
                    subaray[2] = data[i].IsActive ? "Yes" : "No";
                    subaray[3] = "";
                    if (roleId == data[i].RoleId && userId == data[i].Id)
                        if (ViewBag.RightEdit == "True")
                            subaray[3] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/SearchUser/SearchUser?userId=" + data[i].Id + "' title='Edit'></a>";
                }
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region CheckDomainValidation
        /// <summary>
        /// CheckDomainValidation
        /// </summary>
        /// <param name="domainName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult CheckDomainValidation(string domainName, int id = 0)
        {
            var flag = false;
            int count = 0;
            count += (from m in _db.Tbl_SearchUsers where m.Name == domainName && m.Id != id && m.IsDeleted == false select new { m.Name }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}