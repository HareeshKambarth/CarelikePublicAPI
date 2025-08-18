using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Controllers;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class MailSettingController : SessionController
    {
        /// <summary>
        /// Get MailSetting
        /// </summary>
        /// <returns></returns>
        public ActionResult MailSetting()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region Update Email Settings
        /// <summary>
        /// Update Mail Settings
        /// </summary>
        /// <param name="mailData"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult UpdateMailSettings(MailSettingModel mailData)
        {
            bool flag;
            using (var rpty = new MailSettingRepository())
            {
                flag = rpty.UpdateMailSettings(mailData);
            }
            if (flag)
                ViewBag.SuccessMsg = "Email settings saved successfully. :)";
            else
                ViewBag.ErrorMsg = "Please try again. :(";
            return PartialView("P_Main");
        }
        #endregion

        /// <summary>
        /// Set Mail Settings Data
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult SetMailSettingsData(string id)
        {
            using (var db = new CarelikeThemeEntities())
            {
                var datalist = db.Tbl_MailSettings.Where(m => m.Id == id).ToList();
                return Json(new { MailList = datalist }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}