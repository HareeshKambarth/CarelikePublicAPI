using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class AnalyticsAllbusinessRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();

        #region Get ResourceProviders List
        public IEnumerable<AnalyticsAllbusinessModel> GetAnalyticsBscList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<AnalyticsAllbusinessModel> campaignlist = new List<AnalyticsAllbusinessModel>();
                int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var myQuery = (from cm in _db.AnalyticalControls
                               where  cm.UserId == userId
                               select new { cm }).OrderByDescending(x => x.cm.CreatedDate).ToList().Distinct();

                 

                foreach (var data in myQuery)
                {
                    var resourceProviderData = new AnalyticsAllbusinessModel();
                    {
                        resourceProviderData.AnalyticalControlId = data.cm.AnalyticalControlId;
                        resourceProviderData.ProfileViews = data.cm.ProfileViews;
                        resourceProviderData.AppSearch = data.cm.AppSearch;
                        resourceProviderData.AppCareMatches = data.cm.AppCareMatches;
                        resourceProviderData.ProfileSaves = data.cm.ProfileSaves;
                        resourceProviderData.WebsiteClicks = data.cm.WebsiteClicks;
                        resourceProviderData.PhoneNumberReveals = data.cm.PhoneNumberReveals;
                        resourceProviderData.MessageSent = data.cm.MessageSent;
                        resourceProviderData.ReviewsReceived = data.cm.ReviewsReceived;
                        resourceProviderData.SummaryGraph = data.cm.SummaryGraph;
                        resourceProviderData.CreatedDate = data.cm.CreatedDate;
                        campaignlist.Add(resourceProviderData);
                    }
                }

                return campaignlist;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository GetResourceProvidersList", e.Message);
                return null;
            }
        }
        #endregion

        #region Dispose
        private bool _disposed;

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}