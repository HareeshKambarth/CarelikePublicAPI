using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using Carelike.Models;
namespace Carelike.Controllers
{
    public class LicenseMasterController : SessionController
    {
        private readonly LicenseRepository _objRepo = new LicenseRepository();
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();

        /// <summary>
        /// Get License
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns></returns>
        public ActionResult License(int? licenseId)
        {
            var categoryGroupList = (from c in _db.CategoryGroups
                            select new { c.CategoryGroupId, c.CategoryGroupName }).OrderBy(m=>m.CategoryGroupName).ToList();

            

            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (string.IsNullOrEmpty(licenseId.ToString()))
                {
                    ViewBag.FormType = "";
                    var profileDefinitionList = (from c in _db.ProfileDefinitions
                                                 select new { c.ProfileDefinitionId, c.ProfileDefinitionName }).OrderBy(m => m.ProfileDefinitionName).ToList();
                    ViewBag.CategoryGroupList = new SelectList(categoryGroupList, "CategoryGroupId", "CategoryGroupName", "");
                    ViewBag.ProfileDefinitionList = new SelectList(profileDefinitionList, "ProfileDefinitionId", "ProfileDefinitionName", "");
                }
                else
                {
                    ViewBag.FormType = "Edit";
                    var licenseData = _objRepo.GetLicenseDataById(Convert.ToInt32(licenseId));
                    var profileDefinitionList = (from c in _db.ProfileDefinitions
                        where c.CategoryGroupId == licenseData.CategoryGroupId
                        select new {c.ProfileDefinitionId, c.ProfileDefinitionName}).OrderBy(
                            m => m.ProfileDefinitionName).ToList();

                    ViewBag.CategoryGroupList = new SelectList(categoryGroupList, "CategoryGroupId", "CategoryGroupName", licenseData.CategoryGroupId);
                    ViewBag.ProfileDefinitionList = new SelectList(profileDefinitionList, "ProfileDefinitionId", "ProfileDefinitionName", licenseData.ProfileDefinitionId);
                    return PartialView("P_Main", licenseData);
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region License Post Data
        /// <summary>
        /// Save License
        /// </summary>
        /// <param name="licenseData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult License(LicenseModel licenseData)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _objRepo.SaveLicense(licenseData);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "License saved successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete License
        /// <summary>
        /// Set Active Deactive License
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns></returns>
        public ActionResult DeleteLicense(int? licenseId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _objRepo.DeleteLicense(Convert.ToInt32(licenseId));
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Record deleted successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }

        //public ActionResult DeleteAll(string roleIds)
        //{
        //    var data = _roleRepo.DeleteAllRole(roleIds.TrimEnd(','));
        //    if (data)
        //        ViewBag.SuccessMessage = "All selected roles deleted successfully. :)";
        //    else
        //        ViewBag.ErrorMessage = "Please try again. :(";
        //    return PartialView("P_List");
        //}
        #endregion

        #region SetActiveDeactive
        /// <summary>
        /// Active-Deactive License
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int? licenseId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                ViewBag.SuccessMessage = _objRepo.SetActiveDeactive(Convert.ToInt32(licenseId));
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

            var model = _objRepo.GetLicenseList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.ToList();
            var count = model.ToList().Count;
            var roleId = Convert.ToInt32(System.Web.HttpContext.Current.Session["RoleId"].ToString());
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                // count = data[i].TotalRows.ToString();
                var subaray = new string[15];
                subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].LicenseId + "' name='chk_" + data[i].LicenseId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[1] = data[i].FirstName;
                subaray[2] = data[i].LastName;
                subaray[3] = data[i].Address1;
                subaray[4] = data[i].Pincode;
                subaray[5] = data[i].State;
                subaray[6] = data[i].Country;
                subaray[7] = data[i].Phone;
                subaray[8] = data[i].Fax;
                subaray[9] = data[i].Email;
                subaray[10] = data[i].WebSite;
                subaray[11] = data[i].CategoryGroupName;
                subaray[12] = data[i].ProfileDefinitionName;
                if (roleId == 1)
                {
                    if (data[i].IsActive)
                        subaray[13] = "Yes";
                    else
                        subaray[13] = "No";
                }
                else
                {
                    if (data[i].IsActive)
                        subaray[13] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].LicenseId +
                                     "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                    else
                        subaray[13] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].LicenseId +
                                     "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                }

                subaray[14] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[14] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/LicenseMaster/License?licenseId=" + data[i].LicenseId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[14] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteLicense('" + data[i].LicenseId + "')></a>";
                strarr[i] = subaray;
            }

            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region GetProfileDefinition
        /// <summary>
        /// Get Profile Definition List
        /// </summary>
        /// <param name="categoryGroupId"></param>
        /// <returns></returns>
        public JsonResult GetProfileDefinition(int categoryGroupId)
        {
            var profileDefinitionList = (from c in _db.ProfileDefinitions
                                         where c.CategoryGroupId == categoryGroupId
                                         select new { c.ProfileDefinitionId, c.ProfileDefinitionName }).OrderBy(
                           m => m.ProfileDefinitionName).ToList();

            return Json(profileDefinitionList, JsonRequestBehavior.AllowGet);

        }
        #endregion
	}
}