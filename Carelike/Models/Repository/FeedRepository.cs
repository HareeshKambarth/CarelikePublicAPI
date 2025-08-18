using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Carelike.Models;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace Carelike.Models.Repository
{
    public class FeedRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        public List<APIProviderAlz> GetProvidersFeed(bool hasMemoryCare, DateTime? sDate, DateTime? eDate, int categoryId)
        {
            List<APIProviderAlz> _result = new List<APIProviderAlz>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProfileDefinitionId", categoryId);
                param.Add("@HasMemoryCare", hasMemoryCare);
                param.Add("@StartDate", sDate);
                param.Add("@EndDate", eDate);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    _result = conn.Query<APIProviderAlz>("GetProvidersFeed", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("FeedRepository Get", ex.Message + "For CategoryId:" + categoryId);
            }
            return _result;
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