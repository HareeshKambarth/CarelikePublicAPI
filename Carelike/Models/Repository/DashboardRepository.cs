using Carelike.DBHelper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;

namespace Carelike.Models.Repository
{
    public class DashboardRepository
    {
        DashboardDAL DAL = new DashboardDAL();
        public DashboardWidgetModel DashboardWidget(DateTime? FromDate, DateTime? ToDate)
        {
            DashboardWidgetModel rtnModel = new DashboardWidgetModel();
            #region Bind address table field
            DataSet ds = DAL.GetDashboardData(FromDate, ToDate);

            List<APIProviderAddress> lstResult = new List<APIProviderAddress>();
            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                List<DashboardCountModel> lstModel = new List<DashboardCountModel>();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    #region fill Provider Address table property
                    DashboardCountModel obj = new DashboardCountModel();
                    obj.Id = SafeValue<int>(row["Id"]);
                    obj.RecordCount = SafeValue<int>(row["RecordCount"]);
                    obj.Title = SafeValue<string>(row["Title"]);
                    lstModel.Add(obj);
                    #endregion
                }
                rtnModel.TotalRecord = lstModel;

                List<DashboardCountModel> lstModelnew = new List<DashboardCountModel>();
                foreach (DataRow row1 in ds.Tables[1].Rows)
                {
                    #region fill record
                    DashboardCountModel obj = new DashboardCountModel();
                    obj.Id = SafeValue<int>(row1["Id"]);
                    obj.RecordCount = SafeValue<int>(row1["RecordCount"]);
                    obj.Title = SafeValue<string>(row1["Title"]);
                    lstModelnew.Add(obj);
                    #endregion
                }
                rtnModel.DateRangRecord = lstModelnew;

            }
            #endregion
            return rtnModel;
        }

        public List<DashboardWidgetChartModel> GetDashboardChartData(string StartDate, string EndDate)
        {
            #region Bind address table field
            DataTable dt = DAL.GetDashboardChartData(StartDate, EndDate);

            List<DashboardWidgetChartModel> lstResult = new List<DashboardWidgetChartModel>();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    #region fill Provider Address table property
                    DashboardWidgetChartModel obj = new DashboardWidgetChartModel();
                    obj.Title = SafeValue<DateTime>(row["Title"]);
                    obj.FileImportCount = SafeValue<int>(row["FileImportCount"]);
                    obj.CompletedFileCOunt = SafeValue<int>(row["CompletedFileCOunt"]);
                    lstResult.Add(obj);
                    #endregion
                }
                

            }
            #endregion
            return lstResult;
        }

        public List<DashboardCountModel> GetWidgetCountData(string StartDate, string EndDate)
        {
            List<DashboardCountModel> lstModel = new List<DashboardCountModel>();
            DataTable dt = DAL.GetWidgetCountData(StartDate, EndDate);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    #region fill Provider Address table property
                    DashboardCountModel obj = new DashboardCountModel();
                    obj.Id = SafeValue<int>(row["Id"]);
                    obj.RecordCount = SafeValue<int>(row["RecordCount"]);
                    obj.Title = SafeValue<string>(row["Title"]);
                    lstModel.Add(obj);
                    #endregion
                }
            }
            return lstModel;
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
    }
}