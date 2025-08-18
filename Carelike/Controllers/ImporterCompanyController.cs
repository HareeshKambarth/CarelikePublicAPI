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
    public class ImporterCompanyController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();
        private readonly ImporterCompanyRepository _custRepo = new ImporterCompanyRepository();

        #region GET: ImporterCompany
        /// <summary>
        /// GET: ImporterCompany
        /// </summary>
        /// <param name="importerCompanyId"></param>
        /// <returns></returns>
        public ActionResult ImporterCompany(int? importerCompanyId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var menuIds = new int[] { 29, 30 };
                if (importerCompanyId == null || importerCompanyId == 0)
                {
                    ViewBag.Edit = "";
                    ViewBag.MenuList = _dbTheme.Tbl_MenuMaster.Where(m => menuIds.Contains(m.MenuId)).ToList().Where(e => e.IsActive && e.IsDeleted == false).ToList();
                    return View();
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var data = _custRepo.GetImporterCompanyById(Convert.ToInt32(importerCompanyId));
                    ViewBag.MenuList = _dbTheme.Tbl_MenuMaster.Where(m => menuIds.Contains(m.MenuId)).ToList().Where(e => e.IsActive && e.IsDeleted == false).ToList();
                    return PartialView("P_Main", data);
                }
            }
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region Save ImporterCompany
        /// <summary>
        /// ImporterCompany
        /// </summary>
        /// <param name="importerCompany"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult ImporterCompany(ImporterCompanyModel importerCompany, string[] menuGroup)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.SelectedRole = "User";
                var status = _custRepo.SaveImporterCompany(importerCompany, menuGroup);
                if (status)
                    ViewBag.SuccessMessage = "Company saved successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete ImporterCompany
        /// <summary>
        /// Delete ImporterCompany
        /// </summary>
        /// <param name="importerCompanyId"></param>
        /// <returns></returns>
        public ActionResult Delete(int importerCompanyId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteImporterCompany(importerCompanyId);
                if (data)
                    ViewBag.SuccessMessage = "Company deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";


            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string companyIds)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteAllImporterCompanies(companyIds.TrimEnd(','));
                if (data)
                    ViewBag.SuccessMessage = "All selected Companies deleted successfully. :)";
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
        /// <param name="importerCompanyId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int importerCompanyId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var model = _custRepo.SetActiveDeactive(importerCompanyId);
                ViewBag.SuccessMessage = "Company " + model + " successfully. :)";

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
            var searchpara = Request.Params["sSearch"] ?? "";
            var sortablecol = Request.Params["iSortCol_0"] ?? "";
            var sortorder = Request.Params["sSortDir_0"] ?? "";
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            var model = _custRepo.GetImporterCompaniesList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            int userId = 0;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
            }
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[6];
                subaray[0] = data[i].CompanyName;
                subaray[1] = data[i].FirstName + " " + data[i].LastName;
                subaray[2] = data[i].Email;
                subaray[3] = data[i].PhoneNumber;

                subaray[4] = "";
                if (data[i].Active)
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].CompanyId +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].CompanyId +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[5] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[5] =
                        "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/ImporterCompany/ImporterCompany?importerCompanyId=" + data[i].CompanyId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[5] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + data[i].CompanyId + "')></a>";

                if (data[i].Active)
                {
                    subaray[5] += "  <a href='/Login/DirectLogin?username=" + data[i].Username + "&password=" +
                                  data[i].Password + "&parentUserId="+ userId + "' title='Login' class='btn ink-reaction btn-floating-action btn-sm btn-info fa fa-sign-in'></a>";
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
            //var count = (from m in _db.importerCompanys where m.Username == cUserName && m.importerCompanyId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            int count = 0;
            count += (from m in _db.ImporterCompanies where m.Username == cUserName && m.CompanyId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _dbTheme.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.ImporterCompanyId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _dbTheme.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}