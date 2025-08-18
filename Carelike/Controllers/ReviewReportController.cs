using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using Carelike.Helper;

namespace Carelike.Controllers
{
    public class ReviewReportController : SessionController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly CompareRepository _repo = new CompareRepository();
        readonly FeedReportRepository _repoFeedReportRepository = new FeedReportRepository();
        private readonly ManageLicenceRepository _licRepo = new ManageLicenceRepository();

        // GET: ReviewReport
        public ActionResult ReviewReport()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                int fileId = 0;
                #region Set FileId
                if (TempData["FileId"] != null && !string.IsNullOrEmpty(TempData["FileId"].ToString()))
                {
                    fileId = Convert.ToInt32(TempData["FileId"].ToString());
                }                
                #endregion

                var model = _repo.GetReviewReportList(uId, fileId).ToList();
                if (model.Any())
                {
                    ViewBag.ReviewList = model;
                }
                else
                {
                    ViewBag.ReviewList = null;
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        public ActionResult FilterReviewReport(int filterId)
        {
            ViewBag.ReviewList = null;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                int fileId = 0;
                var model = _repo.GetReviewReportList(uId, fileId).ToList();
                if (model.Any())
                {
                    if (filterId == 2)
                    {
                        model = model.Where(p => p.Escalate == 0).ToList();
                    }
                    else if (filterId == 3)
                    {
                        model = model.Where(p => p.Escalate > 0).ToList();
                    }
                    ViewBag.ReviewList = model;
                }
            }
            return PartialView("P_List");
        }

        public ActionResult SummarizeReviewReport()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var model = _repo.GetSummarizeReviewReportList(DateTime.Now.Date, uId).ToList();
                if (model.Any())
                {
                    ViewBag.SummarizedReviewList = model;
                }
                else
                {
                    ViewBag.SummarizedReviewList = null;
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        public ActionResult SummarizeFilterReviewReport(DateTime? uploadDateTime)
        {
            ViewBag.ReviewList = null;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var model = _repo.GetSummarizeReviewReportList(uploadDateTime, uId).ToList();
                if (model.Any())
                {
                    ViewBag.SummarizedReviewList = model;
                }
            }
            return PartialView("P_Summarize_List");
        }

