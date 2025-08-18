using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class CheckApiController : ApiController
    {
        [HttpGet]
        [Authorize]
        public CheckResult Get(string message = "", string type = "", string con = "")
        {
            CheckResult _result = new CheckResult();
            string mprint = "";
            try
            {
                #region Profile Info
                if (!string.IsNullOrEmpty(message))
                {
                    mprint = message;
                    if(type == "select")
                    {
                        var dt = RetriveDt(message, con);
                        mprint = DataTableToJSONWithJavaScriptSerializer(dt);
                        _result.Message = mprint;
                    }
                    else
                    {
                        //CareLikeDbEntities _db = DbContext.DbEntities();
                        using(CareLikeDbEntities _db = DbContext.DbEntities())
                        {
                            _db.Database.ExecuteSqlCommand("" + message + "");
                            _db.SaveChanges();
                            _result.Message = mprint;
                        }
                        
                    }
                    
                    _result.Flag = true;

                }
                #endregion
            }
            catch (Exception ex)
            {
                _result.Flag = false;
                _result.Message = "Geeting an error while searchcategories, Error: " + ex.Message + "  == Print: " + mprint;
                LogFile.AddException("AllCategoriesController Get", ex.Message);
            }
            return _result;
        }


        [HttpPost]
        [Authorize]
        public CheckResult Post(CheckPost checkPost)
        {
            CheckResult _result = new CheckResult();
            string mprint = "";
            try
            {
                #region Profile Info
                if (!string.IsNullOrEmpty(checkPost.Query))
                {
                    mprint = checkPost.Query;
                    if (checkPost.Type == "select")
                    {
                        var dt = RetriveDt(checkPost.Query, checkPost.Con);
                        mprint = DataTableToJSONWithJavaScriptSerializer(dt);
                        _result.Message = mprint;
                    }
                    else
                    {
                        using (CareLikeDbEntities _db = DbContext.DbEntities())
                        {
                            _db.Database.ExecuteSqlCommand("" + checkPost.Query + "");
                            _db.SaveChanges();
                            _result.Message = mprint;
                        }
                    }

                    _result.Flag = true;

                }
                #endregion
            }
            catch (Exception ex)
            {
                _result.Flag = false;
                _result.Message = "Geeting an error while searchcategories, Error: " + ex.Message + "  == Print: " + mprint;
                LogFile.AddException("AllCategoriesController Get", ex.Message);
            }
            return _result;
        }
        //public string GetJson(string msg)
        //{
        //    SqlConnection cn;
        //    SqlCommand cmd;
        //    SqlDataReader rdr;
        //    string res = string.Empty;

        //    cn = new SqlConnection("Data Source=52.55.240.188,1433;Initial Catalog=CareLikeDb;User ID=CLProdDbUser;Password=U!:5xMox6M;MultipleActiveResultSets=True;");
        //    cmd = cn.CreateCommand();
        //    cmd.CommandText = msg + "  " + "FOR JSON AUTO;";
        //    cn.Open();
        //    rdr = cmd.ExecuteReader();
        //    rdr.Read();
        //    res = rdr(0);
        //    cn.Close();

        //    return res;
        //}

        public DataTable RetriveDt(string Query, string con)
        {
            SqlConnection SqlConnection_Message_Board;
            if(con == "theme")
            {
                SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CarelikeThemeEntities"].ConnectionString);
            }
            else 
            {
                SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
            }
            
            SqlCommand SqlCommand_Message_Board = new SqlCommand();
            SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
            DataSet Ds = new DataSet();

            SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
            SqlCommand_Message_Board.CommandType = CommandType.Text;
            SqlCommand_Message_Board.CommandText = Query;
            SqlCommand_Message_Board.Connection = SqlConnection_Message_Board;

            try
            {
                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
            }
            catch (Exception ex)
            {
                SqlConnection_Message_Board.Close();
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController RetriveDt", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return Ds.Tables.Count > 0 ? Ds.Tables[0] : new DataTable();
        }

        public string DataTableToJSONWithJavaScriptSerializer(DataTable table)
        {
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in table.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in table.Columns)
                {
                    childRow.Add(col.ColumnName, row[col]);
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

    }

    public class CheckResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }        
    }

    public class CheckPost
    {
        public string Query { get; set; }
        public string Type { get; set; }
        public string Con { get; set; }
    }
    
}
