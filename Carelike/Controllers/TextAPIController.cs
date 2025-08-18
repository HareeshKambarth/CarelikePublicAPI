using Carelike.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class TextAPIController : Controller
    {
        //
        // GET: /QueryFinder/
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetData(Querycls query)
        {
            // var ProviderList;
            if (!string.IsNullOrEmpty(query.Query))
            {
                SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                SqlCommand SqlCommand_Message_Board = new SqlCommand();
                SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                DataSet Ds = new DataSet();



                SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                SqlCommand_Message_Board.CommandType = CommandType.Text;
                SqlCommand_Message_Board.CommandText = query.Query;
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
                    LogFile.AddException("TextAPI GetData", ex.Message);
                    SqlConnection_Message_Board.Close();
                }
                DataTable dt = new DataTable();
                if (Ds.Tables.Count > 0)
                {
                    dt = Ds.Tables[0];
                }
                List<TextFile> ProviderList = (from DataRow row in dt.Rows
                                               select new TextFile { data = string.Join(",", row.ItemArray.ToList()) }).Take(10).ToList();


                string Text = string.Join("<br/>", ProviderList.Select(e => e.data).ToList());






                return Json(Text, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }
    }

    public class Querycls
    {
        public string Query { get; set; }
    }
}