using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;


namespace Carelike.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Index()
        {

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }


        /// <summary>
        /// APIText
        /// </summary>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <returns>View</returns>
        public ActionResult APIText(string id, int pagesize = 0, int pageno = 0)
        {
            ViewBag.id = id;
            ViewBag.pagesize = pagesize;
            ViewBag.pageno = pageno;

            return View();
        }

        /// <summary>
        /// GetAPIData
        /// </summary>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <returns>TextFile Name and Text to Print in text file</returns>
        public JsonResult GetAPIData(string id, int pagesize = 0, int pageno = 0)
        {
            string Name = "Test.txt";
            string Text = "\"Facility Name\",\"Street Address\",\"City\",\"State\",\"Zip Code\",\"Phone #\",\"Fax #\",\"Service Category\",\"Memory Care\",\"Website URL\",\"Number of Beds\",\"License Number\"\r\n";

            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();

                CustomerAPI APIData = _db.CustomerAPIs.Where(e => e.APIKey == id && e.IsActive && !e.IsDelete).FirstOrDefault();
                if (APIData != null && APIData.FromDate <= DateTime.Now && Convert.ToDateTime(APIData.ToDate ?? (DateTime.Now)).AddDays(1) > DateTime.Now)
                {

                    LogFile.AddException("APIRepository GetAPIData", "Step1: API Has Data");
                    string Query = "";
                    string ProviderIDQuery = APIData.AllowProviderID ? "\"'+ COALESCE(p.ProviderId,'') + '\"," : "";
                    string ProviderIDHeader = APIData.AllowProviderID ? "\"ProviderID\"," : "";
                    Text = ProviderIDHeader + Text;

                    if (pagesize == 0 && pageno == 0)
                    {
                        #region Query Having Pure Physical Address
                        //Query = "select distinct p.ProviderId, ('" + ProviderIDQuery + "\"'+ COALESCE(p.DBAName,'') + '\"" +
                        //    ",\"'+ COALESCE(pa.Address,'') + '\",\"'+ COALESCE(pa.City,'')+ '\",\"'+ COALESCE(pa.State,'')+ '\",\"'+ COALESCE( pa.PostalCode ,'') " +
                        //" + '\",\"'+ COALESCE( php.PhoneNumber,'')+ '\",\"'+ " +
                        //" COALESCE( ppf.PhoneNumber,'')+ '\",\"'+ COALESCE(d.ProfileKey ,'')+ '\",\"'+ " +
                        //"COALESCE((select top(1) convert(nvarchar(100),(case when PropertyBool is not null then PropertyBool else '' end)) as PropertyBool  " +
                        // " from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId " +
                        //"  where b.ProviderId = p.ProviderId and a.QuestionId = 472 order by a.ModifiedDate desc),'')+ '\"" +
                        //",\"'+ COALESCE( psm.SocialMediaLink ,'')+ '\",\"'+" +

                        //" COALESCE(convert(nvarchar(100),(select top (1) PropertyInt from (select top(1) convert(nvarchar(100),(case when PropertyInt is not null then PropertyInt else '' end)) as PropertyInt  from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId  where b.ProviderId = p.ProviderId and a.QuestionId = 260  union  select 0  as PropertyInt) as PropertyInttbl order by PropertyInt desc)),'')" +

                        //"+ '\",\"'+ " +
                        //" COALESCE((select STUFF(( select '#'+  COALESCE(COALESCE(m1.Abbreviation,'') + ' | ' + COALESCE(pm1.MembershipNumber,''),'')  from ProviderMembership pm1 INNER JOIN Membership m1 on pm1.MembershipId = m1.MembershipId where pm1.ProviderId = p.ProviderId FOR XML PATH('')),1 ,1, '')),'')  + '\"') as TableData, p.ModifiedDate " +
                        //" from CustomerAPI c   " +
                        // " left join APIQuestionMapping cq  on c.APIId = cq.APIId " +
                        //"  left join ProfileDefinition d  on cq.ProfileDefinitionId = d.ProfileDefinitionId " +
                        // " left join Question q on cq.QuestionId = q.QuestionId " +
                        // " left join ProviderProfileProperty ppp  on q.QuestionId = ppp.QuestionId " +
                        //"  left join ProviderProfile pp  on ppp.ProviderProfileId = pp.ProviderProfileId AND d.ProfileDefinitionId = pp.ProfileDefinitionId" +
                        // " left join Provider p on pp.ProviderId = p.ProviderId " +
                        //     " left join  ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 " +
                        //     " left join  ProviderPhone php on p.ProviderId = php.ProviderId and php.PhoneTypeId = 2 " +
                        //     " left join  ProviderPhone ppf on p.ProviderId = ppf.ProviderId and ppf.PhoneTypeId = 4 " +
                        //     " left join ProviderSocialMedia psm on p.providerId = psm.ProviderId " +
                        //    //" left join ProviderMembership pm on p.ProviderId = pm.ProviderId " +
                        //    //" left join  Membership m on pm.MembershipId = m.MembershipId " +
                        //      //" where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null order by p.ProviderId ";
                        //      " where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null and pp.IsRemoved <> 1 and p.IsRemoved <> 1 order by p.ProviderId "; 
                        #endregion

                        #region Query Having Physical Address or Mailling Address
                        Query = "select distinct p.ProviderId, ('" + ProviderIDQuery + "\"'+ COALESCE(p.DBAName,'') + '\"" + ",\"'+ " +
                            "(case when pa.AddressId is not null then COALESCE(pa.Address,'') else COALESCE(pa1.Address,'') end) + '\",\"'+ " +
                            "(case when pa.AddressId is not null then COALESCE(pa.City,'') else COALESCE(pa1.City,'') end)+ '\",\"'+ " +
                            "(case when pa.AddressId is not null then COALESCE(pa.State,'') else COALESCE(pa1.State,'') end)+ '\",\"'+ " +
                            "(case when pa.AddressId is not null then COALESCE(pa.PostalCode,'') else COALESCE(pa1.PostalCode,'') end) " +
                                        " + '\",\"'+ COALESCE( php.PhoneNumber,'')+ '\",\"'+ " +
                                        " COALESCE( ppf.PhoneNumber,'')+ '\",\"'+ COALESCE(d.ProfileKey ,'')+ '\",\"'+ " +
                                        "COALESCE((select top(1) convert(nvarchar(100),(case when PropertyBool is not null then PropertyBool else '' end)) as PropertyBool  " +
                                         " from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId " +
                                        "  where b.ProviderId = p.ProviderId and a.QuestionId = 472 order by a.ModifiedDate desc),'')+ '\"" +
                                        ",\"'+ COALESCE( psm.SocialMediaLink ,'')+ '\",\"'+" +

                                        " COALESCE(convert(nvarchar(100),(select top (1) PropertyInt from (select top(1) convert(nvarchar(100),(case when PropertyInt is not null then PropertyInt else '' end)) as PropertyInt  from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId  where b.ProviderId = p.ProviderId and a.QuestionId = 260  union  select 0  as PropertyInt) as PropertyInttbl order by PropertyInt desc)),'')" +

                                        "+ '\",\"'+ " +
                                        " COALESCE((select STUFF(( select '#'+  COALESCE(COALESCE(m1.Abbreviation,'') + ' | ' + COALESCE(pm1.MembershipNumber,''),'')  from ProviderMembership pm1 INNER JOIN Membership m1 on pm1.MembershipId = m1.MembershipId where pm1.ProviderId = p.ProviderId FOR XML PATH('')),1 ,1, '')),'')  + '\"') as TableData, p.ModifiedDate " +
                                        " from CustomerAPI c   " +
                                         " left join APIQuestionMapping cq  on c.APIId = cq.APIId " +
                                        "  left join ProfileDefinition d  on cq.ProfileDefinitionId = d.ProfileDefinitionId " +
                                         " left join Question q on cq.QuestionId = q.QuestionId " +
                                         " left join ProviderProfileProperty ppp  on q.QuestionId = ppp.QuestionId " +
                                        "  left join ProviderProfile pp  on ppp.ProviderProfileId = pp.ProviderProfileId AND d.ProfileDefinitionId = pp.ProfileDefinitionId" +
                                         " left join Provider p on pp.ProviderId = p.ProviderId " +
                                             " left join  ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                             " left join  ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                             " left join  ProviderPhone php on p.ProviderId = php.ProviderId and php.PhoneTypeId = 2 " +
                                             " left join  ProviderPhone ppf on p.ProviderId = ppf.ProviderId and ppf.PhoneTypeId = 4 " +
                                             " left join ProviderSocialMedia psm on p.providerId = psm.ProviderId " +
                            //" left join ProviderMembership pm on p.ProviderId = pm.ProviderId " +
                            //" left join  Membership m on pm.MembershipId = m.MembershipId " +
                            //" where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null order by p.ProviderId ";
                                              " where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null and pp.IsRemoved <> 1 and p.IsRemoved <> 1 order by p.ProviderId ";
                        #endregion


                    }
                    else
                    {
                        int start = 1, end = 10;
                        if (pageno > 0)
                        {
                            start = ((pageno - 1) * pagesize) + 1;
                        }
                        if (pagesize > 0)
                        {
                            end = start + pagesize;
                        }

                        #region Query Having Pure Physical Address
                        //     Query = "select TableData from (select ROW_NUMBER() OVER ( ORDER BY  t.ModifiedDate desc  ) AS rownum, TableData from (select distinct p.ProviderId, ('" + ProviderIDQuery + "\"'+ COALESCE(p.DBAName,'') + '\",\"'+ COALESCE(pa.Address,'') + '\",\"'+ COALESCE(pa.City,'')+ '\",\"'+ COALESCE(pa.State,'')+ '\",\"'+ COALESCE( pa.PostalCode ,'') " +
                        //" + '\",\"'+ COALESCE( php.PhoneNumber,'')+ '\",\"'+ " +
                        //" COALESCE( ppf.PhoneNumber,'')+ '\",\"'+ COALESCE(d.ProfileKey ,'')+ '\",\"'+ " +

                        //" COALESCE((select top(1) convert(nvarchar(100),(case when PropertyBool is not null then PropertyBool else '' end)) as PropertyBool   from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId   where b.ProviderId = p.ProviderId and a.QuestionId = 472 order by a.ModifiedDate desc),'') "

                        //+ "+ '\",\"'+ COALESCE( psm.SocialMediaLink ,'')+ '\",\"'+ " +

                        //"COALESCE(convert(nvarchar(100),(select top (1) PropertyInt from (select top(1) convert(nvarchar(100),(case when PropertyInt is not null then PropertyInt else '' end)) as PropertyInt  from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId  where b.ProviderId = p.ProviderId and a.QuestionId = 260  union  select 0  as PropertyInt) as PropertyInttbl order by PropertyInt desc)),'')"

                        //+ "+ '\",\"'+ " +
                        //" COALESCE((select STUFF(( select '#'+  COALESCE(COALESCE(m1.Abbreviation,'') + ' | ' + COALESCE(pm1.MembershipNumber,''),'')  from ProviderMembership pm1 INNER JOIN Membership m1 on pm1.MembershipId = m1.MembershipId where pm1.ProviderId = p.ProviderId FOR XML PATH('')),1 ,1, '')),'') + '\"') as TableData, p.ModifiedDate " +
                        //" from CustomerAPI c   " +
                        // " left join APIQuestionMapping cq  on c.APIId = cq.APIId " +
                        //"  left join ProfileDefinition d  on cq.ProfileDefinitionId = d.ProfileDefinitionId " +
                        // " left join Question q on cq.QuestionId = q.QuestionId " +
                        // " left join ProviderProfileProperty ppp  on q.QuestionId = ppp.QuestionId " +
                        //"  left join ProviderProfile pp  on ppp.ProviderProfileId = pp.ProviderProfileId AND d.ProfileDefinitionId = pp.ProfileDefinitionId" +
                        // " left join Provider p on pp.ProviderId = p.ProviderId " +
                        //     " left join  ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 " +
                        //     " left join  ProviderPhone php on p.ProviderId = php.ProviderId and php.PhoneTypeId = 2 " +
                        //     " left join  ProviderPhone ppf on p.ProviderId = ppf.ProviderId and ppf.PhoneTypeId = 4 " +
                        //     " left join ProviderSocialMedia psm on p.providerId = psm.ProviderId " +
                        //         //" left join ProviderMembership pm on p.ProviderId = pm.ProviderId " +
                        //         //" left join  Membership m on pm.MembershipId = m.MembershipId " +
                        //      //" where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null  ) as t ) s where rownum >= " + start + " and rownum < " + end + "  ";
                        //      " where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null and p.IsRemoved <> 1 and pp.IsRemoved <> 1 ) as t ) s where rownum >= " + start + " and rownum < " + end + "  "; 
                        #endregion

                        #region Query Having Physical Address or Mailling Address
                        Query = "select TableData from (select ROW_NUMBER() OVER ( ORDER BY  t.ModifiedDate desc  ) AS rownum, TableData from (select distinct p.ProviderId, ('" + ProviderIDQuery +
                            "\"'+ COALESCE(p.DBAName,'') + '\",\"'+" +
                            " (case when pa.AddressId is not null then COALESCE(pa.Address,'') else COALESCE(pa1.Address,'') end) + '\",\"'+" +
                            " (case when pa.AddressId is not null then COALESCE(pa.City,'') else COALESCE(pa1.City,'') end)+ '\",\"'+ " +
                            " (case when pa.AddressId is not null then COALESCE(pa.State,'') else COALESCE(pa1.State,'') end)+ '\",\"'+ " +
                            " (case when pa.AddressId is not null then COALESCE(pa.PostalCode,'') else COALESCE(pa1.PostalCode,'') end) " +
                                   " + '\",\"'+ COALESCE( php.PhoneNumber,'')+ '\",\"'+ " +
                                   " COALESCE( ppf.PhoneNumber,'')+ '\",\"'+ COALESCE(d.ProfileKey ,'')+ '\",\"'+ " +

                                   " COALESCE((select top(1) convert(nvarchar(100),(case when PropertyBool is not null then PropertyBool else '' end)) as PropertyBool   from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId   where b.ProviderId = p.ProviderId and a.QuestionId = 472 order by a.ModifiedDate desc),'') "

                                   + "+ '\",\"'+ COALESCE( psm.SocialMediaLink ,'')+ '\",\"'+ " +

                                   "COALESCE(convert(nvarchar(100),(select top (1) PropertyInt from (select top(1) convert(nvarchar(100),(case when PropertyInt is not null then PropertyInt else '' end)) as PropertyInt  from ProviderProfileProperty a inner join ProviderProfile b on a.ProviderProfileId = b.ProviderProfileId  where b.ProviderId = p.ProviderId and a.QuestionId = 260  union  select 0  as PropertyInt) as PropertyInttbl order by PropertyInt desc)),'')"

                                   + "+ '\",\"'+ " +
                                   " COALESCE((select STUFF(( select '#'+  COALESCE(COALESCE(m1.Abbreviation,'') + ' | ' + COALESCE(pm1.MembershipNumber,''),'')  from ProviderMembership pm1 INNER JOIN Membership m1 on pm1.MembershipId = m1.MembershipId where pm1.ProviderId = p.ProviderId FOR XML PATH('')),1 ,1, '')),'') + '\"') as TableData, p.ModifiedDate " +
                                   " from CustomerAPI c   " +
                                    " left join APIQuestionMapping cq  on c.APIId = cq.APIId " +
                                   "  left join ProfileDefinition d  on cq.ProfileDefinitionId = d.ProfileDefinitionId " +
                                    " left join Question q on cq.QuestionId = q.QuestionId " +
                                    " left join ProviderProfileProperty ppp  on q.QuestionId = ppp.QuestionId " +
                                   "  left join ProviderProfile pp  on ppp.ProviderProfileId = pp.ProviderProfileId AND d.ProfileDefinitionId = pp.ProfileDefinitionId" +
                                    " left join Provider p on pp.ProviderId = p.ProviderId " +
                                        " left join  ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                        " left join  ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                        " left join  ProviderPhone php on p.ProviderId = php.ProviderId and php.PhoneTypeId = 2 " +
                                        " left join  ProviderPhone ppf on p.ProviderId = ppf.ProviderId and ppf.PhoneTypeId = 4 " +
                                        " left join ProviderSocialMedia psm on p.providerId = psm.ProviderId " +
                            //" left join ProviderMembership pm on p.ProviderId = pm.ProviderId " +
                            //" left join  Membership m on pm.MembershipId = m.MembershipId " +
                            //" where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null  ) as t ) s where rownum >= " + start + " and rownum < " + end + "  ";
                                         " where  c.APIKey = '" + id + "' and p.ExpiredBy is null and pp.ExpiredBy is null and p.IsRemoved <> 1 and pp.IsRemoved <> 1 ) as t ) s where rownum >= " + start + " and rownum < " + end + "  ";
                        #endregion
                    }


                    SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                    SqlCommand SqlCommand_Message_Board = new SqlCommand();
                    SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                    DataSet Ds = new DataSet();
                    LogFile.AddException("APIRepository GetAPIData", "Step2: Query : " + Query + " with connectionstring: " + "");


                    SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                    SqlCommand_Message_Board.CommandType = CommandType.Text;
                    SqlCommand_Message_Board.CommandText = Query;
                    SqlCommand_Message_Board.Connection = SqlConnection_Message_Board;
                    //SqlCommand_Message_Board.Connection.ConnectionTimeout = 300;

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
                            SqlDataAdapter_Message_Board.SelectCommand.CommandTimeout = 3000;
                            SqlDataAdapter_Message_Board.Fill(Ds);
                            SqlConnection_Message_Board.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Home GetAPIData", ex.Message);
                        SqlConnection_Message_Board.Close();
                    }
                    LogFile.AddException("APIRepository GetAPIData", "Step3: Data Count : " + Ds.Tables.Count);
                    if (Ds.Tables.Count > 0)
                    {
                        DataTable dt = Ds.Tables[0];
                        List<TextFile> ProviderList = (from DataRow row in dt.Rows
                                                       select new TextFile { data = row["TableData"].ToString() }).ToList();

                        Text += string.Join("\r\n", ProviderList.Select(e => e.data).ToList());
                    }

                    Name = APIData.Name + DateTime.Now.ToShortDateString().Replace("-", "").Replace("/", "") + DateTime.Now.ToShortTimeString().Replace(" ", "").Replace(":", "") + ".txt";
                    LogFile.AddException("APIRepository GetAPIData", "Step4: File Name : " + Name);
                }
                else
                {
                    LogFile.AddException("APIRepository GetAPIData", "Step1: API does not have Data");
                }

            }
            catch (Exception ex)
            {
                Text = "";
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber();
                LogFile.AddException("APIRepository GetAPIData", ex.Message + " at Line: " + line.ToString());
            }
            try
            {
                #region TextFile
                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }
                LogFile.AddException("APIRepository GetAPIData", "Step4: Write into File on path : " + FilePath);
                sw = new StreamWriter(FilePath, false);
                sw.WriteLine(Text);
                sw.Flush();
                sw.Close();
                Text = FileFullPath;
                #endregion
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository GetAPIData", ex.Message + " at Line: " + line.ToString());
            }
            //  Name = Name + ".txt";

            var jsonResult = Json(new { Name, Text }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            //  return Json(new { Name, Text }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult NonCMS(string Since, string Id)
        {
            ViewBag.Since = Since;
            ViewBag.Id = Id;
            return View();
        }

        public JsonResult DwnldNonCMS(string Since, string id)
        {
            string apiName = ApiName(id);
            //string Name = "Mayo_NonCMS_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Name = $"{apiName}_NonCMS_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Link = "";
            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();

                var _data = (from a in _db.CustomerAPIs
                             join b in _db.APICategories on a.APIId equals b.APIId
                             where a.APIKey == id
                             select b.ProfileDefinitionId).ToList();
                string _profileDefinitionIds = string.Join(",", _data);
                // _profileDefinitionIds = "'" + _profileDefinitionIds + "'";

                //StringBuilder sb = new StringBuilder();
                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }

                SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                // SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMS", SqlConnection_Message_Board);[SP_MayoNonCMS]
                SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoNonCMS", SqlConnection_Message_Board);
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@SinceModifiedDate", Since));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ProfileDefinitionIds", _profileDefinitionIds));
                SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                DataSet Ds = new DataSet();

                SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                SqlCommand_Message_Board.CommandType = CommandType.StoredProcedure;

                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.SelectCommand.CommandTimeout = 3000;
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }


                DataTable dt = Ds.Tables[0];

                LogFile.AddException("HomeController DwnldNonCMS PDds: ", _profileDefinitionIds + " dt count: " + dt.Rows.Count);
                sw = new StreamWriter(FilePath, false);

                string[] columnNames = dt.Columns.Cast<DataColumn>().
                                              Select(column => column.ColumnName).
                                              ToArray();


                sw.WriteLine(string.Join("|", columnNames));

                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(field => field.ToString()).
                                                ToArray();
                    sw.WriteLine(string.Join("|", fields));
                }

                //System.IO.File.WriteAllText("test.csv", sb.ToString());


                //sw.WriteLine(Text);
                sw.Flush();
                sw.Close();
                Link = FileFullPath;

                //string filename = Path.GetFileName(source);
                //string ftpfullpath = "ftp://sftp2.carelike.com/ebusse/ArthritisFile";
                //FtpWebRequest ftp = (FtpWebRequest)FtpWebRequest.Create(ftpfullpath);
                //ftp.Credentials = new NetworkCredential("ebusse", "Edw@rd2017");

                //ftp.KeepAlive = true;
                //ftp.UseBinary = true;
                //ftp.Method = WebRequestMethods.Ftp.UploadFile;

                //FileStream fs = System.IO.File.OpenRead(FilePath);
                //byte[] buffer = new byte[fs.Length];
                //fs.Read(buffer, 0, buffer.Length);
                //fs.Close();

                //Stream ftpstream = ftp.GetRequestStream();
                //ftpstream.Write(buffer, 0, buffer.Length);
                //ftpstream.Close();


            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber();
                LogFile.AddException("HomeController DwnldNonCMS", ex.Message + " at Line: " + line.ToString());
            }
            var jsonResult = Json(new { Name, Link }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult CMS(string Since, string Id)
        {
            ViewBag.Since = Since;
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult CMSNonCMSID(string Since, string Id)
        {
            ViewBag.Since = Since;
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult CMSExcludedEpmt(string Since, string Id)
        {
            ViewBag.Since = Since;
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult FullCMS(string Since, string Id)
        {
            ViewBag.Since = Since;
            ViewBag.Id = Id;
            return View();
        }

        public JsonResult DwnldCMS(string Since, string id)
        {
            string apiName = ApiName(id);
            //string Name = "Mayo_CMS_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Name = $"{apiName}_CMS_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Link = "";
            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();

                var _data = (from a in _db.CustomerAPIs
                             join b in _db.APICategories on a.APIId equals b.APIId
                             where a.APIKey == id
                             select b.ProfileDefinitionId).ToList();
                string _profileDefinitionIds = string.Join(",", _data);
                // _profileDefinitionIds = "'" + _profileDefinitionIds + "'";

                var apiData = _db.CustomerAPIs.FirstOrDefault(p => p.APIKey == id);
                var apiId = 0;
                if (apiData != null)
                {
                    apiId = apiData.APIId;
                }

                //StringBuilder sb = new StringBuilder();
                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }
                if (string.IsNullOrEmpty(Since))
                {
                    Since = "1901-01-01";
                }

                SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                // SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMS", SqlConnection_Message_Board);[SP_MayoNonCMS]
                SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMS", SqlConnection_Message_Board);
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@SinceModifiedDate", Since));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ProfileDefinitionIds", _profileDefinitionIds));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ApiId", apiId));
                SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                DataSet Ds = new DataSet();

                SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                SqlCommand_Message_Board.CommandType = CommandType.StoredProcedure;

                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.SelectCommand.CommandTimeout = 3000;
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }


                DataTable dt = Ds.Tables[0];
                sw = new StreamWriter(FilePath, false);

                string[] columnNames = dt.Columns.Cast<DataColumn>().
                                              Select(column => column.ColumnName).
                                              ToArray();


                sw.WriteLine(string.Join("|", columnNames));

                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(field => field.ToString()).
                                                ToArray();
                    sw.WriteLine(string.Join("|", fields));
                }

                //System.IO.File.WriteAllText("test.csv", sb.ToString());


                //sw.WriteLine(Text);
                sw.Flush();
                sw.Close();
                Link = FileFullPath;

                //string filename = Path.GetFileName(source);
                //string ftpfullpath = "ftp://sftp2.carelike.com/ebusse/ArthritisFile";
                //FtpWebRequest ftp = (FtpWebRequest)FtpWebRequest.Create(ftpfullpath);
                //ftp.Credentials = new NetworkCredential("ebusse", "Edw@rd2017");

                //ftp.KeepAlive = true;
                //ftp.UseBinary = true;
                //ftp.Method = WebRequestMethods.Ftp.UploadFile;

                //FileStream fs = System.IO.File.OpenRead(FilePath);
                //byte[] buffer = new byte[fs.Length];
                //fs.Read(buffer, 0, buffer.Length);
                //fs.Close();

                //Stream ftpstream = ftp.GetRequestStream();
                //ftpstream.Write(buffer, 0, buffer.Length);
                //ftpstream.Close();


            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber();
                LogFile.AddException("HomeController DwnldCMS", ex.Message + " at Line: " + line.ToString());
            }
            var jsonResult = Json(new { Name, Link }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult DwnldCMSNonCMSID(string Since, string id)
        {
            string apiName = ApiName(id);
            LogFile.AddException("HomeController DwnldCMSNonCMSID", "Start DwnldCMSNonCMSID - Step 1");
            //string Name = "Mayo_CMS_WihtoutCMSID_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Name = $"{apiName}_CMS_WihtoutCMSID_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Link = "";
            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();

                var _data = (from a in _db.CustomerAPIs
                             join b in _db.APICategories on a.APIId equals b.APIId
                             where a.APIKey == id
                             select b.ProfileDefinitionId).ToList();
                string _profileDefinitionIds = string.Join(",", _data);
                // _profileDefinitionIds = "'" + _profileDefinitionIds + "'";

                var apiData = _db.CustomerAPIs.FirstOrDefault(p => p.APIKey == id);
                var apiId = 0;
                if (apiData != null)
                {
                    apiId = apiData.APIId;
                }

                LogFile.AddException("HomeController DwnldCMSNonCMSID", "Step 2: _profileDefinitionIds " + _profileDefinitionIds.ToString());
                //StringBuilder sb = new StringBuilder();
                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }
                LogFile.AddException("HomeController DwnldCMSNonCMSID", "Step 3: FilePath " + FilePath);
                if (string.IsNullOrEmpty(Since))
                {
                    Since = "1901-01-01";
                }
                LogFile.AddException("HomeController DwnldCMSNonCMSID", "Step 4: Call SP  SP_MayoCMSWithoutCMSID: SinceModifiedDate " + Since + ", ProfileDefinitionIds: " + _profileDefinitionIds);
                SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                // SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMS", SqlConnection_Message_Board);[SP_MayoNonCMS]
                SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMSWithoutCMSID", SqlConnection_Message_Board);
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@SinceModifiedDate", Since));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ProfileDefinitionIds", _profileDefinitionIds));
                SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                DataSet Ds = new DataSet();

                SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                SqlCommand_Message_Board.CommandType = CommandType.StoredProcedure;

                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.SelectCommand.CommandTimeout = 3000;
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }


                DataTable dt = Ds.Tables[0];
                sw = new StreamWriter(FilePath, false);

                string[] columnNames = dt.Columns.Cast<DataColumn>().
                                              Select(column => column.ColumnName).
                                              ToArray();


                sw.WriteLine(string.Join("|", columnNames));
                LogFile.AddException("HomeController DwnldCMSNonCMSID", "Step 5: Row Count: " + dt.Rows.Count.ToString());
                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(field => field.ToString()).
                                                ToArray();
                    sw.WriteLine(string.Join("|", fields));
                }

                //System.IO.File.WriteAllText("test.csv", sb.ToString());


                //sw.WriteLine(Text);
                sw.Flush();
                sw.Close();
                Link = FileFullPath;
                LogFile.AddException("HomeController DwnldCMSNonCMSID", "Step 6: Download Link: " + Link);
                //string filename = Path.GetFileName(source);
                //string ftpfullpath = "ftp://sftp2.carelike.com/ebusse/ArthritisFile";
                //FtpWebRequest ftp = (FtpWebRequest)FtpWebRequest.Create(ftpfullpath);
                //ftp.Credentials = new NetworkCredential("ebusse", "Edw@rd2017");

                //ftp.KeepAlive = true;
                //ftp.UseBinary = true;
                //ftp.Method = WebRequestMethods.Ftp.UploadFile;

                //FileStream fs = System.IO.File.OpenRead(FilePath);
                //byte[] buffer = new byte[fs.Length];
                //fs.Read(buffer, 0, buffer.Length);
                //fs.Close();

                //Stream ftpstream = ftp.GetRequestStream();
                //ftpstream.Write(buffer, 0, buffer.Length);
                //ftpstream.Close();


            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber();
                LogFile.AddException("HomeController DwnldCMSNonCMSID", "Error Message: " + ex.Message + " at Line: " + line.ToString());                
            }
            var jsonResult = Json(new { Name, Link }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult DwnldFullCMS(string Since, string id)
        {
            string apiName = ApiName(id);
            //string Name = "Mayo_CMS_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Name = $"{apiName}_CMS_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Link = "";
            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();
                var _data = (from a in _db.CustomerAPIs
                             join b in _db.APICategories on a.APIId equals b.APIId
                             where a.APIKey == id
                             select b.ProfileDefinitionId).ToList();
                string _profileDefinitionIds = string.Join(",", _data);
                var apiData = _db.CustomerAPIs.FirstOrDefault(p => p.APIKey == id);
                var apiId = 0;
                if (apiData != null)
                {
                    apiId = apiData.APIId;
                }
                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }
                if (string.IsNullOrEmpty(Since))
                {
                    Since = "1901-01-01";
                }

                SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);                
                SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_FullMayoCMS", SqlConnection_Message_Board);
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@SinceModifiedDate", Since));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ProfileDefinitionIds", _profileDefinitionIds));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ApiId", apiId));
                SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                DataSet Ds = new DataSet();
                SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                SqlCommand_Message_Board.CommandType = CommandType.StoredProcedure;
                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.SelectCommand.CommandTimeout = 3000;
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }

                DataTable dt = Ds.Tables[0];
                sw = new StreamWriter(FilePath, false);
                string[] columnNames = dt.Columns.Cast<DataColumn>().
                                              Select(column => column.ColumnName).
                                              ToArray();

                sw.WriteLine(string.Join("|", columnNames));

                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(field => field.ToString()).ToArray();
                    sw.WriteLine(string.Join("|", fields));
                }
                sw.Flush();
                sw.Close();
                Link = FileFullPath;                
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber();
                LogFile.AddException("HomeController DwnldCMS", ex.Message + " at Line: " + line.ToString());
            }
            var jsonResult = Json(new { Name, Link }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult Uploadftp()
        {
            #region FTP File Upload
            //string ftp = "ftp://162.241.243.214/";
            string ftp = "ftp://sftp2.carelike.com/";

            //FTP Folder name. Leave blank if you want to upload to root folder.
            //string ftpFolder = "CareLike2/Upload/";
            string ftpFolder = "ebusse/MayoFile/";

            byte[] fileBytes = null;

            //Read the FileName and convert it to Byte array.
            string fileName = Path.GetFileName(@"C:\inetpub\wwwroot\CareLike2\Carelike\Content\Upload\TextFile\Mayo_CMS_20171213.csv");
            using (StreamReader fileStream = new StreamReader(@"C:\inetpub\wwwroot\CareLike2\Carelike\Content\Upload\TextFile\Mayo_CMS_20171213.csv"))
            {
                fileBytes = Encoding.UTF8.GetBytes(fileStream.ReadToEnd());
                fileStream.Close();
            }

            try
            {
                //Create FTP Request.
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftp + ftpFolder + fileName);
                request.Method = WebRequestMethods.Ftp.UploadFile;

                //Enter FTP Server credentials.
                request.Credentials = new NetworkCredential("ebusse", "Edw@rd2017");
                request.ContentLength = fileBytes.Length;
                request.UsePassive = true;
                request.UseBinary = true;
                request.ServicePoint.ConnectionLimit = fileBytes.Length;
                request.EnableSsl = false;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileBytes, 0, fileBytes.Length);
                    requestStream.Close();
                }

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();

                string Text = fileName + " uploaded.<br />";
                response.Close();
            }
            catch (WebException ex)
            {
                throw new Exception((ex.Response as FtpWebResponse).StatusDescription);
            }
            #endregion
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult DwnldCMSExcludedEpmt(string Since, string id)
        {
            string apiName = ApiName(id);
            //string Name = "Mayo_CMS_ExcludedEpmt_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Name = $"{apiName}_CMS_ExcludedEpmt_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            string Link = "";
            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();
                var _data = (from a in _db.CustomerAPIs
                             join b in _db.APICategories on a.APIId equals b.APIId
                             where a.APIKey == id
                             select b.ProfileDefinitionId).ToList();
                string _profileDefinitionIds = string.Join(",", _data);

                var apiData = _db.CustomerAPIs.FirstOrDefault(p => p.APIKey == id);
                var apiId = 0;
                if (apiData != null)
                {
                    apiId = apiData.APIId;
                }

                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }
                if (string.IsNullOrEmpty(Since))
                {
                    Since = "1901-01-01";
                }
                SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                // SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMS", SqlConnection_Message_Board);[SP_MayoNonCMS]
                SqlCommand SqlCommand_Message_Board = new SqlCommand("SP_MayoCMSExcludedEpmt", SqlConnection_Message_Board);
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@SinceModifiedDate", Since));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ProfileDefinitionIds", _profileDefinitionIds));
                SqlCommand_Message_Board.Parameters.Add(new SqlParameter("@ApiId", apiId));
                SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
                DataSet Ds = new DataSet();
                SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
                SqlCommand_Message_Board.CommandType = CommandType.StoredProcedure;
                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.SelectCommand.CommandTimeout = 3000;
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                DataTable dt = Ds.Tables[0];
                sw = new StreamWriter(FilePath, false);
                string[] columnNames = dt.Columns.Cast<DataColumn>().
                                              Select(column => column.ColumnName).
                                              ToArray();
                sw.WriteLine(string.Join("|", columnNames));
                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(field => field.ToString()).
                                                ToArray();
                    sw.WriteLine(string.Join("|", fields));
                }
                sw.Flush();
                sw.Close();
                Link = FileFullPath;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                int line = frame.GetFileLineNumber();
                LogFile.AddException("HomeController DwnldCMSExcludedEpmt", ex.Message + " at Line: " + line.ToString());
            }
            var jsonResult = Json(new { Name, Link }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public string ApiName(string apikey)
        {
            string name = "";
            try
            {
                Carelike.Models.CareLikeDbEntities _db = new Models.CareLikeDbEntities();
                var apidata = _db.CustomerAPIs.FirstOrDefault(p => p.APIKey == apikey);
                if(apidata != null)
                {
                    name = apidata.Name;
                }
            }
            catch(Exception ex)
            {
                LogFile.AddException("HomeController ApiName", ex.Message);
            }
            return name;
        }
    }

    public class TextFile
    {
        public string data { get; set; }
    }
}