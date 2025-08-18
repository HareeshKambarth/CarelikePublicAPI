using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class QuestionMappingController : SessionController
    {
        private readonly CareLikeDbEntities _db = Helper.DbContext.DbEntities();
        private readonly QuestionMappingRepository _repo = new QuestionMappingRepository();
        private readonly ImporterRepository _importerRepo = new ImporterRepository();

        public ActionResult QuestionMapping(int? fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));

                if (fileId == 0)
                {
                    return View();
                }

                var model = new QuestionMappingModel();
                var fileDetails = (from ud in _db.ImportFileUploadDtls
                                   join fu in _db.ImportFileUploads on ud.FileImportId equals fu.FileImportId
                                   join ft in _db.ImportFileTypeMasters on ud.FileTypeId equals ft.FileTypeId
                                   join iff in _db.ImportFileFormats on fu.UserId equals iff.UserId
                                   where ud.FileId == fileId && ud.FileTypeId == iff.FileTypeId
                                   select new { ud.MapFacilityType, ud.FileOriginalName, ft.FileType, ud.Header, ud.Footer, ft.FileTypeId, ud.FileImportId, ud.FileFormatId }).FirstOrDefault();
                if (fileDetails != null)
                {
                    model.FileId = fileId;
                    model.FileUploadId = fileDetails.FileImportId;
                    model.FileName = fileDetails.FileOriginalName;
                    model.FileType = fileDetails.FileType;
                    model.FromRow = fileDetails.Header;
                    model.ToRow = fileDetails.Footer;
                    model.FileTypeId = fileDetails.FileTypeId;
                    model.FileFormatId = fileDetails.FileFormatId;

                    model.ProfileDefinitionLists = null;
                    //model.ProfileDefinitionLists = _repo.ProfileDefinitionList(Convert.ToInt32(fileId), userId, model.FileTypeId, model.FileFormatId).ToList();
                }
                return View(model);
            }
            return RedirectToAction("Login", "Login");
        }

        public JsonResult SaveQuestionMapping(MappedQuestionList modelList)
        {
            var isMapped = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                //if (modelList != null && !string.IsNullOrEmpty(modelList.FileId.ToString(CultureInfo.InvariantCulture)))
                //{
                //    if (modelList.MappedDataList.Any() && !string.IsNullOrEmpty(modelList.FileTypeId.ToString(CultureInfo.InvariantCulture)))
                //    {
                //        isMapped = _repo.SaveQuestionMapping(modelList, modelList.FileTypeId, userId);
                //    }
                //    _importerRepo.ImportQuestionData(modelList.FileId, userId);
                //}
                isMapped = true;
            }
            return Json(new { isMapped }, JsonRequestBehavior.AllowGet);
        }
    }
}