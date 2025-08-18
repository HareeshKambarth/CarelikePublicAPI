using Carelike.AppCode;
using Carelike.DBHelper;
using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text;

namespace Carelike.Models.Repository
{
    public class CompareRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        //static readonly DO_CareLike_PRODEntities ProDb = new DO_CareLike_PRODEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region Get Compare Staging Data with Legacy data List
        public IEnumerable<StageDataModel> GetStageDataList(string searchfilter, string sortCol, string sortOrder, int userId, int fileId, string categoryName, string statename, int ruleFilterId, int pageNumber, int displayRecords, int iDisplayStart, out int totalRows)
        {
            try
            {
                //userId = GetCompanyUserId(userId);
                //var data = _db.GetCompareListFromStaging(userId, fileId).ToList();
                string ruleIds = "";
                var ruleData = _db.ImporterRuleFileMappings.Where(u => u.UserId == userId && u.FileId == fileId).ToList();
                foreach (var item in ruleData)
                {
                    var groupId = item.GroupId;
                    var groupData = _db.ImporterRuleGroups.Find(item.GroupId);
                    if (groupData != null)
                    {
                        ruleIds += groupData.RuleIds + ",";
                    }
                }
                ruleIds = ruleIds.TrimEnd(',');

                if (ruleFilterId == (int)RuleFilter.All)
                {
                    ruleIds = "";
                }

                pageNumber = pageNumber == 0 ? 1 : pageNumber;

                int totalrows = 0;
                //var data = _db.IdentityReview(userId, fileId, categoryName, statename, ruleIds).ToList();
                var data = ExportFile.RetriveDynamicQueryData(userId, fileId, categoryName, statename, ruleIds, pageNumber, displayRecords, "Name", "asc", out totalrows);

                totalRows = totalrows;
                #region Filter
                if (ruleFilterId == (int)RuleFilter.UnMatched)
                {
                    var alldata = _db.GetCompareListFromStaging(userId, fileId).ToList();

                    var identityReviewResults = data;
                    var unmatched = (from a in alldata where identityReviewResults != null where !(from b in identityReviewResults select b.PartyId).Contains(a.PartyId) select a).ToList();

                    var resultdata = unmatched.Select(item => new FilterResult()
                    {
                        PartyId = item.PartyId,
                        Name = item.Name,
                        SpAddress = item.SpAddress,
                        SpCity = item.SpCity,
                        SpState = item.SpState,
                        SpZip = item.SpZip,
                        SmAddress = item.SmAddress,
                        SmCity = item.SmCity,
                        SmState = item.SmState,
                        SmZip = item.SmZip,
                        Phone = item.Phone,
                        Fax = item.Fax,
                        IsNew = item.IsNew,
                        IsDuplicate = item.IsDuplicate,
                        IsRejected = item.IsRejected,
                        LicenceExpiryDate = item.LicenceExpiryDate
                    }).ToList();

                    totalRows = resultdata.Count();
                    data = resultdata.Skip(iDisplayStart).Take(displayRecords).ToList();
                }
                #endregion

                var stageDataList = new List<StageDataModel>();
                foreach (var iItem in data)
                {
                    var date = DateTime.Now.AddYears(1);
                    try
                    {
                        if (!string.IsNullOrEmpty(iItem.LicenceExpiryDate))
                        {
                            date = Convert.ToDateTime(iItem.LicenceExpiryDate);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("GetStageDataList ", ex.Message);
                    }
                    var sData = new StageDataModel
                    {
                        PartyId = iItem.PartyId,
                        Name = iItem.Name,
                        SpAddress = iItem.SpAddress,
                        SpCity = iItem.SpCity,
                        SpState = iItem.SpState,
                        SpZip = iItem.SpZip,
                        SmAddress = iItem.SmAddress,
                        SmCity = iItem.SmCity,
                        SmState = iItem.SmState,
                        SmZip = iItem.SmZip,
                        Phone = iItem.Phone,
                        Fax = iItem.Fax,
                        IsEscalate = iItem.IsEscalate,
                        IsNew = iItem.IsNew,
                        IsDuplicate = iItem.IsDuplicate,
                        IsRejected = iItem.IsRejected,
                        Reviews = iItem.Reviewed ?? 0,
                        InUse = iItem.IsApproved,
                        LicenseExpireDate = iItem.LicenceExpiryDate,
                        LicenseExpireDt = date
                    };
                    stageDataList.Add(sData);
                }
                AppCode.Code.IdentityReviewList = stageDataList;
                return stageDataList;

                //return data.Select(item => new StageDataModel
                //{
                //    PartyId = item.PartyId,
                //    Name = item.Name,
                //    SpAddress = item.SpAddress,
                //    SpCity = item.SpCity,
                //    SpState = item.SpState,
                //    SpZip = item.SpZip,
                //    SmAddress = item.SmAddress,
                //    SmCity = item.SmCity,
                //    SmState = item.SmState,
                //    SmZip = item.SmZip,
                //    Phone = item.Phone,
                //    Fax = item.Fax,
                //    IsEscalate = item.IsEscasalte,
                //    IsNew = item.IsNew,
                //    IsDuplicate = item.IsDuplicate,
                //    IsRejected = item.IsRejected,
                //    Reviews = item.Reviewed ?? 0,
                //    InUse = item.IsApproved,
                //    LicenseExpireDate = item.LicenceExpiryDate,
                //    LicenseExpireDt = (!string.IsNullOrEmpty(item.LicenceExpiryDate) ? Convert.ToDateTime(item.LicenceExpiryDate) : DateTime.Now.AddYears(1))
                //}).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetStageDataList", e.Message);
                totalRows = 0;
                return null;
            }
        }
        #endregion

        #region Filtered Staging Data with Legacy data
        public IEnumerable<StageDataModel> GetFilteredStageDataList(int userId, int fileId, int ruleFilterId, string searchfilter)
        {
            try
            {
                string ruleIds = "";
                var ruleData = _db.ImporterRuleFileMappings.Where(u => u.UserId == userId && u.FileId == fileId).ToList();
                foreach (var item in ruleData)
                {
                    var groupData = _db.ImporterRuleGroups.Find(item.GroupId);
                    if (groupData != null)
                    {
                        ruleIds += groupData.RuleIds + ",";
                    }
                }
                ruleIds = ruleIds.TrimEnd(',');

                if (ruleFilterId == (int)RuleFilter.UnMatched && ruleIds == "")
                {
                    ruleIds = "0";
                }

                if (ruleFilterId == (int)RuleFilter.All)
                {
                    ruleIds = "";
                }

                //var data = ExportFile.RetriveFilteredData(userId, fileId, ruleIds);
                var data = new List<FilteredIdentityReview_Result>();
                if (ruleFilterId != (int)RuleFilter.OneToMany)
                {
                    data = _db.FilteredIdentityReview(userId, fileId, ruleIds).ToList();
                }

                #region Filter
                if (ruleIds != "0" && ruleFilterId == (int)RuleFilter.UnMatched)
                {
                    var alldata = _db.GetCompareListFromStaging(userId, fileId).ToList();

                    var identityReviewResults = data;
                    var unmatched = (from a in alldata where identityReviewResults != null where !(from b in identityReviewResults select b.PartyId).Contains(a.PartyId) select a).ToList();

                    var resultdata = unmatched.Select(item => new FilteredIdentityReview_Result()
                    {
                        PartyId = item.PartyId,
                        Name = item.Name,
                        SpAddress = item.SpAddress,
                        SpCity = item.SpCity,
                        SpState = item.SpState,
                        SpZip = item.SpZip,
                        SmAddress = item.SmAddress,
                        SmCity = item.SmCity,
                        SmState = item.SmState,
                        SmZip = item.SmZip,
                        Phone = item.Phone,
                        Fax = item.Fax,
                        IsNew = item.IsNew,
                        IsDuplicate = item.IsDuplicate,
                        IsRejected = item.IsRejected,
                        LicenceExpiryDate = item.LicenceExpiryDate
                    }).ToList();

                    data = resultdata;
                }
                #endregion

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                {
                    data = data.Where(e => (!String.IsNullOrEmpty(e.DBAName) && e.DBAName.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                }
                #endregion

                var stageDataList = new List<StageDataModel>();
                for (int i = 0; i < data.Count; i++)
                {
                    var date = DateTime.Now.AddYears(1);
                    try
                    {
                        if (!string.IsNullOrEmpty(data[i].LicenceExpiryDate))
                        {
                            date = Convert.ToDateTime(data[i].LicenceExpiryDate);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("GetStageDataList ", ex.Message);
                    }
                    var sData = new StageDataModel
                    {
                        PartyId = data[i].PartyId,
                        Name = data[i].Name,
                        SpAddress = data[i].SpAddress,
                        SpCity = data[i].SpCity,
                        SpState = data[i].SpState,
                        SpZip = data[i].SpZip,
                        SmAddress = data[i].SmAddress,
                        SmCity = data[i].SmCity,
                        SmState = data[i].SmState,
                        SmZip = data[i].SmZip,
                        Phone = data[i].Phone,
                        Fax = data[i].Fax,
                        IsEscalate = data[i].IsEscasalte,
                        IsNew = data[i].IsNew,
                        IsDuplicate = data[i].IsDuplicate,
                        IsRejected = data[i].IsRejected,
                        Reviews = data[i].Reviewed ?? 0,
                        InUse = data[i].IsApproved,
                        LicenseExpireDate = data[i].LicenceExpiryDate,
                        LicenseExpireDt = date
                    };
                    if (i == (data.Count - 1))
                    {
                        sData.NextPartyId = 0;
                    }
                    else
                    {
                        sData.NextPartyId = data[i + 1].PartyId;
                    }
                    stageDataList.Add(sData);
                }
                AppCode.Code.IdentityReviewList = stageDataList;
                return stageDataList;
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetStageDataList", e.Message);
                return null;
            }
        }
        #endregion

        #region CompareRules
        protected bool CheckDate(String date)
        {
            try
            {
                DateTime dt = DateTime.Parse(date);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get Comparison data from Staging and Legacy data
        /// </summary>
        /// <param name="partyId"></param>
        /// <param name="userId"></param>
        /// <param name="categoryName"></param>
        /// <param name="statename"></param>
        /// <returns></returns>
        public CompareModel GetCompareData(int partyId, int userId, string categoryName, string statename, bool isUnMatched, int fileId, int nextPartyId)
        {
            try
            {
                var cmpData = new CompareModel();
                var stageList = new List<StageDataModel>();
                var legacyList = new List<LegacyDataModel>();
                //var isClaimed = false;
                var claimDate = DateTime.Now;
                var isPhysicalMelissaVerified = false;
                var isMailingMelissaVerified = false;
                string uniqueReferenceId = "";

                #region Get Staging Data
                //var data = _db.GetStagingDataById(partyId).FirstOrDefault();
                var data = new GetStagingDataById();
                var param = new DynamicParameters();
                param.Add("@ImporterProviderId", partyId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    data = conn.Query<GetStagingDataById>("GetStagingDataById", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
                #endregion

                userId = GetCompanyUserId(userId);
                if (data != null)
                {
                    var szip = SplitZip(data.SpZip);
                    var smzip = SplitZip(data.SmZip);

                    #region Address Standrization
                    if ((data.IsPhysicalMelissaVerified == false && !string.IsNullOrEmpty(data.SpAddress)) || (data.IsMailingMelissaVerified == false && !string.IsNullOrEmpty(data.SmAddress)))
                    {
                        _db.Database.ExecuteSqlCommand("Update ImportFileUploadDtl Set MelissaVerified = 0 WHERE FileId IN(Select FileId From ImporterProvider Where ImporterProviderId = " + partyId + ")");
                        _db.SaveChanges();
                    }

                    if (data.IsPhysicalMelissaVerified == true)
                    {
                        isPhysicalMelissaVerified = true;
                    }
                    if (data.IsMailingMelissaVerified == true)
                    {
                        isMailingMelissaVerified = true;
                    }
                    #endregion

                    var licenceExpiryDate = "";
                    if (!string.IsNullOrEmpty(data.LicenceExpiryDate) && CheckDate(data.LicenceExpiryDate))
                    {
                        licenceExpiryDate = data.LicenceExpiryDate;
                    }
                    #region Staging Data
                    var stageData = new StageDataModel
                    {
                        PartyId = data.PartyId,
                        Name = data.Name,
                        SpAddress = !string.IsNullOrEmpty(data.SpAddress) ? data.SpAddress : "",
                        SpCity = !string.IsNullOrEmpty(data.SpCity) ? data.SpCity : "",
                        SpState = !string.IsNullOrEmpty(data.SpState) ? data.SpState : "",
                        SpZip = !string.IsNullOrEmpty(szip) ? szip : "",
                        SpCounty = !string.IsNullOrEmpty(data.SpCounty) ? data.SpCounty : "",
                        SmAddress = !string.IsNullOrEmpty(data.SmAddress) ? data.SmAddress : "",
                        SmCity = !string.IsNullOrEmpty(data.SmCity) ? data.SmCity : "",
                        SmState = !string.IsNullOrEmpty(data.SmState) ? data.SmState : "",
                        SmZip = !string.IsNullOrEmpty(smzip) ? smzip : "",
                        SmCounty = !string.IsNullOrEmpty(data.SmCounty) ? data.SmCounty : "",
                        Phone = !string.IsNullOrEmpty(data.Phone) ? data.Phone : "",
                        Fax = !string.IsNullOrEmpty(data.Fax) ? data.Fax : "",
                        Email = !string.IsNullOrEmpty(data.Email) ? data.Email : "",
                        Category = !string.IsNullOrEmpty(data.Category) ? data.Category : "",
                        LicenseNumber = !string.IsNullOrEmpty(data.LicenseNumber) ? data.LicenseNumber : "",
                        FacilityId = !string.IsNullOrEmpty(data.FacilityId) ? data.FacilityId : "",
                        LicenseExpireDate = licenceExpiryDate,
                        IsEscalate = data.IsEscasalte,
                        IsPhysicalMelissaVerified = isPhysicalMelissaVerified,
                        IsMailingMelissaVerified = isMailingMelissaVerified,
                        LicenseId = data.LicenceId,
                        NextPartyId = nextPartyId
                    };
                    uniqueReferenceId = data.ProviderUniqueReferenceId;
                    #endregion

                    #region Get Staging Data Questions List
                    //var lQueDataList = (from qm in _db.ImporterProviderQuestionMappings
                    //                    join q in _db.Questions on qm.QuestionId equals q.QuestionId
                    //                    where qm.ImporterProviderId == partyId && qm.Answer != "" && qm.Answer != null
                    //                    select new { qm.QuestionId, q.QuestionText, qm.Answer }).OrderBy(m => m.QuestionText).ToList();
                    //if (lQueDataList.Any())
                    //{
                    //    var lQuestionList = lQueDataList.Select(item => new StageQuestions
                    //    {
                    //        QuestionId = item.QuestionId,
                    //        Question = item.QuestionText,
                    //        Answer = item.Answer
                    //    }).ToList();
                    //    stageData.StageQuestionsList = lQuestionList;
                    //}
                    #endregion

                    stageList.Add(stageData);
                    cmpData.StageDataList = stageList;

                    #region Legacy Data
                    var lData = new List<GetLegacyDataByRules>();
                    if (!string.IsNullOrEmpty(uniqueReferenceId))
                    {
                        var lparam = new DynamicParameters();
                        lparam.Add("@ProviderUniqueReferenceId", uniqueReferenceId);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            lData = conn.Query<GetLegacyDataByRules>("GetLegacyDataByReferenceNumber", lparam, commandType: CommandType.StoredProcedure).ToList();
                        }
                    }

                    if (!lData.Any())
                    {
                        #region Apply Rules
                        var rules = "";
                        var ruleMappingData = (from rm in _db.ImporterRuleMasters
                                               join rg in _db.ImporterRuleGroups on userId equals rg.CreatedBy
                                               join rum in _db.ImporterRuleFileMappings on rg.GroupId equals rum.GroupId
                                               where rum.UserId == userId && rum.FileId == fileId && rm.IsActive && rm.IsDeleted == false
                                               select rg).ToList();

                        var ruleIds = new ArrayList();
                        foreach (var ruleItem in ruleMappingData)
                        {
                            if (ruleItem.RuleIds.Length > 1)
                            {
                                var ids = ruleItem.RuleIds.Split(',');
                                foreach (var idItems in ids.Where(idItems => !ruleIds.Contains(idItems)))
                                {
                                    ruleIds.Add(idItems);
                                    rules += idItems + ",";
                                }
                            }
                            else
                            {
                                if (!ruleIds.Contains(ruleItem.RuleIds))
                                {
                                    ruleIds.Add(ruleItem.RuleIds);
                                    rules += ruleItem.RuleIds + ",";
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(rules))
                        {
                            rules = rules.TrimEnd(',');
                        }

                        var spAddress = "";
                        var spZip = "";
                        var smAddress = "";
                        var smZip = "";
                        var phone = "";
                        var fax = "";
                        var email = "";
                        var licenseNumber = "";

                        if (!isUnMatched)
                        {
                            spAddress = stageData.SpAddress;
                            spZip = stageData.SpZip;
                            smAddress = stageData.SmAddress;
                            smZip = stageData.SmZip;
                            phone = stageData.Phone;
                            fax = stageData.Fax;
                            email = stageData.Email;
                            licenseNumber = stageData.LicenseNumber;
                        }
                        else
                        {
                            rules = "";
                        }
                        #endregion

                        //lData = _db.GetLegacyDataByRules(categoryName, statename, rules, data.Name.Replace("'", "''").Replace("  ", " ").TrimStart(' ').TrimEnd(' '),
                        //    spAddress.Replace("'", ""), spZip, smAddress.Replace("'", ""), smZip, phone, fax, email, licenseNumber).Distinct().ToList();

                        var lparam1 = new DynamicParameters();
                        lparam1.Add("@ProfileDefinitionName", categoryName);
                        lparam1.Add("@State", statename);
                        lparam1.Add("@Rule", rules);
                        lparam1.Add("@Name", data.Name.Replace("'", "''").Replace("  ", " ").TrimStart(' ').TrimEnd(' '));
                        lparam1.Add("@PAddress", spAddress.Replace("'", ""));
                        lparam1.Add("@PZip", spZip);
                        lparam1.Add("@MAddress", smAddress.Replace("'", ""));
                        lparam1.Add("@MZip", smZip);
                        lparam1.Add("@Phone", phone);
                        lparam1.Add("@Fax", fax);
                        lparam1.Add("@Email", email);
                        lparam1.Add("@LicenseNumber", licenseNumber);
                        lparam1.Add("@FileId", fileId);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            lData = conn.Query<GetLegacyDataByRules>("GetLegacyDataByRules", lparam1, commandType: CommandType.StoredProcedure, commandTimeout: 900).Distinct().ToList();
                        }
                    }

                    if (lData.Any())
                    {
                        #region Set Order
                        try
                        {
                            if (stageData != null)
                            {
                                if (!string.IsNullOrEmpty(stageData.LicenseId))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.LicenseId.IndexOf(!string.IsNullOrEmpty(l.LicenseId) ? l.LicenseId : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LicenseId) ? l.LicenseId : ""; var index = indexData.IndexOf(stageData.LicenseId); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.LicenseNumber))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.LicenseNumber.IndexOf(!string.IsNullOrEmpty(l.LicenseNumber) ? l.LicenseNumber : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LicenseNumber) ? l.LicenseNumber : ""; var index = indexData.IndexOf(stageData.LicenseNumber); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SmAddress))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SmAddress.IndexOf(!string.IsNullOrEmpty(l.LmAddress) ? l.LmAddress : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LmAddress) ? l.LmAddress : ""; var index = indexData.IndexOf(stageData.SmAddress); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SmCity))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SmCity.IndexOf(!string.IsNullOrEmpty(l.LmCity) ? l.LmCity : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LmCity) ? l.LmCity : ""; var index = indexData.IndexOf(stageData.SmCity); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SmState))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SmState.IndexOf(!string.IsNullOrEmpty(l.LmState) ? l.LmState : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LmState) ? l.LmState : ""; var index = indexData.IndexOf(stageData.SmState); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SmZip))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SmZip.IndexOf(!string.IsNullOrEmpty(l.LmZip) ? l.LmZip : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LmZip) ? l.LmZip : ""; var index = indexData.IndexOf(stageData.SmZip); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Phone))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Phone.IndexOf(!string.IsNullOrEmpty(l.LPhone) ? l.LPhone : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LPhone) ? l.LPhone : ""; var index = indexData.IndexOf(stageData.Phone); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Fax))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Fax.IndexOf(!string.IsNullOrEmpty(l.Fax) ? l.Fax : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.Fax) ? l.Fax : ""; var index = indexData.IndexOf(stageData.Fax); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Email))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Email.IndexOf(!string.IsNullOrEmpty(l.LEmail) ? l.LEmail : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LEmail) ? l.LEmail : ""; var index = indexData.IndexOf(stageData.Email); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Name))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Name.IndexOf(!string.IsNullOrEmpty(l.LName) ? l.LName : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LName) ? l.LName : ""; var index = indexData.IndexOf(stageData.Name); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpAddress))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpAddress.IndexOf(!string.IsNullOrEmpty(l.LpAddress) ? l.LpAddress : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpAddress) ? l.LpAddress : ""; var index = indexData.IndexOf(stageData.SpAddress); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpCity))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpCity.IndexOf(!string.IsNullOrEmpty(l.LpCity) ? l.LpCity : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpCity) ? l.LpCity : ""; var index = indexData.IndexOf(stageData.SpCity); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpState))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpState.IndexOf(!string.IsNullOrEmpty(l.LpState) ? l.LpState : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpState) ? l.LpState : ""; var index = indexData.IndexOf(stageData.SpState); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpZip))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpZip.IndexOf(!string.IsNullOrEmpty(l.LpZip) ? l.LpZip : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpZip) ? l.LpZip : ""; var index = indexData.IndexOf(stageData.SpZip); return index == -1 ? int.MaxValue : index; }).ToList();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("CompareRepository GetCompareData Set Order region", ex.Message);
                        }
                        #endregion

                        foreach (var matchData in lData)
                        {
                            bool isExpired = false;
                            if (matchData != null)
                            {
                                #region Claimed Status
                                ////var claimData = _db.ProviderClaimCarts.Where(p => p.ProviderId == matchData.LPartyId).OrderByDescending(c => c.CreatedDate).FirstOrDefault();
                                //var claimData = (from ps in _db.ProviderSubscriptions
                                //                 join pt in _db.PlanTypes on ps.PlanTypeId equals pt.PlanTypeId
                                //                 where ps.ProviderId == matchData.LPartyId
                                //                 select ps).FirstOrDefault();
                                //if (claimData != null)
                                //{
                                //    isClaimed = true;
                                //    claimDate = claimData.CreatedDate;
                                //}
                                #endregion

                                try
                                {
                                    if (!string.IsNullOrEmpty(matchData.UntilDate.ToString()) && matchData.UntilDate < DateTime.Now)
                                    {
                                        isExpired = true;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogFile.AddException("CompareRepository GetCompareData isExpired", ex.Message + " Value- UntilDate: " + matchData.UntilDate.ToString());
                                }

                                var pzip = SplitZip(matchData.LpZip);
                                var mzip = SplitZip(matchData.LmZip);
                                var legacyData = new LegacyDataModel
                                {
                                    LPartyId = matchData.LPartyId,
                                    LName = !string.IsNullOrEmpty(matchData.LName) ? matchData.LName : "",
                                    LpAddress = !string.IsNullOrEmpty(matchData.LpAddress) ? matchData.LpAddress : "",
                                    LpCity = !string.IsNullOrEmpty(matchData.LpCity) ? matchData.LpCity : "",
                                    LpState = !string.IsNullOrEmpty(matchData.LpState) ? matchData.LpState : "",
                                    LpZip = !string.IsNullOrEmpty(pzip) ? pzip : "",
                                    LpCounty = !string.IsNullOrEmpty(matchData.LpCounty) ? matchData.LpCounty : "",
                                    LmAddress = !string.IsNullOrEmpty(matchData.LmAddress) ? matchData.LmAddress : "",
                                    LmCity = !string.IsNullOrEmpty(matchData.LmCity) ? matchData.LmCity : "",
                                    LmState = !string.IsNullOrEmpty(matchData.LmState) ? matchData.LmState : "",
                                    LmZip = !string.IsNullOrEmpty(mzip) ? mzip : "",
                                    LmCounty = !string.IsNullOrEmpty(matchData.LmCounty) ? matchData.LmCounty : "",
                                    LPhone = !string.IsNullOrEmpty(matchData.LPhone) ? matchData.LPhone : "",
                                    LCategory = !string.IsNullOrEmpty(matchData.LCategory) ? matchData.LCategory : "",
                                    LEmail = !string.IsNullOrEmpty(matchData.LEmail) ? matchData.LEmail : "",
                                    LFax = !string.IsNullOrEmpty(matchData.Fax) ? matchData.Fax : "",
                                    IsClaimed = !string.IsNullOrEmpty(matchData.ClaimedStatus),
                                    ClaimDate = claimDate,
                                    IsExpired = isExpired,
                                    LicenseId = matchData.LicenseId.ToString(),
                                    LicenseNumber = !string.IsNullOrEmpty(matchData.LicenseNumber) ? matchData.LicenseNumber : "",
                                    Issuer = !string.IsNullOrEmpty(matchData.Issuer) ? matchData.Issuer : ""
                                };

                                #region Add Questions
                                //if (stageData.StageQuestionsList != null && stageData.StageQuestionsList.Any())
                                //{
                                //    var lQuestions = new List<LegacyQuestions>();
                                //    foreach (var item in stageData.StageQuestionsList)
                                //    {
                                //        var lQue = new LegacyQuestions { Question = item.Question, QuestionId = item.QuestionId, Answer = "" };
                                //        var queId = item.QuestionId;
                                //        var lDataQue = (from pp in _db.ProviderProfiles
                                //                        join ppp in _db.ProviderProfileProperties on pp.ProviderProfileId equals ppp.ProviderProfileId
                                //                        join q in _db.Questions on ppp.QuestionId equals q.QuestionId
                                //                        where pp.ProviderId == matchData.LPartyId && ppp.QuestionId == queId
                                //                        select new { ppp.PropertyBool, ppp.PropertyInt, ppp.PropertyDateTime, ppp.PropertyDecimal, ppp.PropertyLongText, ppp.PropertyMultiOption, ppp.PropertyShortText }).FirstOrDefault();
                                //        if (lDataQue != null)
                                //        {
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyBool.ToString()))
                                //                lQue.Answer = lDataQue.PropertyBool.ToString();
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyInt.ToString()))
                                //                lQue.Answer = lDataQue.PropertyInt.ToString();
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyDateTime.ToString()))
                                //                lQue.Answer = lDataQue.PropertyDateTime.ToString();
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyDecimal.ToString()))
                                //                lQue.Answer = lDataQue.PropertyDecimal.ToString();
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyLongText))
                                //                lQue.Answer = lDataQue.PropertyLongText;
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyMultiOption))
                                //                lQue.Answer = lDataQue.PropertyMultiOption;
                                //            if (!string.IsNullOrEmpty(lDataQue.PropertyShortText))
                                //                lQue.Answer = lDataQue.PropertyShortText;
                                //        }
                                //        lQuestions.Add(lQue);
                                //    }
                                //    legacyData.LegacyQuestionsList = lQuestions;
                                //}
                                #endregion

                                legacyList.Add(legacyData);
                            }
                        }
                    }
                    cmpData.LegacyDataList = legacyList;
                    #endregion

                    #region Hash Details
                    var partyHashDetails = _db.ImporterProviders.FirstOrDefault(m => m.ImporterProviderId == partyId && m.ProviderHashId != null && m.ProviderHashId != "");
                    if (partyHashDetails != null)
                    {
                        var hashId = partyHashDetails.ProviderHashId;
                        var matchingHashIdData = _db.ImporterProviders.Where(m => m.ImporterProviderId != partyId && m.ProviderHashId == hashId).ToList();
                        if (matchingHashIdData.Any())
                        {
                            cmpData.HashId = hashId;
                            var hashProvidersList = new List<ImporterHashDetails>();
                            foreach (var matchItem in matchingHashIdData)
                            {
                                var impId = matchItem.ImporterProviderId;
                                var hasProvider = new ImporterHashDetails
                                {
                                    ImporterHashId = matchItem.ProviderHashId,
                                    DBAName = matchItem.DBAName,
                                    ImporterProviderId = matchItem.ImporterProviderId
                                };
                                var stages = new List<ImporterStageDetails>();
                                var stageDetails = _db.Tbl_ImporterProviderAction.Where(m => m.ImporterProviderId == impId).ToList();
                                if (stageDetails.Any())
                                {
                                    foreach (var stageItem in stageDetails)
                                    {
                                        var stageId = stageItem.StageId;
                                        var stage = new ImporterStageDetails
                                        {
                                            Action = stageItem.Action,
                                            ActionDate = stageItem.ActionDate,
                                            Comment = !string.IsNullOrEmpty(stageItem.Comment) ? stageItem.Comment : "",
                                            StageId = stageItem.StageId,
                                            StageName = stageItem.StageName
                                        };
                                        var logList = new List<ImporterStageLogDetails>();
                                        var logDetails = _db.Tbl_ImporterProviderActionLog.Where(m => m.ImporterProviderId == impId && m.StageId == stageId).ToList();
                                        if (logDetails.Any())
                                        {
                                            foreach (var logItem in logDetails)
                                            {
                                                var log = new ImporterStageLogDetails
                                                {
                                                    StageId = logItem.StageId,
                                                    FieldName = logItem.FieldName.Replace("PhysicalAddress", "Physical Address").Replace("PhysicalCity", "Physical City").Replace("PhysicalState", "Physical State").Replace("PhysicalCounty", "Physical County").Replace("PhysicalZip", "Physical Zip").Replace("MailingAddress", "Mailing Address").Replace("MailingCity", "Mailing City").Replace("MailingState", "Mailing State").Replace("MailingCounty", "Mailing County").Replace("MailingZip", "Mailing Zip").Replace("PAddress", "Physical Address").Replace("PCounty", "Physical County").Replace("PCity", "Physical City").Replace("PState", "Physical State").Replace("PZip", "Physical Zip").Replace("MAddress", "Mailing Address").Replace("MCity", "Mailing City").Replace("MState", "Mailing State").Replace("MZip", "Mailing Zip").Replace("MCounty", "Mailing County"),
                                                    NewValue = !string.IsNullOrEmpty(logItem.NewValue) ? logItem.NewValue : "",
                                                    OldValue = !string.IsNullOrEmpty(logItem.OldValue) ? logItem.OldValue : "",
                                                    Accepted = logItem.IsAccepted,
                                                    Rejected = logItem.IsRejetcted,
                                                    Differed = logItem.IsDiffered,
                                                    Committed = logItem.IsCommitted,
                                                    ActionDate = logItem.ActionDate
                                                };
                                                logList.Add(log);
                                            }
                                            stage.LogDetails = logList;
                                        }
                                        stages.Add(stage);
                                    }

                                }
                                hasProvider.ImporterStageDetails = stages;
                                hashProvidersList.Add(hasProvider);
                            }
                            if (hashProvidersList.Any())
                            {
                                cmpData.MatchedHashProviders = hashProvidersList;
                            }
                        }
                    }
                    #endregion
                    return cmpData;
                }
                return null;
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository GetCompareData", ex.Message + ", InnerException: " + ex.InnerException + ", StakeTrace: " + ex.StackTrace);
                return null;
            }
        }
        #endregion

        #region Get Review Report List
        public IEnumerable<ReviewRportModel> GetReviewReportList(int? userId, int? fileId)
        {
            try
            {
                userId = GetCompanyUserId(userId);
                try
                {
                    if (fileId != null && fileId != 0)
                    {
                        var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                        if (reviewData != null)
                        {
                            if (reviewData.RecordCount <= 2000)
                            {
                                _db.UpdateReviewReportList(fileId, userId);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("CompareRepository GetReviewReportList UpdateReviewReportList", ex.Message);
                }

                try
                {
                    var mData = _db.Tbl_MsFiles.FirstOrDefault(p => p.IsCommitted == true && p.FileId == fileId && p.IsCompleted == false);
                    if (mData != null)
                    {
                        var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                        if (reviewData != null)
                        {
                            reviewData.IsInMelissaProcess = true;
                            _db.Entry(reviewData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("Compare CommitAllMs", ex.Message);
                }

                //var data = _db.Tbl_ReviewReportList.Where(m => m.UserId == userId).OrderByDescending(p => p.LastModifiedOn).ToList();
                var data = (from r in _db.Tbl_ReviewReportList
                            join ifud in _db.ImportFileUploadDtls on r.FileId equals ifud.FileId
                            join ifu in _db.ImportFileUploads on ifud.FileImportId equals ifu.FileImportId
                            where ifu.UserId == userId
                            orderby ifu.UploadDate descending
                            select r).ToList();

                return data.Select(item => new ReviewRportModel
                {
                    Source = item.MapFacilityType,
                    RecordCount = item.RecordCount,
                    IdentityReviewCount = item.IdentityReviewCount,
                    DataFieldCount = item.DataFieldCount,
                    MembershipCount = item.MembershipCount,
                    InUse = item.InUse,
                    Escalate = item.Escalate,
                    CategoryName = item.MapFacilityType.Replace("'", ""),
                    StateName = item.State,
                    FileType = item.FileType,
                    FileId = Convert.ToInt32(item.FileId),
                    FileName = item.FileName,
                    CommitCount = item.CommitCount,
                    MembershipCommitCount = item.MemberShipCommitCount,
                    IsInMelissaProcess = !string.IsNullOrEmpty(item.IsInMelissaProcess.ToString()) ? Convert.ToBoolean(item.IsInMelissaProcess).ToString().Replace("False", "Ready").Replace("True", "In Process") : "Ready",
                    InProgress = _db.ImporterProviders.Where(e => e.FileId == item.FileId && e.IsProcessing == true).Count()
                }).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetReviewReportList", e.Message);
                return null;
            }
        }
        #endregion

        #region Get Summarize Review Report List
        public IEnumerable<SummarizedReviewRportModel> GetSummarizeReviewReportList(DateTime? uploadDateTime, int? uId)
        {
            try
            {
                var data = _db.SummarizedReviewReport(uId, uploadDateTime).ToList();
                return data.Select(item => new SummarizedReviewRportModel
                {
                    Source = item.FileName,
                    RecordCount = item.TotalRecord,
                    FileId = item.FileId,
                    NewCount = item.New,
                    NoteCount = item.Note,
                    RejectCount = item.Reject,
                    UpdateCount = item.Update,
                    UploadedDateTime = item.UploadDate,
                    NochangeCount = item.NoChange,
                    WaitingCount = item.Waiting,
                    CategoryName = item.MapFacilityType,
                    StateName = item.State
                }).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetReviewReportList", e.Message);
                return null;
            }
        }
        #endregion

        #region Get Summarize Detail Review Report list
        public IEnumerable<StageDataModel> GetSummarizedDetailDataList(string searchfilter, string sortCol, string sortOrder, int userId, int fileId, int type)
        {
            try
            {
                userId = GetCompanyUserId(userId);
                var data = _db.SummarizedReviewRecordList(userId, fileId, type).ToList();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                {
                    data = data.Where(e => (!String.IsNullOrEmpty(e.Name) && e.Name.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.PartyId.ToString(CultureInfo.InvariantCulture)) && e.PartyId.ToString(CultureInfo.InvariantCulture).ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.SpAddress) && e.SpAddress.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.SpCity) && e.SpCity.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.SpState) && e.SpState.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.SpZip) && e.SpZip.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.Phone) && e.Phone.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                }
                #endregion

                #region Sorting Acs/Desc
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        data = data.OrderBy(e => e.PartyId).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        data = data.OrderByDescending(e => e.PartyId).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        data = data.OrderBy(e => e.Name).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        data = data.OrderByDescending(e => e.Name).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        data = data.OrderBy(e => e.SpAddress).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        data = data.OrderByDescending(e => e.SpAddress).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        data = data.OrderBy(e => e.SpCity).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        data = data.OrderByDescending(e => e.SpCity).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "4")
                    {
                        data = data.OrderBy(e => e.SpState).ToList();
                    }
                }
                else
                {
                    if (sortCol == "4")
                    {
                        data = data.OrderByDescending(e => e.SpState).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "5")
                    {
                        data = data.OrderBy(e => e.SpZip).ToList();
                    }
                }
                else
                {
                    if (sortCol == "5")
                    {
                        data = data.OrderByDescending(e => e.SpZip).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "6")
                    {
                        data = data.OrderBy(e => e.Phone).ToList();
                    }
                }
                else
                {
                    if (sortCol == "6")
                    {
                        data = data.OrderByDescending(e => e.Phone).ToList();
                    }
                }
                #endregion

                return data.Select(item => new StageDataModel
                {
                    PartyId = item.PartyId,
                    Name = item.Name,
                    SpAddress = item.SpAddress,
                    SpCity = item.SpCity,
                    SpState = item.SpState,
                    SpZip = item.SpZip,
                    SmAddress = item.SmAddress,
                    SmCity = item.SmCity,
                    SmState = item.SmState,
                    SmZip = item.SmZip,
                    Phone = item.Phone,
                    Fax = item.Fax,
                    IsEscalate = item.IsEscasalte,
                    IsNew = item.IsNew,
                    IsDuplicate = item.IsDuplicate,
                    IsRejected = item.IsRejected
                }).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetSummarizedDetailDataList", e.Message);
                return null;
            }
        }
        #endregion

        public CompareModel Summarized_GetCompareData(int partyId, int userId, string CategoryName, string StateName)
        {
            try
            {
                var cmpData = new CompareModel();
                var stageList = new List<StageDataModel>();
                var legacyList = new List<LegacyDataModel>();
                var isClaimed = false;
                var claimDate = DateTime.Now;
                var data = _db.GetStagingDataById(partyId).FirstOrDefault();
                userId = GetCompanyUserId(userId);
                if (data != null)
                {
                    var szip = SplitZip(data.SpZip);
                    var smzip = SplitZip(data.SmZip);

                    var ImporterReviews = _db.ImporterReviews.Where(ir => ir.ImporterProviderId == data.PartyId).FirstOrDefault();
                    if (data.ApprovedFlag)
                    {
                        #region Legacy Data

                        var lData = _db.GetLegacyDataByName(data.Name, userId, CategoryName, StateName).ToList();
                        if (lData.Any())
                        {
                            var compareRuleData = _db.ImportUserCompareRules.FirstOrDefault(u => u.UserId == userId);

                            if (compareRuleData != null)
                            {
                                if (compareRuleData.WsAll)
                                {
                                    lData = lData.Where(a => a.LName.TrimStart(' ').TrimEnd(' ').Trim() == data.Name.TrimStart(' ').TrimEnd(' ').Trim()).ToList();
                                }
                                else if (compareRuleData.WsLeading)
                                {
                                    lData = lData.Where(a => a.LName.TrimStart(' ') == data.Name.TrimStart(' ')).ToList();
                                }
                                else if (compareRuleData.WsTrailing)
                                {
                                    lData = lData.Where(a => a.LName.TrimEnd(' ') == data.Name.TrimEnd(' ')).ToList();
                                }

                                if (compareRuleData.AllBlankLines || compareRuleData.IgnoreLinebreakStyles)
                                {
                                    lData = lData.Where(a => a.LName.Replace(Environment.NewLine, "").Trim() == data.Name.Replace(Environment.NewLine, "").Trim()).ToList();
                                }
                            }

                            var matchData = lData.FirstOrDefault();
                            if (matchData != null)
                            {
                                #region Claimed Status
                                //var claimData = _db.ProviderClaimCarts.Where(p => p.ProviderId == matchData.LPartyId).OrderByDescending(c => c.CreatedDate).FirstOrDefault();
                                var claimData = (from ps in _db.ProviderSubscriptions
                                                 join pt in _db.PlanTypes on ps.PlanTypeId equals pt.PlanTypeId
                                                 where ps.ProviderId == matchData.LPartyId
                                                 select ps).FirstOrDefault();
                                if (claimData != null)
                                {
                                    isClaimed = true;
                                    claimDate = claimData.CreatedDate;
                                }
                                isClaimed = IsClaimed(matchData.LPartyId);
                                #endregion

                                var pzip = SplitZip(matchData.LpZip);
                                var mzip = SplitZip(matchData.LmZip);
                                var legacyData = new LegacyDataModel
                                {
                                    LPartyId = matchData.LPartyId,
                                    LName = !string.IsNullOrEmpty(matchData.LName) ? matchData.LName : "",
                                    LpAddress = !string.IsNullOrEmpty(matchData.LpAddress) ? matchData.LpAddress : "",
                                    LpCity = !string.IsNullOrEmpty(matchData.LpCity) ? matchData.LpCity : "",
                                    LpState = !string.IsNullOrEmpty(matchData.LpState) ? matchData.LpState : "",
                                    LpZip = !string.IsNullOrEmpty(pzip) ? pzip : "",
                                    LmAddress = !string.IsNullOrEmpty(matchData.LmAddress) ? matchData.LmAddress : "",
                                    LmCity = !string.IsNullOrEmpty(matchData.LmCity) ? matchData.LmCity : "",
                                    LmState = !string.IsNullOrEmpty(matchData.LmState) ? matchData.LmState : "",
                                    LmZip = !string.IsNullOrEmpty(mzip) ? mzip : "",
                                    LPhone = !string.IsNullOrEmpty(matchData.LPhone) ? matchData.LPhone : "",
                                    LCategory = !string.IsNullOrEmpty(matchData.LCategory) ? matchData.LCategory : "",
                                    LEmail = !string.IsNullOrEmpty(matchData.LEmail) ? matchData.LEmail : "",
                                    LFax = !string.IsNullOrEmpty(matchData.Fax) ? matchData.Fax : "",
                                    IsClaimed = isClaimed,
                                    ClaimDate = claimDate
                                };
                                legacyList.Add(legacyData);
                            }

                            cmpData.LegacyDataList = legacyList;
                        }
                        #endregion
                    }
                    else
                    {
                        #region Staging Data
                        var stageData = new StageDataModel
                        {
                            PartyId = data.PartyId,
                            Name = data.Name,
                            SpAddress = !string.IsNullOrEmpty(data.SpAddress) ? data.SpAddress : "",
                            SpCity = !string.IsNullOrEmpty(data.SpCity) ? data.SpCity : "",
                            SpState = !string.IsNullOrEmpty(data.SpState) ? data.SpState : "",
                            SpZip = !string.IsNullOrEmpty(szip) ? szip : "",
                            SmAddress = !string.IsNullOrEmpty(data.SmAddress) ? data.SmAddress : "",
                            SmCity = !string.IsNullOrEmpty(data.SmCity) ? data.SmCity : "",
                            SmState = !string.IsNullOrEmpty(data.SmState) ? data.SmState : "",
                            SmZip = !string.IsNullOrEmpty(smzip) ? smzip : "",
                            Phone = !string.IsNullOrEmpty(data.Phone) ? data.Phone : "",
                            Email = !string.IsNullOrEmpty(data.Email) ? data.Email : "",
                            Category = !string.IsNullOrEmpty(data.Category) ? data.Category : "",
                            LicenseNumber = !string.IsNullOrEmpty(data.LicenseNumber) ? data.LicenseNumber : "",
                            FacilityId = !string.IsNullOrEmpty(data.FacilityId) ? data.FacilityId : "",
                            IsEscalate = data.IsEscasalte,
                            Comment = ImporterReviews != null ? ImporterReviews.Comment : ""
                        };
                        stageList.Add(stageData);
                        cmpData.StageDataList = stageList;
                        #endregion
                    }
                    return cmpData;
                }
                return null;
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository Summarized_GetCompareData", ex.Message);
                return null;
            }
        }

        #region EscalateData
        public bool SetEscalation(int importerProviderId, int userId)
        {
            var isEscalate = false;
            try
            {
                #region Save Escalation Log
                var importerActionModel = new Tbl_ImporterProviderAction
                {
                    ImporterProviderId = importerProviderId,
                    StageId = 1,
                    StageName = "Identity Review",
                    Action = "Escalate",
                    ActionBy = userId,
                    ActionDate = DateTime.Now
                };
                _db.Tbl_ImporterProviderAction.Add(importerActionModel);
                _db.SaveChanges();
                #endregion

                var providerData = _db.ImporterProviders.Find(importerProviderId);
                if (providerData != null)
                {
                    providerData.IsEscasalte = true;
                    _db.Entry(providerData).CurrentValues.SetValues(providerData);
                    _db.SaveChanges();
                    isEscalate = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SetEscalation", ex.Message);
                return isEscalate;
            }
            return isEscalate;
        }
        #endregion

        public string SplitZip(string postalCode)
        {
            var zip = postalCode;
            try
            {
                if (postalCode.Contains('-'))
                {
                    zip = postalCode.Split('-')[0];
                }
            }
            catch
            {
                zip = postalCode;
            }
            return zip;
        }

        #region Save Feed Action
        public bool SaveFeed(FeedData feedData, out int updateCount)
        {
            try
            {
                var importProviderId = feedData.ImporterProviderId;
                updateCount = 0;
                if (feedData.ActionId == (int)FeedAction.Commit)
                {
                    #region Update Merge
                    #region Provider Name
                    if (feedData.SName != null && feedData.EName != null && feedData.LName != null && (feedData.LName.Replace(",", "").Replace(".", "").ToLower().Trim() != feedData.EName.Replace(",", "").Replace(".", "").ToLower().Trim() || feedData.SName.Replace(",", "").Replace(".", "").ToLower().Trim() != feedData.EName.Replace(",", "").Replace(".", "").ToLower().Trim()))
                    {
                        var providerData = _db.ImporterProviders.FirstOrDefault(m => m.ImporterProviderId == importProviderId);
                        if (providerData != null)
                        {
                            providerData.DBAName = feedData.EName;
                            providerData.ModifiedBy = feedData.UserId;
                            providerData.ModifiedDate = DateTime.Now;
                            providerData.UpdateFlag = true;
                            _db.Entry(providerData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SName,
                            UpdatedMerColValues = feedData.EName,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "DBAName"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add DBAName Log
                        if (feedData.SName != feedData.EName)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "DBAName");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EName;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "DBAName",
                                    OldValue = feedData.SName,
                                    NewValue = feedData.EName,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Physical Address
                    var isPAddress = false;
                    if (feedData.SPhysicalAddress != null && feedData.EPhysicalAddress != null && feedData.LPhysicalAddress != null && (feedData.LPhysicalAddress.ToLower().Trim() != feedData.EPhysicalAddress.ToLower().Trim() || feedData.SPhysicalAddress.ToLower().Trim() != feedData.EPhysicalAddress.ToLower().Trim()))
                    {
                        isPAddress = true;
                    }
                    else if (feedData.SPhysicalAddress == null && feedData.EPhysicalAddress != null)
                    {
                        if (feedData.LPhysicalAddress != null && feedData.LPhysicalAddress.ToLower().Trim() != feedData.EPhysicalAddress.ToLower().Trim())
                        {
                            isPAddress = true;
                        }
                        else if (feedData.SPhysicalAddress == null && feedData.LPhysicalAddress == null && feedData.EPhysicalAddress != null)
                        {
                            isPAddress = true;
                        }
                    }
                    else if (feedData.SPhysicalAddress != null && feedData.EPhysicalAddress != null && feedData.LPhysicalAddress == null)
                    {
                        isPAddress = true;
                    }
                    if (isPAddress)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                        if (providerAddressData != null)
                        {
                            providerAddressData.Address1 = feedData.EPhysicalAddress;
                            providerAddressData.Address2 = "";
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        else
                        {
                            var address = new ImporterProviderAddress
                            {
                                ImporterProviderId = feedData.ImporterProviderId,
                                AddressTypeId = 1,
                                Address1 = feedData.EPhysicalAddress,
                                Address2 = "",
                                CreatedBy = feedData.UserId,
                                CreatedDate = DateTime.Now
                            };
                            _db.ImporterProviderAddresses.Add(address);
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SPhysicalAddress,
                            UpdatedMerColValues = feedData.EPhysicalAddress,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "PhysicalAddress"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add PhysicalAddress Log
                        if (feedData.SPhysicalAddress != feedData.EPhysicalAddress)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "PhysicalAddress");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EPhysicalAddress;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "PhysicalAddress",
                                    OldValue = feedData.SPhysicalAddress,
                                    NewValue = feedData.EPhysicalAddress,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Physical Address City
                    var isPcity = false;
                    if (feedData.SPhysicalCity != null && feedData.EPhysicalCity != null && feedData.LPhysicalCity != null && (feedData.LPhysicalCity.ToLower().Trim() != feedData.EPhysicalCity.ToLower().Trim() || feedData.SPhysicalCity.ToLower().Trim() != feedData.EPhysicalCity.ToLower().Trim()))
                    {
                        isPcity = true;
                    }
                    else if (feedData.SPhysicalCity == null && feedData.EPhysicalCity != null)
                    {
                        if (feedData.LPhysicalCity != null && feedData.LPhysicalCity.ToLower().Trim() != feedData.EPhysicalCity.ToLower().Trim())
                        {
                            isPcity = true;
                        }
                        else if (feedData.SPhysicalCity == null && feedData.LPhysicalCity == null && feedData.EPhysicalCity != null)
                        {
                            isPcity = true;
                        }
                    }
                    else if (feedData.SPhysicalCity != null && feedData.EPhysicalCity != null && feedData.LPhysicalCity == null)
                    {
                        isPcity = true;
                    }

                    if (isPcity)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                        if (providerAddressData != null)
                        {
                            providerAddressData.City = feedData.EPhysicalCity;
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SPhysicalCity,
                            UpdatedMerColValues = feedData.EPhysicalCity,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "PhysicalCity"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Physical City Log
                        if (feedData.SPhysicalCity != feedData.EPhysicalCity)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "PhysicalCity");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EPhysicalCity;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "PhysicalCity",
                                    OldValue = feedData.SPhysicalCity,
                                    NewValue = feedData.EPhysicalCity,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Physical Address State
                    var isPstate = false;
                    if (feedData.SPhysicalState != null && feedData.EPhysicalState != null && feedData.LPhysicalState != null && (feedData.LPhysicalState.ToLower().Trim() != feedData.EPhysicalState.ToLower().Trim() || feedData.SPhysicalState.ToLower().Trim() != feedData.EPhysicalState.ToLower().Trim()))
                    {
                        isPstate = true;
                    }
                    else if (feedData.SPhysicalState == null && feedData.EPhysicalState != null)
                    {
                        if (feedData.LPhysicalState != null && feedData.LPhysicalState.ToLower().Trim() != feedData.EPhysicalState.ToLower().Trim())
                        {
                            isPstate = true;
                        }
                        else if (feedData.SPhysicalState == null && feedData.LPhysicalState == null && feedData.EPhysicalState != null)
                        {
                            isPstate = true;
                        }
                    }
                    else if (feedData.SPhysicalState != null && feedData.EPhysicalState != null && feedData.LPhysicalState == null)
                    {
                        isPstate = true;
                    }
                    if (isPstate)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                        if (providerAddressData != null)
                        {
                            providerAddressData.State = feedData.EPhysicalState;
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SPhysicalState,
                            UpdatedMerColValues = feedData.EPhysicalState,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "PhysicalState"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Physical State Log
                        if (feedData.SPhysicalState != feedData.EPhysicalState)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "PhysicalState");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EPhysicalState;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "PhysicalState",
                                    OldValue = feedData.SPhysicalState,
                                    NewValue = feedData.EPhysicalState,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Physical Address Zip
                    var isZip = false;
                    if (feedData.SPhysicalZip != null && feedData.EPhysicalZip != null && feedData.LPhysicalZip != null && (SplitZip(feedData.LPhysicalZip.ToLower().Trim()) != feedData.EPhysicalZip.ToLower().Trim() || feedData.SPhysicalZip.ToLower().Trim() != feedData.EPhysicalZip.ToLower().Trim()))
                    {
                        isZip = true;
                    }
                    else if (feedData.SPhysicalZip == null && feedData.EPhysicalZip != null)
                    {
                        if (feedData.LPhysicalZip != null && (SplitZip(feedData.LPhysicalZip.ToLower().Trim()) != feedData.EPhysicalZip.ToLower().Trim()))
                        {
                            isZip = true;
                        }
                        else if (feedData.SPhysicalZip == null && feedData.LPhysicalZip == null && feedData.EPhysicalZip != null)
                        {
                            isZip = true;
                        }
                    }
                    else if (feedData.SPhysicalZip != null && feedData.EPhysicalZip != null && feedData.LPhysicalZip == null)
                    {
                        isZip = true;
                    }
                    if (isZip)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                        if (providerAddressData != null)
                        {
                            providerAddressData.PostalCode = feedData.EPhysicalZip;
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SPhysicalZip,
                            UpdatedMerColValues = feedData.EPhysicalZip,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "PhysicalZip"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Physical Zip Log
                        if (feedData.SPhysicalZip != feedData.EPhysicalZip)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "PhysicalZip");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EPhysicalZip;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "PhysicalZip",
                                    OldValue = feedData.SPhysicalZip,
                                    NewValue = feedData.EPhysicalZip,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Physical Address County
                    //var isPCounty = false;
                    //if (feedData.SPhysicalCounty != null && feedData.EPhysicalCounty != null && feedData.LPhysicalCounty != null && (feedData.LPhysicalCounty.ToLower().Trim() != feedData.EPhysicalCounty.ToLower().Trim() || feedData.SPhysicalCounty.ToLower().Trim() != feedData.EPhysicalCounty.ToLower().Trim()))
                    //{
                    //    isPCounty = true;
                    //}
                    //else if (feedData.SPhysicalCounty == null && feedData.EPhysicalCounty != null)
                    //{
                    //    if (feedData.LPhysicalCounty != null && feedData.LPhysicalCounty.ToLower().Trim() != feedData.EPhysicalCounty.ToLower().Trim())
                    //    {
                    //        isPCounty = true;
                    //    }
                    //    else if (feedData.SPhysicalCounty == null && feedData.LPhysicalCounty == null && feedData.EPhysicalCounty != null)
                    //    {
                    //        isPCounty = true;
                    //    }
                    //}
                    //else if (feedData.SPhysicalCounty != null && feedData.EPhysicalCounty != null && feedData.LPhysicalCounty == null)
                    //{
                    //    isPCounty = true;
                    //}
                    //if (isPCounty)
                    //{
                    //    var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                    //    if (providerAddressData != null)
                    //    {
                    //        providerAddressData.County = feedData.EPhysicalCounty;
                    //        providerAddressData.ModifiedBy = feedData.UserId;
                    //        providerAddressData.ModifiedDate = DateTime.Now;
                    //        providerAddressData.UpdateFlag = true;
                    //        _db.Entry(providerAddressData).State = EntityState.Modified;
                    //        _db.SaveChanges();
                    //    }
                    //    var importNameMerge = new ImportUpdateMerge
                    //    {
                    //        ImporterProviderId = feedData.ImporterProviderId,
                    //        FileId = feedData.FileId,
                    //        TempId = feedData.FeedId,
                    //        OldColValues = feedData.SPhysicalCounty,
                    //        UpdatedMerColValues = feedData.EPhysicalCounty,
                    //        ModifiedBy = feedData.UserId,
                    //        UmDate = DateTime.Now,
                    //        UpdateMerCol = "PhysicalCounty"
                    //    };
                    //    _db.ImportUpdateMerges.Add(importNameMerge);
                    //    _db.SaveChanges();

                    //    #region Add Physical County Log
                    //    if (feedData.SPhysicalCounty != feedData.EPhysicalCounty)
                    //    {
                    //        var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "PhysicalCounty");
                    //        if (logExists != null)
                    //        {
                    //            logExists.NewValue = feedData.EPhysicalCounty;
                    //            logExists.ActionBy = feedData.UserId;
                    //            logExists.ActionDate = DateTime.Now;
                    //            _db.Entry(logExists).State = EntityState.Modified;
                    //            _db.SaveChanges();
                    //        }
                    //        else
                    //        {
                    //            var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                    //            {
                    //                ImporterProviderId = feedData.ImporterProviderId,
                    //                StageId = 1,
                    //                FieldName = "PhysicalCounty",
                    //                OldValue = feedData.SPhysicalCounty,
                    //                NewValue = feedData.EPhysicalCounty,
                    //                ActionBy = feedData.UserId,
                    //                ActionDate = DateTime.Now,
                    //                IsAccepted = false,
                    //                IsCommitted = false,
                    //                IsDiffered = false,
                    //                IsRejetcted = false
                    //            };
                    //            _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                    //            _db.SaveChanges();
                    //        }
                    //    }
                    //    #endregion

                    //    updateCount++;
                    //}
                    #endregion

                    #region Mailing Address
                    var isMaddress = false;
                    if (feedData.SMailingAddress != null && feedData.EMailingAddress != null && feedData.LMailingAddress != null && (feedData.LMailingAddress.ToLower().Trim() != feedData.EMailingAddress.ToLower().Trim() || feedData.SMailingAddress.ToLower().Trim() != feedData.EMailingAddress.ToLower().Trim()))
                    {
                        isMaddress = true;
                    }
                    else if (feedData.SMailingAddress == null && feedData.EMailingAddress != null)
                    {
                        if (feedData.LMailingAddress != null && feedData.LMailingAddress.ToLower().Trim() != feedData.EMailingAddress.ToLower().Trim())
                        {
                            isMaddress = true;
                        }
                        else if (feedData.SMailingAddress == null && feedData.LMailingAddress == null && feedData.EMailingAddress != null)
                        {
                            isMaddress = true;
                        }
                    }
                    else if (feedData.SMailingAddress != null && feedData.EMailingAddress != null && feedData.LMailingAddress == null)
                    {
                        isMaddress = true;
                    }
                    if (isMaddress)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 2);
                        if (providerAddressData != null)
                        {
                            providerAddressData.Address1 = feedData.EMailingAddress;
                            providerAddressData.Address2 = "";
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        else
                        {
                            var address = new ImporterProviderAddress
                            {
                                ImporterProviderId = feedData.ImporterProviderId,
                                AddressTypeId = 2,
                                Address1 = feedData.EMailingAddress,
                                Address2 = "",
                                CreatedBy = feedData.UserId,
                                CreatedDate = DateTime.Now
                            };
                            _db.ImporterProviderAddresses.Add(address);
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SMailingAddress,
                            UpdatedMerColValues = feedData.EMailingAddress,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "MailingAddress"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Mailing Address Log
                        if (feedData.SMailingAddress != feedData.EMailingAddress)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "MailingAddress");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EMailingAddress;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "MailingAddress",
                                    OldValue = feedData.SMailingAddress,
                                    NewValue = feedData.EMailingAddress,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Mailing Address City
                    var isMcity = false;
                    if (feedData.SMailingCity != null && feedData.EMailingCity != null && feedData.LMailingCity != null && (feedData.LMailingCity.ToLower().Trim() != feedData.EMailingCity.ToLower().Trim() || feedData.SMailingCity.ToLower().Trim() != feedData.EMailingCity.ToLower().Trim()))
                    {
                        isMcity = true;
                    }
                    else if (feedData.SMailingCity == null && feedData.EMailingCity != null)
                    {
                        if (feedData.LMailingCity != null && feedData.LMailingCity.ToLower().Trim() != feedData.EMailingCity.ToLower().Trim())
                        {
                            isMcity = true;
                        }
                        else if (feedData.SMailingCity == null && feedData.LMailingCity == null && feedData.EMailingCity != null)
                        {
                            isMcity = true;
                        }
                    }
                    else if (feedData.SMailingCity != null && feedData.EMailingCity != null && feedData.LMailingCity == null)
                    {
                        isMcity = true;
                    }

                    if (isMcity)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 2);
                        if (providerAddressData != null)
                        {
                            providerAddressData.City = feedData.EMailingCity;
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SMailingCity,
                            UpdatedMerColValues = feedData.EMailingCity,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "MailingCity"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Mailing City Log
                        if (feedData.SMailingCity != feedData.EMailingCity)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "MailingCity");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EMailingCity;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "MailingCity",
                                    OldValue = feedData.SMailingCity,
                                    NewValue = feedData.EMailingCity,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Mailing Address State
                    var isMstate = false;
                    if (feedData.SMailingState != null && feedData.EMailingState != null && feedData.LMailingState != null && (feedData.LMailingState.ToLower().Trim() != feedData.EMailingState.ToLower().Trim() || feedData.SMailingState.ToLower().Trim() != feedData.EMailingState.ToLower().Trim()))
                    {
                        isMstate = true;
                    }
                    else if (feedData.SMailingState == null && feedData.EMailingState != null)
                    {
                        if (feedData.LMailingState != null && feedData.LMailingState.ToLower().Trim() != feedData.EMailingState.ToLower().Trim())
                        {
                            isMstate = true;
                        }
                        else if (feedData.SMailingState == null && feedData.LMailingState == null && feedData.EMailingState != null)
                        {
                            isMstate = true;
                        }
                    }
                    else if (feedData.SMailingState != null && feedData.EMailingState != null && feedData.LMailingState == null)
                    {
                        isMstate = true;
                    }
                    if (isMstate)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 2);
                        if (providerAddressData != null)
                        {
                            providerAddressData.State = feedData.EMailingState;
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SMailingState,
                            UpdatedMerColValues = feedData.EMailingState,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "MailingState"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Mailing State Log
                        if (feedData.SMailingState != feedData.EMailingState)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "MailingState");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EMailingState;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "MailingState",
                                    OldValue = feedData.SMailingState,
                                    NewValue = feedData.EMailingState,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    if (feedData.SMailingState != null && feedData.EMailingState != null && feedData.LMailingState != null && (feedData.LMailingState.ToLower().Trim() != feedData.EMailingState.ToLower().Trim() || feedData.SMailingState.ToLower().Trim() != feedData.EMailingState.ToLower().Trim()))
                    {

                    }
                    #endregion

                    #region Mailing Address Zip
                    var isMzip = false;
                    if (feedData.SMailingZip != null && feedData.EMailingZip != null && feedData.LMailingZip != null && (SplitZip(feedData.LMailingZip.ToLower().Trim()) != feedData.EMailingZip.ToLower().Trim() || feedData.SMailingZip.ToLower().Trim() != feedData.EMailingZip.ToLower().Trim()))
                    {
                        isMzip = true;
                    }
                    else if (feedData.SMailingZip == null && feedData.EMailingZip != null)
                    {
                        if (feedData.LMailingZip != null && (SplitZip(feedData.LMailingZip.ToLower().Trim()) != feedData.EMailingZip.ToLower().Trim()))
                        {
                            isMzip = true;
                        }
                        else if (feedData.SMailingZip == null && feedData.LMailingZip == null && feedData.EMailingZip != null)
                        {
                            isMzip = true;
                        }
                    }
                    else if (feedData.SMailingZip != null && feedData.EMailingZip != null && feedData.LMailingZip == null)
                    {
                        isMzip = true;
                    }
                    if (isMzip)
                    {
                        var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 2);
                        if (providerAddressData != null)
                        {
                            providerAddressData.PostalCode = feedData.EMailingZip;
                            providerAddressData.ModifiedBy = feedData.UserId;
                            providerAddressData.ModifiedDate = DateTime.Now;
                            providerAddressData.UpdateFlag = true;
                            _db.Entry(providerAddressData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SMailingZip,
                            UpdatedMerColValues = feedData.EMailingZip,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "MailingZip"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Mailing Zip Log
                        if (feedData.SMailingZip != feedData.EMailingZip)
                        {
                            var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "MailingZip");
                            if (logExists != null)
                            {
                                logExists.NewValue = feedData.EMailingZip;
                                logExists.ActionBy = feedData.UserId;
                                logExists.ActionDate = DateTime.Now;
                                _db.Entry(logExists).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    StageId = 1,
                                    FieldName = "MailingZip",
                                    OldValue = feedData.SMailingZip,
                                    NewValue = feedData.EMailingZip,
                                    ActionBy = feedData.UserId,
                                    ActionDate = DateTime.Now,
                                    IsAccepted = false,
                                    IsCommitted = false,
                                    IsDiffered = false,
                                    IsRejetcted = false
                                };
                                _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                                _db.SaveChanges();
                            }
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Mailing Address County
                    //var isMCounty = false;
                    //if (feedData.SMailingCounty != null && feedData.EMailingCounty != null && feedData.LMailingCounty != null && (feedData.LMailingCounty.ToLower().Trim() != feedData.EMailingCounty.ToLower().Trim() || feedData.SMailingCounty.ToLower().Trim() != feedData.EMailingCounty.ToLower().Trim()))
                    //{
                    //    isMCounty = true;
                    //}
                    //else if (feedData.SMailingCounty == null && feedData.EMailingCounty != null)
                    //{
                    //    if (feedData.LMailingCounty != null && feedData.LMailingCounty.ToLower().Trim() != feedData.EMailingCounty.ToLower().Trim())
                    //    {
                    //        isMCounty = true;
                    //    }
                    //    else if (feedData.SMailingCounty == null && feedData.LMailingCounty == null && feedData.EMailingCounty != null)
                    //    {
                    //        isMCounty = true;
                    //    }
                    //}
                    //else if (feedData.SMailingCounty != null && feedData.EMailingCounty != null && feedData.LMailingCounty == null)
                    //{
                    //    isMCounty = true;
                    //}
                    //if (isMCounty)
                    //{
                    //    var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 2);
                    //    if (providerAddressData != null)
                    //    {
                    //        providerAddressData.County = feedData.EMailingCounty;
                    //        providerAddressData.ModifiedBy = feedData.UserId;
                    //        providerAddressData.ModifiedDate = DateTime.Now;
                    //        providerAddressData.UpdateFlag = true;
                    //        _db.Entry(providerAddressData).State = EntityState.Modified;
                    //        _db.SaveChanges();
                    //    }
                    //    var importNameMerge = new ImportUpdateMerge
                    //    {
                    //        ImporterProviderId = feedData.ImporterProviderId,
                    //        FileId = feedData.FileId,
                    //        TempId = feedData.FeedId,
                    //        OldColValues = feedData.SMailingCounty,
                    //        UpdatedMerColValues = feedData.EMailingCounty,
                    //        ModifiedBy = feedData.UserId,
                    //        UmDate = DateTime.Now,
                    //        UpdateMerCol = "MailingCounty"
                    //    };
                    //    _db.ImportUpdateMerges.Add(importNameMerge);
                    //    _db.SaveChanges();

                    //    #region Add Mailing County Log
                    //    if (feedData.SMailingCounty != feedData.EMailingCounty)
                    //    {
                    //        var logExists = _db.Tbl_ImporterProviderActionLog.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.StageId == 1 && m.FieldName == "MailingCounty");
                    //        if (logExists != null)
                    //        {
                    //            logExists.NewValue = feedData.EMailingCounty;
                    //            logExists.ActionBy = feedData.UserId;
                    //            logExists.ActionDate = DateTime.Now;
                    //            _db.Entry(logExists).State = EntityState.Modified;
                    //            _db.SaveChanges();
                    //        }
                    //        else
                    //        {
                    //            var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                    //            {
                    //                ImporterProviderId = feedData.ImporterProviderId,
                    //                StageId = 1,
                    //                FieldName = "MailingCounty",
                    //                OldValue = feedData.SMailingCounty,
                    //                NewValue = feedData.EMailingCounty,
                    //                ActionBy = feedData.UserId,
                    //                ActionDate = DateTime.Now,
                    //                IsAccepted = false,
                    //                IsCommitted = false,
                    //                IsDiffered = false,
                    //                IsRejetcted = false
                    //            };
                    //            _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                    //            _db.SaveChanges();
                    //        }
                    //    }
                    //    #endregion

                    //    updateCount++;
                    //}
                    #endregion

                    #region Phone
                    var isPhone = false;
                    if (feedData.SPhone != null && feedData.EPhone != null && feedData.LPhone != null && (feedData.LPhone.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim() != feedData.EPhone.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim() || feedData.SPhone.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim() != feedData.EPhone.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim()))
                    {
                        isPhone = true;
                    }
                    else if (feedData.SPhone == null && feedData.EPhone != null)
                    {
                        if (feedData.LPhone != null && feedData.LPhone.ToLower().Trim() != feedData.EPhone.ToLower().Trim())
                        {
                            isPhone = true;
                        }
                        else if (feedData.SPhone == null && feedData.LPhone == null && feedData.EPhone != null)
                        {
                            isPhone = true;
                        }
                    }
                    else if (feedData.SPhone != null && feedData.EPhone != null && feedData.LPhone == null)
                    {
                        isPhone = true;
                    }
                    if (isPhone)
                    {
                        var providerPhoneData = _db.ImporterProviderPhones.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.PhoneTypeId == 2);
                        if (providerPhoneData != null)
                        {
                            providerPhoneData.PhoneNumber = feedData.EPhone;
                            providerPhoneData.ModifiedBy = feedData.UserId;
                            providerPhoneData.ModifiedDate = DateTime.Now;
                            providerPhoneData.UpdateFlag = true;
                            _db.Entry(providerPhoneData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        else
                        {
                            var providerPhone = new ImporterProviderPhone
                            {
                                ImporterProviderId = feedData.ImporterProviderId,
                                PhoneTypeId = 2,
                                PhoneNumber = feedData.EPhone,
                                CreatedDate = DateTime.Now,
                                CreatedBy = feedData.UserId
                            };
                            _db.ImporterProviderPhones.Add(providerPhone);
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SPhone,
                            UpdatedMerColValues = feedData.EPhone,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "Phone"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Phone Log
                        if (feedData.SPhone != feedData.EPhone)
                        {
                            var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                            {
                                ImporterProviderId = feedData.ImporterProviderId,
                                StageId = 1,
                                FieldName = "Phone",
                                OldValue = feedData.SPhone,
                                NewValue = feedData.EPhone,
                                ActionBy = feedData.UserId,
                                ActionDate = DateTime.Now,
                                IsAccepted = false,
                                IsCommitted = false,
                                IsDiffered = false,
                                IsRejetcted = false
                            };
                            _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                            _db.SaveChanges();
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Fax
                    var isFax = false;
                    if (feedData.SFax != null && feedData.EFax != null && feedData.LFax != null && (feedData.LFax.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim() != feedData.EFax.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim() || feedData.SFax.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim() != feedData.EFax.ToLower().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim()))
                    {
                        isFax = true;
                    }
                    else if (feedData.SFax == null && feedData.EFax != null)
                    {
                        if (feedData.LFax != null && feedData.LFax.ToLower().Trim() != feedData.EFax.ToLower().Trim())
                        {
                            isZip = true;
                        }
                        else if (feedData.SFax == null && feedData.LFax == null && feedData.EFax != null)
                        {
                            isZip = true;
                        }
                    }
                    else if (feedData.SFax != null && feedData.EFax != null && feedData.LFax == null)
                    {
                        isZip = true;
                    }
                    if (isFax)
                    {
                        var providerFaxData = _db.ImporterProviderPhones.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.PhoneTypeId == 4);
                        if (providerFaxData != null)
                        {
                            providerFaxData.PhoneNumber = feedData.EFax;
                            providerFaxData.ModifiedBy = feedData.UserId;
                            providerFaxData.ModifiedDate = DateTime.Now;
                            providerFaxData.UpdateFlag = true;
                            _db.Entry(providerFaxData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        else
                        {
                            var providerPhone = new ImporterProviderPhone
                            {
                                ImporterProviderId = feedData.ImporterProviderId,
                                PhoneTypeId = 4,
                                PhoneNumber = feedData.EFax,
                                CreatedDate = DateTime.Now,
                                CreatedBy = feedData.UserId
                            };
                            _db.ImporterProviderPhones.Add(providerPhone);
                            _db.SaveChanges();
                        }
                        var importNameMerge = new ImportUpdateMerge
                        {
                            ImporterProviderId = feedData.ImporterProviderId,
                            FileId = feedData.FileId,
                            TempId = feedData.FeedId,
                            OldColValues = feedData.SFax,
                            UpdatedMerColValues = feedData.EFax,
                            ModifiedBy = feedData.UserId,
                            UmDate = DateTime.Now,
                            UpdateMerCol = "Fax"
                        };
                        _db.ImportUpdateMerges.Add(importNameMerge);
                        _db.SaveChanges();

                        #region Add Fax Log
                        if (feedData.SFax != feedData.EFax)
                        {
                            var importerProviderActionLog = new Tbl_ImporterProviderActionLog
                            {
                                ImporterProviderId = feedData.ImporterProviderId,
                                StageId = 1,
                                FieldName = "Fax",
                                OldValue = feedData.SFax,
                                NewValue = feedData.EFax,
                                ActionBy = feedData.UserId,
                                ActionDate = DateTime.Now,
                                IsAccepted = false,
                                IsCommitted = false,
                                IsDiffered = false,
                                IsRejetcted = false
                            };
                            _db.Tbl_ImporterProviderActionLog.Add(importerProviderActionLog);
                            _db.SaveChanges();
                        }
                        #endregion

                        updateCount++;
                    }
                    #endregion

                    #region Question's Answer
                    if (!string.IsNullOrEmpty(feedData.QueIdWithAnswers) && !string.IsNullOrEmpty(feedData.EQueIdWithAnswers))
                    {
                        var queAnsStr = feedData.QueIdWithAnswers.Split(new[] { "##" }, StringSplitOptions.None);
                        var eQueAnsStr = feedData.EQueIdWithAnswers.Split(new[] { "##" }, StringSplitOptions.None);
                        var queList = (from qData in queAnsStr
                                       where qData != ""
                                       select qData.Split(new[] { "$$" }, StringSplitOptions.None) into queData
                                       let queId = Convert.ToInt32(queData[0])
                                       let answer = queData[1]
                                       select new StageQuestions { QuestionId = queId, Answer = answer }).ToList();
                        var eQueList = (from qData in eQueAnsStr
                                        where qData != ""
                                        select qData.Split(new[] { "$$" }, StringSplitOptions.None) into queData
                                        let queId = Convert.ToInt32(queData[0])
                                        let answer = queData[1]
                                        select new EditedQuestions { QuestionId = queId, Answer = answer }).ToList();
                        var commonData = (from q in queList
                                          join e in eQueList on q.QuestionId equals e.QuestionId
                                          where q.Answer != e.Answer
                                          select new { q.QuestionId, q.Answer, EAnswer = e.Answer }).ToList();
                        if (commonData.Any())
                        {
                            foreach (var cItem in commonData)
                            {
                                var cQueId = cItem.QuestionId;
                                var providerQueData = _db.ImporterProviderQuestionMappings.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.QuestionId == cQueId);
                                if (providerQueData != null)
                                {
                                    providerQueData.Answer = cItem.EAnswer;
                                    providerQueData.ModifiedBy = feedData.UserId;
                                    providerQueData.ModifiedDate = DateTime.Now;
                                    providerQueData.UpdateFlag = true;
                                    _db.Entry(providerQueData).State = EntityState.Modified;
                                    _db.SaveChanges();
                                }

                                var importNameMerge = new ImportUpdateMerge
                                {
                                    ImporterProviderId = feedData.ImporterProviderId,
                                    FileId = feedData.FileId,
                                    TempId = feedData.FeedId,
                                    OldColValues = cItem.Answer,
                                    UpdatedMerColValues = cItem.EAnswer,
                                    ModifiedBy = feedData.UserId,
                                    UmDate = DateTime.Now,
                                    UpdateMerCol = "Answer",
                                    Description = cItem.QuestionId.ToString(CultureInfo.InvariantCulture)
                                };
                                _db.ImportUpdateMerges.Add(importNameMerge);
                                _db.SaveChanges();
                            }
                        }
                    }
                    #endregion


                    #region Process of LicenceDatas (18-10-2021)
                    if (!string.IsNullOrEmpty(feedData.lProviderLicence))
                    {
                        bool isProcess = false;
                        string[] lEpmtIds = feedData.lProviderLicence.Split(',');
                        foreach (var item in lEpmtIds)
                        {
                            if (Convert.ToString(feedData.EProviderLicence).Trim() == item.Trim())
                            {
                                isProcess = true;
                                break;
                            }
                        }

                        if (isProcess)
                        {
                            var LicenceData = _db.TblLicenceDatas.Where(m => m.ProviderId == feedData.LegacyProviderId && m.MembershipId == feedData.EProviderLicence).ToList();
                            if (LicenceData.Count() > 0)
                            {
                                foreach (var item in LicenceData)
                                {
                                    var dataTbl = _db.TblLicenceDatas.FirstOrDefault(m => m.Id == item.Id);
                                    if (dataTbl != null)
                                    {
                                        dataTbl.MembershipNumber = feedData.EProviderLicenceNo;
                                        _db.Entry(dataTbl).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                            }
                        }

                    }
                    #endregion

                    #region Process of update Licence in "ProviderMembership" table (20-10-2021)
                    if (!string.IsNullOrEmpty(feedData.lProviderLicence))
                    {
                        bool isProcess = false;
                        string[] lEpmtIds = feedData.lProviderLicence.Split(',');
                        foreach (var item in lEpmtIds)
                        {
                            if (Convert.ToString(feedData.EProviderLicence).Trim() == item.Trim())
                            {
                                isProcess = true;
                                break;
                            }
                        }

                        if (isProcess)
                        {
                            var MembershipData = _db.ProviderMemberships.Where(m => m.ProviderId == feedData.LegacyProviderId && m.MembershipId == feedData.EProviderLicence).ToList();
                            if (MembershipData.Count() > 0)
                            {
                                foreach (var item in MembershipData)
                                {
                                    var dataTbl = _db.ProviderMemberships.FirstOrDefault(m => m.ProviderMembershipId == item.ProviderMembershipId);
                                    if (dataTbl != null)
                                    {
                                        dataTbl.MembershipNumber = feedData.EProviderLicenceNo;
                                        dataTbl.ModifiedDate = DateTime.Now;
                                        _db.Entry(dataTbl).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                            }
                        }

                    }
                    #endregion

                    #endregion
                }
                else
                {
                    updateCount = 1;
                }

                if (updateCount == 0)
                {
                    feedData.ActionId = (int)FeedAction.CommitToLegacy;
                }
                _db.SpFeedAction(feedData.ImporterProviderId, feedData.FeedId, feedData.ActionId, feedData.UserId, feedData.Comment, feedData.LegacyProviderId);
                _db.SaveChanges();

                if (updateCount == 0)
                {
                    #region Ms Profile
                    var fileUploadDtl = _db.ImportFileUploadDtls.FirstOrDefault(p => p.FileId == feedData.FileId);
                    if (fileUploadDtl != null && fileUploadDtl.IsMsFile && !string.IsNullOrEmpty(feedData.LegacyProviderId))
                    {
                        _db.Ms_UpdateMembershipAndProfile(feedData.FileId, feedData.UserId, feedData.LegacyProviderId);
                    }
                    #endregion
                }
                return true;
            }
            catch (Exception ex)
            {
                updateCount = 0;
                LogFile.AddException("CompareRepository SaveFeed ", ex.Message);
                return false;
            }
        }
        #endregion

        public int GetCompanyUserId(int? userId)
        {
            int uid = 0;
            try
            {
                var adminUserData = _dbTheme.Tbl_AdminPanelUserMaster.Find(userId);
                if (adminUserData != null)
                {
                    if (adminUserData.ImporterUserId != null)
                    {
                        if (adminUserData.CreatedBy != null)
                        {
                            uid = (int)adminUserData.CreatedBy;
                        }
                    }
                }
            }
            catch { }

            if (uid == 0)
            {
                uid = (int)userId;
            }
            return uid;
        }

        public List<SearchedLegacyDataModel> GetSearchedList(SearchFeed model)
        {
            var searchedData = new List<SearchedLegacyDataModel>();
            try
            {
                var db = new CareLikeDbEntities();
                var dbcontextadapter = (IObjectContextAdapter)db;
                dbcontextadapter.ObjectContext.CommandTimeout = 180;
                var data = db.GetLegacyDataBySearch(model.SearchProviderName, model.SearchProviderId, model.SearchAddress, model.SearchCity, model.SearchState, model.SearchCounty, model.SearchZip, model.SearchPhone, model.SearchFax, model.SearchEmail, model.SearchWebsite, model.SearchLicenceId, model.SearchLicenceNumber).ToList();
                if (data.Any())
                {
                    foreach (var item in data)
                    {
                        var pzip = SplitZip(item.LpZip);
                        var mzip = SplitZip(item.LmZip);
                        bool isExpired = false;
                        try
                        {
                            if (!string.IsNullOrEmpty(item.UntilDate.ToString()) && item.UntilDate < DateTime.Now)
                            {
                                isExpired = true;
                            }
                        }
                        catch { }
                        var searchData = new SearchedLegacyDataModel
                        {
                            PartyId = item.LPartyId,
                            Name = !string.IsNullOrEmpty(item.LName) ? item.LName : "",
                            PAddress = !string.IsNullOrEmpty(item.LpAddress) ? item.LpAddress : "",
                            PCity = !string.IsNullOrEmpty(item.LpCity) ? item.LpCity : "",
                            PState = !string.IsNullOrEmpty(item.LpState) ? item.LpState : "",
                            PZip = !string.IsNullOrEmpty(pzip) ? pzip : "",
                            PCounty = !string.IsNullOrEmpty(item.LpCounty) ? item.LpCounty : "",
                            MAddress = !string.IsNullOrEmpty(item.LmAddress) ? item.LmAddress : "",
                            MCity = !string.IsNullOrEmpty(item.LmCity) ? item.LmCity : "",
                            MState = !string.IsNullOrEmpty(item.LmState) ? item.LmState : "",
                            MZip = !string.IsNullOrEmpty(mzip) ? mzip : "",
                            MCounty = !string.IsNullOrEmpty(item.LmCounty) ? item.LmCounty : "",
                            Phone = !string.IsNullOrEmpty(item.LPhone) ? item.LPhone : "",
                            Category = !string.IsNullOrEmpty(item.LCategory) ? item.LCategory : "",
                            Email = !string.IsNullOrEmpty(item.LEmail) ? item.LEmail : "",
                            LicenceId = !string.IsNullOrEmpty(item.LicenceId.ToString()) ? item.LicenceId.ToString() : "",
                            LicenceNumber = !string.IsNullOrEmpty(item.LicenceNumber) ? item.LicenceNumber : "",
                            Issuer = !string.IsNullOrEmpty(item.Issuer) ? item.Issuer : "",
                            ExpiredDate = !string.IsNullOrEmpty(item.UntilDate.ToString()) ? Convert.ToDateTime(item.UntilDate) : (DateTime?)null,
                            IsExpired = isExpired
                        };
                        searchedData.Add(searchData);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository GetSearchedList ", ex.Message);
            }
            return searchedData;
        }

        #region DataFields
        public List<ProviderDataField> GetDataFieldProviders(int UserId, int FileId, bool IsEscalated)
        {
            List<ProviderDataField> _result = new List<ProviderDataField>();
            try
            {
                var data = new List<GetProviderListForDataFields_Result>();
                if (IsEscalated)
                {
                    var escData = _db.GetProviderListForEscalatedData(UserId, FileId).ToList();
                    if (escData.Any())
                    {
                        foreach (var escItem in escData)
                        {
                            var escModel = new GetProviderListForDataFields_Result
                            {
                                ProviderId = escItem.ProviderId,
                                Address = escItem.Address,
                                DBAName = escItem.DBAName,
                                Phone = escItem.Phone,
                                ProfileCount = escItem.ProfileCount,
                                Profiles = escItem.Profiles,
                                IsDataFieldEscasalte = escItem.IsDataFieldEscasalte,
                                Reviewed = escItem.Reviewed ?? 0,
                                IsEscasalte = escItem.IsEscasalte,
                                RejectFlag = escItem.RejectFlag,
                                NewFlag = escItem.NewFlag,
                                UpdateFlag = escItem.UpdateFlag
                            };
                            data.Add(escModel);
                        }
                    }
                }
                else
                {
                    data = _db.GetProviderListForDataFields(UserId, FileId).OrderBy(m => m.ProviderId).ToList();
                }

                if (data.Any())
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        var dataField = new ProviderDataField
                        {
                            ProviderId = data[i].ProviderId,
                            Address = data[i].Address,
                            DBAName = data[i].DBAName,
                            Phone = data[i].Phone,
                            ProfileCount = data[i].ProfileCount,
                            Profiles = data[i].Profiles,
                            IsEscalate = data[i].IsDataFieldEscasalte,
                            Reviewd = data[i].Reviewed ?? 0,
                            EscalateStatus = data[i].IsEscasalte,
                            RejectStatus = data[i].RejectFlag,
                            NewStatus = data[i].NewFlag,
                            UpdateStatus = data[i].UpdateFlag
                        };
                        if (i == (data.Count - 1))
                        {
                            dataField.NextProviderId = "";
                        }
                        else
                        {
                            dataField.NextProviderId = data[i + 1].ProviderId;
                        }
                        _result.Add(dataField);
                    }
                }
                if (_result.Any())
                {
                    _result = _result.Distinct().ToList();
                }
                //_result = _db.GetProviderListForDataFields(UserId, FileId).Select(e =>
                //    new ProviderDataField
                //    {
                //        ProviderId = e.ProviderId,
                //        Address = e.Address,
                //        DBAName = e.DBAName,
                //        Phone = e.Phone,
                //        ProfileCount = e.ProfileCount ?? 0,
                //        Profiles = e.Profiles,
                //        IsEscalate = e.IsDataFieldEscasalte,
                //        Reviewd = e.Reviewed ?? 0,
                //        EscalateStatus = e.IsEscasalte,
                //        RejectStatus = e.RejectFlag,
                //        NewStatus = e.NewFlag,
                //        UpdateStatus = e.UpdateFlag
                //    }).Distinct().ToList();
                AppCode.Code.DataFieldReviewList = _result;
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepo GetDataFieldProviders", ex.Message);
            }
            return _result;
        }

        public DataFieldCompareModel DataFieldComparer(string PartyId, int fileId, string nextPartyId)
        {
            DataFieldCompareModel model = new DataFieldCompareModel();
            try
            {
                int n;
                bool isNumeric = int.TryParse(PartyId, out n);
                string Query = "", LagacyQuery = "", ImporterQuery = "";
                var isClaimed = false;
                if (isNumeric)
                {
                    Query = " select  ip.DBAName,  " +
                                   " (coalesce(ipa.Address1,'') + coalesce(' ' +ipa.Address2, '') + coalesce(' ' +ipa.City, '') + coalesce(' ' + ipa.State , '') + coalesce(', '+ ipa.County, '') + coalesce(', '+ ipa.PostalCode, '')) as Address , " +
                                   "   ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax, ip.WebsiteUrl as Website, ipe.EmailAddress, ip.ImporterProviderId as ProviderId  " +
                                   " from ImporterProvider ip " +
                                   " left join ImporterProviderAddress ipa on ip.ImporterProviderId = ipa.ImporterProviderId and ipa.AddressTypeId = 1 AND ipa.IsSecondary = 0 " +
                                   " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2  " +
                                   " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId= 4 " +
                                   " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                   " where ip.ImporterProviderId = '" + PartyId + "' and ip.FileId=" + fileId;
                }
                else
                {
                    Query = "select p.DBAName, (coalesce(pa.Address,'') + coalesce(' ' +pa.City, '') + coalesce(' ' + pa.State , '') + coalesce(', '+ pa.County, '') + coalesce(', '+ pa.PostalCode, '')) as Address , " +
                                   " pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                   " from Provider p " +
                                   " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                   " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                   " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                   " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                   " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1  where p.ProviderId = '" + PartyId + "'";
                }


                model = (from DataRow row in (ExportFile.RetriveDataTable(Query)).Rows
                         select new DataFieldCompareModel()
                         {
                             ProviderId = row["ProviderId"].ToString(),
                             Address = row["Address"].ToString(),
                             DBAName = row["DBAName"].ToString(),
                             Email = row["EmailAddress"].ToString(),
                             Fax = row["Fax"].ToString(),
                             PhoneNumber = row["Phone"].ToString(),
                             WebSite = row["Website"].ToString()
                         }).FirstOrDefault();

                if (model == null)
                {
                    if (isNumeric)
                    {
                        Query = "select p.DBAName, (coalesce(pa.Address,'') + coalesce(' ' +pa.City, '') + coalesce(' ' + pa.State , '') + coalesce(', '+ pa.County, '') + coalesce(', '+ pa.PostalCode, '')) as Address , " +
                                   " pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                   " from Provider p " +
                                   " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                   " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                   " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                   " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                   " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1  where p.ProviderId = '" + PartyId + "'";
                    }

                    model = (from DataRow row in (ExportFile.RetriveDataTable(Query)).Rows
                             select new DataFieldCompareModel()
                             {
                                 ProviderId = row["ProviderId"].ToString(),
                                 Address = row["Address"].ToString(),
                                 DBAName = row["DBAName"].ToString(),
                                 Email = row["EmailAddress"].ToString(),
                                 Fax = row["Fax"].ToString(),
                                 PhoneNumber = row["Phone"].ToString(),
                                 WebSite = row["Website"].ToString()
                             }).FirstOrDefault();
                }


                if (model != null)
                {
                    model.Licenses = (from pm in _db.ProviderMemberships
                                      join p in _db.Memberships on pm.MembershipId equals p.MembershipId
                                      where pm.ProviderId == model.ProviderId
                                      select new DataFieldMemberShipList()
                                      {
                                          MembershipId = pm.MembershipId,
                                          MembershipNumber = pm.MembershipNumber,
                                          Issuer = p.Issuer,
                                          MemberShip = p.FullName
                                      }).ToList();



                    LagacyQuery = "select p.DBAName,p.FKAName, p.LAName, pa.Address as PAddress, pa.City as PCity, pa.State as PState, pa.County as PCounty, pa.PostalCode as PZip " +
                                            " , pa1.Address as MAddress, pa1.City as MCity, pa1.State as MState, pa1.County as MCounty, pa1.PostalCode as MZip " +
                                            " , pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                            " from Provider p " +
                                            " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                            " left join ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                            " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                            " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                            " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                            " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1 " +
                                            " where p.ProviderId = '" + model.ProviderId + "'";
                }

                if (!string.IsNullOrEmpty(LagacyQuery))
                {
                    model.LagacyData = (from DataRow row in (ExportFile.RetriveDataTable(LagacyQuery)).Rows
                                        select new DataFieldsCompareFields()
                                        {
                                            ProviderId = row["ProviderId"].ToString(),
                                            Email = row["EmailAddress"].ToString(),
                                            Fax = row["Fax"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                            Phone = row["Phone"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                            mAddress = row["MAddress"].ToString(),
                                            mCity = row["MCity"].ToString(),
                                            mState = row["MState"].ToString(),
                                            mZip = SplitZip(row["MZip"].ToString()),
                                            mCounty = row["MCounty"].ToString(),
                                            pAddress = row["PAddress"].ToString(),
                                            pCity = row["PCity"].ToString(),
                                            pState = row["PState"].ToString(),
                                            pZip = SplitZip(row["PZip"].ToString()),
                                            pCounty = row["PCounty"].ToString(),
                                            Name = row["DBAName"].ToString(),
                                            FirstName = row["FKAName"].ToString(),
                                            LastName = row["LAName"].ToString(),
                                            Website = row["Website"].ToString()
                                        }).FirstOrDefault();
                }

                #region Claimed Status
                if (model != null && model.LagacyData != null)
                {
                    isClaimed = IsClaimed(model.LagacyData.ProviderId);
                    //var claimData = (from ps in _db.ProviderSubscriptions
                    //                 join pt in _db.PlanTypes on ps.PlanTypeId equals pt.PlanTypeId
                    //                 where ps.ProviderId == model.LagacyData.ProviderId
                    //                 select ps).FirstOrDefault();
                    //if (claimData != null)
                    //{
                    //    isClaimed = true;
                    //}
                }
                model.IsClaimed = isClaimed;
                #endregion

                if (model != null)
                {
                    ImporterQuery = "select ip.DBAName,ip.FKAName, ip.LAName, (coalesce(ia1.Address1, '') + coalesce(' ' + ia1.Address2,'')) as PAddress, ia1.City as PCity," +
                                        " ia1.State as PState, ia1.County as PCounty, ia1.PostalCode as PZip " +
                                        " , (coalesce(ia2.Address1, '') + coalesce(' ' + ia2.Address2,'')) as MAddress, ia2.City as MCity, ia2.State as MState, ia2.County as MCounty, ia2.PostalCode as MZip " +
                                        " , ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax,  ipe.EmailAddress, ip.WebsiteUrl as Website, ip.ImporterProviderId from ImporterProvider ip " +
                                        " left join ImporterProviderAddress ia1 on ip.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                                        " left join ImporterProviderAddress ia2 on ip.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                                        " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2 " +
                                        " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId = 4 " +
                                        " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                        " where ip.LegacyProviderId  = '" + model.ProviderId + "' and ip.FileId=" + fileId;
                }

                if (isNumeric && !string.IsNullOrEmpty(ImporterQuery))
                {
                    ImporterQuery += " or ip.ImporterProviderId = '" + model.ProviderId + "'";
                }


                if (!string.IsNullOrEmpty(ImporterQuery))
                {
                    model.ImporterData = (from DataRow row in (ExportFile.RetriveDataTable(ImporterQuery)).Rows
                                          select new DataFieldsCompareFields()
                                          {
                                              ProviderId = row["ImporterProviderId"].ToString(),
                                              Email = row["EmailAddress"].ToString(),
                                              Fax = row["Fax"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                              Phone = row["Phone"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                              mAddress = row["MAddress"].ToString(),
                                              mCity = row["MCity"].ToString(),
                                              mState = row["MState"].ToString(),
                                              mZip = SplitZip(row["MZip"].ToString()),
                                              mCounty = row["MCounty"].ToString(),
                                              pAddress = row["PAddress"].ToString(),
                                              pCity = row["PCity"].ToString(),
                                              pState = row["PState"].ToString(),
                                              pZip = SplitZip(row["PZip"].ToString()),
                                              pCounty = row["PCounty"].ToString(),
                                              Name = row["DBAName"].ToString(),
                                              FirstName = row["FKAName"].ToString(),
                                              LastName = row["LAName"].ToString(),
                                              Website = row["Website"].ToString()
                                          }).ToList();
                }

                try
                {
                    model.HasMaskingAbility = _db.ImportFileUploadDtls.FirstOrDefault(f => f.FileId == fileId).HasMaskingAbility;
                }
                catch { }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepo DataFieldComparer", ex.Message);
            }
            if (!string.IsNullOrEmpty(nextPartyId))
            {
                model.NextPartyId = nextPartyId;
            }
            return model;
        }

        public bool SaveDataFieldReview(int fileId, string LagacyProviderId, int ImporterProviderId, int UserId, string Comment, string Action, string AcceptString, string RejectString, string DeferString, string SubstitutionString, out int updateCount)
        {
            bool issuccess = false;
            updateCount = 0;
            try
            {
                var feedData = _db.ImporterProviders.Where(p => p.FileId == fileId && p.LegacyProviderId == LagacyProviderId && p.PartialActive == false).ToList();
                if (feedData != null && feedData.Any())
                {
                    foreach (var ipid in feedData)
                    {
                        ImporterProviderId = ipid.ImporterProviderId;
                        if (Action == "Commit" || Action == "Escalate")
                        {
                            #region Commit

                            #region Add Record in ImporterReview
                            var ir = new ImporterReview
                            {
                                ImporterProviderId = ImporterProviderId,
                                FeedId = ImporterProviderId,
                                UserId = UserId,
                                Comment = Comment,
                                Action = Action,
                                DataFieldReviewed = true,
                                MembershipReviewed = false
                            };
                            _db.ImporterReviews.Add(ir);
                            _db.SaveChanges();
                            #endregion

                            #region Add To ImporterProviderAction
                            var importerProviderAction = new Tbl_ImporterProviderAction
                            {
                                ImporterProviderId = ImporterProviderId,
                                StageId = 2,
                                StageName = "Data Review",
                                Action = Action,
                                ActionBy = UserId,
                                ActionDate = DateTime.Now,
                                Comment = !string.IsNullOrEmpty(Comment) ? Comment : ""
                            };
                            _db.Tbl_ImporterProviderAction.Add(importerProviderAction);
                            _db.SaveChanges();
                            #endregion

                            #region Add Record in ImportUpdateMerge
                            ImporterProvider ip = (from DataRow row in (ExportFile.RetriveDataTable("select * from ImporterProvider where ImporterProviderId = " + ImporterProviderId)).Rows
                                                   select new ImporterProvider()
                                                   {
                                                       FileId = Convert.ToInt32(row["FileId"].ToString()),
                                                       TempId = Convert.ToInt32(row["TempId"].ToString())
                                                   }).FirstOrDefault();
                            if (!string.IsNullOrEmpty(AcceptString))
                            {
                                foreach (var item in AcceptString.Split(','))
                                {
                                    string ImorterUpdateMergeQuery = "insert into [dbo].[ImportUpdateMerge] " +
                                                                "select " + ImporterProviderId + ", " + ip.FileId + ", " + ip.TempId + ", '" + item + "', '" + GetSingalValue(item, true, LagacyProviderId) + "', '" +
                                                                GetSingalValue(item, false, ImporterProviderId.ToString()) + "', '" + Comment + "', Getdate(), " + UserId +
                                                                ", " + 1;
                                    _db.Database.ExecuteSqlCommand(ImorterUpdateMergeQuery);
                                }
                            }
                            #endregion

                            #region Update MergeFlag in Importer Tables
                            string ImporterTableQuery = "Update ImporterProvider set MergeFlag = 1 ";
                            ImporterTableQuery += ", ApprovedFlag = 1,IsManualUpdate =1, ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1 ";
                            if (!string.IsNullOrEmpty(SubstitutionString))
                            {
                                ImporterTableQuery += ", SubstitutionFlag = 1 ";
                            }
                            ImporterTableQuery += " where ImporterProviderId = " + ImporterProviderId;
                            _db.Database.ExecuteSqlCommand(ImporterTableQuery);

                            if (!string.IsNullOrEmpty(AcceptString))
                            {
                                if (AcceptString.Contains("PAddress") || AcceptString.Contains("PCity") || AcceptString.Contains("PState") || AcceptString.Contains("PZip") || AcceptString.Contains("PCounty"))
                                {
                                    string ImporterAddressTableQuery = "Update ImporterProviderAddress set MergeFlag = 1, ApprovedFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and AddressTypeId = " + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                    _db.Database.ExecuteSqlCommand(ImporterAddressTableQuery);
                                }
                                if (AcceptString.Contains("MAddress") || AcceptString.Contains("MCity") || AcceptString.Contains("MState") || AcceptString.Contains("MZip") || AcceptString.Contains("MCounty"))
                                {
                                    string ImporterAddressTableQuery = "Update ImporterProviderAddress set MergeFlag = 1, ApprovedFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and AddressTypeId = " + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                    _db.Database.ExecuteSqlCommand(ImporterAddressTableQuery);
                                }
                                if (AcceptString.Contains("Phone"))
                                {
                                    string ImporterPhoneTableQuery = "Update ImporterProviderPhone set MergeFlag = 1, ApprovedFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and PhoneTypeId = " + (int)Enum.ProviderPhoneTypeEnum.Phone;
                                    _db.Database.ExecuteSqlCommand(ImporterPhoneTableQuery);
                                }
                                if (AcceptString.Contains("Fax"))
                                {
                                    string ImporterPhoneTableQuery = "Update ImporterProviderPhone set MergeFlag = 1, ApprovedFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and PhoneTypeId = " + (int)Enum.ProviderPhoneTypeEnum.Fax;
                                    _db.Database.ExecuteSqlCommand(ImporterPhoneTableQuery);
                                }
                                if (AcceptString.Contains("EmailAddress"))
                                {
                                    string ImporterEmailTableQuery = "Update ImporterProviderEmail set MergeFlag = 1, ApprovedFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and EmailTypeId = 1";
                                    _db.Database.ExecuteSqlCommand(ImporterEmailTableQuery);
                                }
                            }

                            if (!string.IsNullOrEmpty(SubstitutionString))
                            {
                                if (SubstitutionString.Contains("PAddress") || SubstitutionString.Contains("PCity") || SubstitutionString.Contains("PState") || SubstitutionString.Contains("PZip") || SubstitutionString.Contains("PCounty"))
                                {
                                    string ImporterAddressTableQuery = "Update ImporterProviderAddress set MergeFlag = 1, SubstitutionFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and AddressTypeId = " + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                    _db.Database.ExecuteSqlCommand(ImporterAddressTableQuery);
                                }
                                if (SubstitutionString.Contains("MAddress") || SubstitutionString.Contains("MCity") || SubstitutionString.Contains("MState") || SubstitutionString.Contains("MZip") || SubstitutionString.Contains("MCounty"))
                                {
                                    string ImporterAddressTableQuery = "Update ImporterProviderAddress set MergeFlag = 1, SubstitutionFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and AddressTypeId = " + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                    _db.Database.ExecuteSqlCommand(ImporterAddressTableQuery);
                                }
                                if (SubstitutionString.Contains("Phone"))
                                {
                                    string ImporterPhoneTableQuery = "Update ImporterProviderPhone set MergeFlag = 1, SubstitutionFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and PhoneTypeId = " + (int)Enum.ProviderPhoneTypeEnum.Phone;
                                    _db.Database.ExecuteSqlCommand(ImporterPhoneTableQuery);
                                }
                                if (SubstitutionString.Contains("Fax"))
                                {
                                    string ImporterPhoneTableQuery = "Update ImporterProviderPhone set MergeFlag = 1, SubstitutionFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and PhoneTypeId = " + (int)Enum.ProviderPhoneTypeEnum.Fax;
                                    _db.Database.ExecuteSqlCommand(ImporterPhoneTableQuery);
                                }
                                if (SubstitutionString.Contains("EmailAddress"))
                                {
                                    string ImporterEmailTableQuery = "Update ImporterProviderEmail set MergeFlag = 1, SubstitutionFlag = 1 , ApprovedBy = " + UserId + ", ApprovedDate = Getdate(), PartialActive = 1  where ImporterProviderId = " + ImporterProviderId + " and EmailTypeId = 1";
                                    _db.Database.ExecuteSqlCommand(ImporterEmailTableQuery);
                                }
                            }
                            #endregion

                            #region Add Records in ImporterDataFieldReviewHistory & ImporterProviderActionLog Tables
                            if (!string.IsNullOrEmpty(AcceptString))
                            {
                                foreach (var item in AcceptString.Split(','))
                                {
                                    string AcceptedDataQuery = "INSERT INTO [dbo].[ImporterDataFieldReviewHistory]([ReviewId],[ImporterProviderId],[LegacyProviderId],[ColumnName],[OldValue],[NewValue],[Action],[Date],[UserId])" +
                                        " VALUES (" + ir.ReviewId + "," + ImporterProviderId + ",'" + LagacyProviderId + "','" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                        "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "','Accept',Getdate()," + UserId + ")";
                                    _db.Database.ExecuteSqlCommand(AcceptedDataQuery);

                                    try
                                    {
                                        string acceptedLogQuery = "INSERT INTO [dbo].[Tbl_ImporterProviderActionLog]([ImporterProviderId],[StageId],[FieldName],[OldValue],[NewValue],[IsAccepted],[IsRejetcted],[IsDiffered],[IsCommitted],[ActionDate],[ActionBy])" +
                                        " VALUES (" + ImporterProviderId + ",2,'" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                        "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "',1,0,0,0,Getdate()," + UserId + ")";
                                        _db.Database.ExecuteSqlCommand(acceptedLogQuery);
                                    }
                                    catch (Exception ex)
                                    {
                                        LogFile.AddException("CompareRepository SaveDataFieldReview AcceptString", ex.Message);
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(RejectString))
                            {
                                foreach (var item in RejectString.Split(','))
                                {
                                    string RejectedDataQuery = "INSERT INTO [dbo].[ImporterDataFieldReviewHistory]([ReviewId],[ImporterProviderId],[LegacyProviderId],[ColumnName],[OldValue],[NewValue],[Action],[Date],[UserId])" +
                                            " VALUES (" + ir.ReviewId + "," + ImporterProviderId + ",'" + LagacyProviderId + "','" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                            "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "','Reject',Getdate()," + UserId + ")";
                                    _db.Database.ExecuteSqlCommand(RejectedDataQuery);

                                    try
                                    {
                                        string acceptedLogQuery = "INSERT INTO [dbo].[Tbl_ImporterProviderActionLog]([ImporterProviderId],[StageId],[FieldName],[OldValue],[NewValue],[IsAccepted],[IsRejetcted],[IsDiffered],[IsCommitted],[ActionDate],[ActionBy])" +
                                        " VALUES (" + ImporterProviderId + ",2,'" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                        "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "',0,1,0,0,Getdate()," + UserId + ")";
                                        _db.Database.ExecuteSqlCommand(acceptedLogQuery);
                                    }
                                    catch (Exception ex)
                                    {
                                        LogFile.AddException("CompareRepository SaveDataFieldReview RejectString", ex.Message);
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(DeferString))
                            {
                                foreach (var item in DeferString.Split(','))
                                {
                                    string DeferedDataQuery = "INSERT INTO [dbo].[ImporterDataFieldReviewHistory]([ReviewId],[ImporterProviderId],[LegacyProviderId],[ColumnName],[OldValue],[NewValue],[Action],[Date],[UserId])" +
                                                " VALUES (" + ir.ReviewId + "," + ImporterProviderId + ",'" + LagacyProviderId + "','" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                                "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "','Defer',Getdate()," + UserId + ")";
                                    _db.Database.ExecuteSqlCommand(DeferedDataQuery);

                                    try
                                    {
                                        string acceptedLogQuery = "INSERT INTO [dbo].[Tbl_ImporterProviderActionLog]([ImporterProviderId],[StageId],[FieldName],[OldValue],[NewValue],[IsAccepted],[IsRejetcted],[IsDiffered],[IsCommitted],[ActionDate],[ActionBy])" +
                                        " VALUES (" + ImporterProviderId + ",2,'" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                        "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "',0,0,1,0,Getdate()," + UserId + ")";
                                        _db.Database.ExecuteSqlCommand(acceptedLogQuery);
                                    }
                                    catch (Exception ex)
                                    {
                                        LogFile.AddException("CompareRepository SaveDataFieldReview DeferString", ex.Message);
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(SubstitutionString))
                            {
                                foreach (var item in SubstitutionString.Split(','))
                                {
                                    string SubstitutionDataQuery = "INSERT INTO [dbo].[ImporterDataFieldReviewHistory]([ReviewId],[ImporterProviderId],[LegacyProviderId],[ColumnName],[OldValue],[NewValue],[Action],[Date],[UserId])" +
                                        " VALUES (" + ir.ReviewId + "," + ImporterProviderId + ",'" + LagacyProviderId + "','" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                        "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "','Substitution',Getdate()," + UserId + ")";
                                    _db.Database.ExecuteSqlCommand(SubstitutionDataQuery);

                                    try
                                    {
                                        string substituteLogQuery = "INSERT INTO [dbo].[Tbl_ImporterProviderActionLog]([ImporterProviderId],[StageId],[FieldName],[OldValue],[NewValue],[IsAccepted],[IsRejetcted],[IsDiffered],[IsCommitted],[IsSubstituted],[ActionDate],[ActionBy])" +
                                        " VALUES (" + ImporterProviderId + ",2,'" + item + "','" + GetMembershipSingalValue(item, true, LagacyProviderId) +
                                        "','" + GetMembershipSingalValue(item, false, ImporterProviderId.ToString()) + "',0,0,0,0,1,Getdate()," + UserId + ")";
                                        _db.Database.ExecuteSqlCommand(substituteLogQuery);
                                    }
                                    catch (Exception ex)
                                    {
                                        LogFile.AddException("CompareRepository SaveDataFieldReview SubstitutionString", ex.Message);
                                    }
                                }
                            }
                            #endregion

                            #endregion

                            #region Escalate
                            if (Action == "Escalate")
                            {
                                string importerTableQuery = "Update ImporterProvider set IsDataFieldEscasalte = 1 where ImporterProviderId = " + ImporterProviderId;
                                _db.Database.ExecuteSqlCommand(importerTableQuery);
                            }
                            #endregion

                            updateCount++;
                        }
                        else if (Action == "Revert")
                        {
                            var providerData = _db.ImporterProviders.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId);
                            if (providerData != null)
                            {
                                try
                                {
                                    #region Revert changed data
                                    var mergeData = _db.ImportUpdateMerges.Where(m => m.ImporterProviderId == ImporterProviderId && m.MergeFlag == false && m.OldColValues != m.UpdatedMerColValues).ToList();
                                    foreach (var item in mergeData)
                                    {
                                        switch (item.UpdateMerCol)
                                        {
                                            case "DBAName":
                                                providerData.DBAName = item.OldColValues;
                                                break;
                                            case "PhysicalAddress":
                                                var phyAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (phyAddressData != null)
                                                {
                                                    phyAddressData.Address1 = item.OldColValues;
                                                    phyAddressData.ModifiedBy = UserId;
                                                    phyAddressData.ModifiedDate = DateTime.Now;
                                                    phyAddressData.UpdateFlag = false;
                                                    phyAddressData.NewFlag = false;
                                                    phyAddressData.RejectFlag = false;
                                                    phyAddressData.MergeFlag = false;
                                                    phyAddressData.ApprovedFlag = false;
                                                    phyAddressData.PartialActive = false;
                                                    phyAddressData.ApprovedBy = null;
                                                    phyAddressData.ApprovedDate = null;
                                                    _db.Entry(phyAddressData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "PhysicalCity":
                                                var phyCityData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (phyCityData != null)
                                                {
                                                    phyCityData.City = item.OldColValues;
                                                    phyCityData.ModifiedBy = UserId;
                                                    phyCityData.ModifiedDate = DateTime.Now;
                                                    phyCityData.UpdateFlag = false;
                                                    phyCityData.NewFlag = false;
                                                    phyCityData.RejectFlag = false;
                                                    phyCityData.MergeFlag = false;
                                                    phyCityData.ApprovedFlag = false;
                                                    phyCityData.PartialActive = false;
                                                    phyCityData.ApprovedBy = null;
                                                    phyCityData.ApprovedDate = null;
                                                    _db.Entry(phyCityData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "PhysicalState":
                                                var phyStateData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (phyStateData != null)
                                                {
                                                    phyStateData.State = item.OldColValues;
                                                    phyStateData.ModifiedBy = UserId;
                                                    phyStateData.ModifiedDate = DateTime.Now;
                                                    phyStateData.UpdateFlag = false;
                                                    phyStateData.NewFlag = false;
                                                    phyStateData.RejectFlag = false;
                                                    phyStateData.MergeFlag = false;
                                                    phyStateData.ApprovedFlag = false;
                                                    phyStateData.PartialActive = false;
                                                    phyStateData.ApprovedBy = null;
                                                    phyStateData.ApprovedDate = null;
                                                    _db.Entry(phyStateData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "PhysicalZip":
                                                var phyZipData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (phyZipData != null)
                                                {
                                                    phyZipData.PostalCode = item.OldColValues;
                                                    phyZipData.ModifiedBy = UserId;
                                                    phyZipData.ModifiedDate = DateTime.Now;
                                                    phyZipData.UpdateFlag = false;
                                                    phyZipData.NewFlag = false;
                                                    phyZipData.RejectFlag = false;
                                                    phyZipData.MergeFlag = false;
                                                    phyZipData.ApprovedFlag = false;
                                                    phyZipData.PartialActive = false;
                                                    phyZipData.ApprovedBy = null;
                                                    phyZipData.ApprovedDate = null;
                                                    _db.Entry(phyZipData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "PhysicalCounty":
                                                var phyCountyData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (phyCountyData != null)
                                                {
                                                    phyCountyData.County = item.OldColValues;
                                                    phyCountyData.ModifiedBy = UserId;
                                                    phyCountyData.ModifiedDate = DateTime.Now;
                                                    phyCountyData.UpdateFlag = false;
                                                    phyCountyData.NewFlag = false;
                                                    phyCountyData.RejectFlag = false;
                                                    phyCountyData.MergeFlag = false;
                                                    phyCountyData.ApprovedFlag = false;
                                                    phyCountyData.PartialActive = false;
                                                    phyCountyData.ApprovedBy = null;
                                                    phyCountyData.ApprovedDate = null;
                                                    _db.Entry(phyCountyData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "MailingAddress":
                                                var mAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (mAddressData != null)
                                                {
                                                    mAddressData.Address1 = item.OldColValues;
                                                    mAddressData.ModifiedBy = UserId;
                                                    mAddressData.ModifiedDate = DateTime.Now;
                                                    mAddressData.UpdateFlag = false;
                                                    mAddressData.NewFlag = false;
                                                    mAddressData.RejectFlag = false;
                                                    mAddressData.MergeFlag = false;
                                                    mAddressData.ApprovedFlag = false;
                                                    mAddressData.PartialActive = false;
                                                    mAddressData.ApprovedBy = null;
                                                    mAddressData.ApprovedDate = null;
                                                    _db.Entry(mAddressData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "MailingCity":
                                                var mCityData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (mCityData != null)
                                                {
                                                    mCityData.City = item.OldColValues;
                                                    mCityData.ModifiedBy = UserId;
                                                    mCityData.ModifiedDate = DateTime.Now;
                                                    mCityData.UpdateFlag = false;
                                                    mCityData.NewFlag = false;
                                                    mCityData.RejectFlag = false;
                                                    mCityData.MergeFlag = false;
                                                    mCityData.ApprovedFlag = false;
                                                    mCityData.PartialActive = false;
                                                    mCityData.ApprovedBy = null;
                                                    mCityData.ApprovedDate = null;
                                                    _db.Entry(mCityData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "MailingState":
                                                var mStateData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (mStateData != null)
                                                {
                                                    mStateData.State = item.OldColValues;
                                                    mStateData.ModifiedBy = UserId;
                                                    mStateData.ModifiedDate = DateTime.Now;
                                                    mStateData.UpdateFlag = false;
                                                    mStateData.NewFlag = false;
                                                    mStateData.RejectFlag = false;
                                                    mStateData.MergeFlag = false;
                                                    mStateData.ApprovedFlag = false;
                                                    mStateData.PartialActive = false;
                                                    mStateData.ApprovedBy = null;
                                                    mStateData.ApprovedDate = null;
                                                    _db.Entry(mStateData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "MailingZip":
                                                var mZipData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (mZipData != null)
                                                {
                                                    mZipData.PostalCode = item.OldColValues;
                                                    mZipData.ModifiedBy = UserId;
                                                    mZipData.ModifiedDate = DateTime.Now;
                                                    mZipData.UpdateFlag = false;
                                                    mZipData.NewFlag = false;
                                                    mZipData.RejectFlag = false;
                                                    mZipData.MergeFlag = false;
                                                    mZipData.ApprovedFlag = false;
                                                    mZipData.PartialActive = false;
                                                    mZipData.ApprovedBy = null;
                                                    mZipData.ApprovedDate = null;
                                                    _db.Entry(mZipData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "MailingCounty":
                                                var mCountyData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                                if (mCountyData != null)
                                                {
                                                    mCountyData.County = item.OldColValues;
                                                    mCountyData.ModifiedBy = UserId;
                                                    mCountyData.ModifiedDate = DateTime.Now;
                                                    mCountyData.UpdateFlag = false;
                                                    mCountyData.NewFlag = false;
                                                    mCountyData.RejectFlag = false;
                                                    mCountyData.MergeFlag = false;
                                                    mCountyData.ApprovedFlag = false;
                                                    mCountyData.PartialActive = false;
                                                    mCountyData.ApprovedBy = null;
                                                    mCountyData.ApprovedDate = null;
                                                    _db.Entry(mCountyData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "Phone":
                                                var phoneData = _db.ImporterProviderPhones.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.PhoneTypeId == 2);
                                                if (phoneData != null)
                                                {
                                                    phoneData.PhoneNumber = item.OldColValues;
                                                    phoneData.ModifiedBy = UserId;
                                                    phoneData.ModifiedDate = DateTime.Now;
                                                    phoneData.UpdateFlag = false;
                                                    phoneData.NewFlag = false;
                                                    phoneData.RejectFlag = false;
                                                    phoneData.MergeFlag = false;
                                                    phoneData.ApprovedFlag = false;
                                                    phoneData.PartialActive = false;
                                                    phoneData.ApprovedBy = null;
                                                    phoneData.ApprovedDate = null;
                                                    _db.Entry(phoneData).State = EntityState.Modified;
                                                }
                                                break;
                                            case "Fax":
                                                var faxData = _db.ImporterProviderPhones.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.PhoneTypeId == 4);
                                                if (faxData != null)
                                                {
                                                    faxData.PhoneNumber = item.OldColValues;
                                                    faxData.ModifiedBy = UserId;
                                                    faxData.ModifiedDate = DateTime.Now;
                                                    faxData.UpdateFlag = false;
                                                    faxData.NewFlag = false;
                                                    faxData.RejectFlag = false;
                                                    faxData.MergeFlag = false;
                                                    faxData.ApprovedFlag = false;
                                                    faxData.PartialActive = false;
                                                    faxData.ApprovedBy = null;
                                                    faxData.ApprovedDate = null;
                                                    _db.Entry(faxData).State = EntityState.Modified;
                                                }
                                                break;
                                        }
                                    }

                                    providerData.ModifiedBy = UserId;
                                    providerData.ModifiedDate = DateTime.Now;
                                    providerData.UpdateFlag = false;
                                    providerData.NewFlag = false;
                                    providerData.RejectFlag = false;
                                    providerData.IsEscasalte = false;
                                    providerData.MergeFlag = false;
                                    providerData.ApprovedFlag = false;
                                    providerData.PartialActive = false;
                                    providerData.IsLegacyData = false;
                                    providerData.ApprovedBy = null;
                                    providerData.ApprovedDate = null;
                                    providerData.LegacyProviderId = null;
                                    _db.Entry(providerData).State = EntityState.Modified;
                                    _db.SaveChanges();
                                    #endregion
                                }
                                catch (Exception ex)
                                {
                                    LogFile.AddException("Compare SaveDataFieldReview Revert changes", ex.Message);
                                }
                            }

                            #region Remove from ImportUpdateMerge Table
                            try
                            {
                                using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                                {
                                    var importerProviderMergeData = dbIum.ImportUpdateMerges.Where(m => m.ImporterProviderId == ImporterProviderId).ToList();
                                    if (importerProviderMergeData != null && importerProviderMergeData.Count() != 0)
                                    {
                                        foreach (var item in importerProviderMergeData)
                                        {
                                            dbIum.Entry(item).State = EntityState.Deleted;
                                        }
                                        dbIum.SaveChanges();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare SaveDataFieldReview Revert changes - Remove from ImportUpdateMerge Table", ex.Message);
                                _db.Database.ExecuteSqlCommand("Delete from ImportUpdateMerge WHERE ImporterProviderId = " + ImporterProviderId + "");
                                _db.SaveChanges();
                            }
                            #endregion

                            #region Remove from ImporterRatingsReview Table
                            try
                            {
                                using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                                {
                                    var importerRatingData = dbIum.ImporterRatingsReviews.Where(m => m.ImporterProviderId == ImporterProviderId).ToList();
                                    if (importerRatingData != null && importerRatingData.Count() != 0)
                                    {
                                        foreach (var item in importerRatingData)
                                        {
                                            dbIum.Entry(item).State = EntityState.Deleted;
                                        }
                                        dbIum.SaveChanges();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare SaveDataFieldReview Revert changes - Remove from ImporterRatingsReview Table", ex.Message);
                                _db.Database.ExecuteSqlCommand("Delete from ImporterRatingsReview WHERE ImporterProviderId = " + ImporterProviderId + "");
                                _db.SaveChanges();
                            }
                            #endregion

                            #region Remove from ImporterReview Table
                            try
                            {
                                var importerReviewData = _db.ImporterReviews.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId);
                                if (importerReviewData != null)
                                {
                                    var lastAction = importerReviewData.Action;
                                    if (lastAction == "New" || lastAction == "Commit" || lastAction == "Escalate")
                                    {
                                        var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                        if (reviewData != null)
                                        {
                                            reviewData.IdentityReviewCount = reviewData.IdentityReviewCount - 1;
                                            _db.Entry(reviewData).State = EntityState.Modified;
                                            _db.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                        if (reviewData != null)
                                        {
                                            reviewData.DataFieldCount = reviewData.DataFieldCount - 1;
                                            _db.Entry(reviewData).State = EntityState.Modified;
                                            _db.SaveChanges();
                                        }
                                    }
                                }

                                using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                                {
                                    var impRatData = dbIum.ImporterReviews.Where(m => m.ImporterProviderId == ImporterProviderId).ToList();
                                    if (impRatData != null && impRatData.Count() != 0)
                                    {
                                        foreach (var item in impRatData)
                                        {
                                            dbIum.Entry(item).State = EntityState.Deleted;
                                        }
                                        dbIum.SaveChanges();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare SaveDataFieldReview Revert changes - Remove from ImporterReview Table", ex.Message);
                                _db.Database.ExecuteSqlCommand("Delete from ImporterReview WHERE ImporterProviderId = " + ImporterProviderId + "");
                                _db.SaveChanges();
                            }

                            #endregion

                            #region Remove from ImporterProviderAction Table
                            try
                            {
                                using (CareLikeDbEntities dbIpa = new CareLikeDbEntities())
                                {
                                    var importerActionData = dbIpa.Tbl_ImporterProviderAction.Where(m => m.ImporterProviderId == ImporterProviderId).ToList();
                                    if (importerActionData != null && importerActionData.Count() != 0)
                                    {
                                        foreach (var item in importerActionData)
                                        {
                                            dbIpa.Entry(item).State = EntityState.Deleted;
                                        }
                                        dbIpa.SaveChanges();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare SaveDataFieldReview Revert changes - Remove from ImporterProviderAction Table", ex.Message);
                                _db.Database.ExecuteSqlCommand("Delete from Tbl_ImporterProviderAction WHERE ImporterProviderId = " + ImporterProviderId + "");
                                _db.SaveChanges();
                            }
                            #endregion
                        }
                    }
                }
                issuccess = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare SaveDataFieldReview", ex.Message);
                issuccess = false;
            }
            return issuccess;
        }

        public string GetSingalValue(string ColName, bool IsLagacy, string ProviderId)
        {
            string Value = "";
            string LagacyQuery = "select " + ColName + " from (select p.DBAName,p.FKAName, p.LAName, pa.Address as PAddress, pa.City as PCity, pa.State as PState, pa.County as PCounty, pa.PostalCode as PZip " +
                                        " , pa1.Address as MAddress, pa1.City as MCity, pa1.State as MState, pa1.County as MCounty, pa1.PostalCode as MZip " +
                                        " , pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                        " from Provider p " +
                                        " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0" +
                                        " left join ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                        " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                        " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                        " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                        " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1 " +
                                        " where p.ProviderId = '" + ProviderId + "') as tbl";

            string ImporterQuery = "select " + ColName + " from (select ip.DBAName,ip.FKAName, ip.LAName, (coalesce(ia1.Address1, '') + coalesce(' ' + ia1.Address2,'')) as PAddress, ia1.City as PCity," +
                                        " ia1.State as PState, ia1.County as PCounty, ia1.PostalCode as PZip " +
                                        " , (coalesce(ia2.Address1, '') + coalesce(' ' + ia2.Address2,'')) as MAddress, ia2.City as MCity, ia2.State as MState, ia2.County as MCounty, ia2.PostalCode as MZip " +
                                        " , ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax,  ipe.EmailAddress, ip.ImporterProviderId from ImporterProvider ip " +
                                        " left join ImporterProviderAddress ia1 on ip.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                                        " left join ImporterProviderAddress ia2 on ip.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                                        " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2 " +
                                        " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId = 4 " +
                                        " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                        " where ip.ImporterProviderId  = '" + ProviderId + "' ) as tbl";
            if (IsLagacy)
            {
                Value = (from DataRow row in (ExportFile.RetriveDataTable(LagacyQuery)).Rows
                         select row[ColName].ToString()).FirstOrDefault();
            }
            else
            {
                Value = (from DataRow row in (ExportFile.RetriveDataTable(ImporterQuery)).Rows
                         select row[ColName].ToString()).FirstOrDefault();
            }
            return (Value != null ? Value.Replace("'", "''") : "");
        }
        #endregion

        #region LockStageData
        public bool SetStageDataLockStatus(int importerProviderId, string lockstatus)
        {
            var isLocked = false;
            try
            {
                var providerData = _db.ImporterProviders.Find(importerProviderId);
                if (providerData != null)
                {
                    providerData.ModifiedDate = DateTime.Now;
                    _db.Entry(providerData).CurrentValues.SetValues(providerData);
                    _db.SaveChanges();
                    isLocked = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SetStageDataLockStatus", ex.Message);
                return isLocked;
            }
            return isLocked;
        }
        #endregion

        #region Get Membership Review Data
        public IEnumerable<MembershipReviewData> GetExpiredImporterProviderData(int userId, int fileId)
        {
            try
            {
                var memDataList = new List<MembershipReviewData>();
                var model = _db.GetExpiredImporterProviderData(userId, fileId, "Show").ToList();

                foreach (var iItem in model)
                {
                    var membershipData = GetOtherMemberShipId(iItem.ProviderId);
                    var mData = new MembershipReviewData
                    {
                        ProviderId = iItem.ProviderId,
                        MembershipId = iItem.MembershipId,
                        DBAName = iItem.DBAName,
                        MAddress = iItem.MAddress,
                        MCity = iItem.MCity,
                        MState = iItem.MState,
                        MZip = iItem.MZip,
                        MembershipNumber = iItem.MembershipNumber,
                        MembershipIds = string.Join(",", membershipData.Where(e => e.MembershipId != iItem.MembershipId).ToList().Select(e => e.MembershipId)),
                        MembershipNumbers = string.Join(",", membershipData.Where(e => !string.IsNullOrEmpty(e.MembershipNumber) && e.MembershipNumber != iItem.MembershipNumber).ToList().Select(e => e.MembershipNumber))
                    };
                    memDataList.Add(mData);
                }
                AppCode.Code.MembershipReviewList = memDataList;
                return memDataList;
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetExpiredImporterProviderData", e.Message);
                return null;
            }
        }

        public List<ProviderMembership> GetOtherMemberShipId(string ProviderId)
        {
            return (from pm in _db.ProviderMemberships
                    join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                    join p in _db.Providers on pm.ProviderId equals p.ProviderId
                    where pm.ProviderId == ProviderId && pm.IsRemoved != true && p.IsRemoved != true
                    select pm
                        ).ToList();

        }
        #endregion

        #region Get Membership Commit Data
        public IEnumerable<MemebershipCommiData> GetMembershipCommitData(int userId, int fileId)
        {
            try
            {
                var memDataList = new List<MemebershipCommiData>();
                var model = _db.GetMemberShipCommitData(userId, fileId, "Show").ToList();

                foreach (var iItem in model)
                {
                    var mData = new MemebershipCommiData
                    {
                        ProviderId = iItem.ProviderId,
                        DBAName = iItem.DBAName,
                        Address = iItem.Address,
                        City = iItem.City,
                        State = iItem.State,
                        PostalCode = iItem.PostalCode,
                        ProfileDefinitionName = iItem.ProfileDefinitionName,
                        Action = iItem.Action,
                        Comment = iItem.Comment,
                        CreatedDate = iItem.CreatedDate,
                        CategoryIds = iItem.CategoryIds,
                        EpmtIds = iItem.EpmtIds
                    };
                    memDataList.Add(mData);
                }
                AppCode.Code.MembershipCommitList = memDataList;
                return memDataList;
            }
            catch (Exception e)
            {
                LogFile.AddException("CompareRepository GetMembershipCommitData", e.Message);
                return null;
            }
        }
        #endregion

        #region Membership Actions
        public bool MembershipAction(int providerId, DateTime? expiryDate, int userId, int actionType)
        {
            try
            {
                _db.ManageImporterMemberShipAction(actionType, providerId, expiryDate, userId);
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository MembershipAction", ex.Message);
                return false;
            }
        }
        #endregion

        #region Get Importer Provider Details For Membership
        public ImporterProviderDetail ProviderData(string providerId, int fileId)
        {
            var data = new ImporterProviderDetail();
            var isClaimed = false;
            try
            {
                var searchedList = _db.GetProviderMembershipDetail(providerId, fileId).FirstOrDefault();
                if (searchedList != null)
                {
                    data.ProviderId = searchedList.ProviderId;
                    data.Provider = searchedList.DBAName;
                    data.Attention = searchedList.FKAName + " " + searchedList.LAName;
                    data.Category = searchedList.Category;
                    data.CategoryId = searchedList.CategoryId;

                    data.Address = searchedList.PAddress;
                    data.City = searchedList.PCity;
                    data.State = searchedList.PState;
                    data.PostalCode = searchedList.PZip;

                    data.EmptId = !string.IsNullOrEmpty(searchedList.LicenceId.ToString()) ? searchedList.LicenceId.ToString() : "";
                    data.LicenceNo = searchedList.LicenceNumber;
                    data.ExpiryDate = !string.IsNullOrEmpty(searchedList.ExpiryDate) ? searchedList.ExpiryDate : "";
                    data.Issuer = searchedList.Issuer;
                    data.Abbreviation = searchedList.Abbreviation;

                    data.EmailId = searchedList.Email;
                    data.PhoneNumber = searchedList.Phone;
                    data.Fax = searchedList.Fax;

                    data.MAddress = searchedList.MAddress;
                    data.MCity = searchedList.MCity;
                    data.MState = searchedList.MState;
                    data.MPostalCode = searchedList.MZip;

                    var lastAction = _db.Log_ProviderLicence.Where(m => m.ProviderId == providerId).OrderByDescending(m => m.Id).FirstOrDefault();
                    if (lastAction != null)
                    {
                        data.Action = lastAction.Action;
                        if (lastAction.Action == "Do Not Remove")
                        {
                            data.ActionId = 1;
                        }

                        if (lastAction.Action == "Remove Membership and Service Type")
                        {
                            data.ActionId = 2;
                        }

                        if (lastAction.Action == "Remove License Only")
                        {
                            data.ActionId = 3;
                        }

                        if (lastAction.Action == "Remove from ALL Membership Types & Expire")
                        {
                            data.ActionId = 4;
                        }
                    }

                    var memList = new List<PartyMembership>();
                    try
                    {
                        var memData = (from p in _db.Providers
                                       join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                                       join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                                       where p.ProviderId == providerId
                                       select new { pm.MembershipId, m.Issuer, m.FullName, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate, pm.ModifiedDate, pm.UntilDate }).OrderBy(m => m.MembershipId).ToList();
                        if (memData.Any())
                        {
                            foreach (var memItem in memData)
                            {
                                if (lastAction.Action == "Remove from ALL Membership Types & Expire")
                                {
                                    data.AllEmptIds += memItem.MembershipId + ",";
                                }
                                else
                                {
                                    data.AllEmptIds = data.EmptId;
                                }
                                var mem = new PartyMembership
                                {
                                    MembershipId = memItem.MembershipId,
                                    Issuer = memItem.Issuer,
                                    FullName = memItem.FullName,
                                    Abbreviation = memItem.Abbreviation,
                                    MembershipNumber = memItem.MembershipNumber,
                                    CreatedDate = memItem.CreatedDate,
                                    ModifiedDate = memItem.ModifiedDate,
                                    ExpiryDate = memItem.UntilDate
                                };
                                memList.Add(mem);
                            }
                            if (!string.IsNullOrEmpty(data.AllEmptIds))
                            {
                                if (data.AllEmptIds.Contains(","))
                                {
                                    data.AllEmptIds = data.AllEmptIds.TrimEnd(',');
                                }
                            }
                        }
                    }
                    catch (Exception ex1)
                    {
                        LogFile.AddException("CompareRepository ProviderData PartyMembership", ex1.Message + ", InnerException: " + ex1.InnerException + ", StackTrace: " + ex1.StackTrace);
                    }
                    data.PartyMembershipList = memList;

                    var profiles = new List<PartyProfile>();
                    try
                    {
                        var profileData = (from p in _db.Providers
                                           join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                           join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                           where p.ProviderId == providerId
                                           select new { pp.ProviderProfileId, pp.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, pp.ModifiedDate, pp.UntilDate }).OrderBy(m => m.ProfileDefinitionName).ToList();
                        if (profileData.Any())
                        {
                            foreach (var profileItem in profileData)
                            {
                                if (lastAction.Action == "Remove from ALL Membership Types & Expire")
                                {
                                    data.AllCategoryIds += profileItem.ProfileDefinitionId + ",";
                                }
                                else
                                {
                                    data.AllCategoryIds = data.CategoryId;
                                }
                                var profile = new PartyProfile
                                {
                                    ProfileDefinitionId = profileItem.ProfileDefinitionId,
                                    ProviderProfileId = profileItem.ProviderProfileId,
                                    ProfileDefinitionName = profileItem.ProfileDefinitionName,
                                    CreatedDate = profileItem.CreatedDate,
                                    ModifiedDate = profileItem.ModifiedDate,
                                    UntilDate = profileItem.UntilDate
                                };
                                profiles.Add(profile);
                            }
                            if (!string.IsNullOrEmpty(data.AllCategoryIds))
                            {
                                if (data.AllCategoryIds.Contains(","))
                                {
                                    data.AllCategoryIds = data.AllCategoryIds.TrimEnd(',');
                                }
                            }
                        }
                    }
                    catch (Exception ex2)
                    {
                        LogFile.AddException("CompareRepository ProviderData PartyProfile", ex2.Message + ", InnerException: " + ex2.InnerException + ", StackTrace: " + ex2.StackTrace);
                    }
                    data.PartyProfileList = profiles;
                }

                #region Claimed Status
                if (!string.IsNullOrEmpty(providerId))
                {
                    isClaimed = IsClaimed(providerId);
                    //var claimData = (from ps in _db.ProviderSubscriptions
                    //                 join pt in _db.PlanTypes on ps.PlanTypeId equals pt.PlanTypeId
                    //                 where ps.ProviderId == providerId
                    //                 select ps).FirstOrDefault();
                    //if (claimData != null)
                    //{
                    //    isClaimed = true;
                    //}
                    data.IsClaimed = isClaimed;
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository ProviderData", ex.Message);
            }
            return data;
        }
        #endregion

        #region Membership Review
        public List<ProviderDataField> GetMembershipProviders(int userId, int fileId)
        {
            List<ProviderDataField> result = new List<ProviderDataField>();
            try
            {

                DataTable dt = new DataTable();
                dt = GetMembershipProvidersDAL(userId, fileId);
                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        ProviderDataField mdl = new ProviderDataField();
                        mdl.ProviderId = SafeValue<string>(row["ProviderId"]);
                        mdl.Address = SafeValue<string>(row["Address"]);
                        mdl.DBAName = SafeValue<string>(row["DBAName"]);
                        mdl.ImporterDBAName = SafeValue<string>(row["ImporterDBAName"]);
                        mdl.ImporterProviderId = SafeValue<string>(row["ImporterProviderId"]);
                        mdl.Phone = General.FormatPhoneNumber(SafeValue<string>(row["Phone"]));
                        mdl.ProfileCount = SafeValue<int>(row["ProfileCount"]);
                        mdl.Profiles = SafeValue<string>(row["Profiles"]);
                        mdl.IsEscalate = SafeValue<bool>(row["IsDataFieldEscasalte"]);
                        mdl.Reviewd = SafeValue<int>(row["Reviewed"]);
                        mdl.EscalateStatus = SafeValue<bool>(row["IsEscasalte"]);
                        mdl.RejectStatus = SafeValue<bool>(row["RejectFlag"]);
                        mdl.NewStatus = SafeValue<bool>(row["NewFlag"]);
                        mdl.UpdateStatus = SafeValue<bool>(row["UpdateFlag"]);
                        mdl.IsLegacyData = SafeValue<bool>(row["IsLegacyData"]);
                        mdl.UntilDate = SafeValue<DateTime?>(row["UntilDate"]);
                        mdl.MatchedRule = SafeValue<string>(row["MatchedRule"]);
                        mdl.IsClaim = SafeValue<bool>(row["IsClaim"]);
                        result.Add(mdl);
                    }

                }
                //result = _db.GetProviderListForMembershipReview(userId, fileId).Select(e =>
                //    new ProviderDataField
                //    {
                //        ProviderId = e.ProviderId,
                //        Address = e.Address,
                //        DBAName = e.DBAName,
                //        Phone = General.FormatPhoneNumber(e.Phone),
                //        ProfileCount = e.ProfileCount ?? 0,
                //        Profiles = e.Profiles,
                //        IsEscalate = e.IsDataFieldEscasalte,
                //        Reviewd = e.Reviewed ?? 0,
                //        EscalateStatus = e.IsEscasalte,
                //        RejectStatus = e.RejectFlag,
                //        NewStatus = e.NewFlag,
                //        UpdateStatus = e.UpdateFlag,
                //        IsLegacyData = e.IsLegacyData,
                //        UntilDate = e.UntilDate
                //    }).Distinct().ToList();
                //AppCode.Code.FileCommitDataList = result;
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetMembershipProviders", ex.Message);
            }
            return result;
        }

        private DataTable GetMembershipProvidersDAL(int userId, int fileId)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@UserId", SqlDbType.Int);
            sqlParam[0].Value = userId;
            sqlParam[1] = new SqlParameter("@FileId", SqlDbType.Int);
            sqlParam[1].Value = fileId;
            return new dbHelper().DataTable("GetProviderListForMembershipReview", sqlParam);
        }

        public IEnumerable<ProviderDataField> GetMembershipProvidersList(int userId, int fileId, int pageSize, int pageNum, string searchfilter, string sortCol, string sortOrder)
        {
            var result = new List<ProviderDataField>();
            try
            {
                result = _db.GetProviderListForMembershipReview_Paging(userId, fileId, pageSize, pageNum, sortCol, searchfilter, sortOrder).Select(e =>
                    new ProviderDataField
                    {
                        ProviderId = e.ProviderId,
                        Address = e.Address,
                        DBAName = e.DBAName,
                        Phone = General.FormatPhoneNumber(e.Phone),
                        ProfileCount = 0,
                        Profiles = e.Profiles,
                        IsEscalate = e.IsDataFieldEscasalte,
                        Reviewd = 1,
                        EscalateStatus = e.IsEscasalte,
                        RejectStatus = e.RejectFlag,
                        NewStatus = e.NewFlag,
                        UpdateStatus = e.UpdateFlag,
                        IsLegacyData = e.IsLegacyData,
                        TotalRecords = e.TotalRecords,
                        ImporterProviderId = e.ImporterProviderId.ToString(),
                        MatchedRule = e.MatchedRule,
                        UntilDate = e.UntilDate
                    }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetMembershipProvidersList", ex.Message);
            }
            return result;
        }

        public DataFieldCompareModel MembershipComparer(string partyId, int fileId, string importerProviderId = "")
        {
            var model = new DataFieldCompareModel();
            try
            {

                int n;
                bool isNumeric = int.TryParse(partyId, out n);
                string query = "";
                var isClaimed = false;
                if (isNumeric)
                {
                    query = " select  ip.DBAName,  " +
                                   " (coalesce(ipa.Address1,'') + coalesce(' ' +ipa.Address2, '') + coalesce(' ' +ipa.City, '') + coalesce(' ' + ipa.State , '') + coalesce(' ' + ipa.County , '') + coalesce(', '+ ipa.PostalCode, '')) as Address , " +
                                   "   ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax, ip.WebsiteUrl as Website, ipe.EmailAddress, ip.ImporterProviderId as ProviderId  " +
                                   " from ImporterProvider ip left join ImporterProviderAddress ipa on ip.ImporterProviderId = ipa.ImporterProviderId and ipa.AddressTypeId = 1 AND ipa.IsSecondary = 0 " +
                                   " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2  " +
                                   " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId= 4 " +
                                   " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                   " where ip.ImporterProviderId = '" + partyId + "' and ip.FileId=" + fileId;
                }
                else
                {
                    query = "select p.DBAName, (coalesce(pa.Address,'') + coalesce(' ' +pa.City, '') + coalesce(' ' + pa.State , '') + coalesce(' ' + pa.County , '') + coalesce(', '+ pa.PostalCode, '')) as Address , " +
                                   " pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                   " from Provider p " +
                                   " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                   " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                   " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                   " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                   " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1  where p.ProviderId = '" + partyId + "'";
                }

                try
                {
                    model = (from DataRow row in (ExportFile.RetriveDataTable(query)).Rows
                             select new DataFieldCompareModel()
                             {
                                 ProviderId = row["ProviderId"].ToString(),
                                 Address = row["Address"].ToString(),
                                 DBAName = row["DBAName"].ToString(),
                                 Email = row["EmailAddress"].ToString(),
                                 Fax = row["Fax"].ToString(),
                                 PhoneNumber = row["Phone"].ToString(),
                                 WebSite = row["Website"].ToString()
                             }).FirstOrDefault();
                }
                catch
                {
                    model = null;
                }

                if (model == null)
                {
                    query = "select p.DBAName, (coalesce(pa.Address,'') + coalesce(' ' +pa.City, '') + coalesce(' ' + pa.State , '') + coalesce(' ' + pa.County , '') + coalesce(', '+ pa.PostalCode, '')) as Address , " +
                                   " pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                   " from Provider p " +
                                   " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                   " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                   " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                   " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                   " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1  where p.ProviderId = '" + partyId + "'";

                    model = (from DataRow row in (ExportFile.RetriveDataTable(query)).Rows
                             select new DataFieldCompareModel()
                             {
                                 ProviderId = row["ProviderId"].ToString(),
                                 Address = row["Address"].ToString(),
                                 DBAName = row["DBAName"].ToString(),
                                 Email = row["EmailAddress"].ToString(),
                                 Fax = row["Fax"].ToString(),
                                 PhoneNumber = row["Phone"].ToString(),
                                 WebSite = row["Website"].ToString()
                             }).FirstOrDefault();
                }

                if (model != null)
                {
                    model.Licenses = (from pm in _db.ProviderMemberships
                                      join p in _db.Memberships on pm.MembershipId equals p.MembershipId
                                      //where pm.ProviderId == model.ProviderId
                                      where pm.ProviderId == model.ProviderId && pm.IsRemoved == false && (pm.UntilDate == null || pm.UntilDate >= DateTime.Now) // HL-338 added condition to filter out expired or removed membership IDs.
                                      select new DataFieldMemberShipList()
                                      {
                                          MembershipId = pm.MembershipId,
                                          MembershipNumber = pm.MembershipNumber,
                                          Issuer = p.Issuer,
                                          MemberShip = p.FullName
                                      }).ToList();


                }

                if (model != null)
                {
                    string lagacyQuery = "select p.DBAName,p.FKAName, p.LAName, pa.Address as PAddress, pa.City as PCity, pa.State as PState, pa.County as PCounty, pa.PostalCode as PZip " +
                                         " , pa1.Address as MAddress, pa1.City as MCity, pa1.State as MState, pa1.County as MCounty, pa1.PostalCode as MZip " +
                                         " , pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                         " from Provider p " +
                                         " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0" +
                                         " left join ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                         " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                         " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                         " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                         " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1 " +
                                         " where p.ProviderId = '" + model.ProviderId + "'";

                    model.LagacyData = (from DataRow row in (ExportFile.RetriveDataTable(lagacyQuery)).Rows
                                        select new DataFieldsCompareFields()
                                        {
                                            ProviderId = row["ProviderId"].ToString(),
                                            Email = row["EmailAddress"].ToString(),
                                            Fax = row["Fax"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                            Phone = row["Phone"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                            mAddress = row["MAddress"].ToString(),
                                            mCity = row["MCity"].ToString(),
                                            mState = row["MState"].ToString(),
                                            mZip = SplitZip(row["MZip"].ToString()),
                                            mCounty = row["MCounty"].ToString(),
                                            pAddress = row["PAddress"].ToString(),
                                            pCity = row["PCity"].ToString(),
                                            pState = row["PState"].ToString(),
                                            pZip = SplitZip(row["PZip"].ToString()),
                                            pCounty = row["PCounty"].ToString(),
                                            Name = row["DBAName"].ToString(),
                                            FirstName = row["FKAName"].ToString(),
                                            LastName = row["LAName"].ToString()

                                        }).FirstOrDefault();

                    #region Claimed Status
                    if (model.LagacyData != null)
                    {
                        isClaimed = IsClaimed(model.LagacyData.ProviderId);
                        //var claimData = (from ps in _db.ProviderSubscriptions
                        //                 join pt in _db.PlanTypes on ps.PlanTypeId equals pt.PlanTypeId
                        //                 where ps.ProviderId == model.LagacyData.ProviderId
                        //                 select ps).FirstOrDefault();
                        //if (claimData != null)
                        //{
                        //    isClaimed = true;
                        //}
                    }
                    model.IsClaimed = isClaimed;
                    #endregion
                }

                if (model != null)
                {
                    string importerQuery = "select ip.DBAName,ip.FKAName, ip.LAName, (coalesce(ia1.Address1, '') + coalesce(' ' + ia1.Address2,'')) as PAddress, ia1.City as PCity," +
                                           " ia1.State as PState, ia1.County as PCounty, ia1.PostalCode as PZip " +
                                           " , (coalesce(ia2.Address1, '') + coalesce(' ' + ia2.Address2,'')) as MAddress, ia2.City as MCity, ia2.State as MState, ia2.County as MCounty, ia2.PostalCode as MZip " +
                                           " , ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax,  ipe.EmailAddress, ip.ImporterProviderId,ip.LicenseNumber from ImporterProvider ip " +
                                           " left join ImporterProviderAddress ia1 on ip.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                                           " left join ImporterProviderAddress ia2 on ip.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                                           " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2 " +
                                           " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId = 4 " +
                                           " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                           " where ip.LegacyProviderId = '" + model.ProviderId + "' AND ip.ImporterProviderId = '" + importerProviderId + "' and ip.MergeFlag = 1 and ip.FileId=" + fileId;
                    if (isNumeric)
                    {
                        importerQuery += " or ip.ImporterProviderId = '" + model.ProviderId + "'";
                    }

                    model.ImporterData = (from DataRow row in (ExportFile.RetriveDataTable(importerQuery)).Rows
                                          select new DataFieldsCompareFields()
                                          {
                                              ProviderId = row["ImporterProviderId"].ToString(),
                                              Email = row["EmailAddress"].ToString(),
                                              Fax = row["Fax"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                              Phone = row["Phone"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                              mAddress = row["MAddress"].ToString(),
                                              mCity = row["MCity"].ToString(),
                                              mState = row["MState"].ToString(),
                                              mZip = SplitZip(row["MZip"].ToString()),
                                              mCounty = row["MCounty"].ToString(),
                                              pAddress = row["PAddress"].ToString(),
                                              pCity = row["PCity"].ToString(),
                                              pState = row["PState"].ToString(),
                                              pZip = SplitZip(row["PZip"].ToString()),
                                              pCounty = row["PCounty"].ToString(),
                                              Name = row["DBAName"].ToString(),
                                              FirstName = row["FKAName"].ToString(),
                                              LastName = row["LAName"].ToString(),
                                              LicenseNumber = row["LicenseNumber"].ToString()
                                          }).ToList();
                }


                #region Added by Harry on 24-01-2022
                var Empt = _db.ImportFileUploadDtls.FirstOrDefault(mbox => mbox.FileId == fileId);
                if (Empt != null)
                {
                    model.EmptId = !string.IsNullOrEmpty(Empt.MembershipId) ? Convert.ToInt32(Empt.MembershipId) : 0;
                }

                if (model.Licenses != null && model.Licenses.Count > 0)
                {
                    var obj = model.Licenses.FirstOrDefault(m => m.MembershipId == model.EmptId);
                    if (obj != null)
                    {
                        model.EmptLicenseNumber = obj.MembershipNumber;
                    }
                }
                #endregion

            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare MembershipComparer", ex.Message);
            }
            return model;
        }

        public bool SaveMembershipReview(string lagacyProviderId, int importerProviderId, int userId, string comment, string action, string acceptString, string rejectString, string deferString,
            int fileId, ImporterProvider sData, ImportFileUploadDtl fileData)
        {
            LogFile.PrintLog("Start: Save Membership Review for ImporterProviderId-" + importerProviderId + ", ProviderId-" + lagacyProviderId);
            bool issuccess = false;
            try
            {
                var legId = lagacyProviderId;
                var legacyId = lagacyProviderId;
                string uniqueRefNo = (sData != null && !string.IsNullOrEmpty(sData.ProviderUniqueReferenceId)) ? sData.ProviderUniqueReferenceId : "";
                string
                    createdFor = (fileData != null && fileData.CustomerId > 0) ? fileData.CustomerId.ToString() : "";
                int? customerId = (fileData != null && fileData.CustomerId > 0) ? fileData.CustomerId : 0;
                string customerApiKey = (customerId > 0 && !string.IsNullOrEmpty(fileData.CustomerApiKey)) ? fileData.CustomerApiKey : "";
                long? providerEpicId = (sData != null && Code.isNumeric(sData.EpicId)) ? Convert.ToInt64(sData.EpicId) : 0;

                #region Get Unique No and Created For
                //var sData = _db.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == importerProviderId);
                //if (sData != null)
                //{
                //    if (!string.IsNullOrEmpty(sData.ProviderUniqueReferenceId))
                //    {
                //        uniqueRefNo = sData.ProviderUniqueReferenceId;
                //    }

                //    if (!string.IsNullOrEmpty(sData.EpicId))
                //    {
                //        long n;
                //        bool isNumeric = Int64.TryParse(sData.EpicId, out n);
                //        if (isNumeric)
                //        {
                //            providerEpicId = n;
                //        }
                //    }
                //}
                //var fileData = _db.ImportFileUploadDtls.FirstOrDefault(p => p.FileId == fileId);
                //if (fileData != null && fileData.CustomerId > 0)
                //{
                //    createdFor = fileData.CustomerId.ToString();
                //    customerId = fileData.CustomerId;

                //    if (customerId > 0 && !string.IsNullOrEmpty(fileData.CustomerApiKey))
                //    {
                //        customerApiKey = fileData.CustomerApiKey;
                //    }
                //}
                #endregion

                #region Add Record in ImporterReview
                LogFile.PrintLog($"Add ImpoerterReview Start");
                try
                {
                    using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                    {
                        var ir = new ImporterReview
                        {
                            ImporterProviderId = importerProviderId,
                            FeedId = importerProviderId,
                            UserId = userId,
                            Comment = !string.IsNullOrEmpty(comment) ? comment : "Commit from Memvership Review",
                            Action = action,
                            DataFieldReviewed = true,
                            MembershipReviewed = true
                        };
                        dbIum.ImporterReviews.Add(ir);
                        dbIum.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("CompareRepository SaveMembershipReview", "Line number: InnerExceptin: " + ex.InnerException + ", Message: " + ex.Message);
                }
                LogFile.PrintLog($"Add ImpoerterReview End");
                #endregion

                bool hasMsProfile = HasMsProfile(legacyId);
                if (action == "Commit" && !hasMsProfile)
                {
                    #region Commit
                    #region Add into ImporterProviderAction Table
                    LogFile.PrintLog($"Add ImpoerterProviderAction Start");
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var importerProviderAction = new Tbl_ImporterProviderAction
                            {
                                ImporterProviderId = importerProviderId,
                                StageId = 3,
                                StageName = "File Data Review",
                                Action = "Commit",
                                ActionBy = userId,
                                ActionDate = DateTime.Now
                            };
                            dbIum.Tbl_ImporterProviderAction.Add(importerProviderAction);
                            dbIum.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepository SaveMembershipReview", "Line number: InnerExceptin: " + ex.InnerException + ", Message: " + ex.Message);
                    }
                    LogFile.PrintLog($"Add ImpoerterProviderAction End");
                    #endregion

                    #region Add New Record to Legacy Table
                    using (CareLikeDbEntities dbLegacy = new CareLikeDbEntities())
                    {

                        LogFile.PrintLog($"Get Legacy Provider Start ");
                        var hasLegacyData = dbLegacy.Providers.FirstOrDefault(p => p.ProviderId == lagacyProviderId);
                        LogFile.PrintLog($"Get Legacy Provider End");
                        if (hasLegacyData == null)
                        {
                            LogFile.PrintLog($"Add Legacy provider start ");
                            if ((lagacyProviderId == importerProviderId.ToString()) || lagacyProviderId == "")
                            {
                                string importerQuery = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, NewFlag = 1 WHERE ImporterProviderId = " + importerProviderId + "";
                                try
                                {
                                    dbLegacy.Database.ExecuteSqlCommand(importerQuery);
                                }
                                catch
                                {

                                }
                            }
                            var importerData = dbLegacy.vw_NewImporterProvider.FirstOrDefault(v => v.PartyId == importerProviderId);
                            if (importerData != null)
                            {
                                //if ((lagacyProviderId == importerProviderId.ToString()) || lagacyProviderId == "")
                                //{
                                lagacyProviderId = (from DataRow row in (ExportFile.RetriveDataTable("SELECT ([dbo].[GenProviderId] ())")).Rows
                                                    select row["Column1"].ToString()).FirstOrDefault();
                                legacyId = lagacyProviderId;
                            //string legacyQuery = "INSERT INTO [dbo].[Provider]([ProviderId],[DBAName],[CreatedDate],NPI,CriticalAccessHospital,Taxonomy_Code,Taxonomy_Type,Taxonomy_Classification,Taxonomy_Specialization,PrimaryService) " + " VALUES ('" + lagacyProviderId + "','" + importerData.DBAName + "',Getdate(),'" + importerData.NPI + "','" + importerData.CriticalAccessHospital + "','" + importerData.Taxonomy_Code + "','" + importerData.Taxonomy_Type + "','" + importerData.Taxonomy_Classification + "','" + importerData.Taxonomy_Specialization + "','" + importerData.PrimaryService + "')";
                            //dbLegacy.Database.ExecuteSqlCommand(legacyQuery);
                            GoToEpicBaseId:
                                try
                                {
                                    //epicbaseproviderMax
                                    var epicbaseproviderMax = dbLegacy.Providers.Where(b => b.EpicBaseProviderId != null).Max(p => p.EpicBaseProviderId);
                                    if (epicbaseproviderMax != null && epicbaseproviderMax >= 0)
                                    {
                                        epicbaseproviderMax = epicbaseproviderMax + 1;
                                        var provider = new Provider
                                        {
                                            ProviderId = lagacyProviderId,
                                            DBAName = importerData.DBAName,
                                            CreatedDate = DateTime.Now,
                                            NPI = importerData.NPI,
                                            IsRemoved = false,
                                            CriticalAccessHospital = importerData.CriticalAccessHospital,
                                            Taxonomy_Code = importerData.Taxonomy_Code,
                                            Taxonomy_Type = importerData.Taxonomy_Type,
                                            Taxonomy_Classification = importerData.Taxonomy_Classification,
                                            Taxonomy_Specialization = importerData.Taxonomy_Specialization,
                                            PrimaryService = importerData.PrimaryService,
                                            ProviderUniqueReferenceId = uniqueRefNo,
                                            DisplayOnMs = true,
                                            CreatedBy = userId.ToString(),
                                            CreatedFor = createdFor,
                                            EpicBaseProviderId = epicbaseproviderMax
                                        };
                                        dbLegacy.Providers.Add(provider);
                                        dbLegacy.SaveChanges();
                                    }
                                    else
                                    {
                                        goto GoToEpicBaseId;
                                    }
                                }
                                catch
                                {
                                    goto GoToEpicBaseId;
                                }



                                string commonQuery = "";
                                if (!string.IsNullOrEmpty(importerData.SpAddress))
                                {
                                    string legacyAddressQuery = "INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],[CreatedDate]) " +
                                        " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Physical_Address + ",'" + importerData.SpAddress + "','" + importerData.SpZip + "','" + importerData.SpCity + "','" + importerData.SpState + "','',Getdate())";
                                    commonQuery += legacyAddressQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyAddressQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.SmAddress))
                                {
                                    string legacyAddressQuery = "INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],[CreatedDate]) " +
                                        " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Mailing_Address + ",'" + importerData.SmAddress + "','" + importerData.SmZip + "','" + importerData.SmCity + "','" + importerData.SpZip + "','',Getdate())";
                                    commonQuery += legacyAddressQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyAddressQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.Phone))
                                {
                                    string legacyPhoneQuery = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                           " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.Phone + ",'" + importerData.Phone + "',Getdate())";
                                    commonQuery += legacyPhoneQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyPhoneQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.Fax))
                                {
                                    string legacyPhoneQuery = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                           " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.Fax + ",'" + importerData.Fax + "',Getdate())";
                                    commonQuery += legacyPhoneQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyPhoneQuery);
                                }
                                //if (!string.IsNullOrEmpty(importerData.Fax))
                                //{
                                //    string legacyPhoneQuery = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                //           " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.SecureFax + ",'" + importerData.Fax + "',Getdate())";
                                //    commonQuery += legacyPhoneQuery + "   ";
                                //    //_db.Database.ExecuteSqlCommand(legacyPhoneQuery);
                                //}
                                if (!string.IsNullOrEmpty(importerData.EmailAddress))
                                {
                                    string legacyEmailQuery = "INSERT INTO [dbo].[ProviderEmail]([EmailId],[ProviderId],[EmailTypeId],[EmailAddress],[CreatedDate])" +
                                        " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "',1,'" + importerData.EmailAddress + "',Getdate())";
                                    commonQuery += legacyEmailQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyEmailQuery);
                                }
                                string importerQuery = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, NewFlag = 1, LegacyProviderId = '" + legacyId + "' WHERE ImporterProviderId = " + importerProviderId + "";
                                commonQuery += importerQuery + "   ";
                                try
                                {
                                    dbLegacy.Database.ExecuteSqlCommand(commonQuery);
                                }
                                catch
                                { }
                            }
                            //}
                            LogFile.PrintLog($"Add Legacy provider End ");
                        }
                        else
                        {
                            LogFile.PrintLog($"Update Legacy provider start ");
                            string importerQuery = "UPDATE ImporterProvider SET ApprovedFlag = 1, MergeFlag = 1, UpdateFlag = 1, LegacyProviderId = '" + legacyId + "' WHERE ImporterProviderId = " + importerProviderId + "";
                            try
                            {
                                dbLegacy.Database.ExecuteSqlCommand(importerQuery);
                            }
                            catch { }

                            //HL812 [Start]
                            var hasLegacyDataAddress = dbLegacy.ProviderAddresses.FirstOrDefault(p => p.ProviderId == lagacyProviderId);
                            if (hasLegacyDataAddress == null)
                            {
                                LogFile.PrintLog($"Add Legacy provider Address start ");

                                string importerQuery1 = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, NewFlag = 1 WHERE ImporterProviderId = " + importerProviderId + "";
                                try
                                {
                                    dbLegacy.Database.ExecuteSqlCommand(importerQuery1);
                                }
                                catch
                                {

                                }
                                var importerData = dbLegacy.vw_NewImporterProvider.FirstOrDefault(v => v.PartyId == importerProviderId);
                                if (importerData != null)
                                {
                                   
                                    string commonQuery = "";
                                    if (!string.IsNullOrEmpty(importerData.SpAddress))
                                    {
                                        string legacyAddressQuery = "INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],[CreatedDate]) " +
                                            " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Physical_Address + ",'" + importerData.SpAddress + "','" + importerData.SpZip + "','" + importerData.SpCity + "','" + importerData.SpState + "','',Getdate())";
                                        commonQuery += legacyAddressQuery + "   ";
                                        //_db.Database.ExecuteSqlCommand(legacyAddressQuery);
                                    }
                                    if (!string.IsNullOrEmpty(importerData.SmAddress))
                                    {
                                        string legacyAddressQuery = "INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],[CreatedDate]) " +
                                            " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Mailing_Address + ",'" + importerData.SmAddress + "','" + importerData.SmZip + "','" + importerData.SmCity + "','" + importerData.SpZip + "','',Getdate())";
                                        commonQuery += legacyAddressQuery + "   ";
                                        //_db.Database.ExecuteSqlCommand(legacyAddressQuery);
                                    }

                                    string importerQuery2 = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, NewFlag = 1, LegacyProviderId = '" + legacyId + "' WHERE ImporterProviderId = " + importerProviderId + "";
                                    commonQuery += importerQuery2 + "   ";
                                    try
                                    {
                                        dbLegacy.Database.ExecuteSqlCommand(commonQuery);
                                    }
                                    catch
                                    { }

                                }

                                LogFile.PrintLog($"Add Legacy provider Address end ");
                            }
                                //HL812 [End]

                                LogFile.PrintLog($"Update Legacy provider end");
                        }
                    }
                    #endregion

                    var isClaimedProvider = IsClaimed(lagacyProviderId);
                    if (isClaimedProvider == false)
                    {
                        #region Save Data into LegacyTable
                        if (!string.IsNullOrEmpty(acceptString))
                        {
                            acceptString = acceptString.TrimEnd(',');
                            using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                            {
                                bool hasSubstitutionvalue = false;
                                foreach (var item in acceptString.Split(','))
                                {
                                    string QueryString = "";
                                    var reviewHistory = _db.ImporterDataFieldReviewHistories.Where(m => m.ImporterProviderId == importerProviderId && m.ColumnName == item).OrderBy(m => m.Date).FirstOrDefault();
                                    if (reviewHistory == null || (reviewHistory != null && reviewHistory.Action != "Reject"))
                                    {
                                        switch (item)
                                        {
                                            case "DBAName":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 1, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[Provider] SET [DBAName] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate(), Modifier='"+ fileData.FileName + "', ModifierBy='Feed' where [ProviderId]='" + lagacyProviderId + "'"; // hl-338 Added modifier and ModifierBy to Provider Update
                                                }
                                                break;
                                            case "FKAName":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 2, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[Provider] SET [FKAName] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate(), Modifier='"+ fileData.FileName + "', ModifierBy='Feed' where [ProviderId]='" + lagacyProviderId + "'"; // hl-338 Added modifier and ModifierBy to Provider Update
                                                }
                                                break;
                                            case "LAName":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 3, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[Provider] SET [LAName] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate(), Modifier='"+ fileData.FileName + "', ModifierBy='Feed'  where [ProviderId]='" + lagacyProviderId + "'"; // hl-338 Added modifier and ModifierBy to Provider Update
                                                }
                                                break;
                                            case "PAddress":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 5, 1, " + customerId + ", '" + createdFor + "')  ";
                                                    QueryString = " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 7, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [Address] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                                }
                                                break;
                                            case "PCity":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 10, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [City] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                                }
                                                break;
                                            case "PState":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 11, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [State] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                                }
                                                break;
                                            case "PCounty":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 15, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [County] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                                }
                                                break;
                                            case "PZip":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 9, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [PostalCode] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Physical_Address;
                                                }
                                                break;
                                            case "MAddress":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 5, 2, " + customerId + ", '" + createdFor + "')  ";
                                                    QueryString = " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 7, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;

                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [Address] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                                }
                                                break;
                                            case "MCity":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 10, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [City] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                                }
                                                break;
                                            case "MState":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 11, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [State] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                                }
                                                break;
                                            case "MCounty":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 15, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [County] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                                }
                                                break;
                                            case "MZip":
                                                if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                {
                                                    QueryString += " INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 9, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    hasSubstitutionvalue = true;
                                                }
                                                else
                                                {
                                                    QueryString = "Update [dbo].[ProviderAddress] SET [PostalCode] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and AddressTypeId=" + (int)Enum.ProviderAddressTypeEnum.Mailing_Address;
                                                }
                                                break;
                                            case "EmailAddress":
                                                var hasEmailData = _db.ProviderEmails.FirstOrDefault(p => p.ProviderId == lagacyProviderId && p.EmailTypeId == 1);
                                                if (hasEmailData != null)
                                                {
                                                    if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                    {
                                                        hasSubstitutionvalue = true;
                                                        //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, APIId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 0, 16, 1, " + customerId + ", '" + createdFor + "')  ";
                                                        QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 17, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    }
                                                    else
                                                    {
                                                        QueryString = "Update Top(1) [dbo].[ProviderEmail] SET [EmailAddress] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and EmailTypeId=1";
                                                    }
                                                }
                                                else
                                                {
                                                    if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                    {
                                                        hasSubstitutionvalue = true;
                                                        //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 16, 1, " + customerId + ", '" + createdFor + "')  ";
                                                        QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 17, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()) + "', 1, " + customerId + ", '" + createdFor + "')  ";
                                                    }
                                                    else
                                                    {
                                                        QueryString = "INSERT INTO [dbo].[ProviderEmail]([EmailId],[ProviderId],[EmailTypeId],[EmailAddress],[CreatedDate]) " +
                                                               " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "',1,'" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',GetDate())";
                                                    }
                                                }
                                                break;
                                            case "Phone":
                                                var hasPhoneData = _db.ProviderPhones.FirstOrDefault(p => p.ProviderId == lagacyProviderId && p.PhoneTypeId == 2);
                                                if (hasPhoneData != null)
                                                {
                                                    if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                    {
                                                        hasSubstitutionvalue = true;
                                                        //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 18, 1, " + customerId + ", '" + createdFor + "')  ";
                                                        QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 19, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    }
                                                    else
                                                    {
                                                        QueryString = "Update Top(1) [dbo].[ProviderPhone] SET [PhoneNumber] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "' and PhoneTypeId=" + (int)Enum.ProviderPhoneTypeEnum.Phone;
                                                    }
                                                }
                                                else
                                                {
                                                    if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                    {
                                                        hasSubstitutionvalue = true;
                                                        //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 18, 1, " + customerId + ", '" + createdFor + "')  ";
                                                        QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 19, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', 2, " + customerId + ", '" + createdFor + "')  ";
                                                    }
                                                    else
                                                    {
                                                        QueryString = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                                               " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)ProviderPhoneTypeEnum.Phone + ",'" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',GetDate())";
                                                    }
                                                }
                                                break;
                                            case "Fax":
                                                var hasFaxData = _db.ProviderPhones.FirstOrDefault(p => p.ProviderId == lagacyProviderId && p.PhoneTypeId == 4);
                                                if (hasFaxData != null)
                                                {
                                                    if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                    {
                                                        hasSubstitutionvalue = true;
                                                        //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 18, 1, " + customerId + ", '" + createdFor + "')  ";
                                                        QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 19, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', 4, " + customerId + ", '" + createdFor + "')  ";
                                                    }
                                                    else
                                                    {
                                                        QueryString = "Update Top(1) [dbo].[ProviderPhone] SET [PhoneNumber] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', ModifiedDate = GetDate() where [ProviderId]='" + lagacyProviderId + "' and PhoneTypeId=" + (int)Enum.ProviderPhoneTypeEnum.Fax;
                                                    }
                                                }
                                                else
                                                {
                                                    if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                    {
                                                        hasSubstitutionvalue = true;
                                                        //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 18, 1, " + customerId + ", '" + createdFor + "')  ";
                                                        QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 19, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', 4, " + customerId + ", '" + createdFor + "')  ";
                                                    }
                                                    else
                                                    {
                                                        QueryString = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                                               " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)ProviderPhoneTypeEnum.Fax + ",'" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',GetDate())";
                                                    }
                                                }
                                                break;
                                                //case "Secure Fax":
                                                //    var hasSecureFaxData = _db.ProviderPhones.FirstOrDefault(p => p.ProviderId == lagacyProviderId && p.PhoneTypeId == 5);
                                                //    if (hasSecureFaxData != null)
                                                //    {
                                                //        if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                //        {
                                                //            hasSubstitutionvalue = true;
                                                //            //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 18, 1, " + customerId + ", '" + createdFor + "')  ";
                                                //            QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 19, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', 4, " + customerId + ", '" + createdFor + "')  ";
                                                //        }
                                                //        else
                                                //            QueryString = "Update Top(1) [dbo].[ProviderPhone] SET [PhoneNumber] = '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', ModifiedDate = GetDate() where [ProviderId]='" + lagacyProviderId + "' and PhoneTypeId=" + (int)Enum.ProviderPhoneTypeEnum.Fax;
                                                //    }
                                                //    else
                                                //    {
                                                //        if (reviewHistory != null && reviewHistory.Action == "Substitution")
                                                //        {
                                                //            hasSubstitutionvalue = true;
                                                //            //QueryString = "INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 18, 1, " + customerId + ", '" + createdFor + "')  ";
                                                //            QueryString = "  INSERT INTO ProviderSubstitutions (ProviderId, FieldKey, ValueString, ValueInt, CustomerId, CreatedBy) VALUES('" + lagacyProviderId + "', 19, '" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', 4, " + customerId + ", '" + createdFor + "')  ";
                                                //        }
                                                //        else
                                                //        {
                                                //            QueryString = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                                //                   " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)ProviderPhoneTypeEnum.Fax + ",'" + GetMembershipSingalValue(item, false, importerProviderId.ToString()).Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',GetDate())";
                                                //        }
                                                //    }
                                                //    break;
                                        }
                                    }

                                    if (!string.IsNullOrEmpty(QueryString))
                                    {
                                        try
                                        {
                                            // HL-338 Check if QueryString already contains the Provider update statement
                                            //QueryString += $"  Update [dbo].[Provider] SET ModifiedDate = Getdate(), Modifier='{fileData.FileName}', ModifierBy='Feed' where [ProviderId]='" + lagacyProviderId + "'";
                                            if (!QueryString.Contains("Update [dbo].[Provider] SET"))
                                            {
                                                // Append the update statement if it doesn't already exist
                                                QueryString += $"  Update [dbo].[Provider] SET ModifiedDate = Getdate(), Modifier='{fileData.FileName}', ModifierBy='Feed' where [ProviderId]='" + lagacyProviderId + "'";
                                            }
                                           
                                            var res = dbIum.Database.ExecuteSqlCommand(QueryString);
                                            if (res.ToString() == "Expression has been evaluated and has no value")
                                            {
                                                LogFile.PrintLog("CompareRepository SaveMembershipReview Save Data into LegacyTable: No record update for " + item + " of ProviderId: " + legacyId);
                                            }
                                        }
                                        catch
                                        {
                                            LogFile.AddException("CompareRepository SaveMembershipReview", "No record update for " + item + " of ProviderId: " + legacyId);
                                        }
                                    }
                                }

                                #region Update Reference Number
                                if (!string.IsNullOrEmpty(uniqueRefNo))
                                {
                                    string query = "Update [dbo].[Provider] SET ProviderUniqueReferenceId = '" + uniqueRefNo + "', ModifiedDate = Getdate() where [ProviderId]='" + lagacyProviderId + "'";
                                    var res = dbIum.Database.ExecuteSqlCommand(query);
                                }
                                #endregion

                                #region Manage Provider Substitution
                                if (hasSubstitutionvalue && !string.IsNullOrEmpty(createdFor))
                                {
                                    SaveProviderSubstitutions(fileId, legacyId, createdFor);
                                }
                                #endregion
                            }
                        }
                        #endregion

                        #region Save Secondary Address If exist
                        AddOrUpdateSecondaryAddress(fileId, legacyId);
                        #endregion
                    }

                    #region Update MergeFlag, LegacyProviderId in Importer Tables
                    using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                    {
                        string importerTableQuery = "Update ImporterProvider set IsLegacyData = 1, LegacyProviderId = '" + legacyId + "' where ImporterProviderId = " + importerProviderId;
                        dbIum.Database.ExecuteSqlCommand(importerTableQuery);
                    }

                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var importerData = dbIum.ImporterProviders.Where(p => p.FileId == fileId && p.LegacyProviderId == lagacyProviderId).ToList();
                            if (importerData.Any() && importerData.Count() > 1)
                            {
                                string importerUpdateQuery = "Update ImporterProvider set IsLegacyData = 1, PartialActive = 1 where FileId = " + fileId + " and LegacyProviderId = '" + lagacyProviderId + "'";
                                dbIum.Database.ExecuteSqlCommand(importerUpdateQuery);

                                foreach (var item in importerData)
                                {
                                    var reviewData = dbIum.ImporterReviews.FirstOrDefault(p => p.ImporterProviderId == item.ImporterProviderId && p.DataFieldReviewed == true && p.MembershipReviewed == false);
                                    if (reviewData != null)
                                    {
                                        #region Add Record in ImporterReview
                                        var auto_ir = new ImporterReview
                                        {
                                            ImporterProviderId = item.ImporterProviderId,
                                            FeedId = importerProviderId,
                                            UserId = userId,
                                            Comment = "Auto Final Review",
                                            Action = action,
                                            DataFieldReviewed = true,
                                            MembershipReviewed = true
                                        };
                                        dbIum.ImporterReviews.Add(auto_ir);
                                        dbIum.SaveChanges();
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepository SaveMembershipReview Update IsLegacyData in Importer Tables", ex.Message);
                    }
                    #endregion

                    #region Save Profile
                    SaveProviderProfileAndMembership(userId, fileId, importerProviderId, legacyId);
                    #endregion

                    #region Update Rating
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            LogFile.PrintLog("Save Ratings for ImporterProviderId-" + importerProviderId + ", ProviderId-" + lagacyProviderId);
                            dbIum.SP_SaveLegacyRatings(importerProviderId, lagacyProviderId, userId);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepository SaveMembershipReview Update Rating", ex.Message);
                    }
                    #endregion

                    #region Save Award
                    if (IsAwardFile(fileId))
                    {
                        SaveProviderAwards(importerProviderId, legacyId);
                        //SaveProviderMembership(userId, importerProviderId, legacyId);
                    }
                    #endregion

                    #region Add Importer Provider Action Log
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var actionList = dbIum.Tbl_ImporterProviderActionLog.Where(m => m.ImporterProviderId == importerProviderId && m.StageId == 2 && m.IsAccepted == true).ToList();
                            if (actionList != null && actionList.Any())
                            {
                                foreach (var aItem in actionList)
                                {
                                    var actionModel = new Tbl_ImporterProviderActionLog
                                    {
                                        ImporterProviderId = importerProviderId,
                                        FieldName = aItem.FieldName,
                                        OldValue = aItem.OldValue,
                                        NewValue = aItem.NewValue,
                                        IsCommitted = true,
                                        IsAccepted = false,
                                        IsRejetcted = false,
                                        IsDiffered = false,
                                        StageId = 3,
                                        ActionBy = userId,
                                        ActionDate = DateTime.Now
                                    };
                                    dbIum.Tbl_ImporterProviderActionLog.Add(actionModel);
                                    dbIum.SaveChanges();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepo SaveMembershipReview Add Importer Provider Action Log", ex.Message);
                    }
                    #endregion

                    #region Manage Provider Contacts and Substitutions
                    if (!string.IsNullOrEmpty(createdFor))
                    {
                        SaveProviderContacts(fileId, legacyId);
                    }
                    #endregion

                    #region Manage Provider EpicId
                    if (!string.IsNullOrEmpty(customerApiKey) && providerEpicId > 0)
                    {
                        SaveProviderEpicId(legacyId, customerApiKey, Convert.ToInt64(providerEpicId));
                    }
                    #endregion

                    SaveProviderSecureFax(importerProviderId, legacyId);
                    SaveMultipleResponseOptions(importerProviderId, legacyId); //Behavioral Health Response options & Medical Equipments responses
                    #endregion

                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            dbIum.UpdateStaticTable(legacyId);
                            dbIum.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepo SaveMembershipReview UpdateStaticTable", ex.Message);
                    }
                }
                else
                {
                    #region Commit
                    #region Add into ImporterProviderAction Table
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var importerProviderAction = new Tbl_ImporterProviderAction
                            {
                                ImporterProviderId = importerProviderId,
                                StageId = 3,
                                StageName = "File Data Review",
                                Action = "Commit",
                                ActionBy = userId,
                                ActionDate = DateTime.Now
                            };
                            dbIum.Tbl_ImporterProviderAction.Add(importerProviderAction);
                            dbIum.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepository SaveMembershipReview", "Line number: InnerExceptin: " + ex.InnerException + ", Message: " + ex.Message);
                    }

                    #endregion

                    #region Update MergeFlag, LegacyProviderId in Importer Tables
                    using (CareLikeDbEntities dbLegacy = new CareLikeDbEntities())
                    {
                        var hasLegacyData = dbLegacy.Providers.FirstOrDefault(p => p.ProviderId == lagacyProviderId);
                        if (hasLegacyData != null)
                        {
                            string importerQuery = "UPDATE ImporterProvider SET ApprovedFlag = 1, MergeFlag = 1, UpdateFlag = 1, IsLegacyData = 1, LegacyProviderId = '" + legacyId + "' WHERE ImporterProviderId = " + importerProviderId + "";
                            try
                            {
                                dbLegacy.Database.ExecuteSqlCommand(importerQuery);
                            }
                            catch { }
                        }
                    }

                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var importerData = dbIum.ImporterProviders.Where(p => p.FileId == fileId && p.LegacyProviderId == lagacyProviderId).ToList();
                            if (importerData.Any() && importerData.Count() > 1)
                            {
                                string importerUpdateQuery = "Update ImporterProvider set IsLegacyData = 1, PartialActive = 1 where FileId = " + fileId + " and LegacyProviderId = '" + lagacyProviderId + "'";
                                dbIum.Database.ExecuteSqlCommand(importerUpdateQuery);

                                foreach (var item in importerData)
                                {
                                    var reviewData = dbIum.ImporterReviews.FirstOrDefault(p => p.ImporterProviderId == item.ImporterProviderId && p.DataFieldReviewed == true && p.MembershipReviewed == false);
                                    if (reviewData != null)
                                    {
                                        #region Add Record in ImporterReview
                                        var auto_ir = new ImporterReview
                                        {
                                            ImporterProviderId = item.ImporterProviderId,
                                            FeedId = importerProviderId,
                                            UserId = userId,
                                            Comment = "Auto Final Review",
                                            Action = action,
                                            DataFieldReviewed = true,
                                            MembershipReviewed = true
                                        };
                                        dbIum.ImporterReviews.Add(auto_ir);
                                        dbIum.SaveChanges();
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepository SaveMembershipReview Update IsLegacyData in Importer Tables", ex.Message);
                    }
                    #endregion

                    SaveProviderSecureFax(importerProviderId, legacyId);
                    #endregion
                }
                UpdateProviderLatLong(importerProviderId, legacyId);
                issuccess = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveMembershipReview", ex.Message + ", FileId: " + fileId + ", ProviderId: " + lagacyProviderId + ", ImporterProviderId: " + importerProviderId + "");
                issuccess = false;
            }
            LogFile.PrintLog("End: Save Membership Review for ImporterProviderId-" + importerProviderId + ", ProviderId-" + lagacyProviderId);
            return issuccess;
        }

        public string GetMembershipSingalValue(string colName, bool isLagacy, string providerId)
        {
            string value = "";
            string lagacyQuery = "select " + colName + " from (select p.DBAName,p.FKAName, p.LAName, pa.Address as PAddress, pa.City as PCity, pa.State as PState, pa.County as PCounty, pa.PostalCode as PZip " +
                                        " , pa1.Address as MAddress, pa1.City as MCity, pa1.State as MState, pa1.County as MCounty, pa1.PostalCode as MZip " +
                                        " , pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                        " from Provider p " +
                                        " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                        " left join ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                        " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                        " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                        " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                        " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1 " +
                                        " where p.ProviderId = '" + providerId + "') as tbl";

            string importerQuery = "select " + colName + " from (select ip.DBAName,ip.FKAName, ip.LAName, (coalesce(ia1.Address1, '') + coalesce(' ' + ia1.Address2,'')) as PAddress, ia1.City as PCity," +
                                        " ia1.State as PState, ia1.County as PCounty, ia1.PostalCode as PZip " +
                                        " , (coalesce(ia2.Address1, '') + coalesce(' ' + ia2.Address2,'')) as MAddress, ia2.City as MCity, ia2.State as MState, ia2.County as MCounty, ia2.PostalCode as MZip " +
                                        " , ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax,  ipe.EmailAddress, ip.ImporterProviderId from ImporterProvider ip " +
                                        " left join ImporterProviderAddress ia1 on ip.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                                        " left join ImporterProviderAddress ia2 on ip.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                                        " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2 " +
                                        " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId = 4 " +
                                        " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                        " where ip.ImporterProviderId  = '" + providerId + "' ) as tbl";
            if (isLagacy)
            {
                value = (from DataRow row in (ExportFile.RetriveDataTable(lagacyQuery)).Rows
                         select

                              row[colName].ToString()
                  ).FirstOrDefault();
            }
            else
            {
                value = (from DataRow row in (ExportFile.RetriveDataTable(importerQuery)).Rows
                         select

                              row[colName].ToString()
                      ).FirstOrDefault();
            }
            return (value != null ? value.Replace("'", "''") : "");
        }


        public string GetBlankLagacyRecord(string acceptString, string providerId)
        {
            string value = "";
            var acceptValus = acceptString.Split(',').Select(e => $"(case when {e} is null or {e} = '' then '{e},' else '' end)");

            string concatenatedString = string.Join(" + ", acceptValus);
            concatenatedString = concatenatedString.EndsWith(",") ? concatenatedString.Substring(0, concatenatedString.Length - 2) : concatenatedString;

            string lagacyQuery = "select " + concatenatedString + " as acceptString from (select p.DBAName,p.FKAName, p.LAName, pa.Address as PAddress, pa.City as PCity, pa.State as PState, pa.County as PCounty, pa.PostalCode as PZip " +
                                        " , pa1.Address as MAddress, pa1.City as MCity, pa1.State as MState, pa1.County as MCounty, pa1.PostalCode as MZip " +
                                        " , pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                        " from Provider p " +
                                        " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                        " left join ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                        " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                        " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                        " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                        " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1 " +
                                        " where p.ProviderId = '" + providerId + "') as tbl";

            value = (from DataRow row in (ExportFile.RetriveDataTable(lagacyQuery)).Rows
                     select

                          row["acceptString"].ToString()
                  ).FirstOrDefault();

            return (value != null ? value.Replace("'", "''") : "");
        }
        #endregion

        public bool SetMsFileRule(int userId, int fileId, string server)
        {
            #region Save Rule User Mapping
            var ruleId = 32; // License Number Rule //[32 For Prod] //[23] for Dev
            if (!string.IsNullOrEmpty(server) && server == "dev")
            {
                ruleId = 23;
            }

            var mappedRule = _db.ImporterRuleFileMappings.FirstOrDefault(p => p.GroupId == ruleId && p.FileId == fileId && p.UserId == userId);
            if (mappedRule == null)
            {
                var userRules = new ImporterRuleFileMapping
                {
                    GroupId = ruleId,
                    UserId = userId,
                    FileId = fileId,
                    CreatedDate = DateTime.Now
                };
                _db.ImporterRuleFileMappings.Add(userRules);
                _db.SaveChanges();
            }
            #endregion
            return true;
        }

        #region Ms Record List
        public List<MsOneToOneList> GetOneToOneMsRecords(int fileId, int userId)
        {
            var result = new List<MsOneToOneList>();
            try
            {
                using (CareLikeDbEntities _Msdb = DbContext.DbEntities())
                {
                    result = _Msdb.SP_MsBulkUpload(userId, fileId).Select(e =>
                    new MsOneToOneList
                    {
                        PartyId = e.PartyId,
                        ProviderId = e.ProviderId
                    }).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetMembershipProviders", ex.Message);
            }
            return result;
        }

        public List<MsUnmatchedList> GetMsUnmatchedMsRecords(int fileId, int userId)
        {
            var result = new List<MsUnmatchedList>();
            try
            {
                using (CareLikeDbEntities _Msdb = DbContext.DbEntities())
                {
                    result = _Msdb.SP_GetMsUnmatchedPartyId(userId, fileId).Select(e =>
                    new MsUnmatchedList
                    {
                        PartyId = e.Value
                    }).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetMembershipProviders", ex.Message);
            }
            return result;
        }
        #endregion

        #region Commit Ms Record to Legacy
        public bool SaveMsRecords(string lagacyProviderId, int importerProviderId, int userId, string comment, string action, int fileId, out string provId)
        {
            LogFile.PrintLog("Start: Save Membership Review of MS for ImporterProviderId-" + importerProviderId + ", ProviderId-" + lagacyProviderId);
            bool issuccess = false;
            var legacyId = lagacyProviderId;
            try
            {
                var legId = lagacyProviderId;
                #region Add Record in ImporterReview
                try
                {
                    using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                    {
                        var ir = new ImporterReview
                        {
                            ImporterProviderId = importerProviderId,
                            FeedId = importerProviderId,
                            UserId = userId,
                            Comment = "Commit from Ms Review",
                            Action = action,
                            DataFieldReviewed = true,
                            MembershipReviewed = true
                        };
                        dbIum.ImporterReviews.Add(ir);
                        dbIum.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("Compare SaveMsRecords", "Line number: InnerExceptin: " + ex.InnerException + ", Message: " + ex.Message);
                }

                #endregion

                if (action == "Commit")
                {
                    #region Commit
                    #region Add into ImporterProviderAction Table
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var importerProviderAction = new Tbl_ImporterProviderAction
                            {
                                ImporterProviderId = importerProviderId,
                                StageId = 3,
                                StageName = "Ms Review",
                                Action = "Commit",
                                ActionBy = userId,
                                ActionDate = DateTime.Now
                            };
                            dbIum.Tbl_ImporterProviderAction.Add(importerProviderAction);
                            dbIum.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Compare SaveMsRecords", "Line number: InnerExceptin: " + ex.InnerException + ", Message: " + ex.Message);
                    }
                    #endregion

                    #region Add New Record to Legacy Table
                    using (CareLikeDbEntities dbLegacy = new CareLikeDbEntities())
                    {
                        var hasLegacyData = dbLegacy.Providers.FirstOrDefault(p => p.ProviderId == lagacyProviderId);
                        if (hasLegacyData == null)
                        {
                            if ((lagacyProviderId == importerProviderId.ToString()) || lagacyProviderId == "")
                            {
                                string importerQuery = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, NewFlag = 1 WHERE ImporterProviderId = " + importerProviderId + "";
                                try
                                {
                                    dbLegacy.Database.ExecuteSqlCommand(importerQuery);
                                }
                                catch
                                {

                                }
                            }
                            var importerData = dbLegacy.vw_NewImporterProvider.FirstOrDefault(v => v.PartyId == importerProviderId);
                            if (importerData != null)
                            {
                                //if ((lagacyProviderId == importerProviderId.ToString()) || lagacyProviderId == "")
                                //{
                                lagacyProviderId = (from DataRow row in (ExportFile.RetriveDataTable("SELECT ([dbo].[GenProviderId] ())")).Rows
                                                    select row["Column1"].ToString()).FirstOrDefault();
                                legacyId = lagacyProviderId;

                            //string legacyQuery = "INSERT INTO [dbo].[Provider]([ProviderId],[DBAName],[CreatedDate],NPI,CriticalAccessHospital,Taxonomy_Code,Taxonomy_Type,Taxonomy_Classification,Taxonomy_Specialization,PrimaryService) " + " VALUES ('" + lagacyProviderId + "','" + importerData.DBAName + "',Getdate(),'" + importerData.NPI + "','" + importerData.CriticalAccessHospital + "','" + importerData.Taxonomy_Code + "','" + importerData.Taxonomy_Type + "','" + importerData.Taxonomy_Classification + "','" + importerData.Taxonomy_Specialization + "','" + importerData.PrimaryService + "')";
                            //dbLegacy.Database.ExecuteSqlCommand(legacyQuery);

                            GoToMSEpicBaseId:
                                try
                                {
                                    var epicbaseproviderMax = dbLegacy.Providers.Where(b => b.EpicBaseProviderId != null).Max(p => p.EpicBaseProviderId);
                                    if (epicbaseproviderMax != null && epicbaseproviderMax >= 0)
                                    {
                                        epicbaseproviderMax = epicbaseproviderMax + 1;
                                        var provider = new Provider
                                        {
                                            ProviderId = lagacyProviderId,
                                            DBAName = importerData.DBAName,
                                            CreatedDate = DateTime.Now,
                                            NPI = importerData.NPI,
                                            IsRemoved = false,
                                            CriticalAccessHospital = importerData.CriticalAccessHospital,
                                            Taxonomy_Code = importerData.Taxonomy_Code,
                                            Taxonomy_Type = importerData.Taxonomy_Type,
                                            Taxonomy_Classification = importerData.Taxonomy_Classification,
                                            Taxonomy_Specialization = importerData.Taxonomy_Specialization,
                                            PrimaryService = importerData.PrimaryService,
                                            DisplayOnMs = true,
                                            CreatedBy = userId.ToString(),
                                            EpicBaseProviderId = epicbaseproviderMax
                                        };
                                        dbLegacy.Providers.Add(provider);
                                        dbLegacy.SaveChanges();
                                    }
                                    else
                                    {
                                        goto GoToMSEpicBaseId;
                                    }
                                }
                                catch
                                {
                                    goto GoToMSEpicBaseId;
                                }

                                string commonQuery = "";
                                if (!string.IsNullOrEmpty(importerData.SpAddress))
                                {
                                    string legacyAddressQuery = "INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],[CreatedDate]) " +
                                        " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Physical_Address + ",'" + importerData.SpAddress + "','" + importerData.SpZip + "','" + importerData.SpCity + "','" + importerData.SpState + "','',Getdate())";

                                    commonQuery += legacyAddressQuery + "   ";

                                    //_db.Database.ExecuteSqlCommand(legacyAddressQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.SmAddress))
                                {
                                    string legacyAddressQuery = "INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],[CreatedDate]) " +
                                        " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Mailing_Address + ",'" + importerData.SmAddress + "','" + importerData.SmZip + "','" + importerData.SmCity + "','" + importerData.SpZip + "','',Getdate())";
                                    commonQuery += legacyAddressQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyAddressQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.Phone))
                                {
                                    string legacyPhoneQuery = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                           " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.Phone + ",'" + importerData.Phone + "',Getdate())";

                                    commonQuery += legacyPhoneQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyPhoneQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.Fax))
                                {
                                    string legacyPhoneQuery = "INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                           " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.Fax + ",'" + importerData.Fax + "',Getdate())";
                                    commonQuery += legacyPhoneQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyPhoneQuery);
                                }
                                if (!string.IsNullOrEmpty(importerData.EmailAddress))
                                {
                                    string legacyEmailQuery = "INSERT INTO [dbo].[ProviderEmail]([EmailId],[ProviderId],[EmailTypeId],[EmailAddress],[CreatedDate])" +
                                        " VALUES ('" + Guid.NewGuid().ToString() + "','" + lagacyProviderId + "',1,'" + importerData.EmailAddress + "',Getdate())";
                                    commonQuery += legacyEmailQuery + "   ";
                                    //_db.Database.ExecuteSqlCommand(legacyEmailQuery);
                                }
                                string importerQuery = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, NewFlag = 1, LegacyProviderId = '" + legacyId + "' WHERE ImporterProviderId = " + importerProviderId + "";
                                commonQuery += importerQuery + "   ";
                                try
                                {
                                    dbLegacy.Database.ExecuteSqlCommand(commonQuery);
                                }
                                catch
                                { }
                            }
                            //}
                        }
                        else
                        {
                            string importerQuery = "UPDATE ImporterProvider set ApprovedFlag = 1, MergeFlag = 1, UpdateFlag = 1, LegacyProviderId = '" + legacyId + "' WHERE ImporterProviderId = " + importerProviderId + "";
                            try
                            {
                                dbLegacy.Database.ExecuteSqlCommand(importerQuery);
                            }
                            catch { }
                        }
                    }
                    #endregion

                    #region Save Secondary Address If exist
                    AddOrUpdateSecondaryAddress(fileId, legacyId);
                    #endregion

                    #region Update MergeFlag, LegacyProviderId in Importer Tables
                    using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                    {
                        string importerTableQuery = "Update ImporterProvider set IsLegacyData = 1, LegacyProviderId = '" + legacyId + "' where ImporterProviderId = " + importerProviderId;
                        dbIum.Database.ExecuteSqlCommand(importerTableQuery);
                    }

                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var localData = dbIum.ImporterProviders.Where(p => p.FileId == fileId && p.LegacyProviderId == lagacyProviderId).ToList();
                            if (localData.Any() && localData.Count() > 1)
                            {
                                string importerUpdateQuery = "Update ImporterProvider set IsLegacyData = 1, PartialActive = 1 where FileId = " + fileId + " and LegacyProviderId = '" + lagacyProviderId + "'";
                                dbIum.Database.ExecuteSqlCommand(importerUpdateQuery);

                                foreach (var item in localData)
                                {
                                    var reviewData = dbIum.ImporterReviews.FirstOrDefault(p => p.ImporterProviderId == item.ImporterProviderId && p.DataFieldReviewed == true && p.MembershipReviewed == false);
                                    if (reviewData != null)
                                    {
                                        #region Add Record in ImporterReview
                                        var auto_ir = new ImporterReview
                                        {
                                            ImporterProviderId = item.ImporterProviderId,
                                            FeedId = importerProviderId,
                                            UserId = userId,
                                            Comment = "Auto Final Ms Review",
                                            Action = action,
                                            DataFieldReviewed = true,
                                            MembershipReviewed = true
                                        };
                                        dbIum.ImporterReviews.Add(auto_ir);
                                        dbIum.SaveChanges();
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Compare SaveMsRecords Update IsLegacyData in Importer Tables", ex.Message);
                    }
                    #endregion

                    #region Add Profile & Membership
                    SaveProviderProfileAndMembership(userId, fileId, importerProviderId, legacyId);
                    #endregion

                    #region Update Rating
                    try
                    {
                        _db.SP_SaveLegacyRatings(importerProviderId, lagacyProviderId, userId);
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Compare SaveMsRecords Update Rating", ex.Message);
                    }
                    #endregion

                    #region Save Award
                    if (IsAwardFile(fileId))
                    {
                        SaveProviderAwards(importerProviderId, legacyId);
                        //SaveProviderMembership(userId, importerProviderId, legacyId);
                    }
                    #endregion

                    #region Add Importer Provider Action Log
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var actionList = dbIum.Tbl_ImporterProviderActionLog.Where(m => m.ImporterProviderId == importerProviderId).ToList();
                            if (actionList != null && actionList.Any())
                            {
                                foreach (var aItem in actionList)
                                {
                                    var actionModel = new Tbl_ImporterProviderActionLog
                                    {
                                        ImporterProviderId = importerProviderId,
                                        FieldName = aItem.FieldName,
                                        OldValue = aItem.OldValue,
                                        NewValue = aItem.NewValue,
                                        IsCommitted = true,
                                        IsAccepted = false,
                                        IsRejetcted = false,
                                        IsDiffered = false,
                                        StageId = 3,
                                        ActionBy = userId,
                                        ActionDate = DateTime.Now
                                    };
                                    dbIum.Tbl_ImporterProviderActionLog.Add(actionModel);
                                    dbIum.SaveChanges();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepo SaveMsRecords Add Importer Provider Action Log", ex.Message);
                    }
                    #endregion
                    #endregion

                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            dbIum.UpdateStaticTable(legacyId);
                            dbIum.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("CompareRepo SaveMsRecords UpdateStaticTable", ex.Message);
                    }
                }
                UpdateProviderLatLong(importerProviderId, legacyId);
                issuccess = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare SaveMsRecords", ex.Message);
                issuccess = false;
            }
            provId = legacyId;
            LogFile.PrintLog("Start: Save Membership Review of MS for ImporterProviderId-" + importerProviderId + ", ProviderId-" + legacyId);
            return issuccess;
        }
        #endregion

        #region Save Secondary Address
        public void AddOrUpdateSecondaryAddress(int fileId, string legacyProviderId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                param.Add("@ProviderId", legacyProviderId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("AddOrUpdateSecondaryAddress", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository AddOrUpdateSecondaryAddress", ex.Message + "For FileId:" + fileId + ", ProviderId: " + legacyProviderId + "");
            }
        }
        #endregion

        #region IdentityReviewPaging
        public IEnumerable<StageDataListModel> GetStagedDataList(int userId, int fileId, int pageSize, int pageNum, string searchfilter, string sortCol, string sortOrder, int ruleFilterId)
        {
            var result = new List<StageDataListModel>();
            try
            {
                string ruleIds = "";
                var ruleData = _db.ImporterRuleFileMappings.Where(u => u.UserId == userId && u.FileId == fileId).ToList();
                foreach (var item in ruleData)
                {
                    var groupData = _db.ImporterRuleGroups.Find(item.GroupId);
                    if (groupData != null)
                    {
                        ruleIds += groupData.RuleIds + ",";
                    }
                }
                ruleIds = ruleIds.TrimEnd(',');

                if (ruleFilterId == (int)RuleFilter.UnMatched && ruleIds == "")
                {
                    ruleIds = "0";
                }

                if (ruleFilterId == (int)RuleFilter.All)
                {
                    ruleIds = "";
                }

                var param = new DynamicParameters();
                param.Add("@UserId", userId);
                param.Add("@FileId", fileId);
                param.Add("@Rule", ruleIds);
                param.Add("@PageSize", pageSize);
                param.Add("@PageNumber", pageNum);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var dataList = conn.QueryMultiple("FilteredIdentityReview_Paging", param, commandType: CommandType.StoredProcedure);
                    result = dataList.Read<StageDataListModel>().ToList();

                    #region Filter
                    //if (ruleIds != "0" && ruleFilterId == (int)RuleFilter.UnMatched)
                    //{
                    //    var alldata = _db.GetCompareListFromStaging(userId, fileId).ToList();

                    //    var identityReviewResults = result;
                    //    var unmatched = (from a in alldata where identityReviewResults != null where !(from b in identityReviewResults select b.PartyId).Contains(a.PartyId) select a).ToList();

                    //    var resultdata = unmatched.Select(item => new FilteredIdentityReview_Result()
                    //    {
                    //        PartyId = item.PartyId,
                    //        Name = item.Name,
                    //        SpAddress = item.SpAddress,
                    //        SpCity = item.SpCity,
                    //        SpState = item.SpState,
                    //        SpZip = item.SpZip,
                    //        Phone = item.Phone
                    //    }).ToList();

                    //    data = resultdata;
                    //}
                    #endregion

                    #region Searching
                    if (!string.IsNullOrEmpty(searchfilter))
                    {
                        result = result.Where(e => (!String.IsNullOrEmpty(e.DBAName) && e.DBAName.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                    }
                    #endregion

                    //result = result.Select(e =>
                    //new StageDataListModel
                    //{
                    //    PartyId = e.PartyId,
                    //    Address = e.Address,
                    //    DBAName = e.DBAName,
                    //    Phone = General.FormatPhoneNumber(e.Phone),
                    //    ProfileCount = 0,
                    //    Profiles = e.Profiles,
                    //    IsEscalate = e.IsDataFieldEscasalte,
                    //    Reviewd = 1,
                    //    EscalateStatus = e.IsEscasalte,
                    //    RejectStatus = e.RejectFlag,
                    //    NewStatus = e.NewFlag,
                    //    UpdateStatus = e.UpdateFlag,
                    //    IsLegacyData = e.IsLegacyData,
                    //    TotalRecords = e.TotalRecords
                    //}).ToList();

                    var stageDataList = new List<StageDataListModel>();
                    for (int i = 0; i < result.Count; i++)
                    {
                        var sData = new StageDataListModel
                        {
                            PartyId = result[i].PartyId,
                            DBAName = result[i].DBAName,
                            SpAddress = result[i].SpAddress,
                            SpCity = result[i].SpCity,
                            SpState = result[i].SpState,
                            SpZip = result[i].SpZip,
                            Phone = result[i].Phone
                        };
                        if (i == (result.Count - 1))
                        {
                            sData.NextPartyId = 0;
                        }
                        else
                        {
                            try
                            {
                                sData.NextPartyId = result[i + 1].PartyId;
                            }
                            catch
                            {
                                sData.NextPartyId = 0;
                            }
                        }
                        stageDataList.Add(sData);
                    }
                    AppCode.Code.IdentityPageingReviewList = stageDataList;
                    return stageDataList;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetMembershipProvidersList", ex.Message);
            }
            return result;
        }
        #endregion

        public void SaveProviderProfileAndMembership(int userId, int fileId, int importerProviderId, string legacyProviderId)
        {
            try
            {
                #region Add New Profile & Membership
                try
                {
                    var param = new DynamicParameters();
                    param.Add("@ImporterProviderId", importerProviderId);
                    param.Add("@LegacyProviderId", legacyProviderId);
                    param.Add("@UserId", userId);
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        // update membership id in below store procedure  by harry on 23-01-2022
                        var result = conn.Query("SpAddMembershipAndProfile", param, commandType: CommandType.StoredProcedure);
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("CompareRepository SaveMembershipReview SaveProviderProfileAndMembership Add New Profile & Membership Save Profile & Membership For New Party Only", ex.Message);
                }
                #endregion

                #region Ms Profile
                try
                {
                    using (CareLikeDbEntities dbProfile = new CareLikeDbEntities())
                    {
                        var fileUploadDtl = dbProfile.ImportFileUploadDtls.FirstOrDefault(p => p.FileId == fileId);
                        if (fileUploadDtl != null && fileUploadDtl.IsMsFile && !string.IsNullOrEmpty(legacyProviderId))
                        {
                            //dbProfile.Ms_UpdateMembershipAndProfile(fileId, userId, legacyProviderId);
                            var param = new DynamicParameters();
                            param.Add("@FileId", fileId);
                            param.Add("@UserId", userId);
                            param.Add("@ProviderId", legacyProviderId);
                            using (var conn = CommonDataOperations.GetConnection())
                            {
                                var result = conn.Query("Ms_UpdateMembershipAndProfile", param, commandType: CommandType.StoredProcedure);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("CompareRepository SaveMembershipReview SaveProviderProfileAndMembership Ms Profile Save or Update Ms Profile & Ms Membership", ex.Message);
                }
                #endregion

                #region Insert Questions
                //try
                //{
                //    using (CareLikeDbEntities dbQuestion = new CareLikeDbEntities())
                //    {
                //        var importerData = (from p in dbQuestion.ImporterProviders
                //                            join m in dbQuestion.ImporterProviderProfiles on p.ImporterProviderId equals m.ImporterProviderId
                //                            where p.ImporterProviderId == importerProviderId
                //                            select m).ToList();

                //        if (importerData.Any())
                //        {
                //            foreach(var item in importerData)
                //            {
                //                if(item.ProfileDefinitionId != 0)
                //                {
                //                    try
                //                    {
                //                        dbQuestion.Database.ExecuteSqlCommand("Exec MSProviderInsert '"+ legacyProviderId + "', "+ item.ProfileDefinitionId + "");
                //                        //var param = new DynamicParameters();
                //                        //param.Add("@providerid", legacyProviderId);
                //                        //param.Add("@ProfileDefinitionId", item.ProfileDefinitionId);
                //                        //using (var conn = CommonDataOperations.GetConnection())
                //                        //{
                //                        //    var result = conn.Query("MSProviderInsert", param, commandType: CommandType.StoredProcedure);
                //                        //}
                //                    }
                //                    catch(Exception px)
                //                    {
                //                        LogFile.AddException("Save Questions Provider Insert", px.Message);
                //                    }
                //                }
                //            }
                //        }
                //    }
                //}
                //catch (Exception ex)
                //{
                //    LogFile.AddException("CompareRepository SaveMembershipReview SaveProviderProfile Insert Questions Save or Update Ms Profile & Ms Membership", ex.Message);
                //}
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveMembershipReview SaveProviderProfileAndMembership", ex.Message);
            }
        }

        public void SaveProviderMembership(int userId, int importerProviderId, string legacyProviderId)
        {
            try
            {
                #region Add Provider Membership
                try
                {
                    var param = new DynamicParameters();
                    param.Add("@ImporterProviderId", importerProviderId);
                    param.Add("@LegacyProviderId", legacyProviderId);
                    param.Add("@UserId", userId);
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        var result = conn.Query("SpAddProviderMembership", param, commandType: CommandType.StoredProcedure);
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("CompareRepository SaveMembershipReview SaveProviderMembership Add Membership For New Party Only", ex.Message + ", importerProviderId: " + importerProviderId + ", legacyProviderId: " + legacyProviderId);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveMembershipReview SaveProviderMembership", ex.Message + ", importerProviderId: " + importerProviderId + ", legacyProviderId: " + legacyProviderId);
            }
        }

        #region Award Stuff
        public bool IsAwardFile(int fileId)
        {
            try
            {
                var fileData = _db.ImportFileUploadDtls.FirstOrDefault(f => f.FileTypeId == (int)FiletypeEnum.json && f.FileName.Contains("_Award.json"));
                if (fileData != null)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo IsAwardFile", ex.Message);
            }
            return false;
        }

        public void SaveProviderAwards(int importerProviderId, string legacyProviderId)
        {
            try
            {
                var importerdata = _db.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == importerProviderId);
                if (importerdata != null)
                {
                    var providerdata = _db.Providers.Find(legacyProviderId);
                    if (providerdata != null)
                    {
                        providerdata.IsTrustedProvider = importerdata.IsTrustedProvider;
                        _db.Entry(providerdata).State = EntityState.Modified;
                        _db.SaveChanges();

                        var importerAwardData = _db.ImporterProviderAwardsDetails.Where(p => p.ImporterProviderId == importerProviderId).ToList();
                        if (importerAwardData.Any())
                        {
                            foreach (var awarditem in importerAwardData)
                            {
                                try
                                {
                                    var providerAwardData = _db.ProviderAwards.FirstOrDefault(p => p.ProviderId == legacyProviderId && p.AwardId == awarditem.AwardId && p.AwardYear == awarditem.AwardYear);
                                    if (providerAwardData != null)
                                    {
                                        if (awarditem.AwardId != null)
                                        {
                                            providerAwardData.AwardId = Convert.ToInt32(awarditem.AwardId);
                                            providerAwardData.EarnedDate = awarditem.EarnedDate;
                                            providerAwardData.AwardYear = awarditem.AwardYear;
                                            providerAwardData.ModifiedDate = DateTime.Now;
                                            _db.Entry(providerAwardData).State = EntityState.Modified;
                                            _db.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        if (awarditem.AwardId != null)
                                        {
                                            var providerAward = new ProviderAward()
                                            {
                                                ProviderId = legacyProviderId,
                                                AwardId = Convert.ToInt32(awarditem.AwardId),
                                                EarnedDate = awarditem.EarnedDate,
                                                AwardYear = awarditem.AwardYear,
                                                CreatedDate = DateTime.Now
                                            };
                                            _db.ProviderAwards.Add(providerAward);
                                            _db.SaveChanges();
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogFile.AddException("ImporterRepo SaveProviderAwards UpdateAward Detail", ex.Message + ", ImporterProviderId: " + importerProviderId + ", ProviderId: " + legacyProviderId);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo SaveProviderAwards", ex.Message + ", ImporterProviderId: " + importerProviderId + ", ProviderId: " + legacyProviderId);
            }
        }
        #endregion

        #region Claimed
        public bool IsClaimed(string providerId)
        {
            try
            {
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query<string>("select dbo.FnGetProviderClaimedStatus('" + providerId + "') as Claimed").FirstOrDefault();
                    if (!string.IsNullOrEmpty(result))
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo IsAwardFile", ex.Message);
            }
            return false;
        }
        #endregion

        #region Claimed
        public bool OneToOneCommitWithLicence(int userId, int fileId, string ruleIds, string selectedProviders)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@UserId", userId);
                param.Add("@FileId", fileId);
                param.Add("@Rule", ruleIds);
                param.Add("@SelectedImporterProviders", selectedProviders);

                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("SpAutoCommitWithLicence", param, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepo OneToOneCommitWithLicence", ex.Message);
            }
            return false;
        }
        #endregion

        #region Save Provider Contacts
        public void SaveProviderContacts(int fileId, string legacyProviderId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                param.Add("@ProviderId", legacyProviderId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("AddOrUpdateProviderContact", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveProviderContacts", ex.Message + "For FileId:" + fileId + ", ProviderId: " + legacyProviderId + "");
            }
        }
        #endregion

        #region Save Provider Substitutions
        public void SaveProviderSubstitutions(int fileId, string legacyProviderId, string customerId)
        {
            try
            {
                int custId = Convert.ToInt32(customerId);
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                param.Add("@ProviderId", legacyProviderId);
                param.Add("@CustomerId", custId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("SaveProviderSubstitutions", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveProviderSubstitutions", ex.Message + "For FileId:" + fileId + ", ProviderId: " + legacyProviderId + "");
            }
        }
        #endregion

        #region Save Provider EpicId
        public void SaveProviderEpicId(string legacyProviderId, string apikey, long epicId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProviderId", legacyProviderId);
                param.Add("@ApiKey", apikey);
                param.Add("@EpicId", epicId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("SaveProviderEpicId", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveProviderEpicId", ex.Message + "For EpicId:" + epicId + ", ProviderId: " + legacyProviderId + ", API-KEY: " + apikey);
            }
        }
        #endregion

        public bool HasMsProfile(string providerId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProviderId", providerId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    return conn.Query<bool>("ProviderHasMsProfile", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepo HasMsProfile", ex.Message);
            }
            return false;
        }

        public void SaveProviderSecureFax(int importerProviderId, string legacyProviderId)
        {
            try
            {
                var importerdata = _db.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == importerProviderId);
                if (importerdata != null)
                {
                    var providerdata = _db.Providers.Find(legacyProviderId);
                    if (providerdata != null)
                    {
                        var importerPhoneData = _db.ImporterProviderPhones.FirstOrDefault(p => p.ImporterProviderId == importerProviderId && p.PhoneTypeId == (int)ProviderPhoneTypeEnum.SecureFax);
                        if (importerPhoneData != null)
                        {
                            try
                            {
                                var providerAwardData = _db.ProviderPhones.FirstOrDefault(p => p.ProviderId == legacyProviderId && p.PhoneTypeId == (int)ProviderPhoneTypeEnum.SecureFax);
                                if (providerAwardData != null)
                                {
                                    providerAwardData.PhoneNumber = importerPhoneData.PhoneNumber;
                                    providerAwardData.ModifiedDate = DateTime.Now;
                                    _db.Entry(providerAwardData).State = EntityState.Modified;
                                    _db.SaveChanges();
                                }
                                else
                                {
                                    var providerAward = new ProviderPhone()
                                    {
                                        PhoneId = Guid.NewGuid().ToString(),
                                        ProviderId = legacyProviderId,
                                        PhoneTypeId = (int)Enum.ProviderPhoneTypeEnum.SecureFax,
                                        PhoneNumber = importerPhoneData.PhoneNumber,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderPhones.Add(providerAward);
                                    _db.SaveChanges();
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("ImporterRepo SaveProviderSecureFax UpdateSecureFax Detail", ex.Message + ", ImporterProviderId: " + importerProviderId + ", ProviderId: " + legacyProviderId);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo SaveProviderSecureFax", ex.Message + ", ImporterProviderId: " + importerProviderId + ", ProviderId: " + legacyProviderId);
            }
        }

        #region New Only Selected Commit
        public bool NewOnlySelectedCommit(int userId, int fileId, string selectedProviders)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@UserId", userId);
                param.Add("@FileId", fileId);
                param.Add("@SelectedImporterProviders", selectedProviders);

                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("SP_CommitSelectedNewOnly", param, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepo NewOnlySelectedCommit", ex.Message);
            }
            return false;
        }
        #endregion

        public bool RevertDataFieldReview(int fileId, int ImporterProviderId, int UserId, string Action)
        {
            bool issuccess = false;
            try
            {
                var feedData = _db.ImporterProviders.Where(p => p.FileId == fileId && p.ImporterProviderId == ImporterProviderId).ToList();
                if (feedData != null && feedData.Any())
                {
                    if (Action == "Revert")
                    {
                        var providerData = _db.ImporterProviders.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId);
                        if (providerData != null)
                        {
                            try
                            {
                                #region Revert changed data
                                var mergeData = _db.ImportUpdateMerges.Where(m => m.ImporterProviderId == ImporterProviderId && m.MergeFlag == false && m.OldColValues != m.UpdatedMerColValues).ToList();
                                foreach (var item in mergeData)
                                {
                                    switch (item.UpdateMerCol)
                                    {
                                        case "DBAName":
                                            providerData.DBAName = item.OldColValues;
                                            break;
                                        case "PhysicalAddress":
                                            var phyAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (phyAddressData != null)
                                            {
                                                phyAddressData.Address1 = item.OldColValues;
                                                phyAddressData.ModifiedBy = UserId;
                                                phyAddressData.ModifiedDate = DateTime.Now;
                                                phyAddressData.UpdateFlag = false;
                                                phyAddressData.NewFlag = false;
                                                phyAddressData.RejectFlag = false;
                                                phyAddressData.MergeFlag = false;
                                                phyAddressData.ApprovedFlag = false;
                                                phyAddressData.PartialActive = false;
                                                phyAddressData.ApprovedBy = null;
                                                phyAddressData.ApprovedDate = null;
                                                _db.Entry(phyAddressData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "PhysicalCity":
                                            var phyCityData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (phyCityData != null)
                                            {
                                                phyCityData.City = item.OldColValues;
                                                phyCityData.ModifiedBy = UserId;
                                                phyCityData.ModifiedDate = DateTime.Now;
                                                phyCityData.UpdateFlag = false;
                                                phyCityData.NewFlag = false;
                                                phyCityData.RejectFlag = false;
                                                phyCityData.MergeFlag = false;
                                                phyCityData.ApprovedFlag = false;
                                                phyCityData.PartialActive = false;
                                                phyCityData.ApprovedBy = null;
                                                phyCityData.ApprovedDate = null;
                                                _db.Entry(phyCityData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "PhysicalState":
                                            var phyStateData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (phyStateData != null)
                                            {
                                                phyStateData.State = item.OldColValues;
                                                phyStateData.ModifiedBy = UserId;
                                                phyStateData.ModifiedDate = DateTime.Now;
                                                phyStateData.UpdateFlag = false;
                                                phyStateData.NewFlag = false;
                                                phyStateData.RejectFlag = false;
                                                phyStateData.MergeFlag = false;
                                                phyStateData.ApprovedFlag = false;
                                                phyStateData.PartialActive = false;
                                                phyStateData.ApprovedBy = null;
                                                phyStateData.ApprovedDate = null;
                                                _db.Entry(phyStateData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "PhysicalZip":
                                            var phyZipData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (phyZipData != null)
                                            {
                                                phyZipData.PostalCode = item.OldColValues;
                                                phyZipData.ModifiedBy = UserId;
                                                phyZipData.ModifiedDate = DateTime.Now;
                                                phyZipData.UpdateFlag = false;
                                                phyZipData.NewFlag = false;
                                                phyZipData.RejectFlag = false;
                                                phyZipData.MergeFlag = false;
                                                phyZipData.ApprovedFlag = false;
                                                phyZipData.PartialActive = false;
                                                phyZipData.ApprovedBy = null;
                                                phyZipData.ApprovedDate = null;
                                                _db.Entry(phyZipData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "PhysicalCounty":
                                            var phyCountyData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (phyCountyData != null)
                                            {
                                                phyCountyData.County = item.OldColValues;
                                                phyCountyData.ModifiedBy = UserId;
                                                phyCountyData.ModifiedDate = DateTime.Now;
                                                phyCountyData.UpdateFlag = false;
                                                phyCountyData.NewFlag = false;
                                                phyCountyData.RejectFlag = false;
                                                phyCountyData.MergeFlag = false;
                                                phyCountyData.ApprovedFlag = false;
                                                phyCountyData.PartialActive = false;
                                                phyCountyData.ApprovedBy = null;
                                                phyCountyData.ApprovedDate = null;
                                                _db.Entry(phyCountyData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "MailingAddress":
                                            var mAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (mAddressData != null)
                                            {
                                                mAddressData.Address1 = item.OldColValues;
                                                mAddressData.ModifiedBy = UserId;
                                                mAddressData.ModifiedDate = DateTime.Now;
                                                mAddressData.UpdateFlag = false;
                                                mAddressData.NewFlag = false;
                                                mAddressData.RejectFlag = false;
                                                mAddressData.MergeFlag = false;
                                                mAddressData.ApprovedFlag = false;
                                                mAddressData.PartialActive = false;
                                                mAddressData.ApprovedBy = null;
                                                mAddressData.ApprovedDate = null;
                                                _db.Entry(mAddressData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "MailingCity":
                                            var mCityData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (mCityData != null)
                                            {
                                                mCityData.City = item.OldColValues;
                                                mCityData.ModifiedBy = UserId;
                                                mCityData.ModifiedDate = DateTime.Now;
                                                mCityData.UpdateFlag = false;
                                                mCityData.NewFlag = false;
                                                mCityData.RejectFlag = false;
                                                mCityData.MergeFlag = false;
                                                mCityData.ApprovedFlag = false;
                                                mCityData.PartialActive = false;
                                                mCityData.ApprovedBy = null;
                                                mCityData.ApprovedDate = null;
                                                _db.Entry(mCityData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "MailingState":
                                            var mStateData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (mStateData != null)
                                            {
                                                mStateData.State = item.OldColValues;
                                                mStateData.ModifiedBy = UserId;
                                                mStateData.ModifiedDate = DateTime.Now;
                                                mStateData.UpdateFlag = false;
                                                mStateData.NewFlag = false;
                                                mStateData.RejectFlag = false;
                                                mStateData.MergeFlag = false;
                                                mStateData.ApprovedFlag = false;
                                                mStateData.PartialActive = false;
                                                mStateData.ApprovedBy = null;
                                                mStateData.ApprovedDate = null;
                                                _db.Entry(mStateData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "MailingZip":
                                            var mZipData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (mZipData != null)
                                            {
                                                mZipData.PostalCode = item.OldColValues;
                                                mZipData.ModifiedBy = UserId;
                                                mZipData.ModifiedDate = DateTime.Now;
                                                mZipData.UpdateFlag = false;
                                                mZipData.NewFlag = false;
                                                mZipData.RejectFlag = false;
                                                mZipData.MergeFlag = false;
                                                mZipData.ApprovedFlag = false;
                                                mZipData.PartialActive = false;
                                                mZipData.ApprovedBy = null;
                                                mZipData.ApprovedDate = null;
                                                _db.Entry(mZipData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "MailingCounty":
                                            var mCountyData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                                            if (mCountyData != null)
                                            {
                                                mCountyData.County = item.OldColValues;
                                                mCountyData.ModifiedBy = UserId;
                                                mCountyData.ModifiedDate = DateTime.Now;
                                                mCountyData.UpdateFlag = false;
                                                mCountyData.NewFlag = false;
                                                mCountyData.RejectFlag = false;
                                                mCountyData.MergeFlag = false;
                                                mCountyData.ApprovedFlag = false;
                                                mCountyData.PartialActive = false;
                                                mCountyData.ApprovedBy = null;
                                                mCountyData.ApprovedDate = null;
                                                _db.Entry(mCountyData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "Phone":
                                            var phoneData = _db.ImporterProviderPhones.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.PhoneTypeId == 2);
                                            if (phoneData != null)
                                            {
                                                phoneData.PhoneNumber = item.OldColValues;
                                                phoneData.ModifiedBy = UserId;
                                                phoneData.ModifiedDate = DateTime.Now;
                                                phoneData.UpdateFlag = false;
                                                phoneData.NewFlag = false;
                                                phoneData.RejectFlag = false;
                                                phoneData.MergeFlag = false;
                                                phoneData.ApprovedFlag = false;
                                                phoneData.PartialActive = false;
                                                phoneData.ApprovedBy = null;
                                                phoneData.ApprovedDate = null;
                                                _db.Entry(phoneData).State = EntityState.Modified;
                                            }
                                            break;
                                        case "Fax":
                                            var faxData = _db.ImporterProviderPhones.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId && m.PhoneTypeId == 4);
                                            if (faxData != null)
                                            {
                                                faxData.PhoneNumber = item.OldColValues;
                                                faxData.ModifiedBy = UserId;
                                                faxData.ModifiedDate = DateTime.Now;
                                                faxData.UpdateFlag = false;
                                                faxData.NewFlag = false;
                                                faxData.RejectFlag = false;
                                                faxData.MergeFlag = false;
                                                faxData.ApprovedFlag = false;
                                                faxData.PartialActive = false;
                                                faxData.ApprovedBy = null;
                                                faxData.ApprovedDate = null;
                                                _db.Entry(faxData).State = EntityState.Modified;
                                            }
                                            break;
                                    }
                                }

                                providerData.ModifiedBy = UserId;
                                providerData.ModifiedDate = DateTime.Now;
                                providerData.UpdateFlag = false;
                                providerData.NewFlag = false;
                                providerData.RejectFlag = false;
                                providerData.IsEscasalte = false;
                                providerData.MergeFlag = false;
                                providerData.ApprovedFlag = false;
                                providerData.PartialActive = false;
                                providerData.IsLegacyData = false;
                                providerData.ApprovedBy = null;
                                providerData.ApprovedDate = null;
                                providerData.LegacyProviderId = null;
                                providerData.IsDataFieldEscasalte = false;
                                _db.Entry(providerData).State = EntityState.Modified;
                                _db.SaveChanges();

                                RevertImporterProviderReviewFromFileDataReview(UserId, ImporterProviderId);
                                #endregion
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare RevertDataFieldReview Revert changes", ex.Message);
                            }
                        }

                        #region Remove from ImporterReview Table
                        try
                        {
                            var importerReviewData = _db.ImporterReviews.FirstOrDefault(m => m.ImporterProviderId == ImporterProviderId);
                            if (importerReviewData != null)
                            {
                                var lastAction = importerReviewData.Action;
                                if (lastAction == "New" || lastAction == "Commit" || lastAction == "Escalate")
                                {
                                    var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                    if (reviewData != null)
                                    {
                                        reviewData.IdentityReviewCount = reviewData.IdentityReviewCount - 1;
                                        _db.Entry(reviewData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                    if (reviewData != null)
                                    {
                                        reviewData.DataFieldCount = reviewData.DataFieldCount - 1;
                                        _db.Entry(reviewData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("Compare RevertDataFieldReview Revert changes - Remove from ImporterReview Table", ex.Message);
                        }
                        #endregion
                    }
                }
                issuccess = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare RevertDataFieldReview", ex.Message);
                issuccess = false;
            }
            return issuccess;
        }

        public void RevertImporterProviderReviewFromFileDataReview(int userId, int ImporterProviderId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@UserId", userId);
                param.Add("@ImporterProviderId", ImporterProviderId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("RevertProviderFromFileDaraReview", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepo RevertImporterProviderReviewFromFileDataReview", ex.Message);
            }
        }

        #region Save Multiple ResponseOptions (Behavioral Health)
        public void SaveMultipleResponseOptions(int importerProviderId, string legacyProviderId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@IProviderId", importerProviderId);
                param.Add("@LProviderId", legacyProviderId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("SaveMultipleResponseOptions", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository SaveMultipleResponseOptions", ex.Message + "For ImporterProviderId:" + importerProviderId + ", ProviderId: " + legacyProviderId);
            }
        }
        #endregion

        #region Update Provider LatLong
        public void UpdateProviderLatLong(int importerProviderId, string legacyProviderId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@ImporterProviderId", importerProviderId);
                param.Add("@ProviderId", legacyProviderId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("UpdateProviderLatLongFromImporter", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository UpdateProviderLatLong", ex.Message + "For ImporterProviderId:" + importerProviderId + ", ProviderId: " + legacyProviderId);
            }
        }
        #endregion


        public IEnumerable<ProviderAddress> GetProvidersAddressList(string providerId)
        {
            var resultList = new List<ProviderAddress>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@Mode", "select-webapp");
                param.Add("@ProviderId", providerId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("UpdateProviderLatlongByWebService", param, commandType: CommandType.StoredProcedure);
                    resultList = result.Read<ProviderAddress>().ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetProvidersAddressList => ", ex.Message);
            }
            return resultList;
        }

        public void UpdateCommitAllSelectedProviderLatLong(ProviderAddress model)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@Mode", "update");
                param.Add("@ProviderId", model.ProviderId);
                param.Add("@AddressId", model.AddressId);
                param.Add("@Latitude", model.Latitude);
                param.Add("@Longitude", model.Longitude);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("UpdateProviderLatlongByWebService", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareRepository UpdateCommitAllSelectedProviderLatLong => ", ex.Message + "For ProviderId:" + model.ProviderId + ", AddressId: " + model.AddressId);
            }
        }

        //HL-812 Start
        public DataFieldCompareModel MembershipComparer_ForGroupCommit(string partyId, int fileId, int importerProviderId = 0)
        {
            var model = new DataFieldCompareModel();
            try
            {

                int n;
                bool isNumeric = int.TryParse(partyId, out n);
                string query = "";
                var isClaimed = false;
                if (isNumeric)
                {
                    query = " select  ip.DBAName,  " +
                                   " (coalesce(ipa.Address1,'') + coalesce(' ' +ipa.Address2, '') + coalesce(' ' +ipa.City, '') + coalesce(' ' + ipa.State , '') + coalesce(' ' + ipa.County , '') + coalesce(', '+ ipa.PostalCode, '')) as Address , " +
                                   "   ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax, ip.WebsiteUrl as Website, ipe.EmailAddress, ip.ImporterProviderId as ProviderId  " +
                                   " from ImporterProvider ip left join ImporterProviderAddress ipa on ip.ImporterProviderId = ipa.ImporterProviderId and ipa.AddressTypeId = 1 AND ipa.IsSecondary = 0 " +
                                   " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2  " +
                                   " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId= 4 " +
                                   " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                   " where ip.ImporterProviderId = '" + partyId + "' and ip.FileId=" + fileId;
                }
                else
                {
                    query = "select p.DBAName, (coalesce(pa.Address,'') + coalesce(' ' +pa.City, '') + coalesce(' ' + pa.State , '') + coalesce(' ' + pa.County , '') + coalesce(', '+ pa.PostalCode, '')) as Address , " +
                                   " pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                   " from Provider p " +
                                   " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                   " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                   " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                   " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                   " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1  where p.ProviderId = '" + partyId + "'";
                }

                try
                {
                    model = (from DataRow row in (ExportFile.RetriveDataTable(query)).Rows
                             select new DataFieldCompareModel()
                             {
                                 ProviderId = row["ProviderId"].ToString(),
                                 Address = row["Address"].ToString(),
                                 DBAName = row["DBAName"].ToString(),
                                 Email = row["EmailAddress"].ToString(),
                                 Fax = row["Fax"].ToString(),
                                 PhoneNumber = row["Phone"].ToString(),
                                 WebSite = row["Website"].ToString()
                             }).FirstOrDefault();
                }
                catch
                {
                    model = null;
                }

                if (model == null)
                {
                    query = "select p.DBAName, (coalesce(pa.Address,'') + coalesce(' ' +pa.City, '') + coalesce(' ' + pa.State , '') + coalesce(' ' + pa.County , '') + coalesce(', '+ pa.PostalCode, '')) as Address , " +
                                   " pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                   " from Provider p " +
                                   " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0 " +
                                   " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                   " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                   " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                   " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1  where p.ProviderId = '" + partyId + "'";

                    model = (from DataRow row in (ExportFile.RetriveDataTable(query)).Rows
                             select new DataFieldCompareModel()
                             {
                                 ProviderId = row["ProviderId"].ToString(),
                                 Address = row["Address"].ToString(),
                                 DBAName = row["DBAName"].ToString(),
                                 Email = row["EmailAddress"].ToString(),
                                 Fax = row["Fax"].ToString(),
                                 PhoneNumber = row["Phone"].ToString(),
                                 WebSite = row["Website"].ToString()
                             }).FirstOrDefault();
                }

                if (model != null)
                {
                    model.Licenses = (from pm in _db.ProviderMemberships
                                      join p in _db.Memberships on pm.MembershipId equals p.MembershipId
                                      where pm.ProviderId == model.ProviderId
                                      select new DataFieldMemberShipList()
                                      {
                                          MembershipId = pm.MembershipId,
                                          MembershipNumber = pm.MembershipNumber,
                                          Issuer = p.Issuer,
                                          MemberShip = p.FullName
                                      }).ToList();


                }

                if (model != null)
                {
                    string lagacyQuery = "select p.DBAName,p.FKAName, p.LAName, pa.Address as PAddress, pa.City as PCity, pa.State as PState, pa.County as PCounty, pa.PostalCode as PZip " +
                                         " , pa1.Address as MAddress, pa1.City as MCity, pa1.State as MState, pa1.County as MCounty, pa1.PostalCode as MZip " +
                                         " , pp1.PhoneNumber as Phone, pp2.PhoneNumber as Fax, ps.SocialMediaLink as Website, pe.EmailAddress, p.ProviderId " +
                                         " from Provider p " +
                                         " left join ProviderAddress pa on p.ProviderId = pa.ProviderId and pa.AddressTypeId = 1 AND pa.IsSecondary = 0" +
                                         " left join ProviderAddress pa1 on p.ProviderId = pa1.ProviderId and pa1.AddressTypeId = 2 " +
                                         " left join ProviderPhone pp1 on p.ProviderId = pp1.ProviderId and pp1.PhoneTypeId = 2 " +
                                         " left join ProviderPhone pp2 on p.ProviderId = pp2.ProviderId and pp2.PhoneTypeId = 4 " +
                                         " left join ProviderEmail pe on p.providerid = pe.ProviderId  " +
                                         " left join ProviderSocialMedia ps on p.ProviderId = ps.ProviderId and ps.SocialMediaTypeId = 1 " +
                                         " where p.ProviderId = '" + model.ProviderId + "'";

                    model.LagacyData = (from DataRow row in (ExportFile.RetriveDataTable(lagacyQuery)).Rows
                                        select new DataFieldsCompareFields()
                                        {
                                            ProviderId = row["ProviderId"].ToString(),
                                            Email = row["EmailAddress"].ToString(),
                                            Fax = row["Fax"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                            Phone = row["Phone"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                            mAddress = row["MAddress"].ToString(),
                                            mCity = row["MCity"].ToString(),
                                            mState = row["MState"].ToString(),
                                            mZip = SplitZip(row["MZip"].ToString()),
                                            mCounty = row["MCounty"].ToString(),
                                            pAddress = row["PAddress"].ToString(),
                                            pCity = row["PCity"].ToString(),
                                            pState = row["PState"].ToString(),
                                            pZip = SplitZip(row["PZip"].ToString()),
                                            pCounty = row["PCounty"].ToString(),
                                            Name = row["DBAName"].ToString(),
                                            FirstName = row["FKAName"].ToString(),
                                            LastName = row["LAName"].ToString()

                                        }).FirstOrDefault();

                    #region Claimed Status
                    if (model.LagacyData != null)
                    {
                        isClaimed = IsClaimed(model.LagacyData.ProviderId);
                        //var claimData = (from ps in _db.ProviderSubscriptions
                        //                 join pt in _db.PlanTypes on ps.PlanTypeId equals pt.PlanTypeId
                        //                 where ps.ProviderId == model.LagacyData.ProviderId
                        //                 select ps).FirstOrDefault();
                        //if (claimData != null)
                        //{
                        //    isClaimed = true;
                        //}
                    }
                    model.IsClaimed = isClaimed;
                    #endregion
                }

                if (model != null)
                {
                    string importerQuery = "select ip.DBAName,ip.FKAName, ip.LAName, (coalesce(ia1.Address1, '') + coalesce(' ' + ia1.Address2,'')) as PAddress, ia1.City as PCity," +
                                           " ia1.State as PState, ia1.County as PCounty, ia1.PostalCode as PZip " +
                                           " , (coalesce(ia2.Address1, '') + coalesce(' ' + ia2.Address2,'')) as MAddress, ia2.City as MCity, ia2.State as MState, ia2.County as MCounty, ia2.PostalCode as MZip " +
                                           " , ipp1.PhoneNumber as Phone, ipp2.PhoneNumber as Fax,  ipe.EmailAddress, ip.ImporterProviderId,ip.LicenseNumber from ImporterProvider ip " +
                                           " left join ImporterProviderAddress ia1 on ip.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                                           " left join ImporterProviderAddress ia2 on ip.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                                           " left join ImporterProviderPhone ipp1 on ip.ImporterProviderId = ipp1.ImporterProviderId and ipp1.PhoneTypeId = 2 " +
                                           " left join ImporterProviderPhone ipp2 on ip.ImporterProviderId = ipp2.ImporterProviderId and ipp2.PhoneTypeId = 4 " +
                                           " left join ImporterProviderEmail ipe on ip.ImporterProviderId = ipe.ImporterProviderId  " +
                                           " where ip.LegacyProviderId = '" + model.ProviderId + "' AND ip.ImporterProviderId = '" + importerProviderId + "' and ip.MergeFlag = 1 and ip.FileId=" + fileId;
                    if (isNumeric)
                    {
                        importerQuery += " or ip.ImporterProviderId = '" + model.ProviderId + "'";
                    }

                    model.ImporterData = (from DataRow row in (ExportFile.RetriveDataTable(importerQuery)).Rows
                                          select new DataFieldsCompareFields()
                                          {
                                              ProviderId = row["ImporterProviderId"].ToString(),
                                              Email = row["EmailAddress"].ToString(),
                                              Fax = row["Fax"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                              Phone = row["Phone"].ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""),
                                              mAddress = row["MAddress"].ToString(),
                                              mCity = row["MCity"].ToString(),
                                              mState = row["MState"].ToString(),
                                              mZip = SplitZip(row["MZip"].ToString()),
                                              mCounty = row["MCounty"].ToString(),
                                              pAddress = row["PAddress"].ToString(),
                                              pCity = row["PCity"].ToString(),
                                              pState = row["PState"].ToString(),
                                              pZip = SplitZip(row["PZip"].ToString()),
                                              pCounty = row["PCounty"].ToString(),
                                              Name = row["DBAName"].ToString(),
                                              FirstName = row["FKAName"].ToString(),
                                              LastName = row["LAName"].ToString(),
                                              LicenseNumber = row["LicenseNumber"].ToString()
                                          }).ToList();
                }


                #region Added by Harry on 24-01-2022
                var Empt = _db.ImportFileUploadDtls.FirstOrDefault(mbox => mbox.FileId == fileId);
                if (Empt != null)
                {
                    model.EmptId = !string.IsNullOrEmpty(Empt.MembershipId) ? Convert.ToInt32(Empt.MembershipId) : 0;
                }

                if (model.Licenses != null && model.Licenses.Count > 0)
                {
                    var obj = model.Licenses.FirstOrDefault(m => m.MembershipId == model.EmptId);
                    if (obj != null)
                    {
                        model.EmptLicenseNumber = obj.MembershipNumber;
                    }
                }
                #endregion

            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare MembershipComparer", ex.Message);
            }
            return model;
        }
        //HL-812 End

        public T SafeValue<T>(object value, bool IsAllowNull = false)
        {
            if (value == DBNull.Value || value == null)
            {
                if (typeof(T) == typeof(string))
                {
                    if (IsAllowNull)
                    {
                        return default(T);
                    }
                    else
                    {
                        return (T)Convert.ChangeType(string.Empty, typeof(T));
                    }
                }
                else
                {
                    return default(T);
                }
            }
            else if (value == null)
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            //if (typeof(T).IsEnum)
            //{
            //    return (T)Enum.Parse(typeof(T), value.ToString());
            //}
            if (value.GetType() == typeof(StringBuilder))
            {
                value = value.ToString();
            }
            if (value.GetType() == typeof(Guid))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            //else if (value.GetType() == typeof(StringBuilder) && typeof(T) == typeof(string))
            //{
            //    return (T)Convert.ChangeType(value.ToString(), typeof(T));
            //}
            if (value.GetType() == typeof(byte[]))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            if (Nullable.GetUnderlyingType(typeof(T)) != null)
            {
                Type t = Nullable.GetUnderlyingType(typeof(T));
                return (T)Convert.ChangeType(value, t);

            }
            else
            {

                return (T)Convert.ChangeType(value, typeof(T));
            }
        }


        #region CheckPriority
        public IDictionary<bool, string> CanOverride(ImporterProvider importerProvider, string ImporterMemberShipId, string legacyProviderId, ImportFileUpload file, List<FeedType> feedType, List<Membership> profileDefinitions)
        {
            bool flag = false;
            string membership = "";
            var lagacyData = _db.Providers.FirstOrDefault(e => e.ProviderId == legacyProviderId);
            //HL-338Add added condition to filter out expired or removed membership IDs.
            //var lagacyCategory = _db.ProviderMemberships.Where(e => e.ProviderId == legacyProviderId).ToList(); 
            var lagacyCategory = _db.ProviderMemberships.Where(e => e.ProviderId == legacyProviderId && e.IsRemoved == false && (e.UntilDate == null || e.UntilDate >= DateTime.Now)).ToList(); 
            //HL-338 Ends 
            if (lagacyData != null && lagacyData.FeedTypeId > 0)
            {
                var lagacyPriority = feedType.FirstOrDefault(e => e.FeedTypeId == lagacyData.FeedTypeId).PriorityOrder;
                var importerPriority = feedType.FirstOrDefault(e => e.FeedTypeId == file.FeedTypeId).PriorityOrder;
                if (importerPriority >= lagacyPriority)
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                }
            }
            else
            {
                flag = true;
            }

            if (lagacyCategory.Any())
            {

                //var lagacycategoryId = lagacyCategory.FirstOrDefault().ProfileDefinitionId;
                var lagacyCatPriorityList = (from c in lagacyCategory
                                             join p in profileDefinitions on c.MembershipId equals p.MembershipId
                                             select new { p.PriorityOrder, p.FullName }).OrderByDescending(e => e.PriorityOrder).ToList();


                var lagacyCatPrioritydata = lagacyCatPriorityList.FirstOrDefault();

                var lagacyCatPriority = lagacyCatPrioritydata.PriorityOrder;
                membership = lagacyCatPrioritydata.FullName;

                //var lagacyCatPriority = profileDefinitions.FirstOrDefault(e => e.ProfileDefinitionId == lagacycategoryId).PriorityOrder;
                int importerCatPriority = 0;
                if (!string.IsNullOrEmpty(ImporterMemberShipId))
                {
                    int mId = Convert.ToInt32(ImporterMemberShipId);
                    importerCatPriority = profileDefinitions.FirstOrDefault(e => e.MembershipId == mId) != null ?
                        profileDefinitions.FirstOrDefault(e => e.MembershipId == mId).PriorityOrder : 0;
                }
                if (importerCatPriority >= lagacyCatPriority)
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                }

            }

            return new Dictionary<bool, string> { { flag, membership } };
        }

        public bool IsValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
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
        // HL-2665 Unexpire Provider
        #region Unexpire Provider
        public bool UnexpireProvider(string ProviderId)
        {
            try
            {
                using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                {
                    string query = "Update [dbo].[Provider] SET UntilDate = NULL , ModifiedDate = Getdate(), ModifiedBy = 'PublicApi-Import' where [ProviderId]='" + ProviderId + "'";
                    var res = dbIum.Database.ExecuteSqlCommand(query);
                    return res > 0;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
    }
}