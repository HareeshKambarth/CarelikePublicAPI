using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class AlzController : ApiController
    {
        CareLikeDbEntities _db = new CareLikeDbEntities();
       
        // GET api/<controller>/5
        public List<APIProviderAlz> Get(int id, bool? memorycare = null, int pageno = 1, int pagesize = 10)
        {
            List<APIProviderAlz> _result = new List<APIProviderAlz>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProfileDefinitionId", id);
                param.Add("@HasMemoryCare", memorycare);
                param.Add("@PageNo", pageno);
                param.Add("@PageSize", pagesize);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    _result = conn.Query<APIProviderAlz>("GetAlzApiData", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("AlzController SaveProviderEpicId", ex.Message + "For CategoryId:" + id);
            }
            return _result;
        }    
    }
}