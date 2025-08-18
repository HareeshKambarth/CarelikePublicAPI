using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class EpicRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        public List<CustomCategory> GetCustomCategory(int? apiId)
        {
            List<CustomCategory> custom = new List<CustomCategory>();
            #region Get Custom Category
            try
            {
                var param = new DynamicParameters();
                param.Add("@ApiId", apiId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    custom = conn.Query<CustomCategory>("GetMappedCustomCategories", param, commandTimeout: 0, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository GetCustomCategory", ex.Message + ", ApiId: " + apiId);
            }
            #endregion
            return custom;
        }

        public List<EpicDataContract> Epic2018(DateTime? startdate, DateTime? enddate, string selectedCats, string apikey, string alphabetFilters, string selectedStates, bool isExpired)
        {
            try
            {
                var param = new DynamicParameters();


                param.Add("@StartDate", Convert.ToDateTime(startdate).ToString("MM-dd-yyyy"));
                param.Add("@EndDate", Convert.ToDateTime(enddate).ToString("MM-dd-yyyy"));
                param.Add("@SelectedCategories", selectedCats);
                param.Add("@apiKey", apikey);
                param.Add("@AlphabetFilters", alphabetFilters);
                param.Add("@SelectedStates", selectedStates);
                using (var conn = CommonDataOperations.GetConnection("EpicDbConnection"))
                {
                    //var epicDataContractList = conn.Query<EpicDataContract>("Epic2018_NewLiz", param, commandType: CommandType.StoredProcedure).ToList();
                    if (!isExpired)
                    {
                        //CareLikeDbEntities careLikeDb = new CareLikeDbEntities();
                        //var epicData = careLikeDb.Epic2018_New(startdate, enddate, selectedCats, apikey);
                        var epicDataContractList = conn.Query<EpicDataContract>("Epic2018_New", param, commandTimeout: 3000, commandType: CommandType.StoredProcedure).ToList();
                        var epicList = epicDataContractList.ToList();
                        return epicList;
                    }
                    else
                    {
                        var epicDataContractList = conn.Query<EpicDataContract>("Epic2018_Expired", param, commandTimeout: 0, commandType: CommandType.StoredProcedure).ToList();
                        var epicList = epicDataContractList.ToList();
                        return epicList;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository Epic2018", ex.Message);
                return null;
            }
        }

        public List<EpicDataContract> Epic2017(DateTime? startdate, DateTime? enddate, string selectedCats, string apikey, string alphabetFilters, string selectedStates, bool isExpired)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@StartDate", startdate);
                param.Add("@EndDate", enddate);
                param.Add("@SelectedCategories", selectedCats);
                param.Add("@apiKey", apikey);
                param.Add("@AlphabetFilters", alphabetFilters);
                param.Add("@SelectedStates", selectedStates);
                using (var conn = CommonDataOperations.GetConnection("EpicDbConnection"))
                {
                    //var epicDataContractList = conn.Query<EpicDataContract>("Epic2017_NewLiz", param, commandType: CommandType.StoredProcedure).ToList();
                    if (!isExpired)
                    {
                        var epicDataContractList = conn.Query<EpicDataContract>("Epic2017_New", param, commandTimeout: 0, commandType: CommandType.StoredProcedure).ToList();
                        var epicList = epicDataContractList.ToList();
                        return epicList;
                    }
                    else
                    {
                        var epicDataContractList = conn.Query<EpicDataContract>("Epic2017_Expired", param, commandTimeout: 0, commandType: CommandType.StoredProcedure).ToList();
                        var epicList = epicDataContractList.ToList();
                        return epicList;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository Epic2017", ex.Message);
                return null;
            }
        }

        public string GetEpicId(int apiId)
        {
            string epicId = "";
            try
            {
                epicId = _db.CustomerAPIs.FirstOrDefault(p => p.APIId == apiId).EpicId;
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository GetEpicId", ex.Message);
                return epicId;
            }
            return epicId;
        }

        public bool SaveEpicPortalMapping(EpicPortalMappingModel model)
        {
            try
            {
                var epicData = _db.EpicPortalMappings.Find(model.MappingID);
                var epicTable = new EpicPortalMapping();
                if (epicData == null)
                {
                    epicTable.APIKey = model.APIKey;
                    //epicTable.EpicCode = model.SpecialtyId + model.EpicVersion;
                    epicTable.EpicCode = model.EpicCode;
                    epicTable.EpicVersion = model.EpicVersion;
                    epicTable.CL_Category = model.CL_Category;
                    epicTable.CL_QuestionId = model.CL_QuestionId;
                    epicTable.CL_RO_Id = model.CL_RO_Id;
                    epicTable.IsFilter = model.IsFilter;
                    epicTable.CreatedDate = DateTime.Now;
                    epicTable.CreatedBy = HttpContext.Current.Session["UserId"].ToString();
                    _db.EpicPortalMappings.Add(epicTable);
                    _db.SaveChanges();
                }
                else
                {
                    epicData.APIKey = model.APIKey;
                    //epicData.EpicCode = model.EpicCode + model.EpicVersion;
                    epicData.EpicCode = model.EpicCode;
                    epicData.EpicVersion = model.EpicVersion;
                    epicData.CL_Category = model.CL_Category;
                    epicData.CL_QuestionId = model.CL_QuestionId;
                    epicData.CL_RO_Id = model.CL_RO_Id;
                    epicData.IsFilter = model.IsFilter;
                    epicData.ModifiedDate = DateTime.Now;
                    epicData.ModifiedBy = HttpContext.Current.Session["UserId"].ToString();
                    _db.Entry(epicData).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository SaveEpicPortalMapping", ex.Message);
            }
            return false;
        }

        #region Get EpicMapping List
        public IEnumerable<EpicPortalMappingList> GetEpicMappingList(string searchfilter, string sortCol, string sortOrder, string apikey, int version)
        {
            try
            {
                IList<EpicPortalMappingList> mappingList = new List<EpicPortalMappingList>();
                var param = new DynamicParameters();
                param.Add("@ApiKey", apikey);
                param.Add("@Version", version);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    mappingList = conn.Query<EpicPortalMappingList>("GetEpicPortalMappingList", param, commandType: CommandType.StoredProcedure).ToList();
                }
                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                {
                    mappingList = mappingList.Where(e => (!String.IsNullOrEmpty(e.Category) && e.Category.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                }
                #endregion

                return mappingList;
            }
            catch (Exception e)
            {
                LogFile.AddException("EpicRepository GetEpicMappingList", e.Message);
                return null;
            }
        }
        #endregion

        /// <summary>
        /// GetQuestionList
        /// </summary>
        /// <param name="idList">Region List</param>
        /// <param name="idListc">Profile List</param>
        /// <returns>List of Questions based on Category and State selected in API</returns>
        #region GetQuestionListForApiGenerator
        public List<QuestionListModel> GetQuestionListByCategoryId(int categoryId)
        {
            List<QuestionListModel> _question = new List<QuestionListModel>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProfileDefinitionId", categoryId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    _question = conn.Query<QuestionListModel>("GetQuestionListByCategoryId", param, commandType: CommandType.StoredProcedure).ToList();
                    //if (data.Any())
                    //{
                    //    _question = data.GroupBy(e => e.QuestionId).Select(e => new QuestionListModel { QuestionId = e.Key, QuestionText = e. }).ToList();
                    //}
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("Epic GetQuestionListByCategoryId", e.Message);
            }
            return _question;
        }
        #endregion

        public bool DeleteMapping(int mappingId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var epicData = db.EpicPortalMappings.Find(mappingId);
                if (epicData != null)
                {
                    _db.Entry(epicData).State = EntityState.Deleted;
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("EpicRepository DeleteMapping", e.Message);
                return false;
            }
        }

        public void SaveEpicUploadHistory(string apiKey, string epicId, string epicVersions, string alphabetFilters, string categories, DateTime? startDate, DateTime? endDate, bool without5005, int records)
        {
            try
            {
                var epicTable = new EpicUploadHistory();
                epicTable.ApiKey = apiKey;
                epicTable.EpicId = epicId;
                epicTable.EpicFormats = epicVersions;
                epicTable.AlphabetFilters = alphabetFilters;
                epicTable.Categories = categories;
                epicTable.StartDate = startDate;
                epicTable.EndDate = endDate;
                epicTable.CreatedDate = DateTime.Now;
                epicTable.Without5005 = without5005;
                epicTable.RecordsTransfer = records;
                _db.EpicUploadHistories.Add(epicTable);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository SaveEpicUploadHistory", ex.Message);
            }
        }

        public List<EpicUploadHistoryModel> GetEpicUploadHistory(string searchfilter, string sortCol, string sortOrder, string apiKey)
        {
            List<EpicUploadHistoryModel> custom = new List<EpicUploadHistoryModel>();
            #region Get Custom Category
            try
            {
                var historyData = _db.EpicUploadHistories.Where(p => p.ApiKey == apiKey).ToList();
                if (historyData.Any())
                {
                    foreach (var item in historyData)
                    {
                        var history = new EpicUploadHistoryModel()
                        {
                            EpicId = item.EpicId,
                            EpicFormats = item.EpicFormats,
                            AlphabetFilters = item.AlphabetFilters,
                            StartDate = Convert.ToDateTime(item.StartDate).ToShortDateString(),
                            EndDate = Convert.ToDateTime(item.EndDate).ToShortDateString(),
                            Without5005 = item.Without5005 ? "Yes" : "No",
                            RecordsTransfer = item.RecordsTransfer,
                            CreatedDate = Convert.ToDateTime(item.CreatedDate).ToShortDateString()
                        };
                        custom.Add(history);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository GetEpicUploadHistory", ex.Message + ", ApiKey: " + apiKey);
            }
            #endregion
            return custom;
        }

        public MissingFaxUpdateProgress GetMissingFaxUpdateProgress(string state)
        {
            var boxList = new MissingFaxUpdateProgress();
            var totmix = new List<TotalAndMissingFax>();
            var boxGroupList = new List<MissingFaxProgressModel>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ApiKey", 'a');
                param.Add("@State", state);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("GetMissingFaxUpdateProgress", param, commandType: CommandType.StoredProcedure);
                    totmix = result.Read<TotalAndMissingFax>().ToList();
                    boxGroupList = result.Read<MissingFaxProgressModel>().ToList();

                    boxList.TotalAndMissings = totmix;
                    boxList.MissingFaxProgresses = boxGroupList;
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("EpicRepository GetMissingFaxUpdateProgress", e.Message);
            }
            return boxList;
        }

        public List<CustomerApiState> GetApiStates(int? apiId)
        {
            List<CustomerApiState> states = new List<CustomerApiState>();
            #region Get Custom Category
            try
            {
                var param = new DynamicParameters();
                param.Add("@ApiId", apiId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    states = conn.Query<CustomerApiState>("GetEpicStateByApiId", param, commandTimeout: 0, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository GetApiStates", ex.Message + ", ApiId: " + apiId);
            }
            #endregion
            return states;
        }

        #region Get Epic Default Mapping List
        public IEnumerable<EpicDefaultMappingList> GetEpicDefaultMappingList(string searchfilter, string sortCol, string sortOrder, int version = 2018)
        {
            try
            {
                IList<EpicDefaultMappingList> mappingList = new List<EpicDefaultMappingList>();
                var param = new DynamicParameters();
                param.Add("@Version", version);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    mappingList = conn.Query<EpicDefaultMappingList>("GetEpicDefaultMappingList", param, commandType: CommandType.StoredProcedure).ToList();
                }
                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                {
                    mappingList = mappingList.Where(e => (!String.IsNullOrEmpty(e.Category) && e.Category.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                }
                #endregion

                return mappingList;
            }
            catch (Exception e)
            {
                LogFile.AddException("EpicRepository GetEpicDefaultMappingList", e.Message);
                return null;
            }
        }
        #endregion

        public bool SaveEpicDefaultMapping(EpicDefaultMappingModel model)
        {
            try
            {
                int mappingId = model.MappingID;
                var epicData = _db.EpicDefaultMappings.Find(model.MappingID);
                var epicTable = new EpicDefaultMapping();
                if (epicData == null)
                {
                    epicTable.EpicCode = model.EpicCode;
                    epicTable.EpicVersion = model.EpicVersion;
                    epicTable.CL_Category = model.CL_Category;
                    epicTable.CL_QuestionId = model.CL_QuestionId;
                    epicTable.CL_RO_Id = model.CL_RO_Id;
                    epicTable.IsFilter = model.IsFilter;
                    epicTable.CreatedDate = DateTime.Now;
                    epicTable.CreatedBy = HttpContext.Current.Session["UserId"].ToString();
                    _db.EpicDefaultMappings.Add(epicTable);
                    _db.SaveChanges();
                    mappingId = epicTable.MappingID;
                }
                else
                {
                    epicData.EpicCode = model.EpicCode;
                    epicData.EpicVersion = model.EpicVersion;
                    epicData.CL_Category = model.CL_Category;
                    epicData.CL_QuestionId = model.CL_QuestionId;
                    epicData.CL_RO_Id = model.CL_RO_Id;
                    epicData.IsFilter = model.IsFilter;
                    epicData.ModifiedDate = DateTime.Now;
                    epicData.ModifiedBy = HttpContext.Current.Session["UserId"].ToString();
                    _db.Entry(epicData).State = EntityState.Modified;
                    _db.SaveChanges();
                }

                try
                {
                    _db.Database.ExecuteSqlCommand("DELETE FROM EpicPortalMapping WHERE EpicVersion = " + epicData.EpicVersion + " AND EpicCode = " + epicData.EpicCode + " AND CL_Category = " + epicData.CL_Category + " AND CL_QuestionId = " + epicData.CL_QuestionId + " AND CL_RO_Id = " + epicData.CL_RO_Id);
                    var portalMapData = _db.EpicPortalMappings.Select(p => p.APIKey).Distinct().ToList();
                    if (portalMapData.Any())
                    {
                        int cnt = 0;
                        foreach (var item in portalMapData)
                        {
                            var epicPortalTable = new EpicPortalMapping()
                            {
                                APIKey = item,
                                EpicCode = model.EpicCode,
                                EpicVersion = model.EpicVersion,
                                CL_Category = model.CL_Category,
                                CL_QuestionId = model.CL_QuestionId,
                                CL_RO_Id = model.CL_RO_Id,
                                IsFilter = model.IsFilter,
                                CreatedDate = DateTime.Now,
                                CreatedBy = HttpContext.Current.Session["UserId"].ToString()
                            };
                            _db.EpicPortalMappings.Add(epicPortalTable);
                            cnt++;
                        }
                        if (cnt > 0)
                        {
                            _db.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("EpicRepository SaveEpicPortalMapping", ex.Message);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository SaveEpicDefaultMapping", ex.Message);
            }
            return false;
        }

        public bool DeleteDefaultMapping(int mappingId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var epicData = db.EpicDefaultMappings.Find(mappingId);
                if (epicData != null)
                {
                    _db.Database.ExecuteSqlCommand("DELETE FROM EpicPortalMapping WHERE EpicVersion = " + epicData.EpicVersion + " AND EpicCode = " + epicData.EpicCode + " AND CL_Category = " + epicData.CL_Category + " AND CL_QuestionId = " + epicData.CL_QuestionId + " AND CL_RO_Id = " + epicData.CL_RO_Id);
                    db.Entry(epicData).State = EntityState.Deleted;
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("EpicRepository DeleteDefaultMapping", e.Message);
                return false;
            }
        }

        public List<NoFaxData> GetNoFaxDataList(string state, string categories)
        {
            var faxList = new List<NoFaxData>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@State", state);
                param.Add("@categories", categories);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    faxList = conn.Query<NoFaxData>("GetNoFaxDataList", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("EpicRepository GetNoFaxDataList", e.Message);
            }
            return faxList;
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