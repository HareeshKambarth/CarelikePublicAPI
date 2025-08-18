using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class MappedTempDataController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly MappedTempDataRepository _repo = new MappedTempDataRepository();
        private readonly ImporterRepository _impRepo = new ImporterRepository();        
        public ActionResult MappedTempData(int? fileId, int? fileFormatId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                //_impRepo.DropTempTable(fileId);
                ViewBag.FileId = fileId;
                var fileDetails = (from ud in _db.ImportFileUploadDtls
                                   join fu in _db.ImportFileUploads on ud.FileImportId equals fu.FileImportId
                                   join ft in _db.ImportFileTypeMasters on ud.FileTypeId equals ft.FileTypeId
                                   where ud.FileId == fileId
                                   select new { ud.MapFacilityType, ud.FileOriginalName, ft.FileType, ud.Header, ud.Footer, ft.FileTypeId, ud.TotalRecord }).FirstOrDefault();
                if (fileDetails != null)
                {
                    ViewBag.TotalRecords = fileDetails.TotalRecord;
                    ViewBag.FileName = fileDetails.FileOriginalName;
                    ViewBag.CategoryName = fileDetails.MapFacilityType;
                    ViewBag.fileFormatId = fileFormatId;                    
                }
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
            var fileId = Request.Params["FileId"];
            int fileFormatId = Convert.ToInt32(Request.Params["fileFormatId"]);

            var model = _repo.GetList(searchpara, sortablecol, sortorder, fileId, fileFormatId).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[16];
                subaray[0] = data[i].FaciltyName;
                subaray[1] = data[i].FKAName;
                subaray[2] = data[i].LAName;
                subaray[3] = data[i].FacilityId;
                
                subaray[4] = data[i].StateLicensedBeds;
                subaray[5] = data[i].ProfileDefinition;
                subaray[6] = data[i].MedicareLicensedBeds;
                subaray[7] = data[i].LicenceType;
                subaray[8] = data[i].LicenceExpiryDate;
                subaray[9] = data[i].LicenseNumber;

                subaray[10] = data[i].PAddress;
                if (!string.IsNullOrEmpty(data[i].PCity))
                    subaray[10] += ", " + data[i].PCity;
                if (!string.IsNullOrEmpty(data[i].PState))
                    subaray[10] += ", " + data[i].PState;
                if (!string.IsNullOrEmpty(data[i].PCounty))
                    subaray[10] += ", " + data[i].PCounty;
                if (!string.IsNullOrEmpty(data[i].PZip))
                    subaray[10] += ", " + data[i].PZip;

                subaray[11] = data[i].MAddress;
                if (!string.IsNullOrEmpty(data[i].MCity))
                    subaray[11] += ", " + data[i].MCity;
                if (!string.IsNullOrEmpty(data[i].MState))
                    subaray[11] += ", " + data[i].MState;
                if (!string.IsNullOrEmpty(data[i].MCounty))
                    subaray[11] += ", " + data[i].MCounty;
                if (!string.IsNullOrEmpty(data[i].MZip))
                    subaray[11] += ", " + data[i].MZip;
                
                subaray[12] = data[i].Phone;
                subaray[13] = data[i].Fax;
                subaray[14] = data[i].Email;
                subaray[15] = data[i].WebsiteUrl;
                strarr[i] = subaray;
            }
            if (!string.IsNullOrEmpty(fileId))
            {
                // HL-1476 Generate HashId function already in CarelikeWindow service. 
                // _repo.GenerateHashId(Convert.ToInt32(fileId)); 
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
    }
}