using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class ManageLicenceController : SessionController
    {
        private readonly ManageLicenceRepository _repo = new ManageLicenceRepository();

        public ActionResult ManageLicence()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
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

            var model = _repo.GetList(searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[7];
                subaray[0] = "<a href='javascript:void(0);' data-toggle='modal' data-target='#ProviderDetailModal' style='display: block;' onclick=ProviderDetail('" + data[i].ProviderId + "','" + data[i].LicenceNumber + "')>" + data[i].Provider + "</a>";
                subaray[1] = data[i].Status;
                subaray[2] = data[i].LicenceNumber;
                subaray[3] = data[i].ExpiryDate;
                subaray[4] = data[i].LicenceCount.ToString();
                subaray[5] = data[i].LastAction;
                subaray[6] = "<a href='javascript:void(0);' style='margin-bottom: 4px;' class='btn btn-primary btn-md' onclick=Extend('" + data[i].ProviderId + "')>Do Not Remove</a>";
                subaray[6] += "&nbsp;<a href='javascript:void(0);' style='margin-bottom: 4px;' class='btn btn-primary btn-md' onclick=Remove('" + data[i].ProviderId + "')>Remove Membership and Service Type</a>";
                subaray[6] += "&nbsp;<a href='javascript:void(0);' style='margin-bottom: 4px;' class='btn btn-primary btn-md' onclick=RemoveEmpt('" + data[i].ProviderId + "')>Remove License Only</a>";
                subaray[6] += "&nbsp;<a href='javascript:void(0);' style='margin-bottom: 4px;' class='btn btn-primary btn-md' onclick=Expire('" + data[i].ProviderId + "')>Remove from ALL Membership Types</a>";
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

        public ActionResult ProviderDetail(string providerId, string membershipNumber)
        {
            var model = _repo.ProviderData(providerId, membershipNumber);
            return PartialView("P_ProviderDetail", model);
        }

        public JsonResult Extend(string providerId, string comment)
        {
            var isExtended = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isExtended = _repo.Extend(providerId, comment, userId);
            }
            return Json(new { isExtended }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Remove(string providerId, string comment)
        {
            var isRemoved = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isRemoved = _repo.Remove(providerId, comment, userId);
            }
            return Json(new { isRemoved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveEmpt(string providerId, string comment)
        {
            var isRemoveEmpt = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isRemoveEmpt = _repo.RemoveEmpt(providerId, comment, userId);
            }
            return Json(new { isRemoveEmpt }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Expire(string providerId, string comment)
        {
            var isExpired = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                isExpired = _repo.Expire(providerId, comment, userId);
            }
            return Json(new { isExpired }, JsonRequestBehavior.AllowGet);
        }
    }
}