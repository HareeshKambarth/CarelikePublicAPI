using Carelike.Models;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Helper;

namespace Carelike.Controllers
{
    public class ResourceProviderDetailDisplayController : Controller
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly ResourceProviderDetailDisplayRepository _repository = new ResourceProviderDetailDisplayRepository();
        public ActionResult FileDisplay(string companyName)
        {
            ViewBag.companyName = companyName;
            return View();
        }

        #region FnPaging
        /// <summary>
        /// FnPaging
        /// </summary>
        /// <returns></returns>
        public JsonResult FnPaging()
        {
            string host = System.Web.HttpContext.Current.Request.Url.Host;
            if (host == "162.241.243.214")
            {
                host = host + ":81";
            }
            else if (host == "localhost")
            {
                host = host + ":" + System.Web.HttpContext.Current.Request.Url.Port;
            }
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var searchContent = Request.Params["txtContent"];


            var model = _repository.GetDataList(searchContent, iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[4];
                //subaray[0] = data[i].ContentTitle;
                subaray[0] = "<a href='#' docLink='" + host + "/ResourceProviderDetailDisplay/Download?fileAccessId=" + data[i].FileAccessId + "&fileName=" + data[i].FileName + "' onclick='displayLinkClipboard(this);'>" + Convert.ToString(data[i].ContentTitle) + "</a>";
                subaray[1] = "<a href='/ResourceProviderDetailDisplay/Download?fileAccessId=" + data[i].FileAccessId + "&fileName=" + data[i].FileName + "'>" + Convert.ToString(data[i].FileName) + "</a>";
                subaray[2] = !string.IsNullOrEmpty(Convert.ToString(data[i].Filetype)) ? Convert.ToString(data[i].Filetype).ToUpper() : "";
                subaray[3] = Convert.ToString(Convert.ToDateTime(data[i].CreatedDate).ToShortDateString());

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public FileResult Download(string fileAccessId, string fileName)
        {
            var data = _db.ResourceProviderDtls.FirstOrDefault(m => m.FileAccessId == fileAccessId && m.Uploadfile == fileName);
            if (data != null)
            {
                FileHitsLog(data.ResourceProviderId, data.ResourceProviderDtlId);
                var path = Server.MapPath("~/Upload/ResourceProvider/") + fileName;
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);
                //string fileName = "myfile.txt";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            return null;
        }

        private void FileHitsLog(int resourceProviderId, int resourceProviderDtlId)
        {
            try
            {
                var tblObj = new ResourceProviderFileLog
                {
                    ResourceProviderDtlId = resourceProviderDtlId,
                    ResourceProviderId = resourceProviderId,
                    ViewCount = 1,
                    ViewDate = DateTime.Now
                };
                _db.ResourceProviderFileLogs.Add(tblObj);
                _db.SaveChanges();

                _db.Database.ExecuteSqlCommand("update ResourceProvider set HitsYTD = isnull(HitsYTD,0)+1, HitsCurrentMo = isnull(HitsCurrentMo,0)+1 where ResourceProviderId='" + resourceProviderId + "'");
                _db.Database.ExecuteSqlCommand("update ResourceProviderDtl set HitsYTD = isnull(HitsYTD,0)+1, HitsCurrentMo = isnull(HitsCurrentMo,0)+1 where ResourceProviderDtlId='" + resourceProviderDtlId + "' And ResourceProviderId='" + resourceProviderId + "'");
            }
            catch (Exception ex)
            {
                LogFile.AddException("ResourceProviderDetailDisplayController FileHitsLog ", ex.Message);
            }

        }

        public ActionResult ViewPresentation(string FileName)
        {
            var data = _db.ResourceProviderDtls.FirstOrDefault(m => m.Uploadfile == FileName);
            if (data != null)
            {
                ViewBag.Directory = "/Upload/ResourceProvider/" + data.ResourceProviderDtlId;
                ViewBag.FileCount = new System.IO.DirectoryInfo(Server.MapPath("~/Upload/ResourceProvider/" + data.ResourceProviderDtlId)).GetFiles().Length;
            }
            return View();
        }
    }
}