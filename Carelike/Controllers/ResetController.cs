using System;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;

namespace Carelike.Controllers
{
    public class ResetController : Controller
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Reset
        /// <summary>
        /// Reset
        /// </summary>
        /// <param name="key">key</param>
        /// <returns> Reset View</returns>
        public ActionResult Reset(string key)
        {
            var resetData = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(m => m.ResetId == key);
            if (resetData != null)
            {
                if (resetData.IsActive == false)
                {
                    ViewBag.ErrorMessage = "Your account is not active. Please contact administrator.";
                }
                else if (resetData.IsDeleted)
                {
                    ViewBag.ErrorMessage = "Your account is deleted permanently. Please contact administrator.";
                }
                else
                {
                    ViewBag.UserId = resetData.UserId;
                }
            }
            else
            {
                ViewBag.ErrorMessage = "Your reset link expired or has already been used.";
            }
            return View();
        }

        /// <summary>
        /// Reset Password
        /// </summary>
        /// <param name="userId">userId</param>
        /// <param name="password">password</param>
        /// <returns> Appropriate Message</returns>
        public JsonResult ResetPassword(int userId, string password)
        {
            string message;
            var userData = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(m => m.UserId == userId);
            if (userData != null)
            {
                userData.ResetId = "";
                userData.Password = password;
                userData.ModifiedDate = DateTime.Now;
                _db.Entry(userData).State = EntityState.Modified;
                _db.SaveChanges();
                message = "Your password has been reset successfully.";
            }
            else
            {
                message = "Some error occured.";
            }
            return Json(new { message }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}