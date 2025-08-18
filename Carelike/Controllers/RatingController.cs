using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class RatingController : SessionController
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();
        //
        // GET: /Rating/
        public ActionResult Index()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int UserId = Convert.ToInt16(Convert.ToString(Session["UserId"]));
                var _data = (from ifud in _db.ImportFileUploadDtls
                             join ifu in _db.ImportFileUploads on ifud.FileImportId equals ifu.FileImportId
                             where ifu.UserId == UserId
                             orderby ifu.UploadDate descending
                             select new ddllist() { ID = ifud.FileId, Name = ifud.FileOriginalName }).ToList();

                List<SelectListItem> _fileList = _data.Select(e => new SelectListItem { Value = e.ID.ToString(CultureInfo.InvariantCulture), Text = e.Name }).ToList();
                ViewBag.FileList = _fileList;

                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        //public JsonResult GetCategoryData()
        //{
        //    var _categoryList = new List<SP_GetCategoriesForRating_Result>();
        //    try
        //    {
        //        if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
        //        {
        //            string UserId = Convert.ToString(Session["UserId"]);

        //            _categoryList = _db.SP_GetCategoriesForRating(Convert.ToInt16(UserId)).ToList();
        //        }
        //    }
        //    catch (Exception ex) { }
        //    return Json(_categoryList, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult GetProviderRatingsData(int fileId)
        {
            General._providerData = new List<SP_GetProviderRatings_Result>();
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    string UserId = Convert.ToString(Session["UserId"]);

                    General._providerData = _db.SP_GetProviderRatings(Convert.ToInt16(UserId), fileId).ToList();
                }
            }
            catch (Exception ex) { }
            return Json(General._providerData, JsonRequestBehavior.AllowGet);
        }


        public PartialViewResult GetProviderData(int CatID, int IProviderID, string LProviderID)
        {
            DisplayProviderRating _result = new DisplayProviderRating();
            try
            {
                var _lData = (from ppp in _db.ProviderProfileProperties
                              join pp in _db.ProviderProfiles on ppp.ProviderProfileId equals pp.ProviderProfileId
                              where pp.ProviderId == LProviderID && pp.ProfileDefinitionId == CatID
                              && (ppp.QuestionId == 33 || ppp.QuestionId == 89 || ppp.QuestionId == 354 || ppp.QuestionId == 355 || ppp.QuestionId == 361)
                              select ppp
                                  ).ToList();
                var _data = General._providerData.Where(e => e.Id == CatID && e.ImporterProviderId == IProviderID && e.LegacyProviderId == LProviderID)
                    .Select(e => new DisplayProviderRating
                    {
                        FileId = e.FileId,
                        HealthInsapectionRating = e.HealthInsapectionRating,
                        Id = e.Id,
                        ImporterProviderId = e.ImporterProviderId,
                        LegacyProviderId = e.LegacyProviderId,
                        MapFacilitytype = e.MapFacilitytype,
                        Name = e.Name,
                        OverallRating = e.OverallRating,
                        QMRating = e.QMRating,
                        RNStaffRating = e.RNStaffRating,
                        StaffingRating = e.StaffingRating
                    }).FirstOrDefault();

                _data.LOverallRating = _lData.Where(e => e.QuestionId == 33).Select(e => e.PropertyDecimal).FirstOrDefault() ?? 0;
                _data.LHealthInsapectionRating = _lData.Where(e => e.QuestionId == 89).Select(e => e.PropertyDecimal).FirstOrDefault() ?? 0;
                _data.LQMRating = _lData.Where(e => e.QuestionId == 354).Select(e => e.PropertyDecimal).FirstOrDefault() ?? 0;
                _data.LStaffingRating = _lData.Where(e => e.QuestionId == 355).Select(e => e.PropertyDecimal).FirstOrDefault() ?? 0;
                _data.LRNStaffRating = _lData.Where(e => e.QuestionId == 361).Select(e => e.PropertyDecimal).FirstOrDefault() ?? 0;

                _result = _data;
            }
            catch (Exception xe) { }
            return PartialView("_Ratings", _result);
        }

        [HttpPost]
        public JsonResult SaveRatingsData(ProviderRatingscls _ratings)
        {
            try
            {
                if (_ratings.Action == "Commit")
                {
                    if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                    {
                        int UserId = Convert.ToInt16(Convert.ToString(Session["UserId"]));
                        //_db.SP_SaveLegacyRatings(_ratings.CatId, _ratings.IProviderID, _ratings.LProviderID, _ratings.Action, _ratings.OverallRating, _ratings.HealthInsapectionRating,
                        //    _ratings.QMRating, _ratings.StaffingRating, _ratings.RNStaffRating, _ratings.OverallRatingAction, _ratings.HealthInsapectionRatingAction, _ratings.QMRatingAction,
                        //    _ratings.StaffingRatingAction, _ratings.RNStaffRatingAction, UserId);
                    }
                }
            }
            catch (Exception e) { }
            return Json("", JsonRequestBehavior.AllowGet);
        }


        public ActionResult RatingsReport()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {

                return View();
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }


        public JsonResult GetRatingsData()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int UserId = Convert.ToInt16(Convert.ToString(Session["UserId"]));
                List<SP_GetLegacyRatings_Result> _result = new List<SP_GetLegacyRatings_Result>();
                try
                {
                    _result = _db.SP_GetLegacyRatings(UserId).ToList();

                }
                catch (Exception ex) { }
                var Data = _result.OrderBy(e => e.QuestionId).GroupBy(e => new { e.LegacyProviderId, e.ProfileDefinitionId }).ToList();
                return Json(Data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }


    }

    public class ProviderRatingscls
    {
        public string Action { get; set; }
        public int CatId { get; set; }
        public int IProviderID { get; set; }
        public string LProviderID { get; set; }
        public decimal OverallRating { get; set; }
        public decimal HealthInsapectionRating { get; set; }
        public decimal QMRating { get; set; }
        public decimal StaffingRating { get; set; }
        public decimal RNStaffRating { get; set; }
        public string OverallRatingAction { get; set; }
        public string HealthInsapectionRatingAction { get; set; }
        public string QMRatingAction { get; set; }
        public string StaffingRatingAction { get; set; }
        public string RNStaffRatingAction { get; set; }
    }

    public class DisplayProviderRating
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ImporterProviderId { get; set; }
        public string LegacyProviderId { get; set; }
        public int FileId { get; set; }
        public string MapFacilitytype { get; set; }
        public Nullable<decimal> OverallRating { get; set; }
        public Nullable<decimal> HealthInsapectionRating { get; set; }
        public Nullable<decimal> QMRating { get; set; }
        public Nullable<decimal> StaffingRating { get; set; }
        public Nullable<decimal> RNStaffRating { get; set; }

        public Nullable<decimal> LOverallRating { get; set; }
        public Nullable<decimal> LHealthInsapectionRating { get; set; }
        public Nullable<decimal> LQMRating { get; set; }
        public Nullable<decimal> LStaffingRating { get; set; }
        public Nullable<decimal> LRNStaffRating { get; set; }
    }
}