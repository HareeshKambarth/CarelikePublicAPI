using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class QuestionMappingRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();

        #region Get File ProfileDefinitionwise Question List
        public IEnumerable<ProfileDefinitionList> ProfileDefinitionList(int fileId, int userId, int fileTypeId, int? fileFormatId)
        {
            var list = new List<ProfileDefinitionList>();
            try
            {
                var profileList = (from ip in _db.ImporterProviders
                                   join pd in _db.ProfileDefinitions on ip.ProfileDefinition equals pd.ProfileDefinitionName
                                   where ip.FileId == fileId
                                   select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName }).Distinct().ToList();
                if (profileList.Any())
                {
                    //var headerListData = _db.ImportFileFormats.FirstOrDefault(m => m.UserId == userId && m.FileTypeId == fileTypeId);
                    var headerListData = _db.ImportFileFormats.FirstOrDefault(m => m.UserId == userId && m.FileTypeId == fileTypeId && m.FileFormatId == fileFormatId);
                    if (headerListData != null && !string.IsNullOrEmpty(headerListData.HeaderColumns))
                    {
                        #region Get File Header
                        var data = headerListData.HeaderColumns.Split(',');
                        var hlist = (from hItem in data
                                     where !string.IsNullOrEmpty(hItem)
                                     select new QuestionHeaderForMapping
                                     {
                                         HeaderName = hItem,
                                         HeaderValue = hItem,
                                         IsSelected = false
                                     }).ToList();
                        var headerListDataForMapping = hlist.OrderBy(m => m.HeaderName).ToList();
                        #endregion

                        foreach (var item in profileList)
                        {
                            var queList = GetQuestionList(item.ProfileDefinitionId).ToList();
                            foreach (var qItem in queList)
                            {
                                var questionId = qItem.QuestionId;

                                var profileDefinitionId = item.ProfileDefinitionId;
                                var listData = new ProfileDefinitionList
                                {
                                    ProfileDefinitionId = item.ProfileDefinitionId,
                                    ProfileDefinitionName = item.ProfileDefinitionName,
                                    QuestionId = qItem.QuestionId,
                                    QuestionName = qItem.Question,
                                    AnswerType = qItem.AnswerType
                                };

                                var fieldMapped = "";
                                var mappedData = _db.ImportQuestionMappingFormats.FirstOrDefault(m => m.ProfileDefinitionId == profileDefinitionId && m.UserId == userId && m.FileTypeId == fileTypeId && m.QuestionId == questionId);
                                if (mappedData != null)
                                {
                                    fieldMapped = mappedData.FieldName;
                                }

                                listData.FileColumnList = headerListDataForMapping.Select(e => new SelectListItem { Text = e.HeaderName, Value = e.HeaderValue.ToString(CultureInfo.InvariantCulture), Selected = e.HeaderName == fieldMapped }).ToList();
                                list.Add(listData);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("QuestionMappingRepository ProfileDefinitionList", ex.Message + " at Line: " + line);
            }
            return list;
        }
        #endregion

        #region Get QuestionList
        private IEnumerable<Questions> GetQuestionList(int profileDefinitionId)
        {
            var result = new List<Questions>();
            try
            {
                var questionList = (from q in _db.Questions
                                    join qt in _db.QuestionTypes on q.QuestionTypeId equals qt.QuestionTypeId
                                    join r in _db.ResponseColumnTypes on qt.ResponseColumnTypeId equals r.ResponseColumnTypeId
                                    where q.ProfileDefinitionId == profileDefinitionId && q.Active && q.IsImportQuestion == true
                                    select new { q.QuestionId, q.QuestionText, r.ResponseColumnType1 }).OrderBy(m => m.QuestionText).ToList();
                result = (from hItem in questionList
                          select new Questions
                             {
                                 QuestionId = hItem.QuestionId,
                                 Question = hItem.QuestionText,
                                 AnswerType = hItem.ResponseColumnType1,
                                 IsSelected = false
                             }).ToList();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("QuestionMappingRepository GetQuestionList", ex.Message + " at Line: " + line);
            }
            return result;
        }
        #endregion

        #region Save Question Mapping
        public bool SaveQuestionMapping(MappedQuestionList modelList, int fileTypeId, int userId)
        {
            var flag = false;
            try
            {
                if (modelList != null && modelList.MappedDataList.Any())
                {
                    foreach (var item in modelList.MappedDataList.Select(m => m.ProfileDefinitionId).Distinct())
                    {
                        _db.Database.ExecuteSqlCommand("Delete From ImportQuestionMappingFormat Where UserId = " + userId + " AND ProfileDefinitionId = " + item + " AND FileTypeId = " + fileTypeId);
                        _db.SaveChanges();
                    }

                    foreach (var model in from item in modelList.MappedDataList
                                          let fieldName = item.FieldName
                                          let questionId = item.QuestionId
                                          let answerType = item.AnswerType
                                          let profileDefinitionId = item.ProfileDefinitionId
                                          select new ImportQuestionMappingFormat
                    {
                        ProfileDefinitionId = profileDefinitionId,
                        UserId = userId,
                        FileTypeId = fileTypeId,
                        QuestionId = questionId,
                        FieldName = fieldName,
                        AnswerType = answerType
                    })
                    {
                        _db.ImportQuestionMappingFormats.Add(model);
                        _db.SaveChanges();
                    }
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("QuestionMappingRepository SaveQuestionMapping", ex.Message + " at Line: " + line);
            }
            return flag;
        }
        #endregion

        #region Save File Question Answer
        public void SaveFileQuestionAnswer(int fileId, int userId, int fileTypeId)
        {
            try
            {
                var mappedData = _db.ImportQuestionMappingFormats.Where(m => m.UserId == userId && m.FileTypeId == fileTypeId).ToList();
                if (mappedData.Any())
                {

                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("QuestionMappingRepository SaveFileQuestionAnswer", ex.Message + " at Line: " + line);
            }
        }
        #endregion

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