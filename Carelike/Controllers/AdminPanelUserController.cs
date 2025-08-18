using System;
using System.IO;
using System.Linq;
using Carelike.Models.AdminModel;
using Carelike.Models;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public sealed class AdminPanelUserController : SessionController
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();
        private readonly CareLikeDbEntities _dbCare = new CareLikeDbEntities();
        private readonly AdminPanelUserRepository _userRepo = new AdminPanelUserRepository();

        #region AdminPanel User
        /// <summary>
        /// Get AdminPanel Userlist
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ActionResult AdminPanelUser(int? userId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                RoleList(null);
                if (userId == null || userId == 0)
                    return View();
                ViewBag.Edit = "Edit";
                var data = _userRepo.GetUserById(Convert.ToInt32(userId));
                ViewBag.UserImage = !string.IsNullOrEmpty(data.Image) ? data.Image : "../Content/images/notavailable.png";
                TempData["UserImage"] = data.Image;
                return PartialView("P_Main", data);
            }
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region AdminPanelUser Post
        /// <summary>
        /// Save AdminPanel User
        /// </summary>
        /// <param name="users"></param>
        /// <returns>List of users</returns>
        [ValidateInput(false)]
        [HttpPost]        
        public ActionResult AdminPanelUser(AdminPanelUserModel users)
        {
            ViewBag.SelectedRole = "User";
            if (TempData["UserImage"] != null && !string.IsNullOrEmpty(TempData["UserImage"].ToString()))
                users.Image = TempData["UserImage"].ToString();
            var status = _userRepo.SaveUser(users);
            if (status)
                ViewBag.SuccessMessage = "User saved successfully. :)";
            else
                ViewBag.ErrorMessage = "Please try again. :(";
            return PartialView("P_List");
        }
        #endregion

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

        #region User Pagination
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
            var data = model.ToList();
            var roleId = Convert.ToInt32(Session["RoleId"]);
            var userId = Convert.ToInt32(Session["UserId"]);
            var count = "0";

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                count = data[i].TotalRows.ToString();
                var subaray = new string[6];
                if (data[i].RoleId != 1)
                {
                    if (roleId != data[i].RoleId)
                        subaray[0] =
                            "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].UserId +
                            "' name='chk_" + data[i].UserId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                    else
                        subaray[0] = "<span>&nbsp;</span>";
                }
                else
                    subaray[0] = "<span>&nbsp;</span>";
                subaray[1] = data[i].Name;
                subaray[2] = data[i].RoleName;
                subaray[3] = data[i].Email;

                if (roleId != data[i].RoleId)
                {
                    if (data[i].IsActive)
                        subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].UserId +
                                     "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                    else
                        subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].UserId +
                                     "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                    subaray[5] = "";
                    if (ViewBag.RightEdit == "True")
                        subaray[5] =
                            "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/AdminPanelUser/AdminPanelUser?userId=" +
                            data[i].UserId + "' title='Edit'></a>";
                    if (ViewBag.RightDelete == "True")
                        subaray[5] +=
                            "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" +
                            data[i].UserId + "')></a>";

                    if (data[i].IsActive)
                    {
                        subaray[5] += "  <a href='/Login/DirectLogin?username=" + data[i].Username + "&password=" +
                                      data[i].Password + "' title='Login' class='btn ink-reaction btn-floating-action btn-sm btn-info fa fa-sign-in'></a>";
                    }
                }
                else
                {
                    subaray[4] = data[i].IsActive ? "Yes" : "No";
                    subaray[5] = "";
                    if (roleId == data[i].RoleId && userId == data[i].UserId)
                        if (ViewBag.RightEdit == "True")
                            subaray[5] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/AdminPanelUser/AdminPanelUser?userId=" + data[i].UserId + "' title='Edit'></a>";
                }
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Checkusernamevalidation      
        /// <summary>
        /// Checkusernamevalidation
        /// </summary>
        /// <param name="cUserName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult Checkusernamevalidation(string cUserName, int id =0)
        {
            var flag = false;
            //var count = (from m in _db.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.UserId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            int count = 0;
            count += (from m in _db.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.UserId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _dbCare.Customers where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;            
            count += (from m in _db.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Parent List
        /// <summary>
        /// Parent RoleList
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public string RoleList(int? roleId)
        {
            using (var db = new CarelikeThemeEntities())
            {
                var sessioRoleId = Convert.ToInt32(Session["RoleId"]);
                var roleList = (from rm in db.Tbl_RoleMaster
                                where rm.IsActive && rm.IsDeleted == false
                                select new { rm.RoleId, rm.RoleName }).ToList();

                if (sessioRoleId != 1)
                    roleList = roleList.Where(m => m.RoleId != 1).ToList();
                ViewBag.RoleData = roleId != 0 ? new SelectList(roleList, "RoleId", "RoleName", roleId) : new SelectList(roleList, "RoleId", "RoleName");
            }
            return "Yes";
        }
        #endregion

        #region Upload File
        /// <summary>
        /// Upload Image
        /// </summary>
        [HttpPost]
        public void Upload()
        {
            for (var i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];
                if (file != null)
                {
                    var path = Path.Combine(Server.MapPath("~/Content/Upload/"), DateTime.Now.Ticks + Path.GetExtension(file.FileName));
                    file.SaveAs(path);
                    var base64Path = General.ConvertImageToBase64(path);
                    if (System.IO.File.Exists(path) && base64Path.Length > 10)
                        System.IO.File.Delete(path);
                    TempData["UserImage"] = base64Path;
                }
            }
        }
        #endregion
    }
}