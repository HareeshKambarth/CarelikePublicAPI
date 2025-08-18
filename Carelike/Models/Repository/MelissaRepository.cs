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
    public class MelissaRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();
        public IEnumerable<ApiStatsModel> GetApiStatsList(string searchfilter, string sortCol, string sortOrder, int pagenumber, int pagesize, DateTime? feedStartDate, DateTime? feedEndDate)
        {
            IList<ApiStatsModel> feedList = new List<ApiStatsModel>();
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var param = new DynamicParameters();
                param.Add("@StartDate", feedStartDate);
                param.Add("@EndDate", feedEndDate);
                param.Add("@PageSize", pagesize);
                param.Add("@PageNumber", pagenumber);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    feedList = conn.Query<ApiStatsModel>("GetNonMelissaVerifiedFiles", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("ApiStatsRepository GetFileFeedsList", e.Message);
            }
            return feedList;
        }

        public bool UpdateAddressLatLongFromMelissa(string addressId)
        {
            try
            {
                TblProviderAddress providerData = new TblProviderAddress();
                providerData = GetProviderAddressDetail(addressId);                
                
                if (providerData != null)
                {
                    Melissa melissa = new Melissa();
                    var verifiedAddress = melissa.MelissaVerifiedApi(providerData.Address, providerData.City, providerData.State, providerData.PostalCode);
                    if (verifiedAddress != null)
                    {
                        #region Update Melissa Physical Address
                        try
                        {
                            var param = new DynamicParameters();
                            param.Add("@AddressId", providerData.AddressId);
                            param.Add("@Latitude", verifiedAddress.Latitude);
                            param.Add("@Longitude", verifiedAddress.Longitude);
                            using (var conn = CommonDataOperations.GetConnection())
                            {
                                conn.Query("UpdateProviderAddressLatLng", param, commandType: CommandType.StoredProcedure);
                                LogFile.PrintLog("Update Lat-Long For AddressId:" + providerData.AddressId);
                            }
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("UpdateAddressFromMelissaByProviderId Update Melissa Physical Address For AddressId: " + providerData.AddressId + ", Error: ", ex.Message);
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateAddressFromMelissaByProviderId: ", ex.Message);
            }
            return false;
        }

        public TblProviderAddress GetProviderAddressDetail(string addressId)
        {
            TblProviderAddress addressData = new TblProviderAddress();
            try
            {
                using (var conn = CommonDataOperations.GetConnection())
                {
                    addressData = conn.Query<TblProviderAddress>("Select * FROM ProviderAddress WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MelissaRepository GetProviderAddressDetail: ", ex.Message);
            }
            return addressData;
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