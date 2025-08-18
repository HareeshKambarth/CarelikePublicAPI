using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class CategoryMappingController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly MappedTempDataRepository _mappRepo = new MappedTempDataRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        // GET: CategoryMapping 
        public ActionResult Mapping(int? fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int Userid = Convert.ToInt16(Convert.ToString(Session["UserId"]));
                FileCategoryMappingModel model = new FileCategoryMappingModel();
                model.MappingData = _mappRepo.GetFileCategories(fileId ?? 0, Userid);

                model.CategoryList = _mappRepo.GetProfileDefination();
                model.MemberShipList = _mappRepo.GetLicenceType();
                ViewBag.FileId = fileId;
                var FileData = _mappRepo.GetFileDetail(fileId ?? 0);
                ViewBag.CategoryName = FileData.MapFacilityType;
                ViewBag.FileName = FileData.FileOriginalName;
                return View(model);
            }
            return RedirectToAction("Login", "Login");
        }


        [HttpPost]
        public JsonResult SaveCategoryMapping()
        {
            bool IsSuccess = false;
            try
            {
                string[] SubCategory = Request.Form.GetValues("SubCategory");
                string[] ProfileDefinitionId = Request.Form.GetValues("CategoryID");
                string[] MembershipId = Request.Form.GetValues("MembershipID");
                int FileId = Convert.ToInt16(Request.Form["hdnFileId"].ToString());
                int UserId = Convert.ToInt16(Convert.ToString(Session["UserId"]));
                if (SubCategory != null)
                {
                    IsSuccess = _mappRepo.SaveCategoryMapping(SubCategory, ProfileDefinitionId, MembershipId, FileId, UserId);
                }
                else {
                    IsSuccess = true;
                }
            }
            catch (Exception ex) {
                LogFile.AddException("CategoryMapping SaveCategoryMapping", ex.Message);
                IsSuccess = false; 
            }
            return Json(IsSuccess, JsonRequestBehavior.AllowGet);
        }

    }
}