        public ActionResult SummarizeDetailReviewReport(int? type, string FileName, DateTime? uploadedDateTime, int? FileId, string CategoryName, string StateName)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                ViewBag.FileName = FileName;
                ViewBag.FileId = FileId;
                ViewBag.UploadDate = uploadedDateTime;
                ViewBag.StatusType = type;
                ViewBag.CategoryName = CategoryName;
                ViewBag.StateName = StateName;
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        public ActionResult CompareData(int partyId, string CategoryName, string StateName)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var feedAndLegacyData = _repo.Summarized_GetCompareData(partyId, userId, CategoryName, StateName);
                return PartialView("P_Compare", feedAndLegacyData);
            }
            return PartialView("P_Compare");
        }

        public JsonResult FnSummarizedPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fileId = Convert.ToInt32(Request.Params["FileId"]);
            var Statustype = Convert.ToInt32(Request.Params["type"]);
            var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));

            uId = _repo.GetCompanyUserId(uId);
            var model = _repo.GetSummarizedDetailDataList(searchpara, sortablecol, sortorder, uId, fileId, Statustype).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[10];
                subaray[0] = data[i].PartyId.ToString(CultureInfo.InvariantCulture);
                subaray[1] = "<a href='javascript:void(0);' data-toggle='modal' data-target='#feedMatchModal' style='display: block;' onclick=CompareWithLegacyData(" + data[i].PartyId + ")>" + data[i].Name + "</a>";
                subaray[2] = data[i].SpAddress;
                subaray[3] = data[i].SpCity;
                subaray[4] = data[i].SpState;
                subaray[5] = data[i].SpZip;
                subaray[6] = data[i].Phone;
                subaray[7] = "";
                if (data[i].IsEscalate != null && data[i].IsEscalate == true)
                {
                    subaray[8] = "<i class='fa fa-circle esc' aria-hidden='true'></i>";
                }
                else
                {
                    subaray[8] = "";
                }

                if (data[i].IsRejected)
                {
                    subaray[9] = "Rejected";
                }
                else if (data[i].IsNew)
                {

                    subaray[9] = "New";
                }
                else
                {
                    subaray[9] = "";
                }
                strarr[i] = subaray;
            }
            return Json(new
            {
                sEcho = Request.Params["sEcho"],
                recordsTotal = count,
                recordsFiltered = count,
                iTotalRecords = count,
                iTotalDisplayRecords = count,
                aaData = strarr
            }, JsonRequestBehavior.AllowGet);
        }

        #region Membership Review
        public ActionResult Membership(string categoryName, string stateName, int fileId)
        {
            try
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    ViewBag.Category = categoryName;
                    ViewBag.State = stateName;
                    ViewBag.FileId = fileId;
                    var fileDetail = _db.ImportFileUploadDtls.FirstOrDefault(m => m.FileId == fileId);
                    if (fileDetail != null)
                    {
                        ViewBag.FileName = fileDetail.FileOriginalName;
                    }
                    else
                    {
                        ViewBag.FileName = "";
                    }

                    try
                    {
                        var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                        ViewBag.MembershipData = _repo.GetExpiredImporterProviderData(uId, fileId).ToList();
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("ReviewReportController Membership", ex.Message);
                        ViewBag.MembershipData = null;
                    }
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReportController Membership ", ex.Message);
            }
            return View();
        }

        public ActionResult ReviewMembershipFilterData(int fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    ViewBag.MembershipData = _repo.GetExpiredImporterProviderData(uId, fileId).ToList();
                }
                catch (Exception ex)
                {
                    LogFile.AddException("ReviewReportController ReviewMembershipFilterData", ex.Message);
                    ViewBag.MembershipData = null;
                }
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
            return PartialView("P_MemberShipList");
        }

        public ActionResult GetSavedMembershipReviewData(int fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    ViewBag.MembershipData = AppCode.Code.MembershipReviewList.ToList();
                }
                catch (Exception ex)
                {
                    LogFile.AddException("ReviewReportController GetSavedMembershipReviewData", ex.Message);
                    ViewBag.MembershipData = null;
                }
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
            return PartialView("P_MemberShipList");
        }

        public ActionResult MembershipDetail(string providerId, int fileId)
        {
            var model = _repo.ProviderData(providerId, fileId);
            return PartialView("P_MembershipInfo", model);
        }

        #region Membership Review Actions
        public JsonResult Extend(string providerId, string categoryIds, string epmtIds, int fileId)
        {
            var isExtended = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isExtended = _licRepo.Extend(providerId, "", userId, categoryIds, epmtIds);

                if (isExtended && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                }

                // Update Table Tbl_ReviewReportList
                if (fileId != 0)
                {
                    _db.UpdateReviewReportListMembershipCount(fileId, userId);
                    _db.SaveChanges();
                }
            }
            return Json(new { isExtended }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Remove(string providerId, string categoryIds, string epmtIds, int fileId)
        {
            var isRemoved = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isRemoved = _licRepo.Remove(providerId, "", userId, categoryIds, epmtIds);

                if (isRemoved && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                }

                // Update Table Tbl_ReviewReportList
                if (fileId != 0)
                {
                    _db.UpdateReviewReportListMembershipCount(fileId, userId);
                    _db.SaveChanges();
                }
            }
            return Json(new { isRemoved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveEmpt(string providerId, string categoryIds, string epmtIds, int fileId)
        {
            var isRemovedEpmt = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isRemovedEpmt = _licRepo.RemoveEmpt(providerId, "", userId, categoryIds, epmtIds);
                if (isRemovedEpmt && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                }

                // Update Table Tbl_ReviewReportList
                if (fileId != 0)
                {
                    _db.UpdateReviewReportListMembershipCount(fileId, userId);
                    _db.SaveChanges();
                }
            }
            return Json(new { isRemovedEpmt }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Expire(string providerId, string categoryIds, string epmtIds, int fileId)
        {
            var expire = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                expire = _licRepo.Expire(providerId, "", userId, categoryIds, epmtIds);
                if (expire && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                }

                // Update Table Tbl_ReviewReportList
                if (fileId != 0)
                {
                    _db.UpdateReviewReportListMembershipCount(fileId, userId);
                    _db.SaveChanges();
                }
            }
            return Json(new { expire }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ExtendSelected(SelectedProviders selectedProviders)
        {
            var isExtended = false;
            try
            {
                if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    var providers = selectedProviders.ProvidersList;
                    if (providers != null && providers.Any())
                    {
                        var fileId = 0;
                        foreach (var item in providers)
                        {
                            var providerId = item.ProviderId;
                            var epmtIds = item.EpmtIds;
                            fileId = item.FileId;
                            var getProviderCategoryId = _db.GetProviderCategoryIdForMem(providerId, fileId).FirstOrDefault();
                            isExtended = _licRepo.Extend(providerId, "", userId, getProviderCategoryId, epmtIds);
                            if (isExtended && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                            {
                                AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                            }
                        }

                        // Update Table Tbl_ReviewReportList
                        if (fileId != 0)
                        {
                            _db.UpdateReviewReportListMembershipCount(fileId, userId);
                            _db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReport ExtendSelected", ex.Message);
            }
            return Json(new { isExtended }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RemoveSelected(SelectedProviders selectedProviders)
        {
            var isRemoved = false;
            try
            {
                if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    var providers = selectedProviders.ProvidersList;
                    if (providers != null && providers.Any())
                    {
                        var fileId = 0;
                        foreach (var item in providers)
                        {
                            var providerId = item.ProviderId;
                            var epmtIds = item.EpmtIds;
                            fileId = item.FileId;
                            var getProviderCategoryId = _db.GetProviderCategoryIdForMem(providerId, fileId).FirstOrDefault();
                            isRemoved = _licRepo.Remove(providerId, "", userId, getProviderCategoryId, epmtIds);
                            if (isRemoved && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                            {
                                AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                            }
                        }

                        // Update Table Tbl_ReviewReportList
                        if (fileId != 0)
                        {
                            _db.UpdateReviewReportListMembershipCount(fileId, userId);
                            _db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReport ExtendSelected", ex.Message);
            }
            return Json(new { isRemoved }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RemoveEmptSelected(SelectedProviders selectedProviders)
        {
            var isRemovedEpmt = false;
            try
            {
                if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    var providers = selectedProviders.ProvidersList;
                    if (providers != null && providers.Any())
                    {
                        var fileId = 0;
                        foreach (var item in providers)
                        {
                            var providerId = item.ProviderId;
                            var epmtIds = item.EpmtIds;
                            fileId = item.FileId;
                            var getProviderCategoryId = _db.GetProviderCategoryIdForMem(providerId, fileId).FirstOrDefault();
                            isRemovedEpmt = _licRepo.RemoveEmpt(providerId, "", userId, getProviderCategoryId, epmtIds);
                            if (isRemovedEpmt && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                            {
                                AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                            }
                        }

                        // Update Table Tbl_ReviewReportList
                        if (fileId != 0)
                        {
                            _db.UpdateReviewReportListMembershipCount(fileId, userId);
                            _db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReport RemoveEmptSelected", ex.Message);
            }
            return Json(new { isRemovedEpmt }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ExpireSelected(SelectedProviders selectedProviders)
        {
            var expire = false;
            try
            {
                if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    var providers = selectedProviders.ProvidersList;
                    if (providers != null && providers.Any())
                    {
                        var fileId = 0;
                        foreach (var item in providers)
                        {
                            var providerId = item.ProviderId;
                            var epmtIds = item.EpmtIds;
                            fileId = item.FileId;
                            var getProviderCategoryId = _db.GetProviderCategoryIdForMem(providerId, fileId).FirstOrDefault();
                            expire = _licRepo.Expire(providerId, "", userId, getProviderCategoryId, epmtIds);
                            if (expire && AppCode.Code.MembershipReviewList.Any() && !string.IsNullOrEmpty(providerId))
                            {
                                AppCode.Code.MembershipReviewList = AppCode.Code.MembershipReviewList.Where(m => m.ProviderId != providerId).ToList();
                            }
                        }

                        // Update Table Tbl_ReviewReportList
                        if (fileId != 0)
                        {
                            _db.UpdateReviewReportListMembershipCount(fileId, userId);
                            _db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReport ExpireSelected", ex.Message);
            }
            return Json(new { expire }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #endregion

        #region Membership Commit
        public ActionResult MembershipCommit(string categoryName, string stateName, int fileId)
        {
            try
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    ViewBag.Category = categoryName;
                    ViewBag.State = stateName;
                    ViewBag.FileId = fileId;
                    var fileDetail = _db.ImportFileUploadDtls.FirstOrDefault(m => m.FileId == fileId);
                    if (fileDetail != null)
                    {
                        ViewBag.FileName = fileDetail.FileOriginalName;
                    }
                    else
                    {
                        ViewBag.FileName = "";
                    }

                    try
                    {
                        var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                        ViewBag.MembershipCommitData = _repo.GetMembershipCommitData(uId, fileId).ToList();
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("ReviewReportController Membership", ex.Message);
                        ViewBag.MembershipCommitData = null;
                    }
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReportController Membership ", ex.Message);
            }
            return View();
        }

        public ActionResult CommitMembershipFilterData(int fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    ViewBag.MembershipCommitData = _repo.GetMembershipCommitData(uId, fileId).ToList();
                }
                catch (Exception ex)
                {
                    LogFile.AddException("ReviewReportController CommitMembershipFilterData", ex.Message);
                    ViewBag.MembershipData = null;
                }
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
            return PartialView("P_MemberShipCommitList");
        }

        public ActionResult GetSavedMembershipCommitData(int fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    ViewBag.MembershipCommitData = AppCode.Code.MembershipCommitList.ToList();
                }
                catch (Exception ex)
                {
                    LogFile.AddException("ReviewReportController GetSavedMembershipCommitData", ex.Message);
                    ViewBag.MembershipCommitData = null;
                }
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
            return PartialView("P_MemberShipCommitList");
        }

        public ActionResult MembershipDetailForCommit(string providerId, int fileId)
        {
            var model = _repo.ProviderData(providerId, fileId);
            return PartialView("P_MembershipCommitInfo", model);
        }

        #region Membership Commit Actions
        public JsonResult CommitMembership(string providerId, int actionId, string categoryIds, string epmtIds, int fileId)
        {
            var isCommited = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isCommited = _licRepo.Commit(providerId, actionId, userId, categoryIds, epmtIds);
                if (isCommited && AppCode.Code.MembershipCommitList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    AppCode.Code.MembershipCommitList = AppCode.Code.MembershipCommitList.Where(m => m.ProviderId != providerId).ToList();
                }

                // Update Table Tbl_ReviewReportList
                if (fileId != 0)
                {
                    _db.UpdateReviewReportListMembershipCount(fileId, userId);
                    _db.SaveChanges();
                }
            }
            return Json(new { isCommited }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CommitSelected(SelectedProviders selectedProviders)
        {
            var isCommited = false;
            try
            {
                if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    var providers = selectedProviders.ProvidersList;
                    if (providers != null && providers.Any())
                    {
                        var fileId = 0;
                        foreach (var item in providers)
                        {
                            var providerId = item.ProviderId;
                            var categoryIds = item.CategoryIds;
                            var epmtIds = item.EpmtIds;
                            fileId = item.FileId;
                            var lastAction = _db.Log_ProviderLicence.Where(m => m.ProviderId == providerId).OrderByDescending(m => m.Id).FirstOrDefault();
                            if (lastAction != null)
                            {
                                var actionId = 0;
                                if (lastAction.Action == "Do Not Remove")
                                    actionId = 1;
                                if (lastAction.Action == "Remove Membership and Service Type")
                                    actionId = 2;
                                if (lastAction.Action == "Remove License Only")
                                    actionId = 3;
                                if (lastAction.Action == "Remove from ALL Membership Types & Expire")
                                    actionId = 4;
                                isCommited = _licRepo.Commit(providerId, actionId, userId, categoryIds, epmtIds);
                                if (isCommited && AppCode.Code.MembershipCommitList.Any() && !string.IsNullOrEmpty(providerId))
                                {
                                    AppCode.Code.MembershipCommitList = AppCode.Code.MembershipCommitList.Where(m => m.ProviderId != providerId).ToList();
                                }
                            }
                        }

                        // Update Table Tbl_ReviewReportList
                        if (fileId != 0)
                        {
                            _db.UpdateReviewReportListMembershipCount(fileId, userId);
                            _db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReviewReport CommitSelected", ex.Message);
            }
            return Json(new { isCommited }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #endregion
    }
}