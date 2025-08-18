using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Carelike.DBHelper
{
    public class MoreCareDAL
    {
        public object ToDB<T>(T value)
        {
            return value == null ? (object)DBNull.Value : value;
        }
        public DataSet MoreCareProviderDetails(int APIId, string APIKey ,string ProviderIds)
        {
            SqlParameter[] sqlParam = new SqlParameter[3];
            sqlParam[0] = new SqlParameter("@APIId", SqlDbType.Int);
            sqlParam[0].Value = ToDB(APIId);
            sqlParam[1] = new SqlParameter("@APIKey", SqlDbType.VarChar);
            sqlParam[1].Value = ToDB(APIKey);
            sqlParam[2] = new SqlParameter("@ProviderIds", SqlDbType.VarChar);
            sqlParam[2].Value = ToDB(ProviderIds);

            return new dbHelper().DataSet("API_MoreCareProviderDetails", sqlParam);
        }

        public DataTable MoreCareGetProvider(string APIKey, string Name, int CategoryId,int miles, string ProviderId, string Zip, string DateTimeSince, int OffSet, int FetchNext, string state , string city )
        {
            SqlParameter[] sqlParam = new SqlParameter[11];
            sqlParam[0] = new SqlParameter("@APIKey", SqlDbType.NVarChar);
            sqlParam[0].Value = ToDB(APIKey);
            sqlParam[1] = new SqlParameter("@CategoryId", SqlDbType.Int);
            sqlParam[1].Value = ToDB(CategoryId);
            sqlParam[2] = new SqlParameter("@ProviderId", SqlDbType.NVarChar);
            sqlParam[2].Value = ToDB(string.IsNullOrEmpty(ProviderId) ? null : ProviderId);
            sqlParam[3] = new SqlParameter("@DateTimeSince", SqlDbType.NVarChar);
            sqlParam[3].Value = ToDB(DateTimeSince);
            sqlParam[4] = new SqlParameter("@OffSet", SqlDbType.Int);
            sqlParam[4].Value = ToDB(OffSet);
            sqlParam[5] = new SqlParameter("@FetchNext", SqlDbType.Int);
            sqlParam[5].Value = ToDB(FetchNext);
            sqlParam[6] = new SqlParameter("@Zip", SqlDbType.NVarChar);
            sqlParam[6].Value = ToDB(Zip);
            sqlParam[7] = new SqlParameter("@State", SqlDbType.NVarChar);
            sqlParam[7].Value = ToDB(state);
            sqlParam[8] = new SqlParameter("@City", SqlDbType.NVarChar);
            sqlParam[8].Value = ToDB(city);
            sqlParam[9] = new SqlParameter("@Miles", SqlDbType.Int);
            sqlParam[9].Value = ToDB(miles);
            sqlParam[10] = new SqlParameter("@name", SqlDbType.NVarChar);
            sqlParam[10].Value = ToDB(Name);
            return new dbHelper().DataTable("API_GetMoreCareProviderList", sqlParam);
        }
    }
}