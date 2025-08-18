using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Models;
using System.Data.Entity.Infrastructure;
using System.Data.Objects;
using System.Globalization;
using Carelike.Models.AdminModel;
using System.Data;
using Carelike.Helper;
using System.Diagnostics;

namespace Carelike.Controllers
{
    public class ManagementTeamAnalyticsController : SessionController
    {
        // GET: ManagementTeamAnalytics
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();

        public ActionResult Index()
        {

            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    #region Questions Data

                    string Query = "select ProfileDefinitionId, ProfileDefinitionName from [dbo].[ProfileDefinition] " +
                                    " where ProfileDefinitionName in ('Adult Day Care',  " +
                                        " 'Aging and Disability Resource Center',  " +
                                        " 'Area Agency on Aging',  " +
                                        " 'Assisted Living',  " +
                                        " 'Diabetes Education Center',  " +
                                        " 'Diabetes Educator', " +
                                        " 'Diagnostic Center', " +
                                        " 'Dialysis', " +
                                        " 'Elder Law Attorneys', " +
                                        " 'Geriatric Care Managers', " +
                                        " 'Home Care', " +
                                        " 'Home Health Care', " +
                                        " 'Hospice', " +
                                        " 'Hospitals', " +
                                        " 'Hyperbaric Treatment Center', " +
                                        " 'Independent Living', " +
                                        " 'Infusion Centers', " +
                                        " 'Medical Equipment Providers', " +
                                        " 'Medical rehabilitation', " +
                                        " 'Pharmacies', " +
                                        " 'Referral Agencies', " +
                                        " 'Relocation Advisors', " +
                                        " 'Skilled Nursing', " +
                                        " 'State Unit on Aging', " +
                                        " 'Title-VI', " +
                                        " 'Transportation', " +
                                        " 'Voluntary Health Organization', " +
                                        " 'Food Banks/Soup Kitchens', " +
                                        " 'Homeless Shelters and Support', " +
                                        " 'LTCH Long Term Care Hospital', " +
                                        " 'Mental Health Professional', " +
                                        " 'Wound Care Center')";
                    var result = (from DataRow row in (ExportFile.RetriveDataTable(Query)).Rows
                                  select new SelectListItem
                                  {
                                      Value = row.ItemArray[0].ToString(),
                                      Text = row.ItemArray[1].ToString()
                                  }).ToList();

                    ViewBag.CateogryList = result;// result.Select(e => new SelectListItem { Value = e.ProfileDefinitionId.ToString(CultureInfo.InvariantCulture), Text = e.ProfileDefinitionName }).ToList();

                    #endregion

                    LogFile._providerIdList = new List<AnalyticsData>();
                }
                catch (Exception ex)
                {
                    var st = new StackTrace(ex, true);
                    // Get the top stack frame
                    var frame = st.GetFrame(0);
                    // Get the line number from the stack frame
                    int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                    LogFile.AddException("ManagementTeamAnalyticsController Index", ex.Message + " at Line: " + line.ToString());
                }

