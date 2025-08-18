using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class ClientDashboardController : SessionController
    {
        private readonly CustomerRepository _custRepo = new CustomerRepository();
        /// <summary>
        /// Dashboard
        /// </summary>
        /// <returns>Dashboard View</returns>
        public ActionResult ClientDashboard()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        /// <summary>
        /// Chart Data for Overall Usage
        /// </summary>
        /// <returns>Chart Data</returns>
        public JsonResult GetOverallUsage(string startDate, string endDate)
        {
            var usageList = new List<Sp_OverallUsage_Result>();
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var startDateTime = DateTime.Today.AddDays(-5).ToString("MM/dd/yyyy");
                    var endDateTime = DateTime.Today.ToString("MM/dd/yyyy");
                    if (!string.IsNullOrEmpty(startDate))
                        startDateTime = Convert.ToDateTime(startDate).ToString("MM/dd/yyyy");
                    if (!string.IsNullOrEmpty(endDate))
                        endDateTime = Convert.ToDateTime(endDate).ToString("MM/dd/yyyy");
                    if (Session["RoleId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["RoleId"])))
                    {
                        var db = new CareLikeDbEntities();
                        var dbTheme = new CarelikeThemeEntities();
                        var roleId = Convert.ToInt32(Session["RoleId"].ToString());
                        var userId = Convert.ToInt32(Session["UserId"].ToString());
                        if (roleId == General.RoleId.Admin || roleId == General.RoleId.Client)
                        {
                            usageList = db.Sp_OverallUsage(startDateTime, endDateTime, 0).ToList();
                            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
                        }
                        else if (roleId == General.RoleId.Company)
                        {
                            int? customerId = 0;
                            var loginData = dbTheme.Tbl_AdminPanelUserMaster.Find(userId);
                            if (loginData != null)
                            {
                                customerId = loginData.CustomerId;
                            }
                            if (customerId == null)
                            {
                                customerId = 0;
                            }
                            usageList = db.Sp_OverallUsage(startDateTime, endDateTime, customerId).ToList();
                            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex) {
                LogFile.AddException("ClientDashboard GetOverallUsage", ex.Message);
            }
            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
        }
    }
}