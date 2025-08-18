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
    public class ClaimProviderController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly ClaimProviderRepository _repo = new ClaimProviderRepository();
        // GET: ClaimProvider
        public ActionResult ClaimProvider()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.RoleId = Convert.ToInt32(Session["RoleId"].ToString());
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
            string roleId = "";
            if(Session["RoleId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["RoleId"])))
            {
                roleId = Session["RoleId"].ToString();
            }
            var model = _repo.RegisteredProviderList(searchpara, sortablecol, sortorder, iDisplayStart, iDisplayLength).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            //var data = model.ToList();
            //var count = data.FirstOrDefault().TotalRecords.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[7];
                subaray[0] = data[i].ProviderId;
                subaray[1] = "<a href='javascript:void(0);' onclick=CompareWithLegacyData('" + data[i].ProviderId + "')>" + data[i].DBAName + "</a>";
                subaray[2] = data[i].Address + ", " + data[i].City + ", " + data[i].State + ", " + data[i].PostalCode;
                subaray[3] = data[i].PhoneNumber;
                subaray[4] = data[i].Fax;
                subaray[5] = data[i].CategoryName;
                subaray[6] = data[i].CreatedDate.ToString();
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr, roleId }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Compare        
        public ActionResult CompareData(string partyId, string nextPartyId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var feedAndLegacyData = _repo.GetCompareData(partyId, userId, nextPartyId);
                return PartialView("P_Compare", feedAndLegacyData);
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }

        public ActionResult GetLegacyDataById(string providerId)
        {
            var legacyModel = new LegacyProviderModel();
            if (!string.IsNullOrEmpty(providerId))
            {
                var searchData = new SearchFeed { SearchProviderId = providerId, SearchLicenceId = "", SearchLicenceNumber = "" };
                var searchedList = _repo.GetSearchedList(searchData).FirstOrDefault();
                if (searchedList != null)
                {
                    var isExpired = false;
                    try
                    {
                        if (searchedList.ExpiredDate < DateTime.Now)
                        {
                            isExpired = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("GetLegacyDataById ", ex.Message);
                    }

                    legacyModel.LPartyId = searchedList.PartyId;
                    legacyModel.LName = searchedList.Name;
                    legacyModel.LpAddress = searchedList.PAddress;
                    legacyModel.LpCity = searchedList.PCity;
                    legacyModel.LpState = searchedList.PState;
                    legacyModel.LpZip = searchedList.PZip;
                    legacyModel.LPhone = searchedList.Phone;
                    legacyModel.LFax = searchedList.Fax;
                    legacyModel.LCategory = searchedList.Category;
                    legacyModel.LEmail = searchedList.Email;
                    legacyModel.IsExpired = isExpired;
                    legacyModel.IsClaimed = searchedList.IsClaimed;
                }
            }
            return PartialView("P_StageData", legacyModel);
        }

        public JsonResult SaveFeedAction(FeedProvider feedData)
        {
            var isSuccess = false;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                feedData.UserId = Convert.ToInt32(Session["UserId"].ToString());                
                isSuccess = _repo.SaveFeed(feedData);
                if (isSuccess && AppCode.Code.IdentityReviewList.Any() && !string.IsNullOrEmpty(feedData.ImporterProviderId.ToString()))
                {
                    //AppCode.Code.IdentityReviewList = AppCode.Code.IdentityReviewList.Where(m => m.PartyId != feedData.ImporterProviderId).ToList();
                }
            }
            return Json(new { isSuccess }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SearchFeedData(SearchFeed searchData)
        {
            var searchedList = _repo.GetSearchedList(searchData);
            return PartialView("P_SearchedData", searchedList);
        }

        public ActionResult GetSearchModel()
        {
            var searchModel = new SearchFeed();
            return PartialView("P_SearchFeed", searchModel);
        }
        #endregion
    }
}