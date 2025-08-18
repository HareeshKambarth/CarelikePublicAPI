using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class UpdateRatingRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();

        public DataTable GetDataTable(string filePath)
        {
            DataTable table = new DataTable();
            try
            {
                using (StringReader reader = new StringReader(new StreamReader(filePath, System.Text.Encoding.Default).ReadToEnd()))
                {
                    string line;
                    bool bheader = false, isColumnCreated = false;
                    //reader.ReadLine(); //skip first line
                    while (reader.Peek() != -1)
                    {
                        line = reader.ReadLine();
                        if (line == null || line.Length == 0)
                            continue;

                        string[] values = line.Split('|').ToArray();
                        if (!isColumnCreated)
                        {
                            for (int i = 0; i < values.Count(); i++)
                            {
                                table.Columns.Add(values[i].Replace("\"", ""));
                            }
                            isColumnCreated = true;
                            bheader = true;
                        }

                        if (bheader == false)
                        {
                            DataRow row = table.NewRow();
                            for (int i = 0; i < values.Count(); i++)
                            {
                                row[i] = values[i].Replace("\"", "");
                            }
                            table.Rows.Add(row);
                        }
                        bheader = false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository GetDataTable", ex.Message);
            }
            return table;
        }

        public int GetFileId(string filename, DataTable table, int categoryId)
        {
            int fileId = 0;
            try
            {
                if (table.Rows.Count > 0)
                {
                    string categoryName = table.Rows[0].ItemArray[0].ToString();
                    if (categoryId > 0)
                    {
                        var categoryData = _db.ProfileDefinitions.FirstOrDefault(p => p.ProfileDefinitionId == categoryId);
                        if(categoryData != null && !string.IsNullOrEmpty(categoryData.ProfileDefinitionName))
                        {
                            categoryName = categoryData.ProfileDefinitionName;
                        }
                    }
                    var imported = new RatingFile
                    {
                        FileName = filename,
                        Category = categoryName,
                        UploadDate = DateTime.Now,
                        TotalRecords = table.Rows.Count
                    };
                    _db.RatingFiles.Add(imported);
                    _db.SaveChanges();
                    fileId = imported.FileId;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository GetFileId", ex.Message);
            }
            return fileId;
        }

        public bool ProcessFileData(int fileId, DataTable dt)
        {
            try
            {
                #region Create Table
                string headers = "";
                var tblName = "Tbl_TempRating_" + fileId;
                var tableContent = "";

                tableContent = "IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES   WHERE TABLE_SCHEMA = N'dbo'  AND TABLE_NAME = N'" + tblName + "') BEGIN DROP TABLE [dbo].[" + tblName + "] END  CREATE TABLE [dbo].[" + tblName + "]( [TempId] [int] IDENTITY(1,1) NOT NULL ";

                foreach (DataColumn column in dt.Columns)
                {
                    tableContent += ", [" + column.ColumnName + "] [nvarchar](max) NULL ";
                    headers += column.ColumnName + ",";
                }

                tableContent += " , CONSTRAINT [PK_dbo." + tblName +
                                "] PRIMARY KEY CLUSTERED([TempId] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 80) ON [PRIMARY] ) ON [PRIMARY]";

                _db.Database.ExecuteSqlCommand(tableContent);
                #endregion

                #region InsertData
                var dBconString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;
                using (var con = new SqlConnection(dBconString))
                {
                    using (var sqlBulkCopy = new SqlBulkCopy(con))
                    {
                        sqlBulkCopy.BatchSize = 10000;
                        sqlBulkCopy.BulkCopyTimeout = 0;
                        sqlBulkCopy.DestinationTableName = "dbo." + tblName + "";
                        for (var i = 0; i < dt.Columns.Count; i++)
                        {
                            sqlBulkCopy.ColumnMappings.Add(dt.Columns[i].ColumnName, dt.Columns[i].ColumnName);
                        }
                        con.Open();
                        sqlBulkCopy.WriteToServer(dt);
                        con.Close();
                    }
                }
                #endregion
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ProcessData", ex.Message);
            }
            return false;
        }

        public bool TransferTempData(int fileId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("TransferRatingTempToStage", param, commandType: CommandType.StoredProcedure);
                }

                var param1 = new DynamicParameters();
                param1.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("UpdateRatingFileCount", param1, commandType: CommandType.StoredProcedure);
                }


            }
            catch (Exception ex)
            {
                LogFile.AddException("ImportFileData", ex.Message);
            }
            return false;
        }

        public List<RatingFileModel> GetFiles()
        {
            List<RatingFileModel> files = new List<RatingFileModel>();
            try
            {
                using (var conn = CommonDataOperations.GetConnection())
                {
                    files = conn.Query<RatingFileModel>("GetRatingsFiles", commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository GetFiles", ex.Message);
            }
            return files;
        }

        public FileCount UpdateRating(int fileId)
        {
            FileCount count = new FileCount();
            int totalCount = 0, updatedCount = 0;
            try
            {
                var fileData = _db.RatingFiles.FirstOrDefault(p => p.FileId == fileId);
                if (fileData != null)
                {
                    fileData.InProcess = true;
                    _db.Entry(fileData).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                //if(fileData != null)
                //{
                //    totalCount = fileData.TotalRecords != null ? Convert.ToInt32(fileData.TotalRecords) : 0;
                //}

                //var stageData = (from p in _db.ImporterRatings
                //                 join d in _db.ImporterRatingDetails on p.ImporterRatingId equals d.ImporterRatingId
                //                 where p.FileId == fileId &&  p.IsUpdated == false
                //                 select new
                //                 {
                //                     p.ProviderID,
                //                     p.EPMT,
                //                     d.RatingName,
                //                     d.Rating,
                //                     p.ImporterRatingId
                //                 }).ToList();

                //if (stageData.Any())
                //{
                //    foreach(var ratingItem in stageData)
                //    {
                //        var param = new DynamicParameters();
                //        param.Add("@MembershipNumber", ratingItem.ProviderID);
                //        param.Add("@Epmt", ratingItem.EPMT);
                //        param.Add("@RatingName", ratingItem.RatingName);
                //        param.Add("@Rating", ratingItem.Rating);
                //        param.Add("@ImporterRatingId", ratingItem.ImporterRatingId);
                //        using (var conn = CommonDataOperations.GetConnection())
                //        {
                //            var result = conn.Query("UpdateRatingByMembershipNumber", param, commandType: CommandType.StoredProcedure);
                //            updatedCount++;
                //        }
                //    }
                //    count.UpdatedCount = updatedCount;
                //    count.RemainingCount = totalCount - updatedCount;
                //}

                //var param = new DynamicParameters();
                //param.Add("@FileId", fileId);
                //using (var conn = CommonDataOperations.GetConnection())
                //{
                //    updatedCount = conn.Query<int>("UpdateRatingByFileId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                //}
                //if (updatedCount > 0)
                //{
                //    count.UpdatedCount = updatedCount;
                //    count.RemainingCount = totalCount - updatedCount;
                //}
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository GetFiles", ex.Message);
            }
            return count;
        }

        public bool DeleteRatingFile(int fileId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    conn.Query("DeleteRatingFile", param, commandType: CommandType.StoredProcedure);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository GetFiles", ex.Message);
            }
            return false;
        }

        public IEnumerable<RatingRecord> GetRatingRecordList(string searchfilter, int pageSize, int pageNum, string sortCol, string sortOrder, int fileId, string keyword)
        {
            try
            {
                IList<RatingRecord> ratingList = new List<RatingRecord>();
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    var param = new DynamicParameters();
                    param.Add("@FileId", fileId);
                    param.Add("@Keyword", keyword);
                    param.Add("@PageSize", pageSize);
                    param.Add("@PageNumber", pageNum);
                    param.Add("@Search", searchfilter);
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        var result = conn.Query<RatingRecord>("GetRatingRecordList", param, commandType: CommandType.StoredProcedure).Distinct().ToList();
                        if (result.Any())
                        {
                            ratingList = result;
                        }
                    }

                    //#region Searching
                    //if (!string.IsNullOrEmpty(searchfilter))
                    //{
                    //    ratingList = ratingList.Where(e => (!String.IsNullOrEmpty(e.ProviderName) && e.ProviderName.ToUpper().Contains(searchfilter.ToUpper()))
                    //                            || (!String.IsNullOrEmpty(e.ProviderId) && e.ProviderId.ToUpper().Contains(searchfilter.ToUpper()))
                    //                            || (!String.IsNullOrEmpty(e.MembershipNumber) && e.MembershipNumber.ToUpper().Contains(searchfilter.ToUpper()))
                    //    ).ToList();
                    //}
                    //#endregion

                    //#region Sorting Acs/Desc
                    ///*-------DrugPriceName-----------*/
                    //if (sortOrder == "asc")
                    //{
                    //    if (sortCol == "1")
                    //    {
                    //        ratingList = ratingList.OrderBy(e => e.ProviderName).ToList();
                    //    }
                    //}
                    //else
                    //{
                    //    if (sortCol == "1")
                    //    {
                    //        ratingList = ratingList.OrderByDescending(e => e.ProviderName).ToList();
                    //    }
                    //}
                    //#endregion
                }
                return ratingList;
            }
            catch (Exception e)
            {
                LogFile.AddException("GetRatingRecordList", e.Message);
                return null;
            }
        }

        public RatingQuestionMappingModel GetRatingMappingById(int mappingId)
        {
            var catData = new RatingQuestionMappingModel();
            try
            {
                if (mappingId > 0)
                {
                    catData = (from s in _db.RatingQuestionMappings
                               where s.RatingQuestionMappingId == mappingId
                               select new RatingQuestionMappingModel
                               {
                                   RatingQuestionMappingId = s.RatingQuestionMappingId,
                                   RatingName = s.RatingName,
                                   QuestionId = s.QuestionId,
                                   CategoryId = s.CategoryId
                               }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository GetRatingMappingById", ex.Message);
            }
            return catData;
        }
        public bool SaveRatingMapping(string name, int catId, int queId, int mappingId)
        {
            try
            {
                if (mappingId > 0)
                {
                    var mappingData = _db.RatingQuestionMappings.Find(mappingId);
                    if (mappingData != null)
                    {
                        mappingData.RatingName = name;
                        mappingData.CategoryId = catId;
                        mappingData.QuestionId = queId;
                        _db.Entry(mappingData).State = EntityState.Modified;
                        _db.SaveChanges();
                        return true;
                    }
                }
                else
                {
                    var mapping = new RatingQuestionMapping
                    {
                        RatingName = name,
                        QuestionId = queId,
                        CategoryId = catId
                    };
                    _db.RatingQuestionMappings.Add(mapping);
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository SaveCustomCategory", ex.Message);
            }
            return false;
        }

        public bool DeleteRatingMapping(int mappingId)
        {
            try
            {
                if (mappingId > 0)
                {
                    try
                    {
                        var mappingData = _db.RatingQuestionMappings.Find(mappingId);
                        if (mappingData != null)
                        {
                            _db.Entry(mappingData).State = EntityState.Deleted;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    catch
                    {
                        _db.Database.ExecuteSqlCommand("Delete from RatingQuestionMapping Where RatingQuestionMappingId=" + mappingId);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UpdateRatingRepository DeleteRatingMapping", ex.Message);
            }
            return false;
        }

        #region Dispose
        private bool _disposed;
        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
                }
            }
            _disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}