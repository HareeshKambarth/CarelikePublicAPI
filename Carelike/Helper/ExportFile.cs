using System.Linq;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;

namespace Carelike.Helper
{
    public static class ExportFile
    {
        public static List<FileDtList> FileDatatableList;
        public static DataTable GetExceldt(string FileName)
        {
            DataTable dt = new DataTable();
            try
            {
                string extension = Path.GetExtension(FileName);
                var originalDirectory = new DirectoryInfo(string.Format("{0}Upload", General.ImagePath()));
                var pathString = Path.Combine(originalDirectory.ToString(), "UploadFiles");
                string filePath = string.Format("{0}\\{1}", pathString, FileName);
                string conString = string.Empty;
                switch (extension)
                {
                    case ".xls": //Excel 97-03.
                        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                        break;
                    case ".xlsx": //Excel 07 and above.
                        conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                        break;
                }

                conString = string.Format(conString, filePath);
                using (OleDbConnection connExcel = new OleDbConnection(conString))
                {
                    using (OleDbCommand cmdExcel = new OleDbCommand())
                    {
                        using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                        {
                            cmdExcel.Connection = connExcel;
                            //Get the name of First Sheet.
                            connExcel.Open();
                            DataTable dtExcelSchema;
                            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                            DataRowCollection sheets = dtExcelSchema.Rows;
                            connExcel.Close();

                            //Read Data from First Sheet.
                            foreach (DataRow item in sheets)
                            {
                                connExcel.Open();
                                cmdExcel.CommandText = "SELECT * From [" + item["TABLE_NAME"].ToString() + "]";
                                odaExcel.SelectCommand = cmdExcel;
                                odaExcel.Fill(dt);//
                                connExcel.Close();
                                if (dt.Rows.Count > 0)
                                {
                                    break;
                                }
                            }

                            List<string> list = new List<string>();
                            var itemcount = 1;
                            foreach (DataColumn item in dt.Columns)
                            {
                                if (!string.IsNullOrEmpty(item.ColumnName) && item.ColumnName.StartsWith("F") && item.ColumnName == "F" + itemcount)
                                {
                                    list.Add(item.ColumnName);
                                }
                                itemcount++;
                            }
                            foreach (string dc in list)
                            {
                                dt.Columns.Remove(dc);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                int line = frame.GetFileLineNumber();
                LogFile.AddException("ExportFile GetExceldt", ex.Message + " at Line: " + line.ToString());
            }
            return dt;
        }

        /// <summary>
        /// RetriveDataTable
        /// </summary>
        /// <param name="Query">Sql Query to retrive data from DataBase</param>
        /// <returns>DataTable</returns>
        public static DataTable RetriveDataTable(string Query)
        {
            SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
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
                LogFile.AddException("CareLikeController RetriveDataTable", ex.Message + " at Line: " + line.ToString() + ", Query:" + Query);
            }
            return Ds.Tables.Count > 0 ? Ds.Tables[0] : new DataTable();
        }

        public static IEnumerable<FilterResult> RetriveDynamicQueryData(int userId, int fileId, string categoryName, string state, string ruleIds, int pageNumber, int displayRows, string fieldName, string rowOrder, out int totalRows)
        {
            var filterDataList = new List<FilterResult>();
            var ds = new DataSet();

            totalRows = 0;
            using (var sqlConnectionMessageBoard = new SqlConnection(ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString))
            {
                using (var cmd = new SqlCommand("GetAutoFilterData", sqlConnectionMessageBoard))
                {
                    var sqlDataAdapterMessageBoard = new SqlDataAdapter(cmd);
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.Parameters.AddWithValue("@ProfileDefinitionName", categoryName);
                    cmd.Parameters.AddWithValue("@State", state);
                    cmd.Parameters.AddWithValue("@Rule", ruleIds);
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@Totalrows", displayRows);
                    cmd.Parameters.AddWithValue("@OrderFieldName", fieldName);
                    cmd.Parameters.AddWithValue("@Roworder", rowOrder);

                    sqlConnectionMessageBoard.Open();
                    cmd.ExecuteNonQuery();

                    try
                    {
                        if (sqlConnectionMessageBoard.State == ConnectionState.Open)
                        {
                            sqlDataAdapterMessageBoard.Fill(ds);
                            sqlConnectionMessageBoard.Close();
                        }
                        else
                        {
                            sqlConnectionMessageBoard.Open();
                            sqlDataAdapterMessageBoard.Fill(ds);
                            sqlConnectionMessageBoard.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        sqlConnectionMessageBoard.Close();
                        var st = new StackTrace(ex, true);
                        var frame = st.GetFrame(0);
                        int line = frame.GetFileLineNumber();
                        LogFile.AddException("ExportFile RetriveDynamicQueryData", ex.Message + " at Line: " + line + ", Query: RetriveDynamicQueryData");
                    }

                    try
                    {
                        if (ds.Tables.Count > 1)
                        {
                            #region Set Result
                            totalRows = Convert.ToInt32(ds.Tables[0].Rows[0].ItemArray[0].ToString());

                            var dt = ds.Tables[1];
                            foreach (DataRow iItem in dt.Rows)
                            {
                                var date = DateTime.Now.AddYears(1);
                                try
                                {
                                    if (!string.IsNullOrEmpty(iItem["LicenceExpiryDate"].ToString()))
                                    {
                                        date = Convert.ToDateTime(iItem["LicenceExpiryDate"].ToString());
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogFile.AddException("GetStageDataList ", ex.Message);
                                }
                                var sData = new FilterResult
                                {
                                    PartyId = !string.IsNullOrEmpty(iItem["PartyId"].ToString()) ? Convert.ToInt32(iItem["PartyId"].ToString()) : 0,
                                    Name = iItem["Name"].ToString(),
                                    SpAddress = iItem["SpAddress"].ToString(),
                                    SpCity = iItem["SpCity"].ToString(),
                                    SpState = iItem["SpState"].ToString(),
                                    SpZip = iItem["SpZip"].ToString(),
                                    SmAddress = iItem["SmAddress"].ToString(),
                                    SmCity = iItem["SmCity"].ToString(),
                                    SmState = iItem["SmState"].ToString(),
                                    SmZip = iItem["SmZip"].ToString(),
                                    Phone = iItem["Phone"].ToString(),
                                    Fax = iItem["Fax"].ToString(),
                                    IsEscalate = !string.IsNullOrEmpty(iItem["IsEscasalte"].ToString()) && Convert.ToBoolean(iItem["IsEscasalte"].ToString()),
                                    IsNew = !string.IsNullOrEmpty(iItem["IsNew"].ToString()) && Convert.ToBoolean(iItem["IsNew"].ToString()),
                                    IsDuplicate = !string.IsNullOrEmpty(iItem["IsDuplicate"].ToString()) && Convert.ToBoolean(iItem["IsDuplicate"].ToString()),
                                    IsRejected = !string.IsNullOrEmpty(iItem["IsRejected"].ToString()) && Convert.ToBoolean(iItem["IsRejected"].ToString()),
                                    Reviewed = !string.IsNullOrEmpty(iItem["Reviewed"].ToString()) ? Convert.ToInt32(iItem["Reviewed"].ToString()) : 0,
                                    IsApproved = !string.IsNullOrEmpty(iItem["IsApproved"].ToString()) && Convert.ToBoolean(iItem["IsApproved"].ToString()),
                                    LicenceExpiryDate = iItem["LicenceExpiryDate"].ToString()
                                };
                                filterDataList.Add(sData);
                            }
                            #endregion
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("ExportFile RetriveDynamicQueryData", ex.Message);
                    }
                }
            }
            return filterDataList;
        }

        public static IEnumerable<FilterResult> RetriveFilteredData(int userId, int fileId, string ruleIds)
        {
            var filterDataList = new List<FilterResult>();
            var ds = new DataSet();

            using (var sqlConnectionMessageBoard = new SqlConnection(ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString))
            {
                using (var cmd = new SqlCommand("GetAutoFilterData", sqlConnectionMessageBoard))
                {
                    var sqlDataAdapterMessageBoard = new SqlDataAdapter(cmd);
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.Parameters.AddWithValue("@Rule", ruleIds);

                    sqlConnectionMessageBoard.Open();
                    cmd.ExecuteNonQuery();

                    try
                    {
                        if (sqlConnectionMessageBoard.State == ConnectionState.Open)
                        {
                            sqlDataAdapterMessageBoard.Fill(ds);
                            sqlConnectionMessageBoard.Close();
                        }
                        else
                        {
                            sqlConnectionMessageBoard.Open();
                            sqlDataAdapterMessageBoard.Fill(ds);
                            sqlConnectionMessageBoard.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        sqlConnectionMessageBoard.Close();
                        var st = new StackTrace(ex, true);
                        var frame = st.GetFrame(0);
                        var line = frame.GetFileLineNumber();
                        LogFile.AddException("ExportFile RetriveFilteredData", ex.Message + " at Line: " + line);
                    }

                    try
                    {
                        if (ds.Tables.Count > 1)
                        {
                            #region Set Result
                            var dt = ds.Tables[1];
                            filterDataList.AddRange(from DataRow iItem in dt.Rows
                                                    select new FilterResult
                                                    {
                                                        PartyId = !string.IsNullOrEmpty(iItem["PartyId"].ToString()) ? Convert.ToInt32(iItem["PartyId"].ToString()) : 0,
                                                        Name = iItem["Name"].ToString(),
                                                        SpAddress = iItem["SpAddress"].ToString(),
                                                        SpCity = iItem["SpCity"].ToString(),
                                                        SpState = iItem["SpState"].ToString(),
                                                        SpZip = iItem["SpZip"].ToString(),
                                                        SmAddress = iItem["SmAddress"].ToString(),
                                                        SmCity = iItem["SmCity"].ToString(),
                                                        SmState = iItem["SmState"].ToString(),
                                                        SmZip = iItem["SmZip"].ToString(),
                                                        Phone = iItem["Phone"].ToString(),
                                                        Fax = iItem["Fax"].ToString(),
                                                        IsEscalate = !string.IsNullOrEmpty(iItem["IsEscasalte"].ToString()) && Convert.ToBoolean(iItem["IsEscasalte"].ToString()),
                                                        IsNew = !string.IsNullOrEmpty(iItem["IsNew"].ToString()) && Convert.ToBoolean(iItem["IsNew"].ToString()),
                                                        IsDuplicate = !string.IsNullOrEmpty(iItem["IsDuplicate"].ToString()) && Convert.ToBoolean(iItem["IsDuplicate"].ToString()),
                                                        IsRejected = !string.IsNullOrEmpty(iItem["IsRejected"].ToString()) && Convert.ToBoolean(iItem["IsRejected"].ToString()),
                                                        Reviewed = !string.IsNullOrEmpty(iItem["Reviewed"].ToString()) ? Convert.ToInt32(iItem["Reviewed"].ToString()) : 0,
                                                        IsApproved = !string.IsNullOrEmpty(iItem["IsApproved"].ToString()) && Convert.ToBoolean(iItem["IsApproved"].ToString()),
                                                        LicenceExpiryDate = iItem["LicenceExpiryDate"].ToString()
                                                    });
                            #endregion
                        }
                    }
                    catch
                    { }
                }
            }
            return filterDataList;
        }
    }
}