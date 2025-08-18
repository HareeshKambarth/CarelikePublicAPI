using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class ProviderClaimImportLogController : SessionController
    {
        ProviderClaimImportLogRepository _repo = new ProviderClaimImportLogRepository();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetProviderClaimImportLog(DateTime? FromDate, DateTime? ToDate)
        {
            ViewBag.ProviderClaimImportLog = null;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                //int uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var model = _repo.GetProviderClaimImportLog(FromDate, ToDate);
                if (model.Any())
                {
                    ViewBag.ProviderClaimImportLog = model;
                }
            }
            return PartialView("P_List");
        }
    }
}