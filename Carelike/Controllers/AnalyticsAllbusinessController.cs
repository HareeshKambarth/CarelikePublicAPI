using System;
using System.Linq;
using Carelike.Models.AdminModel;
using Carelike.Models;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models.Repository;
using System.Globalization;

namespace Carelike.Controllers
{
    public class AnalyticsAllbusinessController : SessionController
    {
        readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly AnalyticsAllbusinessRepository _repository = new AnalyticsAllbusinessRepository();
        public ActionResult AnalyticsAllbusiness()
        {
            var toDate = DateTime.UtcNow;
            var fromDate = toDate.AddDays(-90);
            var logRepository = new LogRepository();
            var cldbLogModels = new CldbLogModels
            {
                GetCareMatchLog = logRepository.GetCareMatchLog(fromDate, toDate).ToList(),
                GetContactProviderLog = logRepository.GetContactProviderLog(fromDate, toDate).ToList(),
                GetProviderDetailedViewLog = logRepository.GetProviderDetailedViewlog(fromDate, toDate).ToList(),
                GetSavedProviderLog = logRepository.GetSavedProviderLog(fromDate, toDate).ToList(),
                GetSearchLog = logRepository.GetSearchLog(fromDate, toDate).ToList(),
                GetWebsiteProviderLog = logRepository.GetWebsiteProviderLog(fromDate, toDate).ToList(),
                GetContactProviderPhoneLog = logRepository.GetContactProviderPhoneLog(fromDate, toDate).ToList(),

                GetCareMatchLogsCount = logRepository.GetCareMatchLog(fromDate, toDate).Sum(m => m.LogCount),
                GetContactProviderLogsCount = logRepository.GetContactProviderLog(fromDate, toDate).Sum(m => m.LogCount),
                GetProviderDetailedViewlogsCount = logRepository.GetProviderDetailedViewlog(fromDate, toDate).Sum(m => m.LogCount),
                GetSavedProviderLogsCount = logRepository.GetSavedProviderLog(fromDate, toDate).Sum(m => m.LogCount),
                GetSearchLogsCount = logRepository.GetSearchLog(fromDate, toDate).Sum(m => m.LogCount),
                GetWebsiteProviderLogsCount = logRepository.GetWebsiteProviderLog(fromDate, toDate).Sum(m => m.LogCount),
                GetContactProviderLogsForPhonesCount = logRepository.GetContactProviderPhoneLog(fromDate, toDate).Sum(m => m.LogCount)
            };
            return View(cldbLogModels);
        }

        public JsonResult SetActionType()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            var isData = (dynamic)null;
            if (userId > 0)
            {
                isData = _db.AnalyticalControls.FirstOrDefault(m => m.UserId == userId);
            }
            return Json(new { isData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveActionType(string actionType, string userAction)
        {
            var returnflag = false;
            int userId = Convert.ToInt32(Session["UserId"]);
            string columnName = actionType.Replace("chk", "");
            string columnAction = userAction == "checked" ? "1" : "0";

            if (userId > 0)
            {
                try
                {
                    var isData = _db.AnalyticalControls.FirstOrDefault(m => m.UserId == userId);
                    if (isData == null)
                    {
                        var userTable = new AnalyticalControl
                        {
                            ProfileViews = columnName == "ProfileViews",
                            AppSearch = columnName == "AppSearch",
                            AppCareMatches = columnName == "AppCareMatches",
                            ProfileSaves = columnName == "ProfileSaves",
                            WebsiteClicks = columnName == "WebsiteClicks",
                            PhoneNumberReveals = columnName == "PhoneNumberReveals",
                            MessageSent = columnName == "MessageSent",
                            ReviewsReceived = columnName == "ReviewsReceived",
                            SummaryGraph = columnName == "SummaryGraph",
                            CreatedBy = userId,
                            CreatedDate = DateTime.Now,
                            ModifiedBy = userId,
                            ModifiedDate = DateTime.Now,
                            UserId = userId
                        };
                        _db.AnalyticalControls.Add(userTable);
                        _db.SaveChanges();
                    }
                    else
                    {
                        if (columnName == "ProfileViews")
                        {
                            isData.ProfileViews = !isData.ProfileViews;
                        }
                        else if (columnName == "AppSearch")
                        {
                            isData.AppSearch = !isData.AppSearch;
                        }
                        else if (columnName == "AppCareMatches")
                        {
                            isData.AppCareMatches = !isData.AppCareMatches;
                        }
                        else if (columnName == "ProfileSaves")
                        {
                            isData.ProfileSaves = !isData.ProfileSaves;
                        }
                        else if (columnName == "WebsiteClicks")
                        {
                            isData.WebsiteClicks = !isData.WebsiteClicks;
                        }
                        else if (columnName == "PhoneNumberReveals")
                        {
                            isData.PhoneNumberReveals = !isData.PhoneNumberReveals;
                        }
                        else if (columnName == "MessageSent")
                        {
                            isData.MessageSent = !isData.MessageSent;
                        }
                        else if (columnName == "ReviewsReceived")
                        {
                            isData.ReviewsReceived = !isData.ReviewsReceived;
                        }
                        else if (columnName == "SummaryGraph")
                        {
                            isData.SummaryGraph = !isData.SummaryGraph;
                        }
                        isData.ModifiedBy = userId;
                        isData.ModifiedDate = DateTime.Now;
                        isData.UserId = userId;
                        _db.Entry(isData).State = System.Data.EntityState.Modified;
                        _db.SaveChanges();
                    }

                    //var userRowUpdated =
                    //    _db.Database.ExecuteSqlCommand("Update AnalyticalControl set " + columnName + " = " +
                    //                                   columnAction + " , ModifiedBy = " + userId + " , ModifiedDate = " +
                    //                                   DateTime.Now + "  where UserId='" + userId + "'");
                    returnflag = true;
                }
                catch (Exception ex)
                {
                    LogFile.AddException("AnalyticsAllbusiness SaveActionType", ex.Message);
                }
            }
            return Json(new { returnflag }, JsonRequestBehavior.AllowGet);
        }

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

            var model = _repository.GetAnalyticsBscList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[9];
                subaray[0] = Convert.ToString(data[i].ProfileViews == true ? "On" : "Off");
                subaray[1] = Convert.ToString(data[i].AppSearch == true ? "On" : "Off");
                subaray[2] = Convert.ToString(data[i].AppCareMatches == true ? "On" : "Off");
                subaray[3] = Convert.ToString(data[i].ProfileSaves == true ? "On" : "Off");
                subaray[4] = Convert.ToString(data[i].WebsiteClicks == true ? "On" : "Off");
                subaray[5] = Convert.ToString(data[i].PhoneNumberReveals == true ? "On" : "Off");
                subaray[6] = Convert.ToString(data[i].MessageSent == true ? "On" : "Off");
                subaray[7] = Convert.ToString(data[i].ReviewsReceived == true ? "On" : "Off");
                subaray[8] = Convert.ToString(data[i].SummaryGraph == true ? "On" : "Off");

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}