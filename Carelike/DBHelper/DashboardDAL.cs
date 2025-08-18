using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Carelike.DBHelper
{
    public class DashboardDAL
    {
        public object ToDB<T>(T value)
        {
            return value == null ? (object)DBNull.Value : value;
        }
        public DataSet GetDashboardData(DateTime? FromDate, DateTime? ToDate)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@FromDate", SqlDbType.DateTime);
            sqlParam[0].Value = ToDB(FromDate);
            sqlParam[1] = new SqlParameter("@ToDate", SqlDbType.DateTime);
            sqlParam[1].Value = ToDB(ToDate);

            return new dbHelper().DataSet("GetDashboardCount", sqlParam);
        }

        public DataTable GetDashboardChartData(string StartDate, string EndDate)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@StartDate", SqlDbType.NVarChar);
            sqlParam[0].Value = ToDB(StartDate);
            sqlParam[1] = new SqlParameter("@EndDate", SqlDbType.NVarChar);
            sqlParam[1].Value = ToDB(EndDate);

            return new dbHelper().DataTable("Dashboard_FileUsageChart", sqlParam);
        }

        public DataTable GetWidgetCountData(string StartDate, string EndDate)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@StartDate", SqlDbType.NVarChar);
            sqlParam[0].Value = ToDB(StartDate);
            sqlParam[1] = new SqlParameter("@EndDate", SqlDbType.NVarChar);
            sqlParam[1].Value = ToDB(EndDate);

            return new dbHelper().DataTable("Dashboard_WidgetCount", sqlParam);
        }

        // HL-1049 for getting escalated Claim parties count based on role id 
        public DataTable GetClaimpartiesCount(int RoleId)
        {
            SqlParameter[] sqlParam = new SqlParameter[1];
            sqlParam[0] = new SqlParameter("@RoleId", SqlDbType.Int);
            sqlParam[0].Value = ToDB(RoleId);
            return new dbHelper().DataTable("GetClaimPartiesCount", sqlParam);

        }
    }
}