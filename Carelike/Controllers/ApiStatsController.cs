using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class ApiStatsController : SessionController
    {
        readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        readonly ApiStatsRepository _repo = new ApiStatsRepository();
        // GET: ApiStats

        public ActionResult ApiStats()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.ApiHitData = null;
                ViewBag.TotalCount = 0;
                try
                {
                    //var boxList = new List<MsCategoryBoxModel>();
                    //var startDateTime = DateTime.Today;
                    //var endDateTime = DateTime.Today;
                    //boxList = _repo.GetMsApiCategoryCount(startDateTime, endDateTime).ToList();
                    //ViewBag.TotalCount = boxList.Count();
                    //if (boxList.Any())
                    //{
                    //    ViewBag.ApiHitData = boxList;
                    //}                    
                }
                catch (Exception ex)
                {
                    LogFile.AddException("ApiStats ApiStats", ex.Message);
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        public ActionResult GetBoxCount(string startDate, string endDate)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.ApiHitData = null;
                ViewBag.TotalCount = 0;
                ViewBag.CategoryGroup = null;
                try
                {
                    var boxList = new List<MsCategoryBoxModel>();
                    var boxGroupList = new List<MsCategoryGroupBoxModel>();
                    var startDateTime = DateTime.Today;
                    var endDateTime = DateTime.Today;
                    if (!string.IsNullOrEmpty(startDate))
                        startDateTime = Convert.ToDateTime(startDate);
                    if (!string.IsNullOrEmpty(endDate))
                        endDateTime = Convert.ToDateTime(endDate);

                    boxList = _repo.GetMsApiCategoryCount(startDateTime, endDateTime).ToList();
                    //ViewBag.TotalCount = boxList.Count();
                    if (boxList.Any())
                    {
                        ViewBag.ApiHitData = boxList;

                        var groupdata = (from p in boxList select p.CategoryGroupName).Distinct();

                        foreach(var grpItem in groupdata)
                        {
                            var groupItemData = boxList.Where(g => g.CategoryGroupName == grpItem).ToList();
                            int count = 0;
                            foreach(var item in groupItemData)
                            {
                                count += item.SearchCount;
                            }
                            var grpList = new MsCategoryGroupBoxModel()
                            {
                                CategoryGroupName = grpItem,
                                GroupSearchCount = count
                            };
                            boxGroupList.Add(grpList);
                        }
                        ViewBag.CategoryGroup = boxGroupList;
                    }
                    if (boxGroupList.Any())
                    {
                        var totalhits = 0;
                        foreach(var totitem in boxGroupList)
                        {
                            if(totitem.GroupSearchCount > 0)
                                totalhits += totitem.GroupSearchCount;
                        }
                        ViewBag.TotalCount = totalhits;
                    }
                }
                catch
                {

                }
            }
            return PartialView("P_CatList");
        }

        public ActionResult ApiSummary()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var categoryName = Request.Params["categoryName"];
            var startDate = Request.Params["startDate"];
            var endDate = Request.Params["endDate"];
            var feedStartDate = DateTime.Now;
            var feedEndDate = DateTime.Now;
            if (!string.IsNullOrEmpty(startDate))
            {
                feedStartDate = Convert.ToDateTime(startDate);
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                feedEndDate = Convert.ToDateTime(endDate);
            }
            var model = _repo.GetApiStatsList(searchpara, sortablecol, sortorder, iDisplayStart, iDisplayLength, feedStartDate, feedEndDate, categoryName).ToList();
            //var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var count = 0;
            if (model.Any())
            {
                count = model.FirstOrDefault().TotalRecords;
            }
            if (iDisplayLength == -1)
            {
                iDisplayLength = model.Count;
            }
            //var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var data = model.ToList();
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[9];
                subaray[0] = data[i].RequestUrl;
                subaray[1] = data[i].Zip;
                subaray[2] = data[i].Miles;
                subaray[3] = data[i].CategoryName;
                subaray[4] = data[i].ParentCategoryName;
                subaray[5] = !string.IsNullOrEmpty(data[i].PartnerCare) && data[i].PartnerCare == "1" ? "x" : "";
                subaray[6] = !string.IsNullOrEmpty(data[i].PartnerComprehensiveCare) && data[i].PartnerComprehensiveCare == "1" ? "x" : "";
                //subaray[7] = !string.IsNullOrEmpty(data[i].GroupAffiliation) && data[i].GroupAffiliation == "1" ? "x" : "";
                subaray[7] = !string.IsNullOrEmpty(data[i].NetworkPlan) && data[i].NetworkPlan == "1" ? "x" : "";
                //subaray[7] = !string.IsNullOrEmpty(data[i].RequestTime.ToString()) ? Convert.ToDateTime(data[i].RequestTime).ToString("yyyy-MM-dd") : "";
                subaray[8] = !string.IsNullOrEmpty(data[i].RequestTime.ToString()) ? Convert.ToDateTime(data[i].RequestTime).ToString() : "";
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
    }
}