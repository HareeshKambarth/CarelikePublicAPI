using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Helper;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.IO;
using OfficeOpenXml;

namespace Carelike.Controllers
{
    public class ProvidersFeedController : SessionController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly FeedRepository _feedRepo = new FeedRepository();

        // GET: ProvidersFeed
        public ActionResult Index()
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var profileDefinidionList = (from rm in _db.ProfileDefinitions
                                                 join ac in _db.APICategories on rm.ProfileDefinitionId equals ac.ProfileDefinitionId
                                                 where rm.IsCategory == true && !string.IsNullOrEmpty(rm.ProfileDefinitionName)
                                                 select new { rm.ProfileDefinitionId, rm.ProfileDefinitionName }).OrderBy(r => r.ProfileDefinitionName).Distinct().ToList();

                    ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ProvidersFeedController Index", ex.Message);
            }
            return View();
        }

        [HttpPost]
        public ActionResult ExportExcel(bool hasMemoryCare, DateTime? sDate, DateTime? eDate, int categoryId)
        {
            List<APIProviderAlz> APIProviderLst = new List<APIProviderAlz>();
            var currentDate = DateTime.UtcNow;
            if (sDate == null)
            {
                sDate = currentDate;
            }
            if (eDate == null)
            {
                eDate = currentDate;
            }

            try
            {
                WriteToFile writeToFile = new WriteToFile();
                APIProviderLst = _feedRepo.GetProvidersFeed(hasMemoryCare, sDate, eDate, categoryId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("ProvidersFeedController DownloadEpicFile", ex.Message);
            }
            string categoryName = "";
            categoryName = _db.ProfileDefinitions.FirstOrDefault(p => p.ProfileDefinitionId == categoryId).ProfileDefinitionName;

            string handle = Guid.NewGuid().ToString();

            var memoryStream = new MemoryStream();
            using (var excel = new ExcelPackage(memoryStream))
            {
                var worksheet = excel.Workbook.Worksheets.Add("Providers");
                int row = 1;
                worksheet.Cells[string.Format("A{0}", row)].Value = "Business Name";
                worksheet.Cells[string.Format("B{0}", row)].Value = "Address";
                worksheet.Cells[string.Format("C{0}", row)].Value = "City";
                worksheet.Cells[string.Format("D{0}", row)].Value = "State";
                worksheet.Cells[string.Format("E{0}", row)].Value = "Zip";
                worksheet.Cells[string.Format("F{0}", row)].Value = "Latitude";
                worksheet.Cells[string.Format("G{0}", row)].Value = "Longitude";
                worksheet.Cells[string.Format("H{0}", row)].Value = "Memory Care";
                row++;
                foreach (var item in APIProviderLst)
                {
                    worksheet.Cells[string.Format("A{0}", row)].Value = item.BusinessName;
                    worksheet.Cells[string.Format("B{0}", row)].Value = item.Address;
                    worksheet.Cells[string.Format("C{0}", row)].Value = item.City;
                    worksheet.Cells[string.Format("D{0}", row)].Value = item.State;
                    worksheet.Cells[string.Format("E{0}", row)].Value = item.Zip;
                    worksheet.Cells[string.Format("F{0}", row)].Value = Convert.ToString(item.Latitude);
                    worksheet.Cells[string.Format("G{0}", row)].Value = Convert.ToString(item.Longitude);
                    worksheet.Cells[string.Format("H{0}", row)].Value = item.MemoryCare;
                    row++;
                }
                worksheet.Cells["A:H"].AutoFitColumns();
                TempData[handle] = excel.GetAsByteArray();
            }
            string filename = "ProviderFeeds_" + DateTime.Now.ToShortDateString() + ".xlsx";
            if (!string.IsNullOrEmpty(categoryName))
            {
                filename = "ProviderFeeds_" + categoryName + "_" + Convert.ToDateTime(sDate).ToShortDateString() + "_" + Convert.ToDateTime(eDate).ToShortDateString() + "_" + DateTime.Now.ToShortDateString() + ".xlsx";
            }

            return new JsonResult()
            {
                Data = new { FileGuid = handle, FileName = filename }
            };
        }

        [HttpGet]
        public virtual ActionResult Download(string fileGuid, string fileName)
        {
            if (TempData[fileGuid] != null)
            {
                byte[] data = TempData[fileGuid] as byte[];
                return File(data, "application/octet-stream", fileName);
            }
            else
            {
                // Problem - Log the error, generate a blank file,
                //           redirect to another controller action - whatever fits with your application
                return new EmptyResult();
            }
        }
    }
}