using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class ResourceProviderController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();
        private readonly ResourceProviderRepository _custRepo = new ResourceProviderRepository();

        // GET: ResourceProvider
        #region GET: ResourceProvider
        /// <summary>
        /// GET: ResourceProvider
        /// </summary>
        /// <param name="resourceProviderId"></param>
        /// <returns></returns>
        public ActionResult ResourceProvider(int? resourceProviderId,string showDtlPage)
        {
            ViewBag.showDtlPage = showDtlPage;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var uId = Convert.ToInt32(Session["UserId"].ToString());
                if (resourceProviderId == null || resourceProviderId == 0)
                {
                    ViewBag.Edit = "";
                    CategoryList();
                    TagList();
                    return View();
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var data = (dynamic) null;
                    if (showDtlPage == "submit")
                    {
                        data = _custRepo.GetResourceProviderById(Convert.ToInt32(resourceProviderId), showDtlPage);
                    }
                    else
                    {
                        data = _custRepo.GetResourceProviderById(Convert.ToInt32(resourceProviderId), showDtlPage);
                    }

                    CategoryList();
                    TagList();
                    return PartialView("P_Main", data);
                }
            }
            return RedirectToAction("Login", "Login");
        }

        #endregion

        #region Save ResourceProvider
        /// <summary>
        /// Save ResourceProvider
        /// </summary>
        /// <param name="resourceProvider"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult ResourceProvider(ResourceProviderModel resourceProvider, FormCollection form)
        {
            ViewBag.TopicTags = null;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.SelectedRole = "User";

                if (TempData["UserImage"] != null && !string.IsNullOrEmpty(TempData["UserImage"].ToString()))
                    resourceProvider.Uploadfile = TempData["UserImage"].ToString();

                string selectedCategories = "";
                    string selectedTag = "";
                try
                {
                    selectedCategories = form["ProfileDefinitionId"];
                    selectedTag = form["ContentTagId"];
                }
                catch { }

                var userId = Convert.ToInt32(Session["UserId"].ToString());
                resourceProvider.UserId = Convert.ToInt32(Session["UserId"].ToString());
                var status = _custRepo.SaveResourceProvider(resourceProvider, selectedCategories,selectedTag, userId);
                if (status)
                    ViewBag.SuccessMessage = "ResourceProvider saved successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";
                
                CategoryList();
                TagList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete ResourceProvider
        /// <summary>
        /// Delete ResourceProvider
        /// </summary>
        /// <param name="resourceProviderId"></param>
        /// <returns></returns>
        public ActionResult Delete(int resourceProviderId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteResourceProvider(resourceProviderId);
                if (data)
                    ViewBag.SuccessMessage = "ResourceProvider deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                CategoryList();
            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string userIds)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteAllResourceProviders(userIds.TrimEnd(','));
                if (data)
                    ViewBag.SuccessMessage = "All selected resourceProviders deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                CategoryList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete ResourceProviderDtl
        /// <summary>
        /// Delete ResourceProviderDtl
        /// </summary>
        /// <param name="resourceProviderDtlId"></param>
        /// <returns></returns>
        public ActionResult DeleteResourceProviderDtl(int resourceProviderDtlId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteResourceProviderDtl(resourceProviderDtlId);
                if (data)
                    ViewBag.SuccessMessage = "ResourceProvider deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                //CategoryList();
            }
            return PartialView("P_ResourceProviderList");
        }

        #endregion

        #region Set Active Deactive
        /// <summary>
        /// Set Active Deactive
        /// </summary>
        /// <param name="resourceProviderId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int resourceProviderId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var model = _custRepo.SetActiveDeactive(resourceProviderId);
                ViewBag.SuccessMessage = "ResourceProvider " + model + " successfully. :)";

                //CategoryList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region Set Active Deactive Resource Provider Details 
        /// <summary>
        ///  Set Active Deactive Resource Provider Details 
        /// </summary>
        /// <param name="resourceProviderDtlId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactiveDtl(int resourceProviderDtlId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var model = _custRepo.SetActiveDeactiveDtl(resourceProviderDtlId);
                ViewBag.SuccessMessage = "ResourceProvider " + model + " successfully. :)";

                //CategoryList();
            }
            return PartialView("P_ResourceProviderList");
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

            var model = _custRepo.GetResourceProvidersList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[6];
                subaray[0] = data[i].Name;
                subaray[1] = Convert.ToString(data[i].ResourcesCount);
                subaray[2] = Convert.ToString(data[i].HitsCurrentMo);
                subaray[3] = Convert.ToString(data[i].HitsYtd);


                subaray[4] = "";
                if (data[i].IsActive)
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ResourceProviderId + "','Y') class='btn'>A</a>";
                else
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ResourceProviderId + "','N') class='btn'>I</a>";

                //subaray[4] = "";
                //if (data[i].IsActive)
                //    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ResourceProviderId +
                //                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                //else
                //    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ResourceProviderId +
                //                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";


                subaray[5] = "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary ' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/ResourceProvider/ResourceProvider?resourceProviderId=" + data[i].ResourceProviderId + "' title='Edit'>Edit</a>  " +
                             "<a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger' title='Delete' onclick=Ondelete('" + data[i].ResourceProviderId + "')> Delete</a> " +
                             "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary ' data-ajax-method='GET' href='/ResourceProviderDetailDisplay/FileDisplay?companyname=" + data[i].Name + "' title='Link'>Link</a>";
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region FnPagingResourceProviderDtl
        /// <summary>
        /// FnPaging Resource ProviderDtl
        /// </summary>
        /// <returns></returns>
        public JsonResult FnPagingResourceProviderDtl()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            var newResourceProviderId = Request.Params["ResourceProviderId"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            var model = _custRepo.GetResourceProvidersDtlList(newResourceProviderId, iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[7];
                subaray[0] = data[i].ContentTitle;
                subaray[1] = Convert.ToString(Convert.ToDateTime(data[i].CreatedDate).ToShortDateString());
                subaray[2] = !string.IsNullOrEmpty(Convert.ToString(data[i].FileType)) ? Convert.ToString(data[i].FileType).ToUpper() : "";
                subaray[3] = Convert.ToString(data[i].HitsCurrentMo); 
                subaray[4] = Convert.ToString(data[i].HitsYtd);

                subaray[5] = "";
                if (data[i].IsActive)
                    subaray[5] = "<a href='javascript:void(0);' onclick=SetActiveDeactiveDtl('" + data[i].ResourceProviderDtlId +
                                 "','Y') class='btn '>A</a>";
                else
                    subaray[5] = "<a href='javascript:void(0);' onclick=SetActiveDeactiveDtl('" + data[i].ResourceProviderDtlId +
                                 "','N') class='btn '>I</a>";

                //subaray[4] = "";
                //if (data[i].IsActive)
                //    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactiveDtl('" + data[i].ResourceProviderDtlId +
                //                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                //else
                //    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactiveDtl('" + data[i].ResourceProviderDtlId +
                //                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                //subaray[6] = "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/ResourceProvider/ResourceProvider?resourceProviderId=" + data[i].ResourceProviderId + "' title='Edit'></a>  <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=OnDeleteResourceProviderDtl('" + data[i].ResourceProviderDtlId + "')></a>";
                subaray[6] = "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/ResourceProvider/ResourceProvider?resourceProviderId=" + data[i].ResourceProviderId + "' title='Edit'>Edit</a>  <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger' title='Delete' onclick=OnDeleteResourceProviderDtl('" + data[i].ResourceProviderDtlId + "')>Delete</a>";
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
            //var count = (from m in _db.ResourceProviders where m.Username == cUserName && m.ResourceProviderId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            int count = 0;
            count += (from m in _db.ResourceProviders where m.Name == cUserName && m.ResourceProviderId != id && m.IsDelete == false select new { m.Name }).ToList().Count;
            //count += (from m in _dbTheme.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.ResourceProviderId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            //count += (from m in _dbTheme.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        
        #region Category List
        /// <summary>
        /// CategoryList
        /// </summary>
        /// <returns></returns>
        public string CategoryList()
        {
            var profileDefinidionList = (from rm in _db.ProfileDefinitions
                                         where rm.IsCategory == true /*&& !string.IsNullOrEmpty(rm.ProfileDefinitionName)*/
                                         select new { rm.ProfileDefinitionId, rm.ProfileDefinitionName }).Distinct().OrderBy(r => r.ProfileDefinitionName).ToList();

            ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName");
            return "Yes";
        }
        #endregion

        #region Content Tag List
       /// <summary>
        /// Content Tag List
       /// </summary>
       /// <returns></returns>
        public string TagList()
        {
            var tagList = (from rm in _db.ContentTagMasters
                where rm.IsActive == true && rm.IsDeleted == false
                select new {rm.ContentTagId, rm.ContentTagName}).Distinct().OrderBy(r => r.ContentTagName).ToList();

            ViewBag.TagData = new SelectList(tagList, "ContentTagId", "ContentTagName");
            return "Yes";
        }
        #endregion

        #region Upload File
        /// <summary>
        /// Upload Image
        /// </summary>
        [HttpPost]
        public void Upload(HttpPostedFileBase file)
        {
            for (var i = 0; i < Request.Files.Count; i++)
            {
                //var file = Request.Files[i];
                if (file != null)
                {
                    if (!Directory.Exists(Server.MapPath("~/Upload/ResourceProvider/")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Upload/ResourceProvider/"));
                    }

                    var fileName = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                    var path = Path.Combine(Server.MapPath("~/Upload/ResourceProvider/"), fileName);
                    file.SaveAs(path);
                    TempData["UserImage"] = fileName;
                }
            }
        }

        //public void Upload()
        //{
        //    for (var i = 0; i < Request.Files.Count; i++)
        //    {
        //        var file = Request.Files[i];
        //        if (file != null)
        //        {
        //            if (!Directory.Exists(Server.MapPath("~/Upload/ResourceProvider/")))
        //            {
        //                Directory.CreateDirectory(Server.MapPath("~/Upload/ResourceProvider/"));
        //            }
        //            var path = Path.Combine(Server.MapPath("~/Upload/ResourceProvider/"), DateTime.Now.Ticks + Path.GetExtension(file.FileName));
        //            file.SaveAs(path);
        //            TempData["UserImage"] = file.FileName;
        //        }
        //    }
        //}
        #endregion

        //#region Content Tag
        // public JsonResult AddContentTag(int? resourceProviderId, string tagName)
        //{
        //    string manulaRule = "";
        //    try
        //    {
        //        if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(tagName))
        //        {
        //            var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
        //            var ruleGroup = new ResourceProviderDtl
        //            {
        //                TagName = tagName,
        //                ResourceProviderId = resourceProviderId,
        //                CreatedBy = uId,
        //                CreatedDate = DateTime.Now,
        //                ModifiedBy = uId,
        //                ModifiedDate = DateTime.Now,
        //                IsActive = true,
        //                IsDelete = false
        //            };
        //            _db.ResourceProviderDtls.Add(ruleGroup);
        //            _db.SaveChanges();
        //            manulaRule = "<tr id='"+ruleGroup.ResourceProviderDtlId+"'><td>" + ruleGroup.TagName + "</td><td>Active</td><td style='text-align: center !important;'><a href='javascript:void(0);' onclick='DeleteTag('" + ruleGroup.ResourceProviderDtlId + "');'><i class='fa fa-trash-o red' aria-hidden='true' title='Delete'></i></a></td></tr>";
        //        }
        //    }
        //    catch { }
        //    return Json(new { manulaRule }, JsonRequestBehavior.AllowGet);
        //}

        // public JsonResult DeleteContentTag(int resourceProviderDtlId)
        //{
        //    string manulaRule = "";
        //    try
        //    {
        //        if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && resourceProviderDtlId != 0)
        //        {
        //            var ruleGroup = _db.ResourceProviderDtls.Find(resourceProviderDtlId);
        //            if (ruleGroup != null)
        //            {   
        //                try
        //                {
        //                    _db.Database.ExecuteSqlCommand("Delete from ResourceProviderDtl where ResourceProviderDtlId=" + ruleGroup.ResourceProviderDtlId + "");
        //                }
        //                catch { }
        //                //manulaRule = "<tr><td>" + ruleGroup.TagName + "</td><td>Active</td><td style='text-align: center !important;'><a href='javascript:void(0);' onclick='DeleteTag('" + ruleGroup.ResourceProviderDtlId + "');'><i class='fa fa-trash-o red' aria-hidden='true' title='Delete'></i></a></td></tr>";
        //                manulaRule = "remove";
        //            }
        //        }
        //    }
        //    catch { }
        //    return Json(new { manulaRule }, JsonRequestBehavior.AllowGet);
        //}
        //#endregion
    }
}