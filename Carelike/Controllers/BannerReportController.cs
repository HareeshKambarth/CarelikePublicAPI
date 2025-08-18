using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class BannerReportController:Controller
    {
        private readonly BannerReportRepository _repo = new BannerReportRepository();
        public ActionResult Index(string Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        #region Custom Paging
        public JsonResult fnPaging()
        {
            string Id = Convert.ToString(Request.Params["Id"]); //APIKey
            string SearchFilter = Convert.ToString(Request.Params["sSearch"]);
            string SortColumn = Request.Params["iSortCol_0"] != null ? Convert.ToString(Request.Params["iSortCol_0"]) : null;
            string SortOrder = Request.Params["sSortDir_0"] != null ? Convert.ToString(Request.Params["sSortDir_0"]) : null;
            int SkipRows = Convert.ToInt16(Convert.ToString(Request.Params["iDisplayStart"]));
            int PerPage = Convert.ToInt16(Convert.ToString(Request.Params["iDisplayLength"]));
            string TotalRecord = "0";

            var model = _repo.GetBannerList(SearchFilter, SortColumn, SortOrder, SkipRows, PerPage, Id).ToList();

            string[][] strarr = new string[model.Count()][];
            for (var i = 0; i < model.Count(); i++)
            {
                TotalRecord = Convert.ToString(model[i].TotalRecord);
                string[] subaray = new string[5];
                subaray[0] = Convert.ToString(Convert.ToDateTime(model[i].ClickDate).ToShortDateString());
                subaray[1] = model[i].BannerName;
                subaray[2] = Convert.ToString(model[i].BannerId);
                
                if(!string.IsNullOrEmpty(model[i].BannerName))
                {
                    if(model[i].BannerName == "FirstVirtualEducationBanner")
                    {
                        subaray[3] = "<a href='" + model[i].FirstPageBanner + "' rel='prettyPhoto'><img src='" + model[i].FirstPageBanner + "' width='40' height='30' alt=''/></a>";
                    }
                    else //SecondBanner
                    {
                        subaray[3] = "<a href='" + model[i].SecondPageBanner + "' rel='prettyPhoto'><img src='" + model[i].SecondPageBanner + "' width='40' height='30' alt=''/></a>";
                    }
                }

                subaray[4] = "<a href='javascript:void(0);' onclick=GetBannerClickDetails('" + model[i].APIId + "','" + Convert.ToDateTime(model[i].ClickDate).ToShortDateString() + "','" + model[i].BannerName + "')>" + Convert.ToString(model[i].ClickCount) + "</a>";
                
                strarr[i] = subaray;
            }

            return Json(new { recordsTotal = TotalRecord, recordsFiltered = TotalRecord, iTotalRecords = TotalRecord, iTotalDisplayRecords = TotalRecord, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult BannerClickDetail(int APIId, string ClickDate, string BannerName)
        {
            ViewBag.APIId = APIId;
            ViewBag.ClickDate = ClickDate;
            ViewBag.BannerName = BannerName;
            return PartialView("P_BannerClickDetailList");
        }

        #region Custom Paging for Banner click details
        public JsonResult fnBannerClickDetailPaging()
        {
            int APIId = Convert.ToInt32(Request.Params["APIId"]);
            string ClickDate = Convert.ToString(Request.Params["ClickDate"]);
            string BannerName = Convert.ToString(Request.Params["BannerName"]);

            ClickDate = Convert.ToDateTime(ClickDate).ToString("yyyy-MM-dd");

            string SearchFilter = Convert.ToString(Request.Params["sSearch"]);
            string SortColumn = Request.Params["iSortCol_0"] != null ? Convert.ToString(Request.Params["iSortCol_0"]) : null;
            string SortOrder = Request.Params["sSortDir_0"] != null ? Convert.ToString(Request.Params["sSortDir_0"]) : null;
            int SkipRows = Convert.ToInt16(Convert.ToString(Request.Params["iDisplayStart"]));
            int PerPage = Convert.ToInt16(Convert.ToString(Request.Params["iDisplayLength"]));
            string TotalRecord = "0";

            var model = _repo.GetBannerCountDetailList(SearchFilter, SortColumn, SortOrder, SkipRows, PerPage, APIId, ClickDate, BannerName).ToList();

            string[][] strarr = new string[model.Count()][];
            for (var i = 0; i < model.Count(); i++)
            {
                TotalRecord = Convert.ToString(model[i].TotalRecord);
                string[] subaray = new string[3];
                subaray[0] = Convert.ToString(model[i].ClickDate);
                subaray[1] = model[i].IP;
                subaray[2] = model[i].Browser;

                strarr[i] = subaray;
            }

            return Json(new { recordsTotal = TotalRecord, recordsFiltered = TotalRecord, iTotalRecords = TotalRecord, iTotalDisplayRecords = TotalRecord, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}