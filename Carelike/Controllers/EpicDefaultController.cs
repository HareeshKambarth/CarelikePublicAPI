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
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class EpicDefaultController : SessionController
    {
        private readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        private readonly EpicRepository _epicRepo = new EpicRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        // GET: EpicDefault
        public ActionResult EpicDefault(int? mapId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                EpicDefaultMappingModel model = new EpicDefaultMappingModel();
                if (mapId == null || mapId == 0)
                {
                    ViewBag.Edit = "";
                    BindEpicSpecialty(0, 2018);
                    BindCategoryList(0);
                    BindQuestionList(0, 0);
                    BindQuestionRespponseList(0, 0);
                    BindVersion("2018");
                    model.EpicVersion = 2018;
                    return View();
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var data = _cdb.EpicDefaultMappings.FirstOrDefault(m => m.MappingID == mapId);
                    if (data != null)
                    {
                        model.MappingID = data.MappingID;
                        model.EpicVersion = data.EpicVersion;
                        model.EpicCode = data.EpicCode;
                        model.CL_Category = data.CL_Category;
                        model.CL_QuestionId = data.CL_QuestionId;
                        model.CL_RO_Id = data.CL_RO_Id;
                        model.IsFilter = data.IsFilter;
                        BindEpicSpecialty(0, 2018);
                        BindCategoryList(data.CL_Category);
                        BindQuestionList(data.CL_QuestionId, data.CL_Category);
                        BindQuestionRespponseList(data.CL_QuestionId, data.CL_RO_Id);
                        BindVersion(data.EpicVersion > 0 ? Convert.ToString(data.EpicVersion) : "2018");
                        return PartialView("P_Main", model);
                    }
                    else
                    {
                        model.EpicVersion = 2018;
                        ViewBag.Edit = "";
                        BindEpicSpecialty(0, 2018);
                        BindCategoryList(0);
                        BindQuestionList(0, 0);
                        BindQuestionRespponseList(0, 0);
                        //BindVersion("2018");
                        return View();
                    }
                }
            }
            return RedirectToAction("Login", "Login");
        }

        #region Save Customer
        /// <summary>
        /// Save Customer
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult EpicDefault(EpicDefaultMappingModel model)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                model.EpicVersion = model.EpicVersion > 0 ? model.EpicVersion : 2018;
                var status = _epicRepo.SaveEpicDefaultMapping(model);
                if (status)
                    ViewBag.SuccessMessage = "Epic default mapping saved successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                model.EpicVersion = 2018;
                model.MappingID = 0;
                ViewBag.Edit = "";
                BindEpicSpecialty(0, 2018);
                BindCategoryList(0);
                BindQuestionList(0, 0);
                BindQuestionRespponseList(0, 0);
                BindVersion("2018");
            }
            return PartialView("P_List");
        }
        #endregion

        #region Epic default mapping listing
        /// <summary>
        /// Paging
        /// </summary>
        /// <returns></returns>
        public JsonResult fnPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            int version = 2018;

            var year = Request.Params["version"];
            if (!string.IsNullOrEmpty(year))
                version = Convert.ToInt32(year);

            var model = _epicRepo.GetEpicDefaultMappingList(searchpara, sortablecol, sortorder, version).ToList();
            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[6];
                subaray[0] = _Data[i].EpicCategory;
                subaray[1] = _Data[i].Category;
                subaray[2] = _Data[i].Question;
                subaray[3] = _Data[i].Responses;
                subaray[4] = _Data[i].IsFilter == true ? "Yes" : "No";
                subaray[5] = "";
                subaray[5] = "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/EpicDefault/EpicDefault?mapId=" + _Data[i].MappingID + "' title='Edit'></a>";
                //subaray[5] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' onclick=EditEpicPortalMapping(" + _Data[i].MappingID + "); title='Edit'></a>";
                subaray[5] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + _Data[i].MappingID + "')></a>";

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult GetResponseList(int questionId)
        {
            var questionList = (from q in _cdb.Questions
                                join ro in _cdb.ResponseOptions on q.QuestionId equals ro.QuestionId
                                where q.QuestionId == questionId && !string.IsNullOrEmpty(ro.ResponseOptionText)
                                select new { ro.ResponseOptionId, ro.ResponseOptionText }).OrderBy(r => r.ResponseOptionText).Distinct().ToList();

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string result = javaScriptSerializer.Serialize(questionList);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetQuestionList(int categoryId)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            var questionList = _epicRepo.GetQuestionListByCategoryId(categoryId);

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string result = javaScriptSerializer.Serialize(questionList);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public void BindEpicSpecialty(int? specialtyId, int version)
        {
            var epicCategoryData = (from ep in _cdb.EpicSpecialties
                                    where ep.Year == version
                                    select new { ep.Specialty, ep.SpecialtyId }).OrderBy(r => r.Specialty).Distinct().ToList();
            if (specialtyId > 0)
                ViewBag.EpicCategoryData = new SelectList(epicCategoryData, "SpecialtyId", "Specialty", specialtyId);
            else
                ViewBag.EpicCategoryData = new SelectList(epicCategoryData, "SpecialtyId", "Specialty");
        }

        public void BindCategoryList(int? categoryId)
        {
            var profileDefinidionList = (from rm in _cdb.ProfileDefinitions
                                         where rm.IsCategory == true && !string.IsNullOrEmpty(rm.ProfileDefinitionName)
                                         select new { rm.ProfileDefinitionId, rm.ProfileDefinitionName }).OrderBy(r => r.ProfileDefinitionName).Distinct().ToList();

            if (categoryId > 0)
                ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName", categoryId);
            else
                ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName");
        }

        public void BindQuestionList(int? questionId, int catId)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            var questionList = _epicRepo.GetQuestionListByCategoryId(catId);

            if (questionId > 0)
                ViewBag.CL_QuestionId = new SelectList(questionList, "QuestionId", "QuestionText", questionId);
            else
                ViewBag.CL_QuestionId = new SelectList(questionList, "QuestionId", "QuestionText");
        }

        public void BindQuestionRespponseList(int? questionId, int? responseId)
        {
            var questionList = (from q in _cdb.Questions
                                join ro in _cdb.ResponseOptions on q.QuestionId equals ro.QuestionId
                                where q.QuestionId == questionId && !string.IsNullOrEmpty(ro.ResponseOptionText)
                                select new { ro.ResponseOptionId, ro.ResponseOptionText }).OrderBy(r => r.ResponseOptionText).Distinct().ToList();

            if (questionId > 0)
                ViewBag.CL_RO_Id = new SelectList(questionList, "ResponseOptionId", "ResponseOptionText", responseId);
            else
                ViewBag.CL_RO_Id = new SelectList(questionList, "ResponseOptionId", "ResponseOptionText");
        }

        public void BindVersion(string version = "2018")
        {
            List<SelectListItem> defaultVersions = new List<SelectListItem>() {
                                            new SelectListItem {
                                                Text = "2018", Value = "2018"
                                            },
                                            new SelectListItem {
                                                Text = "2017", Value = "2017"
                                            }
                                        };
            if (!string.IsNullOrEmpty(version))
                ViewBag.Versions = new SelectList(defaultVersions, "Value", "Text", version);
            else
                ViewBag.Versions = defaultVersions;
        }

        #region Delete Mapping
        /// <summary>
        /// Delete Mapping
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        public ActionResult Delete(int mappingId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _epicRepo.DeleteDefaultMapping(mappingId);
                if (data)
                    ViewBag.SuccessMessage = "Default Mapping deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                ViewBag.Edit = "";
                BindEpicSpecialty(0, 2018);
                BindCategoryList(0);
                BindQuestionList(0, 0);
                BindQuestionRespponseList(0, 0);
            }
            return PartialView("P_List");
        }
        #endregion
    }
}