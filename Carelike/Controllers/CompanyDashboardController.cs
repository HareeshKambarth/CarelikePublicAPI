using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class CompanyDashboardController : SessionController
    {
        /// <summary>
        /// CompanyDashboard
        /// </summary>
        /// <returns>CompanyDashboard</returns>
        public ActionResult CompanyDashboard()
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
            var usageList = new List<Sp_FileUsage_Result>();
            //var usageList = 0;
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
                            //usageList = db.Sp_OverallUsage(startDateTime, endDateTime, 0).ToList();
                            usageList = db.Sp_FileUsage(startDateTime, endDateTime, 0).ToList();
                            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
                        }
                        else if (roleId == General.RoleId.ImporterCompany)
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
                            //usageList = db.Sp_OverallUsage(startDateTime, endDateTime, customerId).ToList();
                            usageList = db.Sp_FileUsage(startDateTime, endDateTime, 0).ToList();
                            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompanyDashboard GetOverallUsage", ex.Message);
            }
            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDashboardChartData(string startDate, string endDate)
        {
            var usageList = new List<DashboardWidgetChartModel>();
            //var usageList = 0;
            try
            {
                if (!string.IsNullOrEmpty(startDate))
                    startDate = Convert.ToDateTime(startDate).ToString("MM/dd/yyyy");
                if (!string.IsNullOrEmpty(endDate))
                    endDate = Convert.ToDateTime(endDate).ToString("MM/dd/yyyy");
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    DashboardRepository obj = new DashboardRepository();
                    //usageList = db.Sp_OverallUsage(startDateTime, endDateTime, customerId).ToList();
                    usageList = obj.GetDashboardChartData(startDate, endDate);
                   var Widget = obj.GetWidgetCountData(startDate, endDate);
                    
                    return Json(new { usageList, Widget }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompanyDashboard GetOverallUsage", ex.Message);
            }
            return Json(new { usageList }, JsonRequestBehavior.AllowGet);
        }
    }
}