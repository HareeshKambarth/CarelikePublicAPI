using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class AwardController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly AwardRepository _repo = new AwardRepository();
        // GET: Award
        public ActionResult Award()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                //ViewBag.RoleId = Convert.ToInt32(Session["RoleId"].ToString());
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region Register Provider FnPaging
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

            var model = _repo.AwardList(searchpara, sortablecol, sortorder, iDisplayStart, iDisplayLength).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            //var data = model.ToList();
            //var count = data.FirstOrDefault().TotalRecords.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[7];
                subaray[0] = data[i].AwardId.ToString();
                subaray[1] = "<a href='javascript:void(0);' onclick=ShowAward('" + data[i].AwardId + "')>" + data[i].Title + "</a>";
                subaray[2] = data[i].PreTitle;
                subaray[3] = "<img src='https://www.bestofhomecare.com/bestofhomecare/img/"+ data[i].LogoImage + "' height='50' width='50' alt='Logo' class='zoom'/>";
                subaray[4] = "<div style='background-color:"+ data[i].Color + "; height:20px;width:20px;margin: 0 auto;'></div>";
                subaray[5] = data[i].DisplayOrder.ToString();
                subaray[6] = data[i].IsAward != null && data[i].IsAward == true ? "true" : "false";
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Sync With Award Api
        public JsonResult SyncAwardApi()
        {
            var isSuccess = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    isSuccess = _repo.SyncAwardMasterApi();
                }
            }
            catch(Exception ex)
            {
                LogFile.AddException("AwardController SyncAwardApi", ex.Message);
            }
            return Json(new { isSuccess }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Get Award Detail
        public ActionResult GetAwardDetail(int awardId)
        {
            var awardData = new AwardApiModel();
            try
            {
                var data = _db.Awards.Find(awardId);
                if(data != null)
                {
                    awardData.Id = data.AwardId;
                    awardData.Alias = data.Alias;
                    awardData.PreTitle = data.PreTitle;
                    awardData.Title = data.Title;
                    awardData.Description = data.Description;
                    awardData.DescriptionAdjective = data.DescriptionAdjective;
                    awardData.Summary = data.Summary;
                    awardData.AwardBasis = data.AwardBasis;
                    awardData.QualificationText = data.QualificationText;
                    awardData.LogoImage = data.LogoImage;
                    awardData.Color = data.Color;
                    awardData.Order = data.DisplayOrder;
                    awardData.OverviewOrder = data.OverviewOrder;
                    awardData.Is_Award = data.IsAward;
                    awardData.SeoUrl = data.SeoUrl;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("AwardController GetAwardDetail", ex.Message);
            }
            return PartialView("P_Detail", awardData);
        }
        #endregion
    }
}