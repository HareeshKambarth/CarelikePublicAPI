using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class UpdateRatingController : SessionController
    {
        private readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        private readonly UpdateRatingRepository _custRepo = new UpdateRatingRepository();
        // GET: UpdateRating
        public ActionResult Index()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var catLst = _cdb.ProfileDefinitions.Where(r => r.IsCategory).ToList();
                ViewBag.AllCategoryList = new SelectList(catLst, "ProfileDefinitionId", "ProfileDefinitionName");
                ViewBag.UploadedFiles = _custRepo.GetFiles();
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region FileUpload
        [HttpPost]
        public ActionResult UploadRatingFile(int CategoryId)
        {
            try
            {
                var count = Request.Files.Count;
                string filePath = string.Empty;
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (file != null)
                    {
                        string path = Server.MapPath("~/Uploads/Ratings/");
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        string extension = Path.GetExtension(file.FileName);
                        if (!string.IsNullOrEmpty(extension))
                        {
                            var filename = file.FileName.Replace(extension, "") + "_" + (DateTime.Now.ToShortDateString() + DateTime.Now.ToShortTimeString()).Replace("/", "").Replace("-", "").Replace(" ", "").Replace(":", "") + extension;
                            filePath = path + filename;
                            file.SaveAs(filePath);

                            #region Get data from text file
                            DataTable table = _custRepo.GetDataTable(filePath);
                            #endregion

                            #region Generate File Id
                            int fileId = _custRepo.GetFileId(filename, table, CategoryId);
                            #endregion

                            if (fileId > 0)
                            {
                                var inserted = _custRepo.ProcessFileData(fileId, table);
                                if (inserted)
                                {
                                    bool transferredToStage = _custRepo.TransferTempData(fileId);
                                }
                            }
                        }
                    }
                }

                ViewBag.UploadedFiles = _custRepo.GetFiles();
            }
            catch (Exception ex)
            {
                LogFile.AddException("DrugPriceController DrugFileUpload", ex.Message);
            }
            return PartialView("P_FileList");
        }
        #endregion

        #region Get Not Processed File List
        public ActionResult GetFileList()
        {
            try
            {
                ViewBag.UploadedFiles = _custRepo.GetFiles();
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetFileList", ex.Message);
            }
            return PartialView("P_FileList");
        }
        #endregion

        public JsonResult UpdateRatingFile(int fileId)
        {
            FileCount count = new FileCount();
            try
            {   
                count = _custRepo.UpdateRating(fileId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingFile", ex.Message);
            }
            return Json(new { count }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteRatingFile(int fileId)
        {
            bool isdeleted = false;
            try
            {
                isdeleted = _custRepo.DeleteRatingFile(fileId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("DeleteRatingFile", ex.Message);
            }
            return Json(new { isdeleted }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult fnPagingRatingRecords()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fId = Request.Params["fileId"];
            var fileId = 0;
            if (!string.IsNullOrEmpty(fId))
            {
                fileId = Convert.ToInt32(fId);
            }
            string keyword = Request.Params["keyword"];
            var totalCount = 0;
            var model = _custRepo.GetRatingRecordList(searchpara, iDisplayLength, iDisplayStart, sortablecol, sortorder, fileId, keyword).ToList();
            var _Data = model.ToList();
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                totalCount = Convert.ToInt32(_Data[i].TotalRecords);
                string[] subaray = new string[7];
                subaray[0] = _Data[i].ProviderId;
                subaray[1] = _Data[i].ProviderName;
                subaray[2] = _Data[i].Category;
                subaray[3] = _Data[i].MembershipNumber;
                subaray[4] = Convert.ToString(_Data[i].EPMT);
                subaray[5] = _Data[i].Ratings;
                subaray[6] = _Data[i].IsUpdated == true ? "Yes" : "No";

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }

        #region Rating Question Mappings
        public ActionResult GetRatingQuestionMappings()
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var questionMappingList = (from rqm in _cdb.RatingQuestionMappings
                                                 join q in _cdb.Questions on rqm.QuestionId equals q.QuestionId
                                                 join p in _cdb.ProfileDefinitions on rqm.CategoryId equals p.ProfileDefinitionId                                                 
                                                 select new RatingQuestionMappingModel
                                                 {
                                                     RatingQuestionMappingId = rqm.RatingQuestionMappingId,
                                                     RatingName = rqm.RatingName,
                                                     QuestionId = rqm.QuestionId,
                                                     CategoryId = rqm.CategoryId,
                                                     QuestionText = q.QuestionText,                                                     
                                                     CategoryName = p.ProfileDefinitionName
                                                 }).ToList();

                    ViewBag.RatingQuestionMappingList = questionMappingList;

                    var catLst = _cdb.ProfileDefinitions.Where(r => r.IsCategory).ToList();
                    ViewBag.CategoryList = new SelectList(catLst, "ProfileDefinitionId", "ProfileDefinitionName");

                    var queLst = _cdb.Questions.Where(r => r.Active).ToList();
                    ViewBag.QuestionList = new SelectList(queLst, "QuestionId", "QuestionText");

                    return PartialView("P_RatingQuestionMapping");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRating GetRatingQuestionMappings", ex.Message);
            }
            return View();
        }
        public JsonResult GetRatingMappingById(int mappingId)
        {
            var catData = new RatingQuestionMappingModel();
            try
            {
                catData = _custRepo.GetRatingMappingById(mappingId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRating GetMappingById", ex.Message);
            }
            return Json(new { catData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveRatingMapping(string name, int catId, int queId, int mappingId)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(name))
                {
                    saved = _custRepo.SaveRatingMapping(name, catId, queId, mappingId);
                }
            }
            catch { }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteRatingMapping(int catId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _custRepo.DeleteRatingMapping(catId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeleteCustomCategory", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}