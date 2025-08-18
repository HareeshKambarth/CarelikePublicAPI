using Carelike.Helper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;

namespace Carelike.Models.Repository
{
    public class BannerReportRepository
    {
        #region Get Banner List
        public IEnumerable<BannerModel> GetBannerList(string SearchFilter, string SortColumn, string SortOrder, int SkipRows, int PerPage, string APIKey)
        {
            IList<BannerModel> _List = new List<BannerModel>();

            SqlParameter[] sqlParam = new SqlParameter[]
            {
                    new SqlParameter() {ParameterName = "@SearchFilter",Value= SearchFilter },
                    new SqlParameter() {ParameterName = "@SortColumn",Value= SortColumn },
                    new SqlParameter() {ParameterName = "@SortOrder",Value= SortOrder },
                    new SqlParameter() {ParameterName = "@SkipRows",Value= SkipRows },
                    new SqlParameter() {ParameterName = "@PerPage",Value= PerPage },
                    new SqlParameter() {ParameterName = "@APIKey",Value= APIKey },
             };

            DataTable dt = RetriveDataTable("BannerClickCountList", sqlParam);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BannerModel PageModel = new BannerModel();
                    {
                        PageModel.BannerId = row["BannerId"] != DBNull.Value ? Convert.ToInt32(row["BannerId"]) : 0;
                        PageModel.ClickDate = row["ClickDate"] != DBNull.Value ? Convert.ToDateTime(row["ClickDate"]) : (DateTime?)null;
                        PageModel.BannerName = row["BannerName"] != DBNull.Value ? Convert.ToString(row["BannerName"]) : "";
                        PageModel.FirstPageBanner = row["FirstPageBanner"] != DBNull.Value ? Convert.ToString(row["FirstPageBanner"]) : "";
                        PageModel.SecondPageBanner = row["SecondPageBanner"] != DBNull.Value ? Convert.ToString(row["SecondPageBanner"]) : "";
                        PageModel.APIId = row["APIId"] != DBNull.Value ? Convert.ToInt32(row["APIId"]) : 0;
                        PageModel.ClickCount = row["ClickCount"] != DBNull.Value ? Convert.ToInt32(row["ClickCount"]) : 0;

                        PageModel.TotalRecord = row["totalRecord"] != DBNull.Value ? Convert.ToInt32(row["totalRecord"]) : 0;

                        _List.Add(PageModel);
                    };
                }
            }
            return _List;
        }

        public IEnumerable<BannerModel> GetBannerListByBannerId(string SearchFilter, string SortColumn, string SortOrder, int SkipRows, int PerPage, int BannerId)
        {
            IList<BannerModel> _List = new List<BannerModel>();

            SqlParameter[] sqlParam = new SqlParameter[]
            {
                    new SqlParameter() {ParameterName = "@SearchFilter",Value= SearchFilter },
                    new SqlParameter() {ParameterName = "@SortColumn",Value= SortColumn },
                    new SqlParameter() {ParameterName = "@SortOrder",Value= SortOrder },
                    new SqlParameter() {ParameterName = "@SkipRows",Value= SkipRows },
                    new SqlParameter() {ParameterName = "@PerPage",Value= PerPage },
                    new SqlParameter() {ParameterName = "@BannerId",Value= BannerId },
             };

            DataTable dt = RetriveDataTable("BannerClickCountListByBannerId", sqlParam);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BannerModel PageModel = new BannerModel();
                    {
                        PageModel.BannerId = row["BannerId"] != DBNull.Value ? Convert.ToInt32(row["BannerId"]) : 0;
                        PageModel.ClickDate = row["ClickDate"] != DBNull.Value ? Convert.ToDateTime(row["ClickDate"]) : (DateTime?)null;
                        PageModel.BannerName = row["BannerName"] != DBNull.Value ? Convert.ToString(row["BannerName"]) : "";
                        PageModel.FirstPageBanner = row["FirstPageBanner"] != DBNull.Value ? Convert.ToString(row["FirstPageBanner"]) : "";
                        PageModel.SecondPageBanner = row["SecondPageBanner"] != DBNull.Value ? Convert.ToString(row["SecondPageBanner"]) : "";
                        PageModel.APIId = row["APIId"] != DBNull.Value ? Convert.ToInt32(row["APIId"]) : 0;
                        PageModel.ClickCount = row["ClickCount"] != DBNull.Value ? Convert.ToInt32(row["ClickCount"]) : 0;

                        PageModel.TotalRecord = row["totalRecord"] != DBNull.Value ? Convert.ToInt32(row["totalRecord"]) : 0;

                        _List.Add(PageModel);
                    };
                }
            }
            return _List;
        }

        public IEnumerable<BannerModel> GetBannerPagingList(string SearchFilter, string SortColumn, string SortOrder, int SkipRows, int PerPage, string APIKey)
        {
            IList<BannerModel> _List = new List<BannerModel>();

            SqlParameter[] sqlParam = new SqlParameter[]
            {
                    new SqlParameter() {ParameterName = "@SearchFilter",Value= SearchFilter },
                    new SqlParameter() {ParameterName = "@SortColumn",Value= SortColumn },
                    new SqlParameter() {ParameterName = "@SortOrder",Value= SortOrder },
                    new SqlParameter() {ParameterName = "@SkipRows",Value= SkipRows },
                    new SqlParameter() {ParameterName = "@PerPage",Value= PerPage },
                    new SqlParameter() {ParameterName = "@APIKey",Value= APIKey },
             };

            DataTable dt = RetriveDataTable("BannerList", sqlParam);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BannerModel PageModel = new BannerModel();
                    {
                        PageModel.BannerId = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0;

                        PageModel.BannerName = row["Name"] != DBNull.Value ? Convert.ToString(row["Name"]) : "";
                        PageModel.FirstPageBanner = row["FirstPageBanner"] != DBNull.Value ? Convert.ToString(row["FirstPageBanner"]) : "";
                        PageModel.SecondPageBanner = row["SecondPageBanner"] != DBNull.Value ? Convert.ToString(row["SecondPageBanner"]) : "";
                        PageModel.APIId = row["APIId"] != DBNull.Value ? Convert.ToInt32(row["APIId"]) : 0;


                        PageModel.TotalRecord = row["totalRecord"] != DBNull.Value ? Convert.ToInt32(row["totalRecord"]) : 0;

                        _List.Add(PageModel);
                    };
                }
            }
            return _List;
        }
        #endregion

        #region Get Banner Count Detail List
        public IEnumerable<BannerClickModel> GetBannerCountDetailList(string SearchFilter, string SortColumn, string SortOrder, int SkipRows, int PerPage, int APIId, string ClickDate, string BannerName)
        {
            IList<BannerClickModel> _List = new List<BannerClickModel>();

            SqlParameter[] sqlParam = new SqlParameter[]
            {
                    new SqlParameter() {ParameterName = "@SearchFilter",Value= SearchFilter },
                    new SqlParameter() {ParameterName = "@SortColumn",Value= SortColumn },
                    new SqlParameter() {ParameterName = "@SortOrder",Value= SortOrder },
                    new SqlParameter() {ParameterName = "@SkipRows",Value= SkipRows },
                    new SqlParameter() {ParameterName = "@PerPage",Value= PerPage },
                    new SqlParameter() {ParameterName = "@APIId",Value= APIId },
                    new SqlParameter() {ParameterName = "@ClickDate",Value= ClickDate },
                    new SqlParameter() {ParameterName = "@BannerName",Value= BannerName },
             };

            DataTable dt = RetriveDataTable("BannerClickDetailList", sqlParam);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BannerClickModel PageModel = new BannerClickModel();
                    {
                        PageModel.BannerName = row["BannerName"] != DBNull.Value ? Convert.ToString(row["BannerName"]) : "";
                        PageModel.ClickDate = row["ClickDate"] != DBNull.Value ? Convert.ToDateTime(row["ClickDate"]) : (DateTime?)null;
                        PageModel.IP = row["IP"] != DBNull.Value ? Convert.ToString(row["IP"]) : "";
                        PageModel.Browser = row["Browser"] != DBNull.Value ? Convert.ToString(row["Browser"]) : "";
                        PageModel.TotalRecord = row["totalRecord"] != DBNull.Value ? Convert.ToInt32(row["totalRecord"]) : 0;

                        _List.Add(PageModel);
                    };
                }
            }
            return _List;
        }
        #endregion

        public DataTable RetriveDataTable(string spName, SqlParameter[] pParameter)
        {
            SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
            SqlCommand SqlCommand_Message_Board = new SqlCommand();
            SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
            DataSet Ds = new DataSet();

            if (pParameter != null)
            {
                foreach (SqlParameter p in pParameter)
                {
                    SqlCommand_Message_Board.Parameters.Add(p);
                }
            }

            SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
            SqlCommand_Message_Board.CommandType = CommandType.StoredProcedure;
            SqlCommand_Message_Board.CommandText = spName;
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
                int line = frame.GetFileLineNumber();
                LogFile.AddException("CareLikeController RetriveDataTable", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return Ds.Tables.Count > 0 ? Ds.Tables[0] : new DataTable();
        }

        public int SaveBanner(BannerAd bannerModel)
        {
            if (bannerModel.Id == 0)
            {
                CareLikeDbEntities dbEntities = new CareLikeDbEntities();
                dbEntities.BannerAds.Add(bannerModel);
                dbEntities.SaveChanges();
                return bannerModel.Id;
            }
            else
            {
                CareLikeDbEntities dbEntities = new CareLikeDbEntities();
                dbEntities.Entry(bannerModel).State = EntityState.Modified;
                dbEntities.SaveChanges();
                return bannerModel.Id;
            }
        }

        public void SaveBannerState(string States, int Id)
        {
            if (Id > 0)
            {
                CareLikeDbEntities dbEntities = new CareLikeDbEntities();
                var existingStates = dbEntities.BannerStateMappings.Where(e => e.BannerId == Id).Select(e => e.State).ToList();
                var currentState = States.Split(',');
                var deleteing = existingStates.Where(e => !currentState.Contains(e));
                foreach (var item in deleteing)
                {
                    var delete = dbEntities.BannerStateMappings.FirstOrDefault(e => e.BannerId == Id && e.State == item);
                    if (delete != null)
                    {
                        dbEntities.BannerStateMappings.Remove(delete);
                        dbEntities.SaveChanges();
                    }
                }

                foreach (var item in currentState.Where(e => !existingStates.Contains(e)))
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        var delete = dbEntities.BannerStateMappings.Add(new BannerStateMapping()
                        {
                            BannerId = Id,
                            State = item
                        });
                        dbEntities.SaveChanges();
                    }
                }
            }
        }
        //HL-2098 Save banner category function
        public void SaveBannerCategory(string Categories, int Id )
        {
            if (Id > 0)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();                    
                    var existingCategories = new List<int>();
                    using (SqlCommand command = new SqlCommand("SELECT CategoryId FROM BannerCategoryMapping WHERE BannerId = @BannerId", connection))
                    {
                        command.Parameters.AddWithValue("@BannerId", Id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                existingCategories.Add(Convert.ToInt32( reader["CategoryId"]));
                            }
                        }
                    }

                    var currentCategories = Categories.Split(',');

                    // Delete categories not in the current list
                    var deleting = existingCategories.Where(e => !currentCategories.Contains(e.ToString()));
                    foreach (var category in deleting)
                    {
                        using (SqlCommand command = new SqlCommand("DELETE FROM BannerCategoryMapping WHERE BannerId = @BannerId AND CategoryId = @Category", connection))
                        {
                            command.Parameters.AddWithValue("@BannerId", Id);
                            command.Parameters.AddWithValue("@Category", category);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Add new categories
                    var adding = currentCategories.Where(e => !existingCategories.Contains(Convert.ToInt32(e)));
                    foreach (var category in adding)
                    {
                        if (!string.IsNullOrEmpty(category))
                        {
                            using (SqlCommand command = new SqlCommand("INSERT INTO BannerCategoryMapping (BannerId, CategoryId) VALUES (@BannerId, @Category)", connection))
                            {
                                command.Parameters.AddWithValue("@BannerId", Id);
                                command.Parameters.AddWithValue("@Category", category);
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }
    }
}