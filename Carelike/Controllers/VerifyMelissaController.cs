using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Carelike.Models.Repository;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class VerifyMelissaController : SessionController
    {
        readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        readonly MelissaRepository _repo = new MelissaRepository();
        // GET: VerifyMelissa
        public ActionResult Melissa()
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
            var model = _repo.GetApiStatsList(searchpara, sortablecol, sortorder, iDisplayStart, iDisplayLength, feedStartDate, feedEndDate).ToList();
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