                return View();
            }
            return RedirectToAction("Login", "Login");
        }


        public JsonResult GetAnalyticsData()
        {
            int TotalCount = 0;
            int PhoneCount = 0;
            int SecureFaxCount = 0;
            int EmailCount = 0;
            int PhysicalAddressCount = 0;
            int MailingAddressCount = 0;
            int FaxCount = 0;
            int WebSiteCount = 0;
            int PhotoCount = 0;

            List<CatCount> Providers = new List<CatCount>();
            List<CatCount> Phones = new List<CatCount>();
            List<CatCount> Emails = new List<CatCount>();
            List<CatCount> SecureFaxs = new List<CatCount>();
            List<CatCount> PhysicalAddresses = new List<CatCount>();
            List<CatCount> MailingAddresses = new List<CatCount>();
            List<CatCount> Faxs = new List<CatCount>();
            List<CatCount> Websites = new List<CatCount>();
            List<CatCount> Photos = new List<CatCount>();

            Trendcls ProvidersTrend = new Trendcls();
            Trendcls PhonesTrend = new Trendcls();
            Trendcls SecureFaxTrend = new Trendcls();
            Trendcls EmailsTrend = new Trendcls();
            Trendcls PhysicalAddressTrend = new Trendcls();
            Trendcls MailingAddressTrend = new Trendcls();
            Trendcls FaxTrend = new Trendcls();
            Trendcls WebsiteTrend = new Trendcls();
            Trendcls PhotosTrend = new Trendcls();
            try
            {
                #region ProviderCount
                TotalCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Provider").FirstOrDefault().Value;
                PhoneCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Phone").FirstOrDefault().Value;
                SecureFaxCount = _db.MngmgntAnalyticsTotalActiveProviderCount("SecureFax").FirstOrDefault().Value;
                EmailCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Email").FirstOrDefault().Value;
                PhysicalAddressCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Physical Address").FirstOrDefault().Value;
                MailingAddressCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Mailing Address").FirstOrDefault().Value;
                FaxCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Fax").FirstOrDefault().Value;
                WebSiteCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Website").FirstOrDefault().Value;
                PhotoCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Photos").FirstOrDefault().Value;

                Providers = _db.MngmgntAnalyticsActiveProvidersByCategory("Provider").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Phones = _db.MngmgntAnalyticsActiveProvidersByCategory("Phone").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                SecureFaxs = _db.MngmgntAnalyticsActiveProvidersByCategory("SecureFax").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Emails = _db.MngmgntAnalyticsActiveProvidersByCategory("Email").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                PhysicalAddresses = _db.MngmgntAnalyticsActiveProvidersByCategory("Physical Address").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                MailingAddresses = _db.MngmgntAnalyticsActiveProvidersByCategory("Mailing Address").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Faxs = _db.MngmgntAnalyticsActiveProvidersByCategory("Fax").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Websites = _db.MngmgntAnalyticsActiveProvidersByCategory("Website").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Photos = _db.MngmgntAnalyticsActiveProvidersByCategory("Photos").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();

                //ProvidersTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Provider").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //PhonesTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Phone").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //SecureFaxTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("SecureFax").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //EmailsTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Email").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //PhysicalAddressTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Physical Address").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //MailingAddressTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Mailing Address").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //FaxTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Fax").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //WebsiteTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Website").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //PhotosTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Photos").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();

                #region MyRegion
                //TotalCount = TotalCount1.FirstOrDefault() != null ? TotalCount1.FirstOrDefault().Value : 0;
                //PhoneCount = Phones1.FirstOrDefault() != null ? Phones1.FirstOrDefault().Value : 0;
                //SecureFaxCount = SecureFax1.FirstOrDefault() != null ? SecureFax1.FirstOrDefault().Value : 0;
                //EmailCount = Emails1.FirstOrDefault() != null ? Emails1.FirstOrDefault().Value : 0;
                //Providers = Providers1.Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                //Phones = PhoneList.Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                //SecureFaxs = SecureFaxList.Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                //Emails = EmailList.Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();

                //if (ProvidersTrend.Any())
                //{
                //    ProviderMonth = ProvidersTrend.FirstOrDefault().Month ?? 0;
                //    ProviderYear = ProvidersTrend.FirstOrDefault().Year ?? 0;
                //}
                //if (PhonesTrend.Any())
                //{
                //    PhoneMonth = PhonesTrend.FirstOrDefault().Month ?? 0;
                //    PhoneYear = PhonesTrend.FirstOrDefault().Year ?? 0;
                //}
                //if (SecureFaxTrend.Any())
                //{
                //    SecureFaxMonth = SecureFaxTrend.FirstOrDefault().Month ?? 0;
                //    SecureFaxYear = SecureFaxTrend.FirstOrDefault().Year ?? 0;
                //}
                //if (EmailsTrend.Any())
                //{
                //    EmailMonth = EmailsTrend.FirstOrDefault().Month ?? 0;
                //    EmailYear = EmailsTrend.FirstOrDefault().Year ?? 0;
                //} 
                #endregion

                #endregion

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsData", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {
                TotalCount,
                PhoneCount,
                SecureFaxCount,
                EmailCount,
                PhysicalAddressCount,
                MailingAddressCount,
                FaxCount,
                WebSiteCount,
                PhotoCount,
                Providers,
                Phones,
                Emails,
                SecureFaxs,
                PhysicalAddresses,
                MailingAddresses,
                Faxs,
                Websites,
                Photos,
                ProvidersTrend,
                PhonesTrend,
                SecureFaxTrend,
                EmailsTrend,
                PhysicalAddressTrend,
                MailingAddressTrend,
                FaxTrend,
                WebsiteTrend,
                PhotosTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAnalyticsDataCount()
        {
            int TotalCount = 0;
            int PhoneCount = 0;
            int SecureFaxCount = 0;
            int EmailCount = 0;
            int PhysicalAddressCount = 0;
            int MailingAddressCount = 0;
            int FaxCount = 0;
            int WebSiteCount = 0;
            int PhotoCount = 0;


            try
            {
                #region ProviderCount
                TotalCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Provider").FirstOrDefault().Value;
                PhoneCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Phone").FirstOrDefault().Value;
                SecureFaxCount = _db.MngmgntAnalyticsTotalActiveProviderCount("SecureFax").FirstOrDefault().Value;
                EmailCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Email").FirstOrDefault().Value;
                PhysicalAddressCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Physical Address").FirstOrDefault().Value;
                MailingAddressCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Mailing Address").FirstOrDefault().Value;
                FaxCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Fax").FirstOrDefault().Value;
                WebSiteCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Website").FirstOrDefault().Value;
                PhotoCount = _db.MngmgntAnalyticsTotalActiveProviderCount("Photos").FirstOrDefault().Value;
                #endregion

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsDataCount", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {
                TotalCount,
                PhoneCount,
                SecureFaxCount,
                EmailCount,
                PhysicalAddressCount,
                MailingAddressCount,
                FaxCount,
                WebSiteCount,
                PhotoCount
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAnalyticsDataList()
        {
            List<CatCount> Providers = new List<CatCount>();
            List<CatCount> Phones = new List<CatCount>();
            List<CatCount> Emails = new List<CatCount>();
            List<CatCount> SecureFaxs = new List<CatCount>();
            List<CatCount> PhysicalAddresses = new List<CatCount>();
            List<CatCount> MailingAddresses = new List<CatCount>();
            List<CatCount> Faxs = new List<CatCount>();
            List<CatCount> Websites = new List<CatCount>();
            List<CatCount> Photos = new List<CatCount>();

            try
            {
                #region ProviderCount
                Providers = _db.MngmgntAnalyticsActiveProvidersByCategory("Provider").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Phones = _db.MngmgntAnalyticsActiveProvidersByCategory("Phone").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                SecureFaxs = _db.MngmgntAnalyticsActiveProvidersByCategory("SecureFax").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Emails = _db.MngmgntAnalyticsActiveProvidersByCategory("Email").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                PhysicalAddresses = _db.MngmgntAnalyticsActiveProvidersByCategory("Physical Address").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                MailingAddresses = _db.MngmgntAnalyticsActiveProvidersByCategory("Mailing Address").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Faxs = _db.MngmgntAnalyticsActiveProvidersByCategory("Fax").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Websites = _db.MngmgntAnalyticsActiveProvidersByCategory("Website").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                Photos = _db.MngmgntAnalyticsActiveProvidersByCategory("Photos").Select(e => new CatCount { Category = e.Category, Count = e.Count ?? 0 }).ToList();
                #endregion

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsDataList", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {

                Providers,
                Phones,
                Emails,
                SecureFaxs,
                PhysicalAddresses,
                MailingAddresses,
                Faxs,
                Websites,
                Photos
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAnalyticsDataTrend()
        {

            Trendcls ProvidersTrend = new Trendcls();
            Trendcls PhonesTrend = new Trendcls();
            Trendcls SecureFaxTrend = new Trendcls();
            Trendcls EmailsTrend = new Trendcls();
            Trendcls PhysicalAddressTrend = new Trendcls();
            Trendcls MailingAddressTrend = new Trendcls();
            Trendcls FaxTrend = new Trendcls();
            Trendcls WebsiteTrend = new Trendcls();
            Trendcls PhotosTrend = new Trendcls();
            try
            {
                #region ProviderCount


                //ProvidersTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Provider").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //PhonesTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Phone").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //SecureFaxTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("SecureFax").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //EmailsTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Email").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //PhysicalAddressTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Physical Address").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //MailingAddressTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Mailing Address").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //FaxTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Fax").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //WebsiteTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Website").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();
                //PhotosTrend = _db.MngmgntAnalyticsTotalActiveProviderTrend("Photos").Select(e => new Trendcls { Month = e.Month ?? 0, Year = e.Year ?? 0 }).FirstOrDefault();


                #endregion

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsDataTrend", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {
                ProvidersTrend,
                PhonesTrend,
                SecureFaxTrend,
                EmailsTrend,
                PhysicalAddressTrend,
                MailingAddressTrend,
                FaxTrend,
                WebsiteTrend,
                PhotosTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAnalyticsData1()
        {
            int TotalCount = 0;
            //int PhoneCount = 0;
            //int SecureFaxCount = 0;
            //int EmailCount = 0;
            //int PhysicalAddressCount = 0;
            //int MailingAddressCount = 0;
            //int FaxCount = 0;
            //int WebSiteCount = 0;
            //int PhotoCount = 0;

            List<CatCount> Providers = new List<CatCount>();
            List<CatCount> Phones = new List<CatCount>();
            List<CatCount> Emails = new List<CatCount>();
            List<CatCount> SecureFaxs = new List<CatCount>();
            List<CatCount> PhysicalAddresses = new List<CatCount>();
            List<CatCount> MailingAddresses = new List<CatCount>();
            List<CatCount> Faxs = new List<CatCount>();
            List<CatCount> Websites = new List<CatCount>();
            List<CatCount> Photos = new List<CatCount>();

            Trendcls ProvidersTrend = new Trendcls();
            Trendcls PhonesTrend = new Trendcls();
            Trendcls SecureFaxTrend = new Trendcls();
            Trendcls EmailsTrend = new Trendcls();
            Trendcls PhysicalAddressTrend = new Trendcls();
            Trendcls MailingAddressTrend = new Trendcls();
            Trendcls FaxTrend = new Trendcls();
            Trendcls WebsiteTrend = new Trendcls();
            Trendcls PhotosTrend = new Trendcls();
            try
            {
                string ProviderCountQuery = "select distinct p.ProviderId from Provider p " +
                                            " join ProviderProfile pp on p.ProviderId = pp.ProviderId  " +
                                            " join ProfileDefinition pd on pp.ProfileDefinitionId = pd.ProfileDefinitionId  " +
                                            " WHERE p.ExpiredBy is null and p.IsRemoved =0 and pp.IsRemoved =0 and p.UntilDate is null and pp.UntilDate is null " +
                                            " and pd.ProfileDefinitionName in (  " +
                                                " 'Adult Day Care',  " +
                                                " 'Aging and Disability Resource Center',  " +
                                                " 'Area Agency on Aging',  " +
                                                " 'Assisted Living',  " +
                                                " 'Diabetes Education Center',  " +
                                                " 'Diabetes Educator', " +
                                                " 'Diagnostic Center', " +
                                                " 'Dialysis', " +
                                                " 'Elder Law Attorneys', " +
                                                " 'Geriatric Care Managers', " +
                                                " 'Home Care', " +
                                                " 'Home Health Care', " +
                                                " 'Hospice', " +
                                                " 'Hospitals', " +
                                                " 'Hyperbaric Treatment Center', " +
                                                " 'Independent Living', " +
                                                " 'Infusion Centers', " +
                                                " 'Medical Equipment Providers', " +
                                                " 'Medical rehabilitation', " +
                                                " 'Pharmacies', " +
                                                " 'Referral Agencies', " +
                                                " 'Relocation Advisors', " +
                                                " 'Skilled Nursing', " +
                                                " 'State Unit on Aging', " +
                                                " 'Title-VI', " +
                                                " 'Transportation', " +
                                                " 'Voluntary Health Organization', " +
                                                " 'Food Banks/Soup Kitchens', " +
                                                " 'Homeless Shelters and Support', " +
                                                " 'LTCH Long Term Care Hospital', " +
                                                " 'Mental Health Professional', " +
                                                " 'Wound Care Center')";

                var TotalActiveProviders = (from DataRow row in (ExportFile.RetriveDataTable(ProviderCountQuery)).Rows
                                            select row.ItemArray[0].ToString()
                                            ).ToList();
                TotalCount = TotalActiveProviders.Count();
                string ProviderIdList = string.Join("','", TotalActiveProviders.Select(e => e).ToList());
                string ProviderIds = ProviderIdList.Length > 0 ? "'" + ProviderIdList + "'" : "";
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController Index", ex.Message + " at Line: " + line.ToString());
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProviderAnalyticsData()
        {
            int TotalCount = 0;
            List<CatCount> Providers = new List<CatCount>();
            Trendcls ProvidersTrend = new Trendcls();

            try
            {
                #region ProviderCount
                string Query = "select p.ProviderId, pd.ProfileDefinitionName,pd.ProfileDefinitionId, p.CreatedDate  From [Provider] p " +
                                 " inner join ProviderProfile pp on pp.ProviderId = p.ProviderId " +
                                 " inner join ProfileDefinition pd on pd.ProfileDefinitionId = pp.ProfileDefinitionId " +
                                 " Where p.UntilDate is null and pp.UntilDate is null and p.IsRemoved <> 1 " +
                                 " and pd.ProfileDefinitionName in ( " +
                                 " 	'Adult Day Care',  " +
                                 " 	'Aging and Disability Resource Center',  " +
                                 " 	'Area Agency on Aging',  " +
                                 " 	'Assisted Living',  " +
                                 " 	'Diabetes Education Center',  " +
                                 " 	'Diabetes Educator', " +
                                 " 	'Diagnostic Center', " +
                                 " 	'Dialysis', " +
                                 " 	'Elder Law Attorneys', " +
                                 " 	'Geriatric Care Managers', " +
                                 " 	'Home Care', " +
                                 " 	'Home Health Care', " +
                                 " 	'Hospice', " +
                                 " 	'Hospitals', " +
                                 " 	'Hyperbaric Treatment Center', " +
                                 " 	'Independent Living', " +
                                 " 	'Infusion Centers', " +
                                 " 	'Medical Equipment Providers', " +
                                 " 	'Medical rehabilitation', " +
                                 " 	'Pharmacies', " +
                                 " 	'Referral Agencies', " +
                                 " 	'Relocation Advisors', " +
                                 " 	'Skilled Nursing', " +
                                 " 	'State Unit on Aging', " +
                                 " 	'Title-VI', " +
                                 " 	'Transportation', " +
                                 " 	'Voluntary Health Organization', " +
                                 " 'Food Banks/Soup Kitchens', " +
                                 " 'Homeless Shelters and Support', " +
                                 " 'LTCH Long Term Care Hospital', " +
                                 " 'Mental Health Professional', " +
                                 " 'Wound Care Center')";

                LogFile._providerIdList = (from DataRow row in (ExportFile.RetriveDataTable(Query)).Rows
                                           select new AnalyticsData
                                           {
                                               ID = row.ItemArray[0].ToString(),
                                               ProfileName = row.ItemArray[1].ToString(),
                                               ProfileId = Convert.ToInt32(row.ItemArray[2]),
                                               CreatedDate = Convert.ToDateTime(row.ItemArray[3])
                                           }
                                           ).ToList();


                TotalCount = LogFile._providerIdList.Count();
                Providers = LogFile._providerIdList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                DateTime ToDay = DateTime.Now;
                DateTime CurrentMonth = new DateTime(ToDay.Year, ToDay.Month, 1);
                DateTime LastMonth = CurrentMonth.AddMonths(-1);

                DateTime CurrentYear = new DateTime(ToDay.Year, 1, 1);
                DateTime LastYear = CurrentYear.AddYears(-1);

                var CurrentMonthData = LogFile._providerIdList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                var LastMonthData = LogFile._providerIdList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                var CurrentYearData = LogFile._providerIdList.Where(e => e.CreatedDate >= CurrentYear).Count();
                var LastYearData = LogFile._providerIdList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                ProvidersTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                ProvidersTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));

                #endregion

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsDataCount", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {
                TotalCount,
                Providers,
                ProvidersTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPhoneAnalyticsData()
        {

            int PhoneCount = 0;
            int SecureFaxCount = 0;
            int FaxCount = 0;


            List<CatCount> Phones = new List<CatCount>();
            List<CatCount> SecureFaxs = new List<CatCount>();
            List<CatCount> Faxs = new List<CatCount>();


            Trendcls PhonesTrend = new Trendcls();
            Trendcls SecureFaxTrend = new Trendcls();
            Trendcls FaxTrend = new Trendcls();
            try
            {
                //string ProviderListId = "'" + string.Join("','", LogFile._providerIdList.Select(e => e.ID).ToList()) + "'";
                //var PhoneData = (from pp in _db.ProviderPhones
                //                 //join p in LogFile._providerIdList on pp.ProviderId equals p.ID
                //                 where pp.UntilDate == null && (pp.PhoneTypeId == 2 || pp.PhoneTypeId == 4 || pp.PhoneTypeId == 5)
                //                 && ProviderListId.Contains(pp.ProviderId)
                //                 select new { pp.ProviderId, pp.CreatedDate, pp.PhoneTypeId }
                //                 ).ToList();

                //var Phone = PhoneData.Select(e => new MultiTypeData
                //{
                //    ID = e.ProviderId,
                //    ProfileName = LogFile._providerIdList.Where(a => a.ID == e.ProviderId).Select(a => a.ProfileName).FirstOrDefault(),
                //    CreatedDate = e.CreatedDate,
                //    Type = e.PhoneTypeId
                //}).ToList();




                var Phone = (from DataRow row in (ExportFile.RetriveDataTable(GeQuery("Phone"))).Rows
                             select new MultiTypeData
                                           {
                                               ID = row.ItemArray[0].ToString(),
                                               ProfileName = row.ItemArray[1].ToString(),
                                               CreatedDate = Convert.ToDateTime(row.ItemArray[2]),
                                               Type = Convert.ToInt16(row.ItemArray[3])
                                           }
                                           ).ToList();

                DateTime ToDay = DateTime.Now;
                DateTime CurrentMonth = new DateTime(ToDay.Year, ToDay.Month, 1);
                DateTime LastMonth = CurrentMonth.AddMonths(-1);

                DateTime CurrentYear = new DateTime(ToDay.Year, 1, 1);
                DateTime LastYear = CurrentYear.AddYears(-1);

                var CurrentMonthData = 0;
                var LastMonthData = 0;
                var CurrentYearData = 0;
                var LastYearData = 0;

                #region PhoneData
                var PhoneList = Phone.Where(e => e.Type == 2).ToList();
                PhoneCount = PhoneList.Count();
                Phones = PhoneList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = PhoneList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = PhoneList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = PhoneList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = PhoneList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                PhonesTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                PhonesTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion

                #region SecureFaxData
                CurrentMonthData = 0;
                LastMonthData = 0;
                CurrentYearData = 0;
                LastYearData = 0;
                var SecureFaxList = Phone.Where(e => e.Type == 5).ToList();
                SecureFaxCount = SecureFaxList.Count();
                SecureFaxs = SecureFaxList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = SecureFaxList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = SecureFaxList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = SecureFaxList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = SecureFaxList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                SecureFaxTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                SecureFaxTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion

                #region FaxData
                CurrentMonthData = 0;
                LastMonthData = 0;
                CurrentYearData = 0;
                LastYearData = 0;
                var FaxList = Phone.Where(e => e.Type == 4).ToList();
                FaxCount = FaxList.Count();
                Faxs = FaxList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = FaxList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = FaxList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = FaxList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = FaxList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                FaxTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                FaxTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsData", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {

                PhoneCount,
                SecureFaxCount,
                FaxCount,
                Phones,
                SecureFaxs,
                Faxs,
                PhonesTrend,
                SecureFaxTrend,
                FaxTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmailAnalyticsData()
        {


            int EmailCount = 0;


            List<CatCount> Emails = new List<CatCount>();


            Trendcls EmailsTrend = new Trendcls();
            try
            {



                var EmailList = (from DataRow row in (ExportFile.RetriveDataTable(GeQuery("Email"))).Rows
                                 select new MultiTypeData
                                 {
                                     ID = row.ItemArray[0].ToString(),
                                     ProfileName = row.ItemArray[1].ToString(),
                                     CreatedDate = Convert.ToDateTime(row.ItemArray[2]),
                                     Type = Convert.ToInt16(row.ItemArray[3])
                                 }
                                           ).ToList();


                DateTime ToDay = DateTime.Now;
                DateTime CurrentMonth = new DateTime(ToDay.Year, ToDay.Month, 1);
                DateTime LastMonth = CurrentMonth.AddMonths(-1);

                DateTime CurrentYear = new DateTime(ToDay.Year, 1, 1);
                DateTime LastYear = CurrentYear.AddYears(-1);

                var CurrentMonthData = 0;
                var LastMonthData = 0;
                var CurrentYearData = 0;
                var LastYearData = 0;

                #region PhoneData
                EmailCount = EmailList.Count();
                Emails = EmailList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = EmailList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = EmailList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = EmailList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = EmailList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                EmailsTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                EmailsTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion



            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsData", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {

                EmailCount,
                Emails,
                EmailsTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAddressAnalyticsData()
        {


            int PhysicalAddressCount = 0;
            int MailingAddressCount = 0;

            List<CatCount> PhysicalAddresses = new List<CatCount>();
            List<CatCount> MailingAddresses = new List<CatCount>();

            Trendcls PhysicalAddressTrend = new Trendcls();
            Trendcls MailingAddressTrend = new Trendcls();

            try
            {




                var Phone = (from DataRow row in (ExportFile.RetriveDataTable(GeQuery("Address"))).Rows
                             select new MultiTypeData
                             {
                                 ID = row.ItemArray[0].ToString(),
                                 ProfileName = row.ItemArray[1].ToString(),
                                 CreatedDate = Convert.ToDateTime(row.ItemArray[2]),
                                 Type = Convert.ToInt16(row.ItemArray[3])
                             }
                                           ).ToList();

                DateTime ToDay = DateTime.Now;
                DateTime CurrentMonth = new DateTime(ToDay.Year, ToDay.Month, 1);
                DateTime LastMonth = CurrentMonth.AddMonths(-1);

                DateTime CurrentYear = new DateTime(ToDay.Year, 1, 1);
                DateTime LastYear = CurrentYear.AddYears(-1);

                var CurrentMonthData = 0;
                var LastMonthData = 0;
                var CurrentYearData = 0;
                var LastYearData = 0;

                #region PhoneData
                var PhoneList = Phone.Where(e => e.Type == 1).ToList();
                PhysicalAddressCount = PhoneList.Count();
                PhysicalAddresses = PhoneList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = PhoneList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = PhoneList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = PhoneList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = PhoneList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                PhysicalAddressTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                PhysicalAddressTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion

                #region SecureFaxData
                CurrentMonthData = 0;
                LastMonthData = 0;
                CurrentYearData = 0;
                LastYearData = 0;
                var SecureFaxList = Phone.Where(e => e.Type == 2).ToList();
                MailingAddressCount = SecureFaxList.Count();
                MailingAddresses = SecureFaxList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = SecureFaxList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = SecureFaxList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = SecureFaxList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = SecureFaxList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                MailingAddressTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                MailingAddressTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion


            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsData", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {

                PhysicalAddressCount,
                MailingAddressCount,

                PhysicalAddresses,
                MailingAddresses,

                PhysicalAddressTrend,
                MailingAddressTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWebsiteAnalyticsData()
        {


            int WebSiteCount = 0;


            List<CatCount> Websites = new List<CatCount>();


            Trendcls WebsiteTrend = new Trendcls();
            try
            {



                var EmailList = (from DataRow row in (ExportFile.RetriveDataTable(GeQuery("Website"))).Rows
                                 select new MultiTypeData
                                 {
                                     ID = row.ItemArray[0].ToString(),
                                     ProfileName = row.ItemArray[1].ToString(),
                                     CreatedDate = Convert.ToDateTime(row.ItemArray[2]),
                                     Type = Convert.ToInt16(row.ItemArray[3])
                                 }
                                          ).ToList();

                DateTime ToDay = DateTime.Now;
                DateTime CurrentMonth = new DateTime(ToDay.Year, ToDay.Month, 1);
                DateTime LastMonth = CurrentMonth.AddMonths(-1);

                DateTime CurrentYear = new DateTime(ToDay.Year, 1, 1);
                DateTime LastYear = CurrentYear.AddYears(-1);

                var CurrentMonthData = 0;
                var LastMonthData = 0;
                var CurrentYearData = 0;
                var LastYearData = 0;

                #region PhoneData
                WebSiteCount = EmailList.Count();
                Websites = EmailList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = EmailList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = EmailList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = EmailList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = EmailList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                WebsiteTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                WebsiteTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion



            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsData", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {

                WebSiteCount,
                Websites,
                WebsiteTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPhotoAnalyticsData()
        {


            int PhotoCount = 0;


            List<CatCount> Photos = new List<CatCount>();


            Trendcls PhotosTrend = new Trendcls();
            try
            {



                var EmailList = (from DataRow row in (ExportFile.RetriveDataTable(GeQuery("Photo"))).Rows
                                 select new MultiTypeData
                                 {
                                     ID = row.ItemArray[0].ToString(),
                                     ProfileName = row.ItemArray[1].ToString(),
                                     CreatedDate = Convert.ToDateTime(row.ItemArray[2])
                                 }
                                         ).ToList();


                DateTime ToDay = DateTime.Now;
                DateTime CurrentMonth = new DateTime(ToDay.Year, ToDay.Month, 1);
                DateTime LastMonth = CurrentMonth.AddMonths(-1);

                DateTime CurrentYear = new DateTime(ToDay.Year, 1, 1);
                DateTime LastYear = CurrentYear.AddYears(-1);

                var CurrentMonthData = 0;
                var LastMonthData = 0;
                var CurrentYearData = 0;
                var LastYearData = 0;

                #region PhoneData
                PhotoCount = EmailList.Count();
                Photos = EmailList.GroupBy(e => e.ProfileName).Select(e => new CatCount { Category = e.Key, Count = e.Count() }).OrderBy(e => e.Category).ToList();

                CurrentMonthData = EmailList.Where(e => e.CreatedDate >= CurrentMonth).Count();
                LastMonthData = EmailList.Where(e => e.CreatedDate >= LastMonth && e.CreatedDate < CurrentMonth).Count();
                CurrentYearData = EmailList.Where(e => e.CreatedDate >= CurrentYear).Count();
                LastYearData = EmailList.Where(e => e.CreatedDate >= LastYear && e.CreatedDate < CurrentYear).Count();

                PhotosTrend.Month = (LastMonthData == 0 && CurrentMonthData > 0 ? "-" : (LastMonthData == 0 && CurrentMonthData == 0 ? "-" : (LastMonthData > 0 && CurrentMonthData == 0 ? "-" : ((100 * (CurrentMonthData - LastMonthData)) / LastMonthData).ToString())));
                PhotosTrend.Year = (LastYearData == 0 && CurrentYearData > 0 ? "-" : (LastYearData == 0 && CurrentYearData == 0 ? "-" : (LastYearData > 0 && CurrentYearData == 0 ? "-" : ((100 * (CurrentYearData - LastMonthData)) / LastYearData).ToString())));
                #endregion



            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ManagementTeamAnalyticsController GetAnalyticsData", ex.Message + " at Line: " + line.ToString());
            }
            return Json(new
            {

                PhotoCount,
                Photos,
                PhotosTrend
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryData(string ProfileDefinitoinIdstr)
        {
            OverAllFillRate _rateResult = new OverAllFillRate();
            try
            {
                List<int> ProfileDefinitoinId = ProfileDefinitoinIdstr.Split(',').Select(Int32.Parse).ToList();
                string _query = "	select distinct [Category],QuestionId,QuestionText,  [ResponseCount],[TotalActiveProvidersByCategory], ProfileDefinitionId from  " +
                                    " (Select distinct a.ProfileDefinitionName as [Category], b.QuestionId, b.QuestionText,  " +
                                    " (Select count(*) from ProviderProfile pp " +
                                    " Inner Join ProviderProfileProperty ppp ON pp.ProviderProfileId = ppp.ProviderProfileId " +
                                    " Inner Join Provider p ON pp.ProviderId = p.ProviderId " +
                                    " Where p.UntilDate is null and p.IsRemoved <> 1 and pp.UntilDate is null AND ppp.QuestionId = b.QuestionId) as [ResponseCount], " +
                                     " " +
                                    " (Select  Count(*) AS [TotalActiveProvidersByCategory] From Provider a1 " +
                                    " Inner Join ProviderProfile b1 ON a1.ProviderId = b1.ProviderId " +
                                    " Inner Join ProfileDefinition c1 ON b1.ProfileDefinitionId = c1.ProfileDefinitionId " +
                                    " Where a1.UntilDate is null AND b1.UntilDate is null and c1.ProfileDefinitionId = a.ProfileDefinitionId) as [TotalActiveProvidersByCategory] " +
                                     " " +
                                    " ,  a.ProfileDefinitionId " +
                                    " From ProfileDefinition a " +
                                    " Inner Join Question b ON a.ProfileDefinitionId = b.ProfileDefinitionId " +
                    //" join APIQuestionMapping q on b.QuestionId = q.QuestionId " +
                                    " WHERE a.IsCategory = 1 and b.Active = 1 and a.ProfileDefinitionName in ('Adult Day Care', 'Aging and Disability Resource Center', 'Area Agency on Aging', 'Assisted Living', 'Diabetes Education Center', " +
                                    "'Diabetes Educator','Diagnostic Center','Dialysis','Elder Law Attorneys','Geriatric Care Managers','Home Care','Home Health Care','Hospice','Hospitals','Hyperbaric Treatment Center','Independent Living', " +
                                    " 'Infusion Centers','Medical Equipment Providers','Medical rehabilitation','Pharmacies','Referral Agencies','Relocation Advisors','Skilled Nursing','State Unit on Aging','Title-VI','Transportation', " +
                                    "'Voluntary Health Organization','Wound Care Center','Food Banks/Soup Kitchens','Homeless Shelters and Support','LTCH Long Term Care Hospital','Mental Health Professional') ) as tbl   order by Category, QuestionId";

                _rateResult.Categories = (from DataRow row in (ExportFile.RetriveDataTable(_query)).Rows

                                          select new CategoryFillRateModel
                                          {
                                              Category = row["Category"].ToString(),
                                              QuestionText = row["QuestionText"].ToString(),
                                              ResponseCount = Convert.ToInt32(row["ResponseCount"].ToString()),
                                              TotalCount = Convert.ToInt32(row["TotalActiveProvidersByCategory"].ToString()),
                                              FillRate = Convert.ToDouble(100 * Convert.ToDouble(row["ResponseCount"].ToString()) / Convert.ToDouble((row["TotalActiveProvidersByCategory"].ToString()))),
                                              CategoryId = Convert.ToInt32(row["ProfileDefinitionId"].ToString()),
                                              QuestionId = Convert.ToInt32(row["QuestionId"].ToString())
                                          }).ToList().Distinct().ToList();

                _rateResult.AvgFillRates = _rateResult.Categories.GroupBy(e => e.CategoryId)
                    .Select(a => new CatFillRate
                    {
                        CategoryId = a.First().CategoryId,
                        FillRate = a.Sum(c => c.FillRate) / a.Count(),
                        TotalFillRate = a.First().TotalCount
                    }).ToList();

                var TotalFillRate = _rateResult.Categories.Sum(e => e.FillRate);
                _rateResult.TotalFilRate = _rateResult.Categories.Count > 0 ? TotalFillRate / _rateResult.Categories.Count : 0;
                //_rateResult.Categories = _rateResult.Categories.Where(e => ProfileDefinitoinId.Any(y => y == e.CategoryId)).ToList();
                _rateResult.Categories = _rateResult.Categories.ToList();

            }
            catch (Exception ex)
            {
                LogFile.AddException("ManagementTeamAnalyticsController GetCategoryData", ex.Message);
                _rateResult = new OverAllFillRate();
            }
            return Json(_rateResult, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProviderDetail(int ProfileDefinitionID, int QuestionID)
        {
            string _query = "Select  a1.ProviderId, a1.DBAName " +
                              ", 	  (coalesce(pa.Address, '') + coalesce(', ' + pa.City, '') + coalesce(', ' + pa.State, '') + coalesce(', ' + pa.PostalCode, '')) as  Address " +
                              ",pph.PhoneNumber " +
                              "From Provider a1   " +
                              "Inner Join ProviderProfile b1 ON a1.ProviderId = b1.ProviderId   " +
                              "Inner Join ProfileDefinition c1 ON b1.ProfileDefinitionId = c1.ProfileDefinitionId  " +
                              "Inner Join Question b ON c1.ProfileDefinitionId = b.ProfileDefinitionId   " +
                              "left outer join ProviderAddress pa on a1.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                              "left outer join ProviderPhone pph on a1.ProviderId = pph.ProviderId and pph.PhonetypeId = 2  " +
                              "Where a1.UntilDate is null AND b1.UntilDate is null  and  c1.IsCategory = 1 and b.Active = 1 and c1.ProfileDefinitionId = " + ProfileDefinitionID + " and b.QuestionId = " + QuestionID + 
                              "and a1.ProviderId not in  ( " +
                              "Select pp.ProviderId  " +
                              "from ProviderProfile pp   " +
                              "Inner Join ProviderProfileProperty ppp ON pp.ProviderProfileId = ppp.ProviderProfileId   " +
                              "Inner Join Provider p ON pp.ProviderId = p.ProviderId  " +
                              "Where p.UntilDate is null and pp.UntilDate is null AND ppp.QuestionId = b.QuestionId)";


            var Data = (from DataRow row in (ExportFile.RetriveDataTable(_query)).Rows
                        select new ProviderDataCls
                        {
                            ProviderId = row["ProviderId"].ToString(),
                            Name = row["DBAName"].ToString(),
                            Address = row["Address"].ToString(),
                            Phone = row["PhoneNumber"].ToString()
                        }).ToList().Distinct().ToList();

            return Json(Data, JsonRequestBehavior.AllowGet);
        }

        public string GeQuery(string Type)
        {
            string str = "";
            switch (Type)
            {
                case "Phone":
                    str = "Select p.ProviderId, pd.ProfileDefinitionName, pph.CreatedDate, pph.PhoneTypeId    From [Provider] p " +
                            " inner join ProviderProfile pp on pp.ProviderId = p.ProviderId " +
                            " inner join ProfileDefinition pd on pd.ProfileDefinitionId = pp.ProfileDefinitionId " +
                            " Inner Join ProviderPhone pph ON p.ProviderId = pph.ProviderId " +
                            " Where p.UntilDate is null and pp.UntilDate is null and p.IsRemoved <> 1 " +
                            " and pph.UntilDate is null " +
                            " 	and (pph.PhoneTypeId = 2  or pph.PhoneTypeId = 4 or pph.PhoneTypeId = 5) " +
                            " and pd.ProfileDefinitionName in ( " +
                            " 	'Adult Day Care',  " +
                            " 	'Aging and Disability Resource Center',  " +
                            " 	'Area Agency on Aging',  " +
                                " 'Assisted Living',  " +
                                " 'Diabetes Education Center',  " +
                                " 'Diabetes Educator', " +
                                " 'Diagnostic Center', " +
                                " 'Dialysis', " +
                                " 'Elder Law Attorneys', " +
                                " 'Geriatric Care Managers', " +
                                " 'Home Care', " +
                                " 'Home Health Care', " +
                                " 'Hospice', " +
                                " 'Hospitals', " +
                                " 'Hyperbaric Treatment Center', " +
                                " 'Independent Living', " +
                                " 'Infusion Centers', " +
                                " 'Medical Equipment Providers', " +
                                " 'Medical rehabilitation', " +
                                " 'Pharmacies', " +
                                " 'Referral Agencies', " +
                                " 'Relocation Advisors', " +
                                " 'Skilled Nursing', " +
                                " 'State Unit on Aging', " +
                                " 'Title-VI', " +
                                " 'Transportation', " +
                                " 'Voluntary Health Organization', " +
                                " 'Wound Care Center', " +
                                " 'Food Banks/Soup Kitchens', " +
                                " 'Homeless Shelters and Support', " +
                                " 'LTCH Long Term Care Hospital', " +
                                " 'Mental Health Professional' " +
                                " )";
                    break;
                case "Address":
                    str = "Select p.ProviderId, pd.ProfileDefinitionName, pph.CreatedDate, pph.AddressTypeId    From [Provider] p " +
                            " inner join ProviderProfile pp on pp.ProviderId = p.ProviderId " +
                            " inner join ProfileDefinition pd on pd.ProfileDefinitionId = pp.ProfileDefinitionId " +
                            " Inner Join ProviderAddress pph ON p.ProviderId = pph.ProviderId " +
                            " Where p.UntilDate is null and pp.UntilDate is null and p.IsRemoved <> 1 " +
                            " and pph.UntilDate is null " +
                            " 	and (pph.AddressTypeId = 1  or pph.AddressTypeId = 2 ) AND pph.IsSecondary = 0 " +
                            " and pd.ProfileDefinitionName in ( " +
                            " 	'Adult Day Care',  " +
                            " 	'Aging and Disability Resource Center',  " +
                            " 	'Area Agency on Aging',  " +
                                " 'Assisted Living',  " +
                                " 'Diabetes Education Center',  " +
                                " 'Diabetes Educator', " +
                                " 'Diagnostic Center', " +
                                " 'Dialysis', " +
                                " 'Elder Law Attorneys', " +
                                " 'Geriatric Care Managers', " +
                                " 'Home Care', " +
                                " 'Home Health Care', " +
                                " 'Hospice', " +
                                " 'Hospitals', " +
                                " 'Hyperbaric Treatment Center', " +
                                " 'Independent Living', " +
                                " 'Infusion Centers', " +
                                " 'Medical Equipment Providers', " +
                                " 'Medical rehabilitation', " +
                                " 'Pharmacies', " +
                                " 'Referral Agencies', " +
                                " 'Relocation Advisors', " +
                                " 'Skilled Nursing', " +
                                " 'State Unit on Aging', " +
                                " 'Title-VI', " +
                                " 'Transportation', " +
                                " 'Voluntary Health Organization', " +
                                " 'Wound Care Center', " +
                                " 'Food Banks/Soup Kitchens', " +
                                " 'Homeless Shelters and Support', " +
                                " 'LTCH Long Term Care Hospital', " +
                                " 'Mental Health Professional' " +
                                " )";
                    break;
                case "Email":
                    str = "Select p.ProviderId, pd.ProfileDefinitionName, pph.CreatedDate, pph.EmailTypeId    From [Provider] p " +
                            " inner join ProviderProfile pp on pp.ProviderId = p.ProviderId " +
                            " inner join ProfileDefinition pd on pd.ProfileDefinitionId = pp.ProfileDefinitionId " +
                            " Inner Join ProviderEmail pph ON p.ProviderId = pph.ProviderId " +
                            " Where p.UntilDate is null and pp.UntilDate is null and p.IsRemoved <> 1 " +
                            " and pph.UntilDate is null " +
                            " 	and (pph.EmailTypeId = 1  ) " +
                            " and pd.ProfileDefinitionName in ( " +
                            " 	'Adult Day Care',  " +
                            " 	'Aging and Disability Resource Center',  " +
                            " 	'Area Agency on Aging',  " +
                                " 'Assisted Living',  " +
                                " 'Diabetes Education Center',  " +
                                " 'Diabetes Educator', " +
                                " 'Diagnostic Center', " +
                                " 'Dialysis', " +
                                " 'Elder Law Attorneys', " +
                                " 'Geriatric Care Managers', " +
                                " 'Home Care', " +
                                " 'Home Health Care', " +
                                " 'Hospice', " +
                                " 'Hospitals', " +
                                " 'Hyperbaric Treatment Center', " +
                                " 'Independent Living', " +
                                " 'Infusion Centers', " +
                                " 'Medical Equipment Providers', " +
                                " 'Medical rehabilitation', " +
                                " 'Pharmacies', " +
                                " 'Referral Agencies', " +
                                " 'Relocation Advisors', " +
                                " 'Skilled Nursing', " +
                                " 'State Unit on Aging', " +
                                " 'Title-VI', " +
                                " 'Transportation', " +
                                " 'Voluntary Health Organization', " +
                                " 'Wound Care Center', " +
                                " 'Food Banks/Soup Kitchens', " +
                                " 'Homeless Shelters and Support', " +
                                " 'LTCH Long Term Care Hospital', " +
                                " 'Mental Health Professional' " +
                                " )";
                    break;
                case "Website":
                    str = "Select p.ProviderId, pd.ProfileDefinitionName, pph.CreatedDate, pph.SocialMediaTypeId    From [Provider] p " +
                            " inner join ProviderProfile pp on pp.ProviderId = p.ProviderId " +
                            " inner join ProfileDefinition pd on pd.ProfileDefinitionId = pp.ProfileDefinitionId " +
                            " Inner Join ProviderSocialMedia pph ON p.ProviderId = pph.ProviderId " +
                            " Where p.UntilDate is null and pp.UntilDate is null and p.IsRemoved <> 1 " +
                            " and pph.UntilDate is null " +
                            " 	and (pph.SocialMediaTypeId = 1 ) " +
                            " and pd.ProfileDefinitionName in ( " +
                            " 	'Adult Day Care',  " +
                            " 	'Aging and Disability Resource Center',  " +
                            " 	'Area Agency on Aging',  " +
                                " 'Assisted Living',  " +
                                " 'Diabetes Education Center',  " +
                                " 'Diabetes Educator', " +
                                " 'Diagnostic Center', " +
                                " 'Dialysis', " +
                                " 'Elder Law Attorneys', " +
                                " 'Geriatric Care Managers', " +
                                " 'Home Care', " +
                                " 'Home Health Care', " +
                                " 'Hospice', " +
                                " 'Hospitals', " +
                                " 'Hyperbaric Treatment Center', " +
                                " 'Independent Living', " +
                                " 'Infusion Centers', " +
                                " 'Medical Equipment Providers', " +
                                " 'Medical rehabilitation', " +
                                " 'Pharmacies', " +
                                " 'Referral Agencies', " +
                                " 'Relocation Advisors', " +
                                " 'Skilled Nursing', " +
                                " 'State Unit on Aging', " +
                                " 'Title-VI', " +
                                " 'Transportation', " +
                                " 'Voluntary Health Organization', " +
                                " 'Wound Care Center', " +
                                " 'Food Banks/Soup Kitchens', " +
                                " 'Homeless Shelters and Support', " +
                                " 'LTCH Long Term Care Hospital', " +
                                " 'Mental Health Professional' " +
                                " )";
                    break;
                case "Photo":
                    str = "Select p.ProviderId, pd.ProfileDefinitionName, pph.CreatedDate   From [Provider] p " +
                            " inner join ProviderProfile pp on pp.ProviderId = p.ProviderId " +
                            " inner join ProfileDefinition pd on pd.ProfileDefinitionId = pp.ProfileDefinitionId " +
                            " Inner Join ProviderPhoto pph ON p.ProviderId = pph.ProviderId " +
                            " Where p.UntilDate is null and pp.UntilDate is null and p.IsRemoved <> 1 " +
                            " and pph.UntilDate is null " +
                        //" 	and (pph.AddressTypeId = 1  or pph.AddressTypeId = 2 ) " +
                            " and pd.ProfileDefinitionName in ( " +
                            " 	'Adult Day Care',  " +
                            " 	'Aging and Disability Resource Center',  " +
                            " 	'Area Agency on Aging',  " +
                                " 'Assisted Living',  " +
                                " 'Diabetes Education Center',  " +
                                " 'Diabetes Educator', " +
                                " 'Diagnostic Center', " +
                                " 'Dialysis', " +
                                " 'Elder Law Attorneys', " +
                                " 'Geriatric Care Managers', " +
                                " 'Home Care', " +
                                " 'Home Health Care', " +
                                " 'Hospice', " +
                                " 'Hospitals', " +
                                " 'Hyperbaric Treatment Center', " +
                                " 'Independent Living', " +
                                " 'Infusion Centers', " +
                                " 'Medical Equipment Providers', " +
                                " 'Medical rehabilitation', " +
                                " 'Pharmacies', " +
                                " 'Referral Agencies', " +
                                " 'Relocation Advisors', " +
                                " 'Skilled Nursing', " +
                                " 'State Unit on Aging', " +
                                " 'Title-VI', " +
                                " 'Transportation', " +
                                " 'Voluntary Health Organization', " +
                                " 'Wound Care Center', " +
                                " 'Food Banks/Soup Kitchens', " +
                                " 'Homeless Shelters and Support', " +
                                " 'LTCH Long Term Care Hospital', " +
                                " 'Mental Health Professional' " +
                                " )";
                    break;
            }
            return str;
        }
        
    }

    public class ProviderDataCls
    {
        public string ProviderId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
    }


    public class CatCount
    {
        public string Category { get; set; }
        public int Count { get; set; }
    }

    public class Trendcls
    {
        public string Month { get; set; }
        public string Year { get; set; }
    }

    public class MultiTypeData
    {
        public string ID { get; set; }
        public string ProfileName { get; set; }
        public int ProfileId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Type { get; set; }
    }

}
