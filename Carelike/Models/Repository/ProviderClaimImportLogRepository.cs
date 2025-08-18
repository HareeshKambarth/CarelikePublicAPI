using Carelike.DBHelper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace Carelike.Models.Repository
{
    public class ProviderClaimImportLogRepository
    {
        public List<ProviderClaimImportLogModel> GetProviderClaimImportLog(DateTime? FromDate, DateTime? ToDate)
        {
            try
            {
                DataTable dt = GetProviderClaimImportLogDAL(FromDate, ToDate);
                List<ProviderClaimImportLogModel> lstResult = new List<ProviderClaimImportLogModel>();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        ProviderClaimImportLogModel obj = new ProviderClaimImportLogModel();
                        obj.ProviderId = SafeValue<string>(row["ProviderId"]);
                        obj.Name = SafeValue<string>(row["providername"]);
                        obj.FileName = SafeValue<string>(row["FileName"]);
                        obj.FacilityType = SafeValue<string>(row["MapFacilityType"]);
                        obj.State = SafeValue<string>(row["State"]);
                        obj.UploadDate = SetModifiedDate(SafeValue<DateTime>(row["UploadDate"]));
                        lstResult.Add(obj);
                    }

                }
                return lstResult;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        private DataTable GetProviderClaimImportLogDAL(DateTime? FromDate, DateTime? ToDate)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@FromDate", SqlDbType.DateTime);
            sqlParam[0].Value = ToDB(FromDate);
            sqlParam[1] = new SqlParameter("@ToDate", SqlDbType.DateTime);
            sqlParam[1].Value = ToDB(ToDate);
            return new dbHelper().DataTable("Get_ClaimImportLog", sqlParam);
        }

        private object ToDB<T>(T value)
        {
            return value == null ? (object)DBNull.Value : value;
        }

        public T SafeValue<T>(object value, bool IsAllowNull = false)
        {
            if (value == DBNull.Value || value == null)
            {
                if (typeof(T) == typeof(string))
                {
                    if (IsAllowNull)
                    {
                        return default(T);
                    }
                    else
                    {
                        return (T)Convert.ChangeType(string.Empty, typeof(T));
                    }
                }
                else
                {
                    return default(T);
                }
            }
            else if (value == null)
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            //if (typeof(T).IsEnum)
            //{
            //    return (T)Enum.Parse(typeof(T), value.ToString());
            //}
            if (value.GetType() == typeof(StringBuilder))
            {
                value = value.ToString();
            }
            if (value.GetType() == typeof(Guid))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            //else if (value.GetType() == typeof(StringBuilder) && typeof(T) == typeof(string))
            //{
            //    return (T)Convert.ChangeType(value.ToString(), typeof(T));
            //}
            if (value.GetType() == typeof(byte[]))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            if (Nullable.GetUnderlyingType(typeof(T)) != null)
            {
                Type t = Nullable.GetUnderlyingType(typeof(T));
                return (T)Convert.ChangeType(value, t);

            }
            else
            {

                return (T)Convert.ChangeType(value, typeof(T));
            }
        }

        private DateTime? SetModifiedDate(DateTime modifiedDate)
        {
            if (modifiedDate != DateTime.MinValue)
                return modifiedDate;
            return null;
        }
    }
}