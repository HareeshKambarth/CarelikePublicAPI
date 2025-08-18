using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class EmailTemplateController : SessionController
    {
        readonly EmailTemplateRepository _objEtemp = new EmailTemplateRepository();
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        /// <summary>
        /// Get Email Template
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public ActionResult EmailTemplate(int? templateId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (string.IsNullOrEmpty(templateId.ToString()))
                {
                    ViewBag.EmailTypeList = _db.Tbl_Param.Where(e => e.RefType == "Email Type").ToList();
                    return View();
                }

                var emailTemplate = _objEtemp.GetEmailTemplateById(Convert.ToInt16(templateId));
                var emailTypeList = _db.Tbl_Param.Where(e => e.RefType == "Email Type").ToList();
                ViewBag.selectedtype = emailTypeList.Where(e => e.Id == emailTemplate.EmailType).Select(e => e.Id).FirstOrDefault();
                ViewBag.EmailTypeList = emailTypeList;
                return PartialView("P_Main", emailTemplate);
            }
            return RedirectToAction("Login", "Login");
        }

        /// <summary>
        /// Save Email Template
        /// </summary>
        /// <param name="etemp"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult EmailTemplate(EmailTemplateModel etemp)
        {
            try
            {
                var flag = _objEtemp.SaveEmailTemplate(etemp);
                ViewBag.Successmessage = flag == false ? "Please try again." : "Email template saved successfully.";
                return PartialView("P_List");
            }
            catch (Exception ex)
            {
                LogFile.AddException("EmailTemplateController EmailTemplate", ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Delete Template
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Delete(int templateId)
        {
            try
            {
                var flag = _objEtemp.DeleteEmailTemplateById(templateId);
                ViewBag.Successmessage = flag == false ? "Please try again" : "Email template deleted successfully.";
                return PartialView("P_List");
            }
            catch (Exception ex)
            {
                LogFile.AddException("EmailTemplateController Delete", ex.Message);
                return null;
            }
        }

        /// <summary>
        /// FnPaging
        /// </summary>
        /// <returns></returns>
        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            var model = _objEtemp.GetEmailTemplate(searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[3];
                subaray[0] = data[i].EmailName;
                subaray[1] = data[i].Subject;

                subaray[2] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[2] = "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/EmailTemplate/EmailTemplate?templateId=" + data[i].TemplateId + "' title='Edit'></a>";
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// GetTags
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult GetTags(string id)
        {
            var tagList = new List<string>{};
            if (id == "1")
            {
                tagList.Add("{emailid}");
                tagList.Add("{username}");
                tagList.Add("{name}");
                tagList.Add("{resetlink}");
            }
            else if( id == "2")
            {
                tagList.Add("{apiname}");
                tagList.Add("{companyname}");
                tagList.Add("{expiredate}");
                tagList.Add("{loginlink}");
            }
            return Json(new { tag = tagList.ToList() }, JsonRequestBehavior.AllowGet);
        }

        #region Check EmailType
        /// <summary>
        /// Check EmailType
        /// </summary>
        /// <param name="emailType"></param>
        /// <returns></returns>
        public JsonResult CheckEmailType(int emailType)
        {
            var flag = false;
            if (emailType > 0)
            {
                var query = _db.Tbl_TemplateMaster.FirstOrDefault(e => e.EmailType == emailType && e.IsDeleted == false);
                if (query != null)
                {
                    flag = true;
                }
                return Json(flag, JsonRequestBehavior.AllowGet);
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        #endregion
	}
}