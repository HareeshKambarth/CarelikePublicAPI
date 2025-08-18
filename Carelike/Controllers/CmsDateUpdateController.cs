using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Helper;
using Carelike.Models.Repository;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class CmsDateUpdateController : SessionController
    {
        private readonly APIRepository _repo = new APIRepository();
        // GET: CmsDateUpdate
        public ActionResult CmsDateUpdate()
        {
            return View();
        }

        public JsonResult UpdateDate(string beforeDate, string datetoupdate)
        {
            int updatedRecords = 0;
            try
            {
                var startDateTime = DateTime.Today.AddDays(-5).ToString("MM/dd/yyyy");
                var endDateTime = DateTime.Today.ToString("MM/dd/yyyy");
                if (!string.IsNullOrEmpty(beforeDate))
                    startDateTime = Convert.ToDateTime(beforeDate).ToString("MM/dd/yyyy");
                if (!string.IsNullOrEmpty(datetoupdate))
                    endDateTime = Convert.ToDateTime(datetoupdate).ToString("MM/dd/yyyy");
                updatedRecords = _repo.GetCMSUpdatedRecords(startDateTime, endDateTime);
            }
            catch(Exception ex)
            {
                LogFile.AddException("CmsDateUpdate UpdateDate", ex.Message);
            }
            return Json(updatedRecords, JsonRequestBehavior.AllowGet);
        }
    }
}