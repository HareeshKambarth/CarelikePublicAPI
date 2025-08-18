using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Carelike.Models.Repository
{
    public class LogRepository
    {

        #region Instance Fields
        protected readonly CarelikeDbContextLog ConnectionTypeLog;
        #endregion

        public LogRepository()
        {
            ConnectionTypeLog = new CarelikeDbContextLog();
        }


        public List<CareMatchProviderModelLog> GetCareMatchLog(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var sqlMatch = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(CareMatchProviderId) AS LogCount From CareMatchProvider Where CAST(CreatedDate as date) between CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
                var careMatchs = ConnectionTypeLog.Database.SqlQuery<CareMatchProviderModelLog>(sqlMatch);
                return careMatchs.ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("LogRepository GetCareMatchLog ", ex.Message);
                return null;
            }
        }

        public List<ContactProviderModelLog> GetContactProviderLog(DateTime fromDate, DateTime toDate)
        {
            var sqlContact = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(ContactProviderId) AS LogCount From ContactProvider Where CAST(CreatedDate as date) between  CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
            var careContact = ConnectionTypeLog.Database.SqlQuery<ContactProviderModelLog>(sqlContact);
            return careContact.ToList();
        }

        public List<ProviderDetailedViewModelLog> GetProviderDetailedViewlog(DateTime fromDate, DateTime toDate)
        {
            var sqlProviderDetailed = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(DetailedViewId) AS LogCount From ProviderDetailedView Where CAST(CreatedDate as date) between  CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
            var providerDetailed = ConnectionTypeLog.Database.SqlQuery<ProviderDetailedViewModelLog>(sqlProviderDetailed);
            return providerDetailed.ToList();
        }

        public List<SavedProvidersModelLog> GetSavedProviderLog(DateTime fromDate, DateTime toDate)
        {
            var sqlSavedProvider = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(SavedProviderId) AS LogCount From SavedProviders Where CAST(CreatedDate as date) between  CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
            var savedProviders = ConnectionTypeLog.Database.SqlQuery<SavedProvidersModelLog>(sqlSavedProvider);
            return savedProviders.ToList();
        }

        public List<SearchModelLog> GetSearchLog(DateTime fromDate, DateTime toDate)
        {
            var sqlSearch = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(SearchId) AS LogCount From Search Where CAST(CreatedDate as date) between CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
            var search = ConnectionTypeLog.Database.SqlQuery<SearchModelLog>(sqlSearch);
            return search.ToList();
        }

        public List<WebsiteProviderModelLog> GetWebsiteProviderLog(DateTime fromDate, DateTime toDate)
        {
            var sqlWebsite = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(WebsiteProviderId) AS LogCount From WebsiteProvider Where CAST(CreatedDate as date) between CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
            var webProvider = ConnectionTypeLog.Database.SqlQuery<WebsiteProviderModelLog>(sqlWebsite);
            return webProvider.ToList();
        }

        public List<ContactProviderModelLog> GetContactProviderPhoneLog(DateTime fromDate, DateTime toDate)
        {
            var sqlContact = "Select DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) AS CreatedDate, Count(ContactProviderId) AS LogCount From ContactProvider Where CAST(CreatedDate as date) between  CAST('" + fromDate.ToShortDateString() + "' as date) and CAST('" + toDate.ToShortDateString() + "' as date) AND FromPhone IS NOT NULL AND FromPhone != '' GROUP BY DATENAME(MONTH, CreatedDate) + ' ' + DATENAME(YEAR, CreatedDate) ";//and providerid in (" + providers + ")";
            var careContact = ConnectionTypeLog.Database.SqlQuery<ContactProviderModelLog>(sqlContact);
            return careContact.ToList();
        }

        public void InsertApiLog(LogMetadata logMetadata)
        {
            try
            {
                ApiParameters apiParameters = new ApiParameters();
                var parameters = logMetadata.RequestParameters.Replace("?", "").Trim().Split('&');
                if (parameters.Length > 0)
                {
                    foreach (var item in parameters)
                    {
                        var itemvalue = item.Split('=');
                        if (itemvalue.Length == 2)
                        {
                            switch (itemvalue[0].ToLower())
                            {
                                case "name":
                                    apiParameters.Name = itemvalue[1].ToString();
                                    break;
                                case "address":
                                    apiParameters.Address = itemvalue[1].ToString();
                                    break;
                                case "state":
                                    apiParameters.State = itemvalue[1].ToString();
                                    break;
                                case "zip":
                                    apiParameters.Zip = itemvalue[1].ToString();
                                    break;
                                case "phone":
                                    apiParameters.Phone = itemvalue[1].ToString();
                                    break;
                                case "category":
                                    apiParameters.Category = itemvalue[1].ToString();
                                    break;
                                case "miles":
                                    apiParameters.Miles = itemvalue[1].ToString();
                                    break;
                                case "parentCategory":
                                    apiParameters.ParentCategory = itemvalue[1].ToString();
                                    break;
                                case "partnerComprehensiveCare":
                                    apiParameters.PartnerComprehensiveCare = itemvalue[1].ToString();
                                    break;
                                case "partnerCare":
                                    apiParameters.PartnerCare = itemvalue[1].ToString();
                                    break;
                                case "groupaffiliation":
                                    apiParameters.GroupAffiliation = itemvalue[1].ToString();
                                    break;
                                case "networkplan":
                                    apiParameters.NetworkPlan = itemvalue[1].ToString();
                                    break;
                                case "categoryid":
                                    apiParameters.CategoryId = itemvalue[1].ToString();
                                    break;
                                case "providerid":
                                    apiParameters.ProviderId = itemvalue[1].ToString();
                                    break;
                            }
                        }
                    }
                }
                string query = "INSERT INTO ApiRequestLog (RequestUrl, RequestUserIp,[Name],[Address],[State],[Zip],[Phone],[Category],[Miles],[ParentCategory],[PartnerComprehensiveCare],[PartnerCare],[GroupAffiliation],[NetworkPlan],[ProviderId],[CategoryId]) VALUES ('" + logMetadata.RequestUri + "', '" + logMetadata.RequestUserIp + "','" + apiParameters.Name + "','" + apiParameters.Address + "','" + apiParameters.State + "','" + apiParameters.Zip + "','" + apiParameters.Phone + "','" + apiParameters.Category + "','" + apiParameters.Miles + "','" + apiParameters.ParentCategory + "','" + apiParameters.PartnerComprehensiveCare + "','" + apiParameters.PartnerCare + "','" + apiParameters.GroupAffiliation + "','" + apiParameters.NetworkPlan + "','"+ apiParameters.ProviderId + "','"+ apiParameters.CategoryId + "')";
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query(query);
                }
            }
            catch { }
        }
    }
}

