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
    public class CategoryListController : ApiController
    {
        CareLikeDbEntities _db = new CareLikeDbEntities();
        public List<ddllist> Get(string id)
        {
            List<ddllist> _result = new List<ddllist>();
            try
            {
                var result = (from s in _db.APICategories
                              join ca in _db.CustomerAPIs on s.APIId equals ca.APIId
                              join pd in _db.ProfileDefinitions on s.ProfileDefinitionId equals pd.ProfileDefinitionId
                              join ccm in _db.CustomerCategoryMappings on new { ca.CustomerId, s.ProfileDefinitionId } equals new { ccm.CustomerId, ccm.ProfileDefinitionId }
                              // where ca.APIKey == "75253bcd-114e-4198-bc2c-b6fb905566c1"
                              where ca.APIKey == id
                              orderby pd.ProfileDefinitionName descending
                              select new { id = pd.ProfileDefinitionId, name = pd.ProfileDefinitionName }).Distinct().ToList();

                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        _result.Add(new ddllist { ID = item.id, Name = item.name });
                    }
                }

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController categorylist", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString() + "");
            }
            return _result;
        }
    }
}
