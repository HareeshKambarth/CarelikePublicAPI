using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Enum;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class ImporterUserController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();
        private readonly ImporterUserRepository _custRepo = new ImporterUserRepository();
        // GET: ImporterUser
        #region GET: ImporterUser
        /// <summary>
        /// ImporterUser
        /// </summary>
        /// <param name="importerUserId"></param>
        /// <returns></returns>
        public ActionResult ImporterUser(int? importerUserId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var roleIds = new int[] { 8, 9 };
                if (importerUserId == null || importerUserId == 0)
                {
                    ViewBag.Edit = "";
                    ViewBag.RoleList = _dbTheme.Tbl_RoleMaster.Where(m => roleIds.Contains(m.RoleId)).ToList().Where(e => e.IsActive && e.IsDeleted == false).Select(e => new SelectListItem { Text = e.RoleName, Value = e.RoleId.ToString(CultureInfo.InvariantCulture) }).ToList();
                    return View();
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var data = _custRepo.GetImporterUserById(Convert.ToInt32(importerUserId));
                    var roleList = (from rm in _dbTheme.Tbl_RoleMaster
                                    where rm.IsActive && rm.IsDeleted == false && roleIds.Contains(rm.RoleId)
                                    select new { rm.RoleId, rm.RoleName }).ToList();
                    ViewBag.RoleList = new SelectList(roleList, "RoleId", "RoleName", data.UserType);
                    return PartialView("P_Main", data);
                }
            }
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region Save ImporterUser
        /// <summary>
        /// ImporterUser
        /// </summary>
        /// <param name="importerUser"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult ImporterUser(ImporterUserModel importerUser)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.SelectedRole = "User";
                try
                {
                }
                catch { }

                var status = _custRepo.SaveImporterUser(importerUser);
                if (status)
                    ViewBag.SuccessMessage = "User saved successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";


            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete ImporterUser
        /// <summary>
        /// Delete ImporterUser
        /// </summary>
        /// <param name="importerUserId"></param>
        /// <returns></returns>
        public ActionResult Delete(int importerUserId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteImporterUser(importerUserId);
                if (data)
                    ViewBag.SuccessMessage = "User deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";


            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string companyIds)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteAllImporterUsers(companyIds.TrimEnd(','));
                if (data)
                    ViewBag.SuccessMessage = "All selected users deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";


            }
            return PartialView("P_List");
        }
        #endregion

        #region Set Active Deactive
        /// <summary>
        /// Set Active Deactive
        /// </summary>
        /// <param name="importerUserId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int importerUserId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var model = _custRepo.SetActiveDeactive(importerUserId);
                ViewBag.SuccessMessage = "User " + model + " successfully. :)";

            }
            return PartialView("P_List");
        }
        #endregion

        #region FnPaging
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

            var model = _custRepo.GetImporterUsersList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[6];
                subaray[0] = data[i].FirstName + " " + data[i].LastName;
                subaray[1] = data[i].Email;
                subaray[2] = data[i].PhoneNumber;
                subaray[3] = data[i].UserType == (int)UserRole.IdentityReviewer ? UserRole.IdentityReviewer.ToString() : UserRole.DataFeedReviewer.ToString();
                subaray[4] = "";
                if (data[i].IsActive)
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ImporterUserId +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ImporterUserId +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[5] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[5] =
                        "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/ImporterUser/ImporterUser?importerUserId=" + data[i].ImporterUserId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[5] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + data[i].ImporterUserId + "')></a>";

                if (data[i].IsActive)
                {
                    subaray[5] += "  <a href='/Login/DirectLogin?username=" + data[i].Username + "&password=" +
                                  data[i].Password + "' title='Login' class='btn ink-reaction btn-floating-action btn-sm btn-info fa fa-sign-in'></a>";
                }

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Checkusernamevalidation
        /// <summary>
        /// Check username validation
        /// </summary>
        /// <param name="cUserName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult Checkusernamevalidation(string cUserName, int id = 0)
        {
            var flag = false;
            //var count = (from m in _db.importerUsers where m.Username == cUserName && m.importerUserId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            int count = 0;
            count += (from m in _db.ImporterUsers where m.Username == cUserName && m.ImporterUserId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count == 0)
            {
                count += (from m in _dbTheme.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.ImporterUserId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            }
            if (count == 0)
            {
                count += (from m in _dbTheme.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            }
            if (count == 0)
            {
                count += (from m in _db.ImporterCompanies where m.Username == cUserName && m.CompanyId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            }
            
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}