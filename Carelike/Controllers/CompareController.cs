using Carelike.AppCode;
using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Metadata.Edm;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using static Carelike.Models.AdminModel.MelissadataModel;

namespace Carelike.Controllers
{
    public class CompareController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CompareRepository _repo = new CompareRepository();

        public ActionResult Compare(string categoryName, string stateName, int fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                bool isMsFlie = false;
                ViewBag.StateName = stateName;
                if (!string.IsNullOrEmpty(stateName) && stateName.Contains(','))
                {
                    stateName = stateName.Replace(", ", ",");
                }
                var mapModel = new MapDataModel();

                #region FileData
                var filedata = (from fud in _db.ImportFileUploadDtls
                                join fu in _db.ImportFileUploads on fud.FileImportId equals fu.FileImportId
                                where fu.UserId == uId && fud.FileId == fileId && fud.IsRejected == false
                                select new
                                {
                                    fud.FileId,
                                    fud.FileOriginalName,
                                    fud.MapFacilityType,
                                    fud.State,
                                    fud.IsMsFile
                                }).ToList();

                //if (filedata.Any())
                //{
                //    if (!string.IsNullOrEmpty(categoryName))
                //    {
                //        filedata = filedata.Where(f => f.MapFacilityType.ToLower().Contains(categoryName.ToLower())).ToList();
                //    }

                //    if (!string.IsNullOrEmpty(stateName))
                //    {
                //        filedata = filedata.Where(f => f.State.ToLower().Contains(stateName.ToLower())).ToList();
                //    }
                //}

                if (filedata.Any())
                {
                    ViewBag.CategoryName = categoryName;
                    ViewBag.FileId = fileId;
                    ViewBag.UserFileList = filedata.ToList().Select(e => new SelectListItem { Text = e.FileOriginalName, Value = e.FileId.ToString(CultureInfo.InvariantCulture) }).ToList();
                    mapModel.IsMsFile = filedata.FirstOrDefault().IsMsFile;
                    isMsFlie = filedata.FirstOrDefault().IsMsFile;
                    if (mapModel.IsMsFile)
                    {
                        if (Request.Url != null)
                        {
                            LogFile.FileLog("Request from Server : ", Request.Url.Authority);
                            if (Request.Url.Authority.Contains("dev"))
                            {
                                _repo.SetMsFileRule(uId, fileId, "dev");
                            }
                            else
                            {
                                _repo.SetMsFileRule(uId, fileId, "prod");
                            }
                        }
                    }
                }
                else
                {
                    return RedirectToAction("Upload", "Upload");
                }
                #endregion

                #region Compare Rules
                var compareRules = _db.ImportUserCompareRules.FirstOrDefault(m => m.UserId == uId);
                if (compareRules != null)
                {
                    var cRules = new ImportUserCompareRule
                    {
                        IgnoreCase = compareRules.IgnoreCase,
                        IgnoreLinebreakStyles = compareRules.IgnoreLinebreakStyles,
                        IgnoreComments = compareRules.IgnoreComments,
                        WsAll = compareRules.WsAll,
                        WsLeading = compareRules.WsLeading,
                        WsTrailing = compareRules.WsTrailing,
                        WsChangeAmount = compareRules.WsChangeAmount,
                        AllBlankLines = compareRules.AllBlankLines,
                        LinesAtEof = compareRules.LinesAtEof,
                        LineMatchExpression = compareRules.LineMatchExpression,
                        LinesRanges = compareRules.LinesRanges,
                        PartMatchingExpression = compareRules.PartMatchingExpression,
                        ColumnRanges = compareRules.ColumnRanges,
                        BinaryComparison = compareRules.BinaryComparison
                    };
                    mapModel.CompareUserMapping = cRules;
                }
                else
                {
                    var cRules = new ImportUserCompareRule
                    {
                        IgnoreCase = false,
                        IgnoreLinebreakStyles = false,
                        IgnoreComments = false,
                        WsAll = false,
                        WsLeading = false,
                        WsTrailing = false,
                        WsChangeAmount = false,
                        AllBlankLines = false,
                        LinesAtEof = false,
                        LineMatchExpression = "",
                        LinesRanges = "",
                        PartMatchingExpression = "",
                        ColumnRanges = "",
                        BinaryComparison = false
                    };
                    mapModel.CompareUserMapping = cRules;
                }
                #endregion

                #region Result Rules
                var resultRules = _db.ImportUserResultRules.FirstOrDefault(m => m.UserId == uId);
                if (resultRules != null)
                {
                    var rRules = new ImportUserResultRule
                    {
                        SplitResultsHorizontally = resultRules.SplitResultsHorizontally,
                        ShowOnlyDifferences = resultRules.ShowOnlyDifferences,
                        ShowLineInspector = resultRules.ShowLineInspector,
                        LineCountLimit = resultRules.LineCountLimit,
                        WordWrap = resultRules.WordWrap,
                        WrapWidth = resultRules.WrapWidth
                    };
                    mapModel.ResultUserMapping = rRules;
                }
                else
                {
                    var rRules = new ImportUserResultRule
                    {
                        SplitResultsHorizontally = false,
                        ShowOnlyDifferences = false,
                        ShowLineInspector = false,
                        LineCountLimit = null,
                        WordWrap = false,
                        WrapWidth = null
                    };
                    mapModel.ResultUserMapping = rRules;
                }
                #endregion

                #region Color Rules
                var colorRules = new List<ColorRules>();
                var colorRulesList = new List<MappedColorRules>();
                var importColorRules = _db.ImportColorRules.ToList();
                if (importColorRules.Any())
                {
                    foreach (var cItem in importColorRules)
                    {
                        var cRule = new ColorRules
                        {
                            ColorRuleId = cItem.Id,
                            ColorRuleName = cItem.ColorRuleName,
                            ColorRuleType = cItem.ColorRuleType
                        };
                        colorRules.Add(cRule);

                        var colorRule = new MappedColorRules
                        {
                            ColorRuleId = cItem.Id,
                        };

                        var colorRuleId = cItem.Id;
                        var mappedColorRules = _db.ImportUserColorRules.FirstOrDefault(m => m.UserId == uId && m.ColorRuleId == colorRuleId);
                        if (mappedColorRules != null)
                        {
                            colorRule.RuleId = mappedColorRules.ColorRuleId;
                            colorRule.IsStrikethrough = mappedColorRules.IsStrikethrough;
                            colorRule.IsUnderline = mappedColorRules.IsUnderline;
                            colorRule.TextColor = mappedColorRules.TextColor;
                            colorRule.BgColor = mappedColorRules.BgColor;
                        }
                        else
                        {
                            colorRule.IsStrikethrough = false;
                            colorRule.IsUnderline = false;
                            colorRule.TextColor = "#ff0000";
                            colorRule.BgColor = "#ffffff";
                        }
                        colorRulesList.Add(colorRule);
                    }
                }
                mapModel.ColorRules = colorRules;
                mapModel.ColorRuleList = colorRulesList;
                #endregion

                #region Rules
                var rules = new List<RuleGroup>();
                var userRuleGroupData = _db.ImporterRuleGroups.Where(c => c.CreatedBy == uId && c.IsActive).ToList();
                if (!userRuleGroupData.Any())
                {
                    var ruleUser = new ImporterRuleGroup()
                    {
                        Name = "PhysicalAddress",
                        Description = "Find providers with the Physical Address.",
                        RuleIds = "2",
                        CreatedBy = uId,
                        ModifiedBy = uId,
                        CreatedDate = DateTime.Now,
                        ModifiedDate = DateTime.Now,
                        IsActive = true
                    };
                    _db.ImporterRuleGroups.Add(ruleUser);
                    _db.SaveChanges();
                }

                var ruleuserMapping = _db.ImporterRuleFileMappings.Where(u => u.UserId == uId && u.FileId == fileId).ToList();
                var ruleUserMapping = ruleuserMapping.Select(rItem => new RuleFileMapping
                {
                    RuleId = rItem.GroupId,
                    UserId = rItem.UserId,
                    FileId = rItem.FileId
                }).ToList();

                mapModel.RuleFileMappingList = ruleUserMapping;

                var ruleGroupData = _db.ImporterRuleGroups.Where(r => r.IsActive && r.CreatedBy == uId).ToList();
                if (ruleGroupData.Any())
                {
                    rules.AddRange(ruleGroupData.Select(cItem => new RuleGroup
                    {
                        GroupId = cItem.GroupId,
                        Name = cItem.Name,
                        Description = cItem.Description,
                        RuleIds = cItem.RuleIds
                    }));
                }
                bool hasnewonlyrule = false;
                var checknewonlydata = rules.FirstOrDefault(r => r.RuleIds.Contains("12"));
                if (checknewonlydata != null)
                {
                    hasnewonlyrule = true;
                }
                mapModel.HasNewOnlyRule = hasnewonlyrule;

                mapModel.RuleMasterList = rules;

                var ruleLst = _db.ImporterRuleMasters.Where(r => r.IsActive).ToList();
                ViewBag.ManualRuleList = new SelectList(ruleLst, "RuleId", "RuleName");
                #endregion

                uId = _repo.GetCompanyUserId(uId);

                ViewBag.FilteredStagingData = null;
                TempData["FileId"] = fileId;
                return View(mapModel);
            }
            return RedirectToAction("Login", "Login");
        }

        public ActionResult RuleFilterData(int fileId, int ruleFilteredId, int licenseFilterId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    uId = _repo.GetCompanyUserId(uId);
                    var model = _repo.GetFilteredStageDataList(uId, fileId, ruleFilteredId, "").ToList();

                    DateTime currentDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    if (licenseFilterId == 2)
                    {
                        model = model.Where(e => e.LicenseExpireDt <= currentDt).ToList();
                    }
                    else if (licenseFilterId == 3)
                    {
                        model = model.Where(e => e.LicenseExpireDt > currentDt).ToList();
                    }

                    ViewBag.FilteredStagingData = model.ToList();
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare RuleFilterData", ex.Message);
                ViewBag.FilteredStagingData = null;
            }
            return PartialView("P_FilteredList");
        }

        public ActionResult GetFilteredSavedData(int fileId, int ruleFilteredId, int licenseFilterId, int nextPartyId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    uId = _repo.GetCompanyUserId(uId);
                    List<StageDataModel> model = new List<StageDataModel>();
                    model = AppCode.Code.IdentityReviewList.ToList();

                    if (model.Any())
                    {
                        var data = model.FirstOrDefault(d => d.FileId == fileId);
                        if (data == null)
                        {
                            model = _repo.GetFilteredStageDataList(uId, fileId, ruleFilteredId, "").ToList();
                        }
                    }

                    //if(nextPartyId > 0)
                    //{
                    //    var importerData = _db.ImporterProviders.FirstOrDefault(p => p.FileId == fileId && p.ImporterProviderId == nextPartyId && (p.UpdateFlag == true || p.NewFlag == true));
                    //    if(importerData != null)
                    //    {

                    //    }
                    //    var nxtPartyId = model.FirstOrDefault(p => p.NextPartyId == nextPartyId && p.IsNew == false || p.);
                    //}

                    DateTime currentDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    if (licenseFilterId == 2)
                    {
                        model = model.Where(e => e.LicenseExpireDt <= currentDt).ToList();
                    }
                    else if (licenseFilterId == 3)
                    {
                        model = model.Where(e => e.LicenseExpireDt > currentDt).ToList();
                    }

                    ViewBag.FilteredStagingData = model.ToList();
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetFilteredSavedData", ex.Message);
                ViewBag.FilteredStagingData = null;
            }
            return PartialView("P_FilteredList");
        }

        public JsonResult MapRules(ImportUserCompareRuleModel compareData)
        {
            var rulesMapped = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));

                    #region Save Compare Rules of User
                    var importCompareRuleData = _db.ImportUserCompareRules.FirstOrDefault(m => m.UserId == userId);
                    if (importCompareRuleData != null)
                    {
                        _db.Entry(importCompareRuleData).State = EntityState.Modified;
                        importCompareRuleData.IgnoreCase = compareData.IgnoreCase;
                        importCompareRuleData.IgnoreLinebreakStyles = compareData.IgnoreLinebreakStyles;
                        importCompareRuleData.IgnoreComments = compareData.IgnoreComments;
                        importCompareRuleData.WsAll = compareData.WsAll;
                        importCompareRuleData.WsLeading = compareData.WsLeading;
                        importCompareRuleData.WsTrailing = compareData.WsTrailing;
                        importCompareRuleData.WsChangeAmount = compareData.WsChangeAmount;
                        importCompareRuleData.AllBlankLines = compareData.AllBlankLines;
                        importCompareRuleData.LinesAtEof = compareData.LinesAtEof;
                        importCompareRuleData.LineMatchExpression = compareData.LineMatchExpression;
                        importCompareRuleData.LinesRanges = compareData.LinesRanges;
                        importCompareRuleData.PartMatchingExpression = compareData.PartMatchingExpression;
                        importCompareRuleData.ColumnRanges = compareData.ColumnRanges;
                        importCompareRuleData.BinaryComparison = compareData.BinaryComparison;
                        _db.SaveChanges();
                    }
                    else
                    {
                        var compareRules = new ImportUserCompareRule
                        {
                            UserId = userId,
                            IgnoreCase = compareData.IgnoreCase,
                            IgnoreLinebreakStyles = compareData.IgnoreLinebreakStyles,
                            IgnoreComments = compareData.IgnoreComments,
                            WsAll = compareData.WsAll,
                            WsLeading = compareData.WsLeading,
                            WsTrailing = compareData.WsTrailing,
                            WsChangeAmount = compareData.WsChangeAmount,
                            AllBlankLines = compareData.AllBlankLines,
                            LinesAtEof = compareData.LinesAtEof,
                            LineMatchExpression = compareData.LineMatchExpression,
                            LinesRanges = compareData.LinesRanges,
                            PartMatchingExpression = compareData.PartMatchingExpression,
                            ColumnRanges = compareData.ColumnRanges,
                            BinaryComparison = compareData.BinaryComparison
                        };
                        _db.ImportUserCompareRules.Add(compareRules);
                        _db.SaveChanges();
                    }
                    #endregion

                    #region Save Result Rules of User
                    var importResultRuleData = _db.ImportUserResultRules.FirstOrDefault(m => m.UserId == userId);
                    if (importResultRuleData != null)
                    {
                        _db.Entry(importResultRuleData).State = EntityState.Modified;
                        importResultRuleData.ShowOnlyDifferences = compareData.ShowDifferencesOnly;
                        importResultRuleData.SplitResultsHorizontally = compareData.SplitHorizontally;
                        importResultRuleData.ShowLineInspector = compareData.ShowLineInspector;
                        importResultRuleData.LineCountLimit = compareData.LineCountLimit;
                        importResultRuleData.WordWrap = compareData.WordWrap;
                        importResultRuleData.WrapWidth = compareData.WrapWidth;
                        _db.SaveChanges();
                    }
                    else
                    {
                        var resultRules = new ImportUserResultRule
                        {
                            UserId = userId,
                            ShowOnlyDifferences = compareData.ShowDifferencesOnly,
                            SplitResultsHorizontally = compareData.ShowDifferencesOnly,
                            ShowLineInspector = compareData.ShowLineInspector,
                            LineCountLimit = compareData.LineCountLimit,
                            WordWrap = compareData.WordWrap,
                            WrapWidth = compareData.WrapWidth
                        };
                        _db.ImportUserResultRules.Add(resultRules);
                        _db.SaveChanges();
                    }
                    #endregion

                    #region Save Color Rules
                    var dataforMapping = compareData.MappedColorRules.Split(new[] { "##" }, StringSplitOptions.None);
                    foreach (var item in dataforMapping)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            var colData = item.Split(new[] { "$$" }, StringSplitOptions.None);
                            var colorRuleId = Convert.ToInt32(colData[0]);
                            var textColor = colData[1];
                            var bgColor = colData[2];
                            var isUnderLine = Convert.ToBoolean(colData[3]);
                            var isStrikethrough = Convert.ToBoolean(colData[4]);

                            var importFileColorRules = _db.ImportUserColorRules.FirstOrDefault(m => m.UserId == userId && m.ColorRuleId == colorRuleId);
                            if (importFileColorRules != null)
                            {
                                _db.Entry(importFileColorRules).State = EntityState.Modified;
                                importFileColorRules.TextColor = textColor;
                                importFileColorRules.BgColor = bgColor;
                                importFileColorRules.IsUnderline = isUnderLine;
                                importFileColorRules.IsStrikethrough = isStrikethrough;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var colorRule = new ImportUserColorRule
                                {
                                    BgColor = bgColor,
                                    ColorRuleId = colorRuleId,
                                    UserId = userId,
                                    IsStrikethrough = isStrikethrough,
                                    IsUnderline = isUnderLine,
                                    TextColor = textColor
                                };
                                _db.ImportUserColorRules.Add(colorRule);
                                _db.SaveChanges();
                            }
                        }
                    }
                    #endregion

                    #region Remove Master Rules of User
                    _db.Database.ExecuteSqlCommand("Delete from ImporterRuleFileMapping where UserId = '" + userId + "' and FileId = '" + compareData.FileId + "'");
                    #endregion

                    #region Save Master Rules of User
                    if (!string.IsNullOrEmpty(compareData.MasterRules))
                    {
                        var ruleMapping = compareData.MasterRules.Split(new[] { "," }, StringSplitOptions.None);
                        foreach (var item in ruleMapping)
                        {
                            if (!string.IsNullOrEmpty(item))
                            {
                                #region Save Rule User Mapping
                                var ruleId = Convert.ToInt32(item);
                                var userRules = new ImporterRuleFileMapping
                                {
                                    GroupId = ruleId,
                                    UserId = userId,
                                    FileId = compareData.FileId,
                                    CreatedDate = DateTime.Now
                                };
                                _db.ImporterRuleFileMappings.Add(userRules);
                                _db.SaveChanges();
                                #endregion
                            }
                        }
                    }
                    #endregion

                    rulesMapped = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MapDataController MapRules", ex.Message);
            }
            return Json(new { rulesMapped }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CompareData(int partyId, string categoryName, string statename, bool isUnMatched, int fileId, int nextPartyId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var feedAndLegacyData = _repo.GetCompareData(partyId, userId, categoryName, statename, isUnMatched, fileId, nextPartyId);
                return PartialView("P_Compare", feedAndLegacyData);
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }

        public JsonResult EscalateData(int importerProviderId)
        {
            var isEscalate = false;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                isEscalate = _repo.SetEscalation(importerProviderId, Convert.ToInt32(Session["UserId"]));
            }
            return Json(new { isEscalate }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveFeedAction(FeedData feedData)
        {
            var isSuccess = false;
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                feedData.UserId = Convert.ToInt32(Session["UserId"].ToString());
                int updateCount = 0;
                isSuccess = _repo.SaveFeed(feedData, out updateCount);
                if (isSuccess && AppCode.Code.IdentityReviewList.Any() && !string.IsNullOrEmpty(feedData.ImporterProviderId.ToString()))
                {
                    AppCode.Code.IdentityReviewList = AppCode.Code.IdentityReviewList.Where(m => m.PartyId != feedData.ImporterProviderId).ToList();
                }

                if (updateCount == 0)
                {
                    feedData.ActionId = (int)FeedAction.CommitToLegacy;
                }

                // Update Table Tbl_ReviewReportList
                var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == feedData.FileId);
                if (reviewData != null)
                {
                    if (feedData.ActionId == 2 || feedData.ActionId == 3 || feedData.ActionId == 4)
                    {
                        reviewData.IdentityReviewCount = reviewData.IdentityReviewCount + 1;
                    }
                    else
                    {
                        reviewData.DataFieldCount = reviewData.DataFieldCount + 1;
                    }
                    _db.Entry(reviewData).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                //_db.UpdateReviewReportList(feedData.FileId, feedData.UserId);
                //_db.SaveChanges();
            }
            return Json(new { isSuccess }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AddManualRule(string ruleId, string groupName, string groupDescription)
        {
            string manulaRule = "";
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(ruleId))
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));

                    var ruleGroup = new ImporterRuleGroup
                    {
                        Name = groupName,
                        Description = groupDescription,
                        RuleIds = ruleId,
                        CreatedBy = uId,
                        CreatedDate = DateTime.Now,
                        ModifiedBy = uId,
                        ModifiedDate = DateTime.Now,
                        IsActive = true
                    };
                    _db.ImporterRuleGroups.Add(ruleGroup);
                    _db.SaveChanges();

                    //manulaRule = "<tr><td><input type=\"checkbox\" name=\"cmpRule\" id=\"chkRule_" + ruleGroup.GroupId + "\" title=\"" + ruleGroup.Name + "\" alt=\"" + ruleGroup.RuleIds + "\"></td><td>" + ruleGroup.Name + "</td><td>" + ruleGroup.Description + "</td><td style='text-align: center !important;'><a href='javascript:void(0);' onclick=DeleteRuleGroup('" + ruleGroup.GroupId + "')><i class='fa fa-trash-o red' aria-hidden='true' title='Delete'></i></a></td></tr>";
                    manulaRule = "<tr><td><input type=\"checkbox\" name=\"cmpRule\" id=\"chkRule_" + ruleGroup.GroupId + "\" title=\"" + ruleGroup.Name + "\" alt=\"" + ruleGroup.RuleIds + "\"></td><td>" + ruleGroup.Name + "</td><td>" + ruleGroup.Description + "</td></tr>";
                }
            }
            catch { }
            return Json(new { manulaRule }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteRuleGroup(string ruleGroupId)
        {
            string manulaRule = "";
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(ruleGroupId))
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    var groupId = Convert.ToInt32(ruleGroupId);
                    var ruleGroup = _db.ImporterRuleGroups.Find(groupId);
                    if (ruleGroup != null)
                    {
                        var groupUserMapping = _db.ImporterRuleFileMappings.Where(g => g.GroupId == ruleGroup.GroupId && g.UserId == ruleGroup.CreatedBy).ToList();
                        if (groupUserMapping.Any())
                        {
                            try
                            {
                                _db.Database.ExecuteSqlCommand("Delete from ImporterRuleFileMapping where GroupId=" + ruleGroup.GroupId + " and UserId=" + ruleGroup.CreatedBy + "");
                            }
                            catch { }
                        }
                        try
                        {
                            _db.Database.ExecuteSqlCommand("Delete from ImporterRuleGroup where GroupId=" + ruleGroup.GroupId + "");
                        }
                        catch { }
                        //manulaRule = "<tr><td><input type=\"checkbox\" name=\"cmpRule\" id=\"chkRule_" + ruleGroup.GroupId + "\" title=\"" + ruleGroup.Name + "\" alt=\"" + ruleGroup.RuleIds + "\"></td><td>" + ruleGroup.Name + "</td><td>" + ruleGroup.Description + "</td></tr>";
                        manulaRule = "remove";
                    }
                }
            }
            catch { }
            return Json(new { manulaRule }, JsonRequestBehavior.AllowGet);
        }

        #region DataField Review
        public ActionResult DataFieldCompare(string categoryName, string stateName, int fileId, bool IsEscalated = false)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    uId = _repo.GetCompanyUserId(uId);
                    ViewBag.StateName = stateName;
                    var mapModel = new ProviderDataField();

                    #region FileDdl
                    var filedata = (from fud in _db.ImportFileUploadDtls
                                    join fu in _db.ImportFileUploads on fud.FileImportId equals fu.FileImportId
                                    where fu.UserId == uId && fud.FileId == fileId && fud.IsRejected == false
                                    select new
                                    {
                                        fud.FileId,
                                        fud.FileOriginalName,
                                        fud.MapFacilityType,
                                        fud.State
                                    }).ToList();

                    if (filedata.Any())
                    {
                        ViewBag.CategoryName = categoryName;
                        ViewBag.FileId = fileId;
                        ViewBag.UserFileList = filedata.ToList().Select(e => new SelectListItem { Text = e.FileOriginalName, Value = e.FileId.ToString(CultureInfo.InvariantCulture) }).ToList();
                    }
                    else
                    {
                        return RedirectToAction("Upload", "Upload");
                    }
                    #endregion

                    #region Listing
                    ViewBag.FilteredDataFieldData = _repo.GetDataFieldProviders(uId, fileId, IsEscalated);
                    #endregion

                    TempData["FileId"] = fileId;
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare DataFieldCompare", ex.Message);
            }
            return View();
        }

        public ActionResult DataFieldCompareData(string partyId, string categoryName, string statename, int fileId, string nextPartyId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var feedAndLegacyData = _repo.DataFieldComparer(partyId, fileId, nextPartyId);
                return PartialView("P_CompareData", feedAndLegacyData);
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }

        public JsonResult SaveDataFieldReview(DataFieldStore feedData)
        {
            bool isSuccess = false;
            string message = "";
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    int updateCount = 0;
                    int iProviderId = Convert.ToInt32(feedData.ImporterProviderId);
                    var importerData = _db.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == iProviderId);
                    var fileData = _db.ImportFileUploadDtls.FirstOrDefault(e => e.FileId == importerData.FileId);
                    if (feedData.ActionId == "3" && (!string.IsNullOrEmpty(feedData.AcceptString)))
                    {
                        //var canOverrideValue = _repo.CanOverride(importerData, fileData.MembershipId, feedData.LagacyProviderId, _db.ImportFileUploads.Find(feedData.FileId), _db.FeedTypes.ToList(), _db.Memberships.ToList());
                        bool canOverride = true;//canOverrideValue.FirstOrDefault().Key;
                        //if (!canOverride && !string.IsNullOrEmpty(feedData.AcceptString))
                        //{
                        //    feedData.AcceptString = _repo.GetBlankLagacyRecord(feedData.AcceptString, feedData.LagacyProviderId);
                        //}
                        //else
                        //{
                        //    var lagacyData = _db.Providers.Find(feedData.LagacyProviderId);
                        //    if (lagacyData != null && !string.IsNullOrEmpty(lagacyData.Modifier) && _repo.IsValid(lagacyData.Modifier))
                        //    {
                        //        var lockperiod = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["lockperiod"].ToString());
                        //        if (lagacyData.ModifiedDate != null && lockperiod > 0 && ((lagacyData.ModifiedDate.Value.AddYears(lockperiod)) > DateTime.Now))
                        //        {
                        //            canOverride = false;
                        //        }
                        //    }
                        //}

                        if (canOverride || (!canOverride && !string.IsNullOrEmpty(feedData.AcceptString)))
                        {
                            isSuccess = _repo.SaveDataFieldReview(feedData.FileId, feedData.LagacyProviderId, Convert.ToInt32(feedData.ImporterProviderId), userId, feedData.Comment, System.Enum.GetName(typeof(Enum.FeedAction), Convert.ToInt16(feedData.ActionId)), feedData.AcceptString, feedData.RejectedString, feedData.DeferString, feedData.SubstitutionString, out updateCount);
                        }
                        else
                        {
                            isSuccess = true;
                            var ir = new ImporterReview
                            {
                                ImporterProviderId = Convert.ToInt32(feedData.ImporterProviderId),
                                FeedId = Convert.ToInt32(feedData.ImporterProviderId),
                                UserId = userId,
                                Comment = feedData.Comment,
                                Action = System.Enum.GetName(typeof(Enum.FeedAction), Convert.ToInt16(feedData.ActionId)),
                                DataFieldReviewed = true,
                                MembershipReviewed = false
                            };
                            _db.ImporterReviews.Add(ir);
                            _db.SaveChanges();
                            var name = _db.Memberships.Find(Convert.ToInt32(fileData.MembershipId));
                            //message = $@"Can not overwrite {name.FullName} record over {canOverrideValue.FirstOrDefault().Value} record";
                        }
                    }
                    else
                    {
                        isSuccess = _repo.SaveDataFieldReview(feedData.FileId, feedData.LagacyProviderId, Convert.ToInt32(feedData.ImporterProviderId), userId, feedData.Comment, System.Enum.GetName(typeof(Enum.FeedAction), Convert.ToInt16(feedData.ActionId)), feedData.AcceptString, feedData.RejectedString, feedData.DeferString, feedData.SubstitutionString, out updateCount);
                    }


                    if (isSuccess && AppCode.Code.DataFieldReviewList.Any() && !string.IsNullOrEmpty(feedData.ImporterProviderId) && (feedData.ActionId == "3" || feedData.ActionId == "4" || feedData.ActionId == "11"))
                    {
                        AppCode.Code.DataFieldReviewList = AppCode.Code.DataFieldReviewList.Where(m => m.ProviderId != feedData.ImporterProviderId && m.ProviderId != feedData.LagacyProviderId).ToList();
                    }

                    if (isSuccess)
                    {
                        // Update Table Tbl_ReviewReportList
                        if (feedData.ActionId == "3" || feedData.ActionId == "4")
                        {
                            var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == feedData.FileId);
                            if (reviewData != null)
                            {
                                reviewData.IdentityReviewCount = reviewData.IdentityReviewCount - updateCount;
                                reviewData.CommitCount = reviewData.CommitCount + updateCount;
                                reviewData.DataFieldCount = reviewData.DataFieldCount + updateCount;
                                _db.Entry(reviewData).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                        }
                        //_db.UpdateReviewReportList(feedData.FileId, userId);
                        //_db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare SaveDataFieldReview", ex.Message);
            }
            return Json(new { isSuccess, message }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDataFieldData(int fileId)
        {
            try
            {
                var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                ViewBag.FilteredDataFieldData = _repo.GetDataFieldProviders(uId, fileId, false);
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetDataFieldData", ex.Message);
                ViewBag.FilteredDataFieldData = null;
            }
            return PartialView("P_DataFieldList");
        }

        public ActionResult GetSavedDataFieldData(int fileId)
        {
            try
            {
                var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var model = AppCode.Code.DataFieldReviewList.ToList();
                ViewBag.FilteredDataFieldData = model.ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetSavedDataFieldData", ex.Message);
                ViewBag.FilteredDataFieldData = null;
            }
            return PartialView("P_DataFieldList");
        }
        #endregion

        public ActionResult GetSearchModel()
        {
            var searchModel = new SearchFeed();
            return PartialView("P_SearchFeed", searchModel);
        }

        public ActionResult GetLegacyDataById(string providerId, int stageProviderId)
        {
            var legacyModel = new LegacyDataModel();
            if (!string.IsNullOrEmpty(providerId))
            {
                var searchData = new SearchFeed { SearchProviderId = providerId };
                var searchedList = _repo.GetSearchedList(searchData).FirstOrDefault();
                if (searchedList != null)
                {
                    var isExpired = false;
                    try
                    {
                        if (searchedList.ExpiredDate < DateTime.Now)
                        {
                            isExpired = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("GetLegacyDataById ", ex.Message);
                    }

                    legacyModel.LPartyId = searchedList.PartyId;
                    legacyModel.LName = searchedList.Name;
                    legacyModel.LpAddress = searchedList.PAddress;
                    legacyModel.LpCity = searchedList.PCity;
                    legacyModel.LpState = searchedList.PState;
                    legacyModel.LpZip = searchedList.PZip;
                    legacyModel.LmAddress = searchedList.MAddress;
                    legacyModel.LmCity = searchedList.MCity;
                    legacyModel.LmState = searchedList.MState;
                    legacyModel.LmZip = searchedList.MZip;
                    legacyModel.LPhone = searchedList.Phone;
                    legacyModel.LFax = searchedList.Fax;
                    legacyModel.LCategory = searchedList.Category;
                    legacyModel.LEmail = searchedList.Email;
                    legacyModel.FacilityId = searchedList.FacilityId;
                    legacyModel.LicenseNumber = searchedList.LicenceNumber;
                    legacyModel.LicenseId = searchedList.LicenceId;
                    legacyModel.LWebsiteUrl = searchedList.WebsiteUrl;
                    legacyModel.IsExpired = isExpired;

                    #region Get Questions List
                    var lQueDataList = (from qm in _db.ImporterProviderQuestionMappings
                                        join q in _db.Questions on qm.QuestionId equals q.QuestionId
                                        where qm.ImporterProviderId == stageProviderId && qm.Answer != "" && qm.Answer != null
                                        select new { qm.QuestionId, q.QuestionText, qm.Answer }).OrderBy(m => m.QuestionText).ToList();
                    if (lQueDataList.Any())
                    {
                        var lQuestions = new List<LegacyQuestions>();
                        foreach (var item in lQueDataList)
                        {
                            var lQue = new LegacyQuestions { Question = item.QuestionText, QuestionId = item.QuestionId, Answer = "" };
                            var queId = item.QuestionId;
                            var lDataQue = (from pp in _db.ProviderProfiles
                                            join ppp in _db.ProviderProfileProperties on pp.ProviderProfileId equals ppp.ProviderProfileId
                                            join q in _db.Questions on ppp.QuestionId equals q.QuestionId
                                            where pp.ProviderId == searchedList.PartyId && ppp.QuestionId == queId
                                            select new { ppp.PropertyBool, ppp.PropertyInt, ppp.PropertyDateTime, ppp.PropertyDecimal, ppp.PropertyLongText, ppp.PropertyMultiOption, ppp.PropertyShortText }).FirstOrDefault();
                            if (lDataQue != null)
                            {
                                if (!string.IsNullOrEmpty(lDataQue.PropertyBool.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyBool.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyInt.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyInt.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyDateTime.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyDateTime.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyDecimal.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyDecimal.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyLongText))
                                {
                                    lQue.Answer = lDataQue.PropertyLongText;
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyMultiOption))
                                {
                                    lQue.Answer = lDataQue.PropertyMultiOption;
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyShortText))
                                {
                                    lQue.Answer = lDataQue.PropertyShortText;
                                }
                            }
                            lQuestions.Add(lQue);
                        }
                        legacyModel.LegacyQuestionsList = lQuestions;
                    }
                    #endregion
                }
            }
            return PartialView("P_StageData", legacyModel);
        }

        public ActionResult GetLegacyDataByIdAndLicence(string providerId, int stageProviderId, string licenceId, string licenceNumber)
        {
            var legacyModel = new LegacyDataModel();
            if (!string.IsNullOrEmpty(providerId))
            {
                var licId = licenceId;
                var licNo = licenceNumber;
                if (!string.IsNullOrEmpty(licenceId) && licenceId.Split(',').Length > 1)
                {
                    licenceId = "";
                }
                if (!string.IsNullOrEmpty(licenceNumber) && licenceNumber.Split(',').Length > 1)
                {
                    licenceNumber = "";
                }
                var searchData = new SearchFeed { SearchProviderId = providerId, SearchLicenceId = licenceId, SearchLicenceNumber = licenceNumber };
                var searchedList = _repo.GetSearchedList(searchData).FirstOrDefault();
                if (searchedList != null)
                {
                    var isExpired = false;
                    try
                    {
                        if (searchedList.ExpiredDate < DateTime.Now)
                        {
                            isExpired = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("GetLegacyDataById ", ex.Message);
                    }

                    legacyModel.LPartyId = searchedList.PartyId;
                    legacyModel.LName = searchedList.Name;
                    legacyModel.LpAddress = searchedList.PAddress;
                    legacyModel.LpCity = searchedList.PCity;
                    legacyModel.LpState = searchedList.PState;
                    legacyModel.LpZip = searchedList.PZip;
                    legacyModel.LmAddress = searchedList.MAddress;
                    legacyModel.LmCity = searchedList.MCity;
                    legacyModel.LmState = searchedList.MState;
                    legacyModel.LmZip = searchedList.MZip;
                    legacyModel.LPhone = searchedList.Phone;
                    legacyModel.LFax = searchedList.Fax;
                    legacyModel.LCategory = searchedList.Category;
                    legacyModel.LEmail = searchedList.Email;
                    legacyModel.FacilityId = searchedList.FacilityId;
                    legacyModel.LicenseNumber = !string.IsNullOrEmpty(licNo) ? licNo : searchedList.LicenceNumber;
                    legacyModel.LicenseId = !string.IsNullOrEmpty(licId) ? licId : searchedList.LicenceId;
                    legacyModel.LWebsiteUrl = searchedList.WebsiteUrl;
                    legacyModel.IsExpired = isExpired;

                    #region Get Questions List
                    var lQueDataList = (from qm in _db.ImporterProviderQuestionMappings
                                        join q in _db.Questions on qm.QuestionId equals q.QuestionId
                                        where qm.ImporterProviderId == stageProviderId && qm.Answer != "" && qm.Answer != null
                                        select new { qm.QuestionId, q.QuestionText, qm.Answer }).OrderBy(m => m.QuestionText).ToList();
                    if (lQueDataList.Any())
                    {
                        var lQuestions = new List<LegacyQuestions>();
                        foreach (var item in lQueDataList)
                        {
                            var lQue = new LegacyQuestions { Question = item.QuestionText, QuestionId = item.QuestionId, Answer = "" };
                            var queId = item.QuestionId;
                            var lDataQue = (from pp in _db.ProviderProfiles
                                            join ppp in _db.ProviderProfileProperties on pp.ProviderProfileId equals ppp.ProviderProfileId
                                            join q in _db.Questions on ppp.QuestionId equals q.QuestionId
                                            where pp.ProviderId == searchedList.PartyId && ppp.QuestionId == queId
                                            select new { ppp.PropertyBool, ppp.PropertyInt, ppp.PropertyDateTime, ppp.PropertyDecimal, ppp.PropertyLongText, ppp.PropertyMultiOption, ppp.PropertyShortText }).FirstOrDefault();
                            if (lDataQue != null)
                            {
                                if (!string.IsNullOrEmpty(lDataQue.PropertyBool.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyBool.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyInt.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyInt.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyDateTime.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyDateTime.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyDecimal.ToString()))
                                {
                                    lQue.Answer = lDataQue.PropertyDecimal.ToString();
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyLongText))
                                {
                                    lQue.Answer = lDataQue.PropertyLongText;
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyMultiOption))
                                {
                                    lQue.Answer = lDataQue.PropertyMultiOption;
                                }

                                if (!string.IsNullOrEmpty(lDataQue.PropertyShortText))
                                {
                                    lQue.Answer = lDataQue.PropertyShortText;
                                }
                            }
                            lQuestions.Add(lQue);
                        }
                        legacyModel.LegacyQuestionsList = lQuestions;
                    }
                    #endregion
                }
            }
            return PartialView("P_StageData", legacyModel);
        }

        public ActionResult SearchFeedData(SearchFeed searchData)
        {
            var searchedList = _repo.GetSearchedList(searchData);
            return PartialView("P_SearchedData", searchedList);
        }

        public ActionResult MelissaCompareData(int partyId, int feedId)
        {
            var model = new MelisaModel();
            var stageDataList = new List<MelissaStageDataModel>();
            var melissaDataList = new List<MelissaDataModel>();
            try
            {
                var data = _db.GetStagingDataById(partyId).FirstOrDefault();
                if (data != null)
                {
                    var szip = data.SpZip;
                    var smzip = data.SmZip;

                    var stageData = new MelissaStageDataModel
                    {
                        PartyId = data.PartyId,
                        FeedId = feedId,
                        PAddress = !string.IsNullOrEmpty(data.SpAddress) ? data.SpAddress : "",
                        PCity = !string.IsNullOrEmpty(data.SpCity) ? data.SpCity : "",
                        PState = !string.IsNullOrEmpty(data.SpState) ? data.SpState : "",
                        PZip = !string.IsNullOrEmpty(szip) ? szip : "",
                        PCounty = !string.IsNullOrEmpty(data.SpCounty) ? data.SpCounty : "",
                        MAddress = !string.IsNullOrEmpty(data.SmAddress) ? data.SmAddress : "",
                        MCity = !string.IsNullOrEmpty(data.SmCity) ? data.SmCity : "",
                        MState = !string.IsNullOrEmpty(data.SmState) ? data.SmState : "",
                        MZip = !string.IsNullOrEmpty(smzip) ? smzip : "",
                        MCounty = !string.IsNullOrEmpty(data.SmCounty) ? data.SmCounty : ""
                    };
                    stageDataList.Add(stageData);

                    #region Melissa Api Call
                    var phyPostData = new MelissadataModel.PostData
                    {
                        Actions = "Check",
                        Columns = "Plus4,Suite,CountyName",
                        TransmissionReference = "Sample",
                        CustomerId = "114725804"
                    };

                    var recordList = new List<MelissadataModel.Records>();

                    #region Physical Address
                    if (!string.IsNullOrEmpty(data.SpAddress))
                    {
                        var phyRecord = new MelissadataModel.Records
                        {
                            RecordId = 1,
                            CompanyName = data.Name,
                            AddressLine1 = data.SpAddress,
                            City = data.SpCity,
                            State = data.SpState,
                            PostalCode = data.SpZip
                        };
                        recordList.Add(phyRecord);
                    }
                    #endregion

                    #region Mailing Address
                    if (!string.IsNullOrEmpty(data.SmAddress))
                    {
                        var mailingRecord = new MelissadataModel.Records
                        {
                            RecordId = 2,
                            CompanyName = data.Name,
                            AddressLine1 = data.SmAddress,
                            City = data.SmCity,
                            State = data.SmState,
                            PostalCode = data.SmZip
                        };
                        recordList.Add(mailingRecord);
                    }
                    #endregion

                    phyPostData.RecordsList = recordList;
                    #endregion

                    if (phyPostData.RecordsList.Any())
                    {
                        bool isVerified = false;
                        var mData = Api.PersonatorApi(phyPostData, out isVerified);
                        if (mData.Any() && isVerified)
                        {
                            var melissaData = new MelissaDataModel();
                            var phyData = mData.FirstOrDefault(m => m.RecordId == "1");
                            if (phyData != null)
                            {
                                melissaData.PAddress = phyData.AddressLine1;
                                if (!string.IsNullOrEmpty(phyData.AddressLine2) && phyData.AddressLine2.Trim() != "")
                                {
                                    melissaData.PAddress += ", " + phyData.AddressLine2;
                                }
                                if (!string.IsNullOrEmpty(phyData.Suite) && phyData.Suite.Trim() != "")
                                {
                                    melissaData.PAddress += ", " + phyData.Suite;
                                }
                                melissaData.PCity = phyData.City;
                                melissaData.PState = phyData.State;
                                melissaData.PPostalCode = phyData.PostalCode;
                                melissaData.PCounty = phyData.County;
                            }
                            var mainingData = mData.FirstOrDefault(m => m.RecordId == "2");
                            if (mainingData != null)
                            {
                                melissaData.MAddress = mainingData.AddressLine1;
                                if (!string.IsNullOrEmpty(mainingData.AddressLine2) && mainingData.AddressLine2.Trim() != "")
                                {
                                    melissaData.MAddress += ", " + mainingData.AddressLine2;
                                }
                                if (!string.IsNullOrEmpty(mainingData.Suite) && mainingData.Suite.Trim() != "")
                                {
                                    melissaData.MAddress += ", " + mainingData.Suite;
                                }
                                melissaData.MCity = mainingData.City;
                                melissaData.MState = mainingData.State;
                                melissaData.MPostalCode = mainingData.PostalCode;
                                melissaData.MCounty = mainingData.County;
                            }
                            melissaDataList.Add(melissaData);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareController MelissaCompareData ", ex.Message);
            }
            model.MelissaStageDataList = stageDataList;
            model.MelissaDataList = melissaDataList;
            return PartialView("P_MellisaCompareData", model);
        }

        public JsonResult SaveMelissaData(MelissaFeedData feedData)
        {
            #region Update Merge
            var isSuccess = false;
            try
            {
                var importProviderId = feedData.ImporterProviderId;
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                feedData.UserId = userId;

                #region Physical Address
                if (feedData.SPhysicalAddress != null && feedData.SPhysicalAddress.ToLower().Trim() != feedData.EPhysicalAddress.ToLower().Trim())
                {
                    var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 1 && m.IsSecondary == false);
                    if (providerAddressData != null)
                    {
                        providerAddressData.Address1 = feedData.EPhysicalAddress;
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
                }
                #endregion

                #region Physical Address City
                if (feedData.SPhysicalCity != null && feedData.SPhysicalCity.ToLower().Trim() != feedData.EPhysicalCity.ToLower().Trim())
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
                }
                #endregion

                #region Physical Address State
                if (feedData.SPhysicalState != null && feedData.SPhysicalState.ToLower().Trim() != feedData.EPhysicalState.ToLower().Trim())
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
                }
                #endregion

                #region Physical Address Zip
                if (feedData.SPhysicalZip != null && feedData.SPhysicalZip.ToLower().Trim() != feedData.EPhysicalZip.ToLower().Trim())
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
                }
                #endregion

                #region Mailing Address
                if (feedData.SMailingAddress != null && feedData.SMailingAddress.ToLower().Trim() != feedData.EMailingAddress.ToLower().Trim())
                {
                    var providerAddressData = _db.ImporterProviderAddresses.FirstOrDefault(m => m.ImporterProviderId == importProviderId && m.AddressTypeId == 2);
                    if (providerAddressData != null)
                    {
                        providerAddressData.Address1 = feedData.EMailingAddress;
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
                }
                #endregion

                #region Mailing Address City
                if (feedData.SMailingCity != null && feedData.SMailingCity.ToLower().Trim() != feedData.EMailingCity.ToLower().Trim())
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
                }
                #endregion

                #region Mailing Address State
                if (feedData.SMailingState != null && feedData.SMailingState.ToLower().Trim() != feedData.EMailingState.ToLower().Trim())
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
                }
                #endregion

                #region Mailing Address Zip
                if (feedData.SMailingZip != null && feedData.SMailingZip.ToLower().Trim() != feedData.EMailingZip.ToLower().Trim())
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
                }
                #endregion

                isSuccess = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareController SaveMelissaData ", ex.Message);
            }
            #endregion

            return Json(new { isSuccess }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult LoadMap(string _physicalAddress, string _mailingAddress)
        {
            ViewBag.PhysicalAddress = _physicalAddress;
            ViewBag.MailingAddress = _mailingAddress;
            return PartialView("P_Map");
        }

        #region File Data Commit
        public ActionResult MembershipCompare(string categoryName, string stateName, int fileId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    uId = _repo.GetCompanyUserId(uId);
                    ViewBag.StateName = stateName;

                    #region FileDdl
                    var mapModel = new ProviderDataField();
                    var filedata = (from fud in _db.ImportFileUploadDtls
                                    join fu in _db.ImportFileUploads on fud.FileImportId equals fu.FileImportId
                                    where fu.UserId == uId && fud.FileId == fileId && fud.IsRejected == false
                                    select new
                                    {
                                        fud.FileId,
                                        fud.FileOriginalName,
                                        fud.MapFacilityType,
                                        fud.State
                                    }).ToList();

                    if (filedata.Any())
                    {
                        ViewBag.CategoryName = categoryName;
                        ViewBag.FileId = fileId;
                        ViewBag.UserFileList = filedata.ToList().Select(e => new SelectListItem { Text = e.FileOriginalName, Value = e.FileId.ToString(CultureInfo.InvariantCulture) }).ToList();
                    }
                    else
                    {
                        return RedirectToAction("Upload", "Upload");
                    }
                    #endregion

                    #region Listing
                    var dataCount = _db.Tbl_ReviewReportList.Where(m => m.FileId == fileId).FirstOrDefault();
                    if (dataCount != null)
                    {
                        if (dataCount.CommitCount > 10000)
                        {
                            ViewBag.LargeData = "true";
                        }
                        else
                        {
                            ViewBag.LargeData = "false";
                            AppCode.Code.FileCommitDataList = _repo.GetMembershipProviders(uId, fileId);
                            ViewBag.DataFieldCommitData = AppCode.Code.FileCommitDataList;
                        }
                    }
                    #endregion

                    TempData["FileId"] = fileId;
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare MembershipCompare", ex.Message);
            }
            return View();
        }

        public JsonResult FnMembershipReviewPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fileId = Convert.ToInt32(Request.Params["FileId"]);

            var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
            uId = _repo.GetCompanyUserId(uId);
            var totalCount = 0;
            var model = _repo.GetMembershipProvidersList(uId, fileId, iDisplayLength, iDisplayStart, searchpara, sortablecol, sortorder).ToList();
            var _Data = model.ToList();

            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                totalCount = Convert.ToInt32(_Data[i].TotalRecords);
                string[] subaray = new string[10];

                subaray[0] = "<input type='checkbox' class='checkBox' id='" + _Data[i].ProviderId + "'>";
                subaray[1] = _Data[i].ProviderId;
                subaray[2] = _Data[i].IsLegacyData ? _Data[i].DBAName : "<a href='javascript:void(0);' data-toggle='modal' data-target='#feedMatchModal' style='display: block;' onclick=CompareWithLegacyData('" + _Data[i].ProviderId + "','" + _Data[i].ImporterProviderId + "')>" + _Data[i].DBAName + "</a>";
                subaray[3] = _Data[i].ImporterDBAName;
                subaray[4] = _Data[i].Address;
                subaray[5] = _Data[i].Phone;
                subaray[6] = _Data[i].UntilDate != null ? _Data[i].UntilDate.ToString() : "";
                subaray[7] = _Data[i].MatchedRule;
                subaray[8] = _Data[i].IsClaim ? "Yes" : "No";

                if (_Data[i].EscalateStatus == true)
                {
                    subaray[9] = "<span class='label label-warning'>Escalate</span>";
                }
                else if (_Data[i].RejectStatus)
                {
                    subaray[9] = "<span class='label label-danger'>Reject</span>";
                }
                else if (_Data[i].NewStatus)
                {
                    subaray[9] = "<span class='label label-success'>New</span>";
                }
                else if (_Data[i].UpdateStatus)
                {
                    subaray[9] = "<span class='label label-success'>Update</span>";
                }



                strarr[i] = subaray;
            }

            var jsonResult = Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult GetDataFieldCommitData(int fileId)
        {
            try
            {
                var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                AppCode.Code.FileCommitDataList = _repo.GetMembershipProviders(uId, fileId);
                ViewBag.DataFieldCommitData = AppCode.Code.FileCommitDataList;
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetDataFieldCommitData", ex.Message);

                ViewBag.DataFieldCommitData = null;
            }
            return PartialView("P_MembershipList");
        }

        public ActionResult GetSavedDataFieldCommitData(int fileId)
        {
            try
            {
                var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var model = AppCode.Code.FileCommitDataList.ToList();
                ViewBag.DataFieldCommitData = model.ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare GetSavedDataFieldCommitData", ex.Message);
                ViewBag.DataFieldCommitData = null;
            }
            return PartialView("P_MembershipList");
        }

        public ActionResult MembershipCompareData(string partyId, string categoryName, string statename, int fileId, string importerProviderId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var feedAndLegacyData = _repo.MembershipComparer(partyId, fileId, importerProviderId);
                return PartialView("P_CompareMembership", feedAndLegacyData);
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }

        public JsonResult SaveMembershipReview(DataFieldStore feedData)
        {
            bool isSuccess = false;
            string message = "";
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    var importerProviderId = Convert.ToInt32(feedData.ImporterProviderId);
                    var importerData = _db.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == importerProviderId);

                    string provId = "";
                    if (importerData != null)
                    {
                        var fileData = _db.ImportFileUploadDtls.FirstOrDefault(e => e.FileId == importerData.FileId);
                        if (feedData.ActionId == Convert.ToString((int)Enum.FeedAction.Revert))
                        {
                            isSuccess = _repo.RevertDataFieldReview(feedData.FileId, Convert.ToInt32(feedData.ImporterProviderId), userId, System.Enum.GetName(typeof(Enum.FeedAction), Convert.ToInt16(feedData.ActionId)));
                            UpdateLatLong(feedData.LagacyProviderId);
                        }
                        else
                        {
                            bool isPhysicianFile = (!string.IsNullOrEmpty(fileData.MembershipId) && ((fileData.MembershipId == "772") || (fileData.MembershipId == "776") || (fileData.MembershipId == "777")
                                || (fileData.MembershipId == "782") || (fileData.MembershipId == "791") || (fileData.MembershipId == "822") || (fileData.MembershipId == "823") || (fileData.MembershipId == "824")
                                || (fileData.MembershipId == "859") || (fileData.MembershipId == "860") || (fileData.MembershipId == "861") || (fileData.MembershipId == "862")
                                // HL-1472 Added new Membership Ids for checking Physician files 
                                || (fileData.MembershipId == "887") || (fileData.MembershipId == "888") || (fileData.MembershipId == "890") || (fileData.MembershipId == "892") || (fileData.MembershipId == "894") || (fileData.MembershipId == "895")
                                || (fileData.MembershipId == "896") || (fileData.MembershipId == "897") || (fileData.MembershipId == "898") || (fileData.MembershipId == "899")));
                            
                            var canOverrideValue = !importerData.IsManualUpdate && !importerData.IsMsFile && !isPhysicianFile ?
                                _repo.CanOverride(importerData, fileData.MembershipId, feedData.LagacyProviderId, _db.ImportFileUploads.Find(importerData.FileId), _db.FeedTypes.ToList(), _db.Memberships.ToList()) :
                                new Dictionary<bool, string> { { true, "" } };
                            var canOverride = canOverrideValue.FirstOrDefault().Key;
                            if (!canOverride)
                            {
                                var HasLicence = feedData.AcceptString.Contains("Fax");
                                feedData.AcceptString = _repo.GetBlankLagacyRecord(feedData.AcceptString, feedData.LagacyProviderId);
                                if (!feedData.AcceptString.Contains("Fax") && HasLicence)
                                {
                                    feedData.AcceptString += (!string.IsNullOrEmpty(feedData.AcceptString)) ? $",Fax" : "Fax";
                                }
                                
                            }
                            else if (!importerData.IsManualUpdate && !importerData.IsMsFile)
                            {
                                var lagacyData = _db.Providers.Find(feedData.LagacyProviderId);
                                if (lagacyData != null && !string.IsNullOrEmpty(lagacyData.Modifier) && _repo.IsValid(lagacyData.Modifier))
                                {
                                    var lockperiod = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["lockperiod"].ToString());
                                    if (lagacyData.ModifiedDate != null && lockperiod > 0 && ((lagacyData.ModifiedDate.Value.AddYears(lockperiod)) > DateTime.Now))
                                    {
                                        canOverride = false;
                                    }
                                }
                            }

                            if (canOverride || (!canOverride && !string.IsNullOrEmpty(feedData.AcceptString)))
                            {
                                if (importerData.IsMsFile == true)
                                {
                                    isSuccess = _repo.SaveMsRecords(feedData.LagacyProviderId, Convert.ToInt32(feedData.ImporterProviderId), userId, feedData.Comment,
                                        System.Enum.GetName(typeof(Enum.FeedAction), Convert.ToInt16(feedData.ActionId)), feedData.FileId, out provId);
                                    UpdateLatLong(feedData.LagacyProviderId);
                                }
                                else
                                {
                                    isSuccess = _repo.SaveMembershipReview(feedData.LagacyProviderId, Convert.ToInt32(feedData.ImporterProviderId), userId, feedData.Comment, System.Enum.GetName(typeof(Enum.FeedAction),
                                        Convert.ToInt16(feedData.ActionId)), feedData.AcceptString, feedData.RejectedString, feedData.DeferString, feedData.FileId, importerData, fileData);
                                    UpdateLatLong(feedData.LagacyProviderId);
                                }
                            }
                            else
                            {
                                isSuccess = true;
                                using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                                {
                                    var ir = new ImporterReview
                                    {
                                        ImporterProviderId = Convert.ToInt32(feedData.ImporterProviderId),
                                        FeedId = Convert.ToInt32(feedData.ImporterProviderId),
                                        UserId = userId,
                                        Comment = !string.IsNullOrEmpty(feedData.Comment) ? feedData.Comment : (importerData.IsMsFile == true ? feedData.Comment : "Commit from Memvership Review"),
                                        Action = System.Enum.GetName(typeof(Enum.FeedAction), Convert.ToInt16(feedData.ActionId)),
                                        DataFieldReviewed = true,
                                        MembershipReviewed = true
                                    };
                                    dbIum.ImporterReviews.Add(ir);
                                    dbIum.SaveChanges();
                                }
                                UpdateLatLong(feedData.LagacyProviderId);
                                message = $@"Can not overwrite {_db.Memberships.Find(Convert.ToInt32(fileData.MembershipId)).FullName} record over {canOverrideValue.FirstOrDefault().Value} record";
                            }

                        }
                        if (isSuccess && AppCode.Code.FileCommitDataList.Any() && !string.IsNullOrEmpty(feedData.ImporterProviderId))
                        {
                            AppCode.Code.FileCommitDataList = AppCode.Code.FileCommitDataList.Where(m => m.ProviderId != feedData.ImporterProviderId && m.ProviderId != feedData.LagacyProviderId).ToList();
                        }

                        // Update Table Tbl_ReviewReportList
                        if (isSuccess && feedData.FileId != 0)
                        {
                            // Update Table Tbl_ReviewReportList
                            if (feedData.ActionId == "3" || feedData.ActionId == "11")
                            {
                                var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == feedData.FileId);
                                if (reviewData != null)
                                {
                                    reviewData.CommitCount = reviewData.CommitCount - 1;
                                    _db.Entry(reviewData).State = EntityState.Modified;
                                    _db.SaveChanges();
                                }
                            }
                            //  Note for canNotOverwrite: Can not overwrite {current membership name} record over {Higher Membership Name} record
                            //try
                            //{
                            //    using(CareLikeDbEntities dbUpdate = DbContext.DbEntities())
                            //    {
                            //        dbUpdate.UpdateReviewReportList(feedData.FileId, userId);
                            //        dbUpdate.SaveChanges();
                            //    }                            
                            //}
                            //catch(Exception ex)
                            //{
                            //    LogFile.AddException("CompareController SaveMembershipReview UpdateReviewReportList", ex.Message + ", InnerException: " + ex.InnerException + ", StackTrace: " + ex.StackTrace);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CompareController SaveMembershipReview", ex.Message + ", InnerException: " + ex.InnerException + ", StackTrace: " + ex.StackTrace);
            }
            return Json(new { isSuccess, message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CommitSelected(SelectedProviders selectedProviders)
        {
            bool isCommited = false;
            if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && selectedProviders.ProvidersList != null && selectedProviders.ProvidersList.Any())
            {
                foreach (var item in selectedProviders.ProvidersList)
                {
                    //var importerList = _db.ImporterProviders.Where(e => pnList.Contains(e.ImporterProviderId) || psList.Contains(e.LegacyProviderId)).ToList();
                    ImporterProvider importerProvider = new ImporterProvider();
                    if (Code.isNumeric(item.ProviderId))
                    {
                        int provider = Convert.ToInt32(item.ProviderId);
                        importerProvider = _db.ImporterProviders.FirstOrDefault(e => e.ImporterProviderId == provider && e.FileId == item.FileId);
                        //below tt added extra bcos sometime legacy providerid also numbers only 18jan2022
                        if (importerProvider == null)
                        {
                            importerProvider = _db.ImporterProviders.FirstOrDefault(e => e.LegacyProviderId == item.ProviderId && e.FileId == item.FileId);
                        }
                    }
                    else
                    {
                        importerProvider = _db.ImporterProviders.FirstOrDefault(e => e.LegacyProviderId == item.ProviderId && e.FileId == item.FileId);
                    }
                    if (importerProvider != null)
                    {
                        importerProvider.IsProcessing = true;
                        _db.Entry(importerProvider).State = EntityState.Modified;
                        _db.SaveChanges();
                        isCommited = true;
                    }

                    if (isCommited && AppCode.Code.FileCommitDataList.Any())
                    {
                        AppCode.Code.FileCommitDataList = AppCode.Code.FileCommitDataList.Where(m => m.ProviderId != item.ProviderId).ToList();

                    }
                }
            }
            return Json(new { isCommited }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CommitSelected1(SelectedProviders selectedProviders)
        {
            var isCommited = false;
            try
            {
                //Task.Run(() => CommitImporteres(selectedProviders));
                if (true)
                {
                    #region Original Code
                    LogFile.PrintLog("Start Committing ");
                    if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && selectedProviders.ProvidersList != null && selectedProviders.ProvidersList.Any())
                    {
                        var userId = Convert.ToInt32(Session["UserId"]);
                        //var providers = selectedProviders.ProvidersList;
                        Console.WriteLine("DebugLog:Provider and FIleDetial List:" + DateTime.Now.ToString("HH:mm:ss"));
                        int fileId = selectedProviders.ProvidersList.FirstOrDefault().FileId;
                        var psList = selectedProviders.ProvidersList.Select(e => e.ProviderId).ToList();
                        var pnList = selectedProviders.ProvidersList.Select(e => (Code.isNumeric(e.ProviderId) ? Convert.ToInt32(e.ProviderId) : 0)).ToList();
                        var importerList = _db.ImporterProviders.Where(e => pnList.Contains(e.ImporterProviderId) || psList.Contains(e.LegacyProviderId)).ToList();
                        var fileData = _db.ImportFileUploadDtls.FirstOrDefault(p => p.FileId == fileId);

                        //var res = (from p in importerList
                        //                    select new {p.ImporterProviderId}).First();



                        LogFile.PrintLog("Get File Data and importerData");
                        //var importerList = _db.ImporterProviders.Where(e => selectedProviders.ProvidersList.Any(a => a.ProviderId == e.ImporterProviderId.ToString() || a.ProviderId == e.LegacyProviderId)).ToList();

                        var ImporterProvider = new ImporterProvider();
                        int importprovid = 0;

                        foreach (var item in selectedProviders.ProvidersList)
                        {
                            LogFile.PrintLog($"Process start for ProviderId : {item.ProviderId}");
                            var providerId = item.ProviderId;
                            fileId = item.FileId;


                            //HL-812 Start
                            //var feedAndLegacyData = _repo.MembershipComparer(providerId, fileId);
                            var res = (from p in importerList
                                       where p.LegacyProviderId == item.ProviderId
                                       select new { p.ImporterProviderId }).First();  //Importer provider id listing here to use it for apply in the 1915 line method

                          

                            ImporterProvider.ImporterProviderId = res.ImporterProviderId;
                            importprovid = Convert.ToInt32(ImporterProvider.ImporterProviderId);


                           
                            
                            var feedAndLegacyData = _repo.MembershipComparer_ForGroupCommit(providerId, fileId, importprovid);
                            //HL-812 End

                            LogFile.PrintLog($"Get Feed and Legacy data");
                            var acceptString = "";
                            if (feedAndLegacyData.LagacyData != null)
                            {
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Name) && feedAndLegacyData.LagacyData.Name.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Name.ToLower().Trim())
                                {
                                    acceptString += "DBAName,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].FirstName) && feedAndLegacyData.LagacyData.FirstName.ToLower().Trim() != feedAndLegacyData.ImporterData[0].FirstName.ToLower().Trim())
                                {
                                    acceptString += "FKAName,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].LastName) && feedAndLegacyData.LagacyData.LastName.ToLower().Trim() != feedAndLegacyData.ImporterData[0].LastName.ToLower().Trim())
                                {
                                    acceptString += "LAName,";
                                }
                                if ((feedAndLegacyData.LagacyData.pAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pAddress.ToLower().Trim()) || (feedAndLegacyData.LagacyData.pCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCity.ToLower().Trim())
                                    || (feedAndLegacyData.LagacyData.pState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pState.ToLower().Trim()) || (feedAndLegacyData.LagacyData.pZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pZip.ToLower().Trim())
                                    || (feedAndLegacyData.LagacyData.pCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCounty.ToLower().Trim()))
                                {
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pAddress) && feedAndLegacyData.LagacyData.pAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pAddress.ToLower().Trim())
                                    {
                                        acceptString += "PAddress,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCity) && feedAndLegacyData.LagacyData.pCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCity.ToLower().Trim())
                                    {
                                        acceptString += "PCity,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pState) && feedAndLegacyData.LagacyData.pState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pState.ToLower().Trim())
                                    {
                                        acceptString += "PState,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pZip) && feedAndLegacyData.LagacyData.pZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pZip.ToLower().Trim())
                                    {
                                        acceptString += "PZip,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCounty) && feedAndLegacyData.LagacyData.pCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCounty.ToLower().Trim())
                                    {
                                        acceptString += "PCounty,";
                                    }
                                }
                                if ((feedAndLegacyData.LagacyData.mAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mAddress.ToLower().Trim()) || (feedAndLegacyData.LagacyData.mCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCity.ToLower().Trim())
                                    || (feedAndLegacyData.LagacyData.mState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mState.ToLower().Trim()) || (feedAndLegacyData.LagacyData.mZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mZip.ToLower().Trim())
                                    || (feedAndLegacyData.LagacyData.mCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCounty.ToLower().Trim()))
                                {
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mAddress) && feedAndLegacyData.LagacyData.mAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mAddress.ToLower().Trim())
                                    {
                                        acceptString += "MAddress,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCity) && feedAndLegacyData.LagacyData.mCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCity.ToLower().Trim())
                                    {
                                        acceptString += "MCity,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mState) && feedAndLegacyData.LagacyData.mState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mState.ToLower().Trim())
                                    {
                                        acceptString += "MState,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mZip) && feedAndLegacyData.LagacyData.mZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mZip.ToLower().Trim())
                                    {
                                        acceptString += "MZip,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCounty) && feedAndLegacyData.LagacyData.mCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCounty.ToLower().Trim())
                                    {
                                        acceptString += "MCounty,";
                                    }
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Email) && feedAndLegacyData.LagacyData.Email.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Email.ToLower().Trim())
                                {
                                    acceptString += "EmailAddress,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Phone) && feedAndLegacyData.LagacyData.Phone.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Phone.ToLower().Trim())
                                {
                                    acceptString += "Phone,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Fax) && feedAndLegacyData.LagacyData.Fax.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Fax.ToLower().Trim())
                                {
                                    acceptString += "Fax,";
                                }
                            }
                            else if (feedAndLegacyData.ImporterData != null)
                            {
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Name))
                                {
                                    acceptString += "DBAName,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].FirstName))
                                {
                                    acceptString += "FKAName,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].LastName))
                                {
                                    acceptString += "LAName,";
                                }
                                if ((!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pAddress)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCity))
                                    || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pState)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pZip))
                                    || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCounty)))
                                {
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pAddress))
                                    {
                                        acceptString += "PAddress,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCity))
                                    {
                                        acceptString += "PCity,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pState))
                                    {
                                        acceptString += "PState,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pZip))
                                    {
                                        acceptString += "PZip,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCounty))
                                    {
                                        acceptString += "PCounty,";
                                    }
                                }
                                if ((!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mAddress)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCity))
                                    || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mState)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mZip))
                                    || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCounty)))
                                {
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mAddress))
                                    {
                                        acceptString += "MAddress,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCity))
                                    {
                                        acceptString += "MCity,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mState))
                                    {
                                        acceptString += "MState,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mZip))
                                    {
                                        acceptString += "MZip,";
                                    }
                                    if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCounty))
                                    {
                                        acceptString += "MCounty,";
                                    }
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Email))
                                {
                                    acceptString += "EmailAddress,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Phone))
                                {
                                    acceptString += "Phone,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Fax))
                                {
                                    acceptString += "Fax,";
                                }
                            }
                            LogFile.PrintLog($"Prepared acceptString");
                            var importerProviderId = Convert.ToInt32(feedAndLegacyData.ImporterData[0].ProviderId);
                            var importerData = importerList.FirstOrDefault(p => p.ImporterProviderId == importerProviderId);
                            string provId = "";
                            if (importerData != null && importerData.IsMsFile == true)
                            {
                                LogFile.PrintLog($"SaveMsRecord Start");
                                isCommited = _repo.SaveMsRecords(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId, Convert.ToInt32(feedAndLegacyData.ImporterData[0].ProviderId), userId, "", System.Enum.GetName(typeof(Enum.FeedAction), 3), fileId, out provId);
                                UpdateLatLong(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId);
                                LogFile.PrintLog($"SaveMsRecord End");
                            }
                            else
                            {
                                LogFile.PrintLog($"SaveMemberShipReview Start");
                                isCommited = _repo.SaveMembershipReview(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId,
                                    Convert.ToInt32(feedAndLegacyData.ImporterData[0].ProviderId), userId, "", System.Enum.GetName(typeof(Enum.FeedAction), 3), acceptString, "", "", fileId, importerData, fileData);
                                UpdateLatLong(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId);
                                LogFile.PrintLog($"SaveMemberShipReview End");
                            }

                            try
                            {
                                LogFile.PrintLog($"Update FileCommitDataList Starts");
                                if (isCommited && AppCode.Code.FileCommitDataList.Any())
                                {
                                    if (feedAndLegacyData.LagacyData != null && !string.IsNullOrEmpty(feedAndLegacyData.LagacyData.ProviderId))
                                    {
                                        AppCode.Code.FileCommitDataList = AppCode.Code.FileCommitDataList.Where(m => m.ProviderId != feedAndLegacyData.LagacyData.ProviderId).ToList();
                                    }
                                    else if (feedAndLegacyData.ImporterData != null && !string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].ProviderId))
                                    {
                                        AppCode.Code.FileCommitDataList = AppCode.Code.FileCommitDataList.Where(m => m.ProviderId != feedAndLegacyData.ImporterData[0].ProviderId).ToList();
                                    }
                                }
                                LogFile.PrintLog($"Update FileCommitDataList Ends");
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare CommitSelected", ex.Message);
                            }


                            // Update Table Tbl_ReviewReportList
                            if (isCommited && fileId != 0)
                            {
                                // Update Table Tbl_ReviewReportList
                                var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                if (reviewData != null)
                                {
                                    reviewData.CommitCount = reviewData.CommitCount - 1;
                                    _db.Entry(reviewData).State = EntityState.Modified;
                                    _db.SaveChanges();
                                }
                            }
                            LogFile.PrintLog($"Process end for ProviderId : {item.ProviderId}");
                        }





                        // Update Table Tbl_ReviewReportList
                        if (fileId != 0)
                        {
                            try
                            {
                                //_db.UpdateReviewReportList(fileId, userId);
                                //_db.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("CompareController CommitSelected UpdateReviewReportList", ex.Message + ", InnerException: " + ex.InnerException + ", StackTrace: " + ex.StackTrace);
                            }
                        }

                    }
                    LogFile.PrintLog("End Committing ");
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare CommitSelected", ex.Message);
            }
            return Json(new { isCommited }, JsonRequestBehavior.AllowGet);
        }

        public async void CommitImporteres(SelectedProviders selectedProviders)
        {
            var isCommited = false;
            try
            {
                LogFile.PrintLog("Start Committing ");
                if (selectedProviders != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && selectedProviders.ProvidersList != null && selectedProviders.ProvidersList.Any())
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    //var providers = selectedProviders.ProvidersList;
                    Console.WriteLine("DebugLog:Provider and FIleDetial List:" + DateTime.Now.ToString("HH:mm:ss"));
                    int fileId = selectedProviders.ProvidersList.FirstOrDefault().FileId;
                    var psList = selectedProviders.ProvidersList.Select(e => e.ProviderId).ToList();
                    var pnList = selectedProviders.ProvidersList.Select(e => (Code.isNumeric(e.ProviderId) ? Convert.ToInt32(e.ProviderId) : 0)).ToList();
                    var importerList = _db.ImporterProviders.Where(e => pnList.Contains(e.ImporterProviderId) || psList.Contains(e.LegacyProviderId)).ToList();
                    var fileData = _db.ImportFileUploadDtls.FirstOrDefault(p => p.FileId == fileId);
                    LogFile.PrintLog("Get File Data and importerData");
                    //var importerList = _db.ImporterProviders.Where(e => selectedProviders.ProvidersList.Any(a => a.ProviderId == e.ImporterProviderId.ToString() || a.ProviderId == e.LegacyProviderId)).ToList();


                    foreach (var item in selectedProviders.ProvidersList)
                    {
                        LogFile.PrintLog($"Process start for ProviderId : {item.ProviderId}");
                        var providerId = item.ProviderId;
                        fileId = item.FileId;
                        var feedAndLegacyData = _repo.MembershipComparer(providerId, fileId);
                        LogFile.PrintLog($"Get Feed and Legacy data");
                        var acceptString = "";
                        if (feedAndLegacyData.LagacyData != null)
                        {
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Name) && feedAndLegacyData.LagacyData.Name.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Name.ToLower().Trim())
                            {
                                acceptString += "DBAName,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].FirstName) && feedAndLegacyData.LagacyData.FirstName.ToLower().Trim() != feedAndLegacyData.ImporterData[0].FirstName.ToLower().Trim())
                            {
                                acceptString += "FKAName,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].LastName) && feedAndLegacyData.LagacyData.LastName.ToLower().Trim() != feedAndLegacyData.ImporterData[0].LastName.ToLower().Trim())
                            {
                                acceptString += "LAName,";
                            }
                            if ((feedAndLegacyData.LagacyData.pAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pAddress.ToLower().Trim()) || (feedAndLegacyData.LagacyData.pCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCity.ToLower().Trim())
                                || (feedAndLegacyData.LagacyData.pState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pState.ToLower().Trim()) || (feedAndLegacyData.LagacyData.pZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pZip.ToLower().Trim())
                                || (feedAndLegacyData.LagacyData.pCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCounty.ToLower().Trim()))
                            {
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pAddress) && feedAndLegacyData.LagacyData.pAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pAddress.ToLower().Trim())
                                {
                                    acceptString += "PAddress,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCity) && feedAndLegacyData.LagacyData.pCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCity.ToLower().Trim())
                                {
                                    acceptString += "PCity,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pState) && feedAndLegacyData.LagacyData.pState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pState.ToLower().Trim())
                                {
                                    acceptString += "PState,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pZip) && feedAndLegacyData.LagacyData.pZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pZip.ToLower().Trim())
                                {
                                    acceptString += "PZip,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCounty) && feedAndLegacyData.LagacyData.pCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].pCounty.ToLower().Trim())
                                {
                                    acceptString += "PCounty,";
                                }
                            }
                            if ((feedAndLegacyData.LagacyData.mAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mAddress.ToLower().Trim()) || (feedAndLegacyData.LagacyData.mCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCity.ToLower().Trim())
                                || (feedAndLegacyData.LagacyData.mState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mState.ToLower().Trim()) || (feedAndLegacyData.LagacyData.mZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mZip.ToLower().Trim())
                                || (feedAndLegacyData.LagacyData.mCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCounty.ToLower().Trim()))
                            {
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mAddress) && feedAndLegacyData.LagacyData.mAddress.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mAddress.ToLower().Trim())
                                {
                                    acceptString += "MAddress,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCity) && feedAndLegacyData.LagacyData.mCity.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCity.ToLower().Trim())
                                {
                                    acceptString += "MCity,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mState) && feedAndLegacyData.LagacyData.mState.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mState.ToLower().Trim())
                                {
                                    acceptString += "MState,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mZip) && feedAndLegacyData.LagacyData.mZip.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mZip.ToLower().Trim())
                                {
                                    acceptString += "MZip,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCounty) && feedAndLegacyData.LagacyData.mCounty.ToLower().Trim() != feedAndLegacyData.ImporterData[0].mCounty.ToLower().Trim())
                                {
                                    acceptString += "MCounty,";
                                }
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Email) && feedAndLegacyData.LagacyData.Email.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Email.ToLower().Trim())
                            {
                                acceptString += "EmailAddress,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Phone) && feedAndLegacyData.LagacyData.Phone.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Phone.ToLower().Trim())
                            {
                                acceptString += "Phone,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Fax) && feedAndLegacyData.LagacyData.Fax.ToLower().Trim() != feedAndLegacyData.ImporterData[0].Fax.ToLower().Trim())
                            {
                                acceptString += "Fax,";
                            }
                        }
                        else if (feedAndLegacyData.ImporterData != null)
                        {
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Name))
                            {
                                acceptString += "DBAName,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].FirstName))
                            {
                                acceptString += "FKAName,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].LastName))
                            {
                                acceptString += "LAName,";
                            }
                            if ((!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pAddress)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCity))
                                || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pState)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pZip))
                                || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCounty)))
                            {
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pAddress))
                                {
                                    acceptString += "PAddress,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCity))
                                {
                                    acceptString += "PCity,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pState))
                                {
                                    acceptString += "PState,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pZip))
                                {
                                    acceptString += "PZip,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].pCounty))
                                {
                                    acceptString += "PCounty,";
                                }
                            }
                            if ((!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mAddress)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCity))
                                || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mState)) || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mZip))
                                || (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCounty)))
                            {
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mAddress))
                                {
                                    acceptString += "MAddress,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCity))
                                {
                                    acceptString += "MCity,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mState))
                                {
                                    acceptString += "MState,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mZip))
                                {
                                    acceptString += "MZip,";
                                }
                                if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].mCounty))
                                {
                                    acceptString += "MCounty,";
                                }
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Email))
                            {
                                acceptString += "EmailAddress,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Phone))
                            {
                                acceptString += "Phone,";
                            }
                            if (!string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].Fax))
                            {
                                acceptString += "Fax,";
                            }
                        }
                        LogFile.PrintLog($"Prepared acceptString");
                        var importerProviderId = Convert.ToInt32(feedAndLegacyData.ImporterData[0].ProviderId);
                        var importerData = importerList.FirstOrDefault(p => p.ImporterProviderId == importerProviderId);
                        string provId = "";
                        if (importerData != null && importerData.IsMsFile == true)
                        {
                            LogFile.PrintLog($"SaveMsRecord Start");
                            isCommited = _repo.SaveMsRecords(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId, Convert.ToInt32(feedAndLegacyData.ImporterData[0].ProviderId), userId, "", System.Enum.GetName(typeof(Enum.FeedAction), 3), fileId, out provId);
                            UpdateLatLong(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId);
                            LogFile.PrintLog($"SaveMsRecord End");
                        }
                        else
                        {
                            LogFile.PrintLog($"SaveMemberShipReview Start");
                            isCommited = _repo.SaveMembershipReview(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId,
                                Convert.ToInt32(feedAndLegacyData.ImporterData[0].ProviderId), userId, "", System.Enum.GetName(typeof(Enum.FeedAction), 3), acceptString, "", "", fileId, importerData, fileData);
                            UpdateLatLong(feedAndLegacyData.LagacyData != null ? feedAndLegacyData.LagacyData.ProviderId : feedAndLegacyData.ImporterData[0].ProviderId);
                            LogFile.PrintLog($"SaveMemberShipReview End");
                        }

                        try
                        {
                            LogFile.PrintLog($"Update FileCommitDataList Starts");
                            if (isCommited && AppCode.Code.FileCommitDataList.Any())
                            {
                                if (feedAndLegacyData.LagacyData != null && !string.IsNullOrEmpty(feedAndLegacyData.LagacyData.ProviderId))
                                {
                                    AppCode.Code.FileCommitDataList = AppCode.Code.FileCommitDataList.Where(m => m.ProviderId != feedAndLegacyData.LagacyData.ProviderId).ToList();
                                }
                                else if (feedAndLegacyData.ImporterData != null && !string.IsNullOrEmpty(feedAndLegacyData.ImporterData[0].ProviderId))
                                {
                                    AppCode.Code.FileCommitDataList = AppCode.Code.FileCommitDataList.Where(m => m.ProviderId != feedAndLegacyData.ImporterData[0].ProviderId).ToList();
                                }
                            }
                            LogFile.PrintLog($"Update FileCommitDataList Ends");
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("Compare CommitSelected", ex.Message);
                        }


                        // Update Table Tbl_ReviewReportList
                        if (isCommited && fileId != 0)
                        {
                            // Update Table Tbl_ReviewReportList
                            var reviewData = _db.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                            if (reviewData != null)
                            {
                                reviewData.CommitCount = reviewData.CommitCount - 1;
                                _db.Entry(reviewData).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                        }
                        LogFile.PrintLog($"Process end for ProviderId : {item.ProviderId}");
                    }





                    // Update Table Tbl_ReviewReportList
                    if (fileId != 0)
                    {
                        try
                        {
                            //_db.UpdateReviewReportList(fileId, userId);
                            //_db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("CompareController CommitSelected UpdateReviewReportList", ex.Message + ", InnerException: " + ex.InnerException + ", StackTrace: " + ex.StackTrace);
                        }
                    }

                }
                LogFile.PrintLog("End Committing ");
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare CommitSelected", ex.Message);
            }
        }

        #endregion

        public void UpdateLatLong(string ProviderId)
        {
            string googleApiCall = @"https://maps.googleapis.com/maps/api/geocode/json?address=";

            //< !--Regards with task HL - 812, Latitude and longitude not updating issue, Instead of hardcode in the code, take from config file (Modification start)-->
            //string googleApiKey = "&key=AIzaSyCN3Y8CKAgUOWHCEOxmOSMzEbiSmlNn1bU";

            string googleApiKeyFromconfig = ConfigurationManager.AppSettings["googleMapApiKey"];
            string googleApiKey = "&key="+ googleApiKeyFromconfig;
            //< !--Regards with task HL - 812, Latitude and longitude not updating issue, Instead of hardcode in the code, take from config file (Modification End)-->

            var ProviderAddresses = _repo.GetProvidersAddressList(ProviderId).ToList();
            foreach (var item in ProviderAddresses)
            {
                string AddressId = string.Empty;
                string Address = string.Empty;
                string City = string.Empty;
                string State = string.Empty;
                string PostalCode = string.Empty;

                double Latitude = 0.00;
                double Longitude = 0.00;

                AddressId = item.AddressId;
                Address = item.Address;
                City = item.City;
                State = item.State;
                PostalCode = item.PostalCode;

                string fullAddress = Address + " " + City + " " + State + " " + PostalCode;
                string url = googleApiCall + fullAddress + googleApiKey;
                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    WebRequest request = WebRequest.Create(url);
                    WebResponse response = request.GetResponse();
                    Stream data = response.GetResponseStream();
                    StreamReader reader = new StreamReader(data);
                    string responseFromServer = reader.ReadToEnd();
                    response.Close();
                    GoogleApiResponseModel.GoogleMapAPIResponse model = JsonConvert.DeserializeObject<GoogleApiResponseModel.GoogleMapAPIResponse>(responseFromServer);
                    if (model.status == "OK")
                    {
                        Latitude = model.results[0].geometry.location.lat;
                        Longitude = model.results[0].geometry.location.lng;

                        ProviderAddress updtmodel = new ProviderAddress();
                        updtmodel.ProviderId = item.ProviderId;
                        updtmodel.AddressId = item.AddressId;
                        updtmodel.Latitude = Latitude;
                        updtmodel.Longitude = Longitude;

                        _repo.UpdateCommitAllSelectedProviderLatLong(updtmodel);

                        LogFile.PrintLog("Compare CommitSelected UpdateLatLong ImporterProviderId-" + ProviderId);
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("Compare CommitSelected UpdateLatLong => ", ex.Message);
                }
            }
        }

        #region Ms All Commit
        public JsonResult CommitAllMs(int fileId)
        {
            bool isSuccess = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && fileId > 0)
                {
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    using (CareLikeDbEntities dbMs = new CareLikeDbEntities())
                    {
                        if (fileId != 0 && userId != 0)
                        {
                            var msData = dbMs.Tbl_MsFiles.FirstOrDefault(m => m.FileId == fileId && m.UserId == userId && m.IsCommitted == false);
                            if (msData == null)
                            {
                                var ir = new Tbl_MsFiles
                                {
                                    FileId = fileId,
                                    UserId = userId,
                                    MatchType = (int)MatchType.OneToOne,
                                    IsCommitted = true,
                                    IsCompleted = false,
                                    StartTime = DateTime.Now
                                };
                                dbMs.Tbl_MsFiles.Add(ir);
                                dbMs.SaveChanges();
                            }

                            try
                            {
                                var reviewData = dbMs.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                if (reviewData != null)
                                {
                                    reviewData.IsInMelissaProcess = true;
                                    dbMs.Entry(reviewData).State = EntityState.Modified;
                                    dbMs.SaveChanges();
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare CommitAllMs", ex.Message);
                            }
                        }

                        #region Commit All Ms Records                                                
                        //var msData = _repo.GetOneToOneMsRecords(fileId, userId).ToList();
                        ////var msData = dbMs.SP_MsBulkUpload(fileId, userId).ToList();
                        //int updatedRecordCount = 0;
                        //if (msData != null && msData.Any())
                        //{
                        //    LogFile.MsFileLog("Start One To One Commit Match for FileId", fileId.ToString());
                        //    foreach (var item in msData)
                        //    {
                        //        string provId = "";
                        //        LogFile.MsFileLog("Start One To One Commit Match for ", " ImporterProviderId: " + item.PartyId.ToString() + ", ProviderId: " + item.ProviderId);
                        //        var importerData = dbMs.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == item.PartyId);
                        //        if (importerData != null && importerData.IsMsFile == true)
                        //        {
                        //            isSuccess = _repo.SaveMsRecords(item.ProviderId, item.PartyId, userId, "", "Commit", fileId, out provId);
                        //        }

                        //        if (isSuccess && AppCode.Code.IdentityReviewList.Any() && item.PartyId != 0)
                        //        {
                        //            updatedRecordCount++;
                        //            AppCode.Code.IdentityReviewList = AppCode.Code.IdentityReviewList.Where(m => m.PartyId != item.PartyId).ToList();
                        //        }
                        //        LogFile.MsFileLog("End One To One Commit Match for ", " ImporterProviderId: " + item.PartyId.ToString() + ", ProviderId: " + item.ProviderId);
                        //    }
                        //    if (isSuccess && fileId != 0)
                        //    {
                        //        try
                        //        {
                        //            var reviewData = dbMs.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                        //            if (reviewData != null)
                        //            {
                        //                reviewData.DataFieldCount = reviewData.DataFieldCount + updatedRecordCount;
                        //                dbMs.Entry(reviewData).State = EntityState.Modified;
                        //                dbMs.SaveChanges();
                        //            }
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            LogFile.AddException("Compare CommitAllMs", ex.Message);
                        //        }
                        //    }
                        //    try
                        //    {
                        //        dbMs.UpdateReviewReportList(fileId, userId);
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        LogFile.AddException("Compare CommitAllMs", ex.Message);
                        //    }
                        //    LogFile.MsFileLog("End One To One Commit Match for FileId", fileId.ToString());
                        //    isSuccess = true;
                        //}
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare CommitAllMs", ex.Message);
                isSuccess = false;
            }
            return Json(isSuccess, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CommitAllUnmatchedMs(int fileId)
        {
            bool isSuccess = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    using (CareLikeDbEntities dbMs = new CareLikeDbEntities())
                    {
                        if (fileId != 0 && userId != 0)
                        {
                            var msData = dbMs.Tbl_MsFiles.FirstOrDefault(m => m.FileId == fileId && m.UserId == userId && m.IsCommitted == false);
                            if (msData == null)
                            {
                                var ir = new Tbl_MsFiles
                                {
                                    FileId = fileId,
                                    UserId = userId,
                                    MatchType = (int)MatchType.UnMatched,
                                    IsCommitted = true,
                                    IsCompleted = false,
                                    StartTime = DateTime.Now
                                };
                                dbMs.Tbl_MsFiles.Add(ir);
                                dbMs.SaveChanges();
                                isSuccess = true;
                            }

                            try
                            {
                                var reviewData = dbMs.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                                if (reviewData != null)
                                {
                                    reviewData.IsInMelissaProcess = true;
                                    dbMs.Entry(reviewData).State = EntityState.Modified;
                                    dbMs.SaveChanges();
                                    isSuccess = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Compare CommitAllMs", ex.Message);
                            }
                        }

                        #region Commit All UnMatched Records
                        //var stagedata = _repo.GetMsUnmatchedMsRecords(fileId, userId).ToList();                        
                        ////var stagedata = AppCode.Code.IdentityReviewList.Select(p => p.PartyId).ToList();
                        ////var stagedata = dbMs.SP_GetMsUnmatchedPartyId(fileId, userId).ToList();
                        //var updatedRecordCount = 0;
                        //if (stagedata != null && stagedata.Any())
                        //{
                        //    LogFile.MsFileLog("Start UnMatched for FileId", fileId.ToString());
                        //    foreach (var item in stagedata)
                        //    {
                        //        string provId = "";
                        //        LogFile.MsFileLog("Start UnMatched for ImporterProviderId", item.ToString());
                        //        var importerData = dbMs.ImporterProviders.FirstOrDefault(p => p.ImporterProviderId == item.PartyId);
                        //        if (importerData != null && importerData.IsMsFile == true)
                        //        {
                        //            isSuccess = _repo.SaveMsRecords(item.ToString(), item.PartyId, userId, "", "Commit", fileId, out provId);
                        //        }

                        //        if (isSuccess && AppCode.Code.IdentityReviewList.Any() && item.PartyId != 0)
                        //        {
                        //            updatedRecordCount++;
                        //            AppCode.Code.IdentityReviewList = AppCode.Code.IdentityReviewList.Where(m => m.PartyId != item.PartyId).ToList();
                        //        }                                
                        //        LogFile.MsFileLog("End UnMatched for ", " ImporterProviderId: " + item.ToString() + ", ProviderId: " + provId);
                        //    }
                        //    if (isSuccess && fileId != 0)
                        //    {
                        //        try
                        //        {
                        //            var reviewData = dbMs.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                        //            if (reviewData != null)
                        //            {
                        //                reviewData.DataFieldCount = reviewData.DataFieldCount + updatedRecordCount;
                        //                dbMs.Entry(reviewData).State = EntityState.Modified;
                        //                dbMs.SaveChanges();
                        //            }
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            LogFile.AddException("Compare CommitAllUnmatchedMs", ex.Message);
                        //        }
                        //    }
                        //    try
                        //    {
                        //        dbMs.UpdateReviewReportList(fileId, userId);
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        LogFile.AddException("Compare CommitAllUnmatchedMs", ex.Message);
                        //    }
                        //    LogFile.MsFileLog("End UnMatched for FileId", fileId.ToString());
                        //    isSuccess = true;
                        //}
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                LogFile.AddException("Compare CommitAllUnmatchedMs", ex.Message);
            }
            return Json(isSuccess, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public JsonResult OneToOneCommitSelected(int fileId, string selectedPartyIds)
        {
            var isCommited = false;
            try
            {
                if (!string.IsNullOrEmpty(selectedPartyIds) && Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var userId = Convert.ToInt32(Session["UserId"]);
                    selectedPartyIds = selectedPartyIds.TrimEnd(',');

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
                    isCommited = _repo.OneToOneCommitWithLicence(userId, fileId, ruleIds, selectedPartyIds);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare OneToOneCommitSelected", ex.Message);
            }
            return Json(new { isCommited }, JsonRequestBehavior.AllowGet);
        }

        #region First Stage Pagination
        public JsonResult FnIdentityReviewPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fileId = Convert.ToInt32(Request.Params["FileId"]);
            int ruleFilteredId = Convert.ToInt32(Request.Params["RuleFilteredId"]);
            int licenseFilterId = Convert.ToInt32(Request.Params["LicenseFilterId"]);

            var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
            uId = _repo.GetCompanyUserId(uId);
            var totalCount = 0;
            var model = _repo.GetStagedDataList(uId, fileId, iDisplayLength, iDisplayStart, searchpara, sortablecol, sortorder, ruleFilteredId).ToList();
            var _Data = model.ToList();

            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                totalCount = Convert.ToInt32(_Data[i].TotalRecords);
                string[] subaray = new string[6];

                subaray[0] = _Data[i].PartyId.ToString();
                subaray[1] = "<a id='nextPartyId_ " + _Data[i].PartyId + "' href='javascript:void(0);' data-toggle='modal' data-target='#feedMatchModal' style='display: block;' onclick='CompareWithLegacyData(" + _Data[i].PartyId + ", " + _Data[i].NextPartyId + ")>" + _Data[i].DBAName + "</a>";
                subaray[2] = _Data[i].SpAddress;
                subaray[3] = _Data[i].SpCity;
                subaray[4] = _Data[i].SpZip;
                subaray[5] = _Data[i].Phone;
                strarr[i] = subaray;
            }

            var jsonResult = Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        #endregion

        #region Commit All New Only
        public JsonResult CommitAllNewOnly(int fileId, string selectedPartyIds)
        {
            bool isSuccess = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && fileId > 0)
                {
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    selectedPartyIds = selectedPartyIds.TrimEnd(',');
                    //using (CareLikeDbEntities dbMs = new CareLikeDbEntities())
                    //{
                    //    if (fileId != 0 && userId != 0)
                    //    {
                    //        var msData = dbMs.Tbl_NewOnlyFile.FirstOrDefault(m => m.FileId == fileId && m.UserId == userId && m.IsCommitted == false);
                    //        if (msData == null)
                    //        {
                    //            var ir = new Tbl_NewOnlyFile
                    //            {
                    //                FileId = fileId,
                    //                UserId = userId,
                    //                IsCommitted = true,
                    //                IsCompleted = false,
                    //                StartTime = DateTime.Now
                    //            };
                    //            dbMs.Tbl_NewOnlyFile.Add(ir);
                    //            dbMs.SaveChanges();
                    //            isSuccess = true;
                    //        }

                    //        try
                    //        {
                    //            var reviewData = dbMs.Tbl_ReviewReportList.FirstOrDefault(m => m.FileId == fileId);
                    //            if (reviewData != null)
                    //            {
                    //                reviewData.IsInMelissaProcess = true;
                    //                dbMs.Entry(reviewData).State = EntityState.Modified;
                    //                dbMs.SaveChanges();
                    //                isSuccess = true;
                    //            }
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            isSuccess = false;
                    //            LogFile.AddException("Compare CommitAllNewOnly", ex.Message);
                    //        }
                    //    }
                    //}
                    isSuccess = _repo.NewOnlySelectedCommit(userId, fileId, selectedPartyIds);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Compare CommitAllNewOnly", ex.Message);
                isSuccess = false;
            }
            return Json(isSuccess, JsonRequestBehavior.AllowGet);
        }
        #endregion

        //HL-2665 UnExpire Provider 
        #region UnExpire Provider
        [HttpPost]
        public JsonResult Unexpire(string ProviderId)
        {
            
            try
            {
                bool isSuccess = _repo.UnexpireProvider(ProviderId);
                return Json(new { success = isSuccess });
            }
            catch
            {
                return Json(new { success = false });
            }
        }
        #endregion
    }
}