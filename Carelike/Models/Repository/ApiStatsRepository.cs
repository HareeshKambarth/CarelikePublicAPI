using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;

namespace Carelike.Models.Repository
{
    public class ApiStatsRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();

        public IEnumerable<ApiStatsModel> GetApiStatsList(string searchfilter, string sortCol, string sortOrder, int pagenumber, int pagesize, DateTime? feedStartDate, DateTime? feedEndDate, string categoryName)
        {
            IList<ApiStatsModel> feedList = new List<ApiStatsModel>();
            try
            {   
                var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);                
                var param = new DynamicParameters();
                param.Add("@CategoryName", categoryName);
                param.Add("@StartDate", feedStartDate);
                param.Add("@EndDate", feedEndDate);
                param.Add("@PageSize", pagesize);
                param.Add("@PageNumber", pagenumber);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    feedList = conn.Query<ApiStatsModel>("GetApiStatsReportData", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("ApiStatsRepository GetFileFeedsList", e.Message);
            }
            return feedList;
        }

        public IEnumerable<MsCategoryBoxModel> GetMsApiCategoryCount(DateTime startDate, DateTime endDate)
        {
            IList<MsCategoryBoxModel> feedList = new List<MsCategoryBoxModel>();
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var param = new DynamicParameters();
                param.Add("@StartDate", startDate);
                param.Add("@EndDate", endDate);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    feedList = conn.Query<MsCategoryBoxModel>("GetMsApiCategoryCount", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("ApiStatsRepository GetFileFeedsList", e.Message);
            }
            return feedList;
        }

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