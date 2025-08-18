using Carelike.Controllers;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Carelike.Models.Repository
{
    public class APIRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        /// <summary>
        /// GetAPIList 
        /// </summary>
        /// <param name="skipRows">skip Rows</param>
        /// <param name="perPage">perPage records</param>
        /// <param name="searchfilter">searchfilter</param>
        /// <param name="sortCol">sorting Column</param>
        /// <param name="sortOrder">sorting Order</param>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>API List</returns>
        #region Get API List
        public IEnumerable<APIModel> GetAPIList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder, int CustomerID)
        {
            var apiList = new List<APIModel>();
            try
            {


                apiList = (from c in _db.CustomerAPIs
                           where c.CustomerId == CustomerID && !c.IsDelete
                           select new APIModel
                           {
                               APIId = c.APIId,
                               CustomerId = c.CustomerId,
                               Name = c.Name,
                               Description = c.Description,
                               IsActive = c.IsActive
                           }
                               ).ToList();


            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository GetAPIList", e.Message);
                apiList = new List<APIModel>();
            }
            return apiList;
        }
        #endregion

        /// <summary>
        /// GetAPIDataById
        /// </summary>
        /// <param name="apiId">APIId </param>
        /// <returns>API Data</returns>
        #region Get APIData By Id
        public APIModel GetAPIDataById(int apiId)
        {
            APIModel apiData = new APIModel();
            try
            {
                apiData = (from a in _db.CustomerAPIs
                           where a.APIId == apiId
                           select new APIModel()
                           {
                               APIId = a.APIId,
                               CustomerId = a.CustomerId,
                               Name = a.Name,
                               Description = a.Description,
                               ProfileDefinitionId = a.ProfileDefinitionId,
                               IsActive = a.IsActive,
                               CreatedBy = a.CreatedBy,
                               ModifiedBy = a.ModifiedBy,
                               CreatedDate = a.CreatedDate,
                               ModifiedDate = a.ModifiedDate,
                               IsDelete = a.IsDelete,
                               APIKey = a.APIKey,
                               FromDate = a.FromDate,
                               ToDate = a.ToDate,
                               Email = a.Email,
                               AllowProviderID = a.AllowProviderID,
                               PortalURL = a.PortalURL,
                               UploadLogo = a.UploadLogo,
                               TargetUrl = a.TargetUrl,
                               WelcomeTitle = a.WelcomeTitle,
                               Instruction = a.Instruction,
                               ShowAdvancedfilters = a.ShowAdvancedfilters,
                               DisplayCarematch = a.DisplayCarematch,
                               ListingIntro = a.ListingIntro,
                               TermsOfServiceType = a.TermsOfServiceType,
                               PrivacyPolicyType = a.PrivacyPolicyType,
                               TermsOfServiceValue = a.TermsOfServiceValue,
                               PrivacyPolicyValue = a.PrivacyPolicyValue,
                               ShowAwards = a.ShowAwards,
                               IsMultiProfileMapping = a.IsMultiProfileMapping,
                               WebBannerImage = a.WebBannerImage,
                               EpicId = a.EpicId,
                               EpicFormat2017 = a.EpicFormat2017,
                               EpicFormat2018 = a.EpicFormat2018,
                               EpicFormat2018Plus = a.EpicFormat2018Plus,
                               EpicSeries = a.EpicSeries,
                               CategoryInstruction = a.CategoryInstruction,
                               BottomTopTitle = a.BottomTopTitle,
                               Disclaimer = a.Disclaimer,
                               FooterLeft = a.FooterLeft,
                               FooterRight = a.FooterRight,
                               FontFamily = a.FontFamily,
                               NumberOfColumns = a.NumberOfColumns,
                               Without5005 = a.Without5005,
                               DefaultSortType = a.DefaultSortType,
                               Resources = a.Resources,
                               Help = a.Help,
                               IsDistanceShownPDF = a.IsDistanceShownPDF,
                               IsReqContactProvider = a.IsReqContactProvider,
                               IsReqShareReport = a.IsReqShareReport,
                               IsDisplayCustomCategoryOnPortal = a.IsDisplayCustomCategoryOnPortal,
                               SuppressQuotes = a.SuppressQuotes,
                               ProviderIdType = a.ProviderIdType,
                               ShowAdvancedfiltersRating = a.ShowAdvancedfiltersRating,
                               ShowProviderRegistrationPage = a.ShowProviderRegistrationPage,
                               ProviderRegistrationPageLogo = a.ProviderRegistrationPageLogo,
                               ProviderRegistrationPageText = a.ProviderRegistrationPageText,
                               SavePastHistory = a.SavePastHistory,
                               ShowNSP = a.ShowNSP,
                               IsPublicAPIProviderEdit = a.IsPublicAPIProviderEdit == true,
                               DefaultSearchDistance = a.DefaultSearchDistance,
                               ShowBusinessDescription = a.ShowBusinessDescription,
                               IsDemoSite = a.IsDemoSite,
                               IsProviderNameHyperlinked = a.IsProviderNameHyperlinked,
                               EpicCountryDisplay = a.EpicCountryDisplay
                           }).FirstOrDefault();

                apiData.APIStateList = (from s in _db.APIStates
                                        join ca in _db.CustomerAPIs on s.APIId equals ca.APIId
                                        join ccm in _db.CustomerStateMappings on new { ca.CustomerId, s.RegionDefinitionId } equals new { ccm.CustomerId, ccm.RegionDefinitionId }
                                        where s.APIId == apiData.APIId && s.IsActive
                                        select s.RegionDefinitionId).ToList();

                apiData.APICategoryList = (from s in _db.APICategories
                                           join ca in _db.CustomerAPIs on s.APIId equals ca.APIId
                                           join ccm in _db.CustomerCategoryMappings on new { ca.CustomerId, s.ProfileDefinitionId } equals new { ccm.CustomerId, ccm.ProfileDefinitionId }
                                           where s.APIId == apiData.APIId && s.IsActive
                                           orderby s.SrNo
                                           select s.ProfileDefinitionId).ToList();

                apiData.APIPhoneTypeList = (from s in _db.APIPhoneMappings where s.APIId == apiData.APIId select s.PhoneTypeID).ToList();
                apiData.APIMembershipTypeList = (from s in _db.APIMembershipMappings where s.APIId == apiData.APIId select s.MembershipTypeID).ToList();
                apiData.APIAddressTypeList = (from s in _db.APIAddressMappings where s.APIId == apiData.APIId select s.AddressTypeID).ToList();
                apiData.APIExcludedEpmtIdList = (from s in _db.ExcludedEpmts where s.ApiId == apiData.APIId select s.EmptId).ToList();
                apiData.APIExcludedEpicMembershipIdList = (from s in _db.MembershipCustomerAPIMappingExcludeds where s.APIId == apiData.APIId select s.MembershipId).ToList();
                apiData.APIQuestionList = (from s in _db.APIQuestionMappings
                                           where s.APIId == apiData.APIId && s.IsActive
                                           select new { s.QuestionId, s.ProfileDefinitionId }).ToList().Select(e => string.Format("{0}_{1}", e.QuestionId.ToString(), e.ProfileDefinitionId.ToString())).ToList();

                apiData.APIPDFMapping = _db.APIPDFMappings.FirstOrDefault(p => p.APIId == apiData.APIId);
                if (apiData.APIPDFMapping == null)
                {
                    APIPDFMapping aPIPDF = new APIPDFMapping();
                    aPIPDF.IsDefault = true;
                    aPIPDF.CreatedDate = DateTime.Now;
                    aPIPDF.APIId = apiData.APIId;
                    apiData.APIPDFMapping = aPIPDF;
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository GetAPIDataById", e.Message);
                apiData = new APIModel();
            }
            return apiData;
        }
        #endregion

        /// <summary>
        /// GetColorCode
        /// </summary>
        /// <param name="apiID">apiID</param>
        /// <returns>String Array</returns>
        #region GetColorCode
        public string[] GetColorCode(int apiID)
        {
            string[] Colorcode = new string[5];
            try
            {
                var Colors = _db.APIColorCodes.Where(e => e.APIID == apiID).ToList();
                Colorcode[0] = Colors.Where(e => e.ColorName == "PrimaryColor").Select(e => e.ColorCode).FirstOrDefault() ?? "#ff0000";
                Colorcode[1] = Colors.Where(e => e.ColorName == "SecondaryColor").Select(e => e.ColorCode).FirstOrDefault() ?? "#ff0000";
                Colorcode[2] = Colors.Where(e => e.ColorName == "SupportingColor").Select(e => e.ColorCode).FirstOrDefault() ?? "#ff0000";
                Colorcode[3] = Colors.Where(e => e.ColorName == "CategoryGroupColor").Select(e => e.ColorCode).FirstOrDefault() ?? "#ff0000";
                Colorcode[4] = Colors.Where(e => e.ColorName == "CategoryColor").Select(e => e.ColorCode).FirstOrDefault() ?? "#ff0000";
            }
            catch (Exception ex)
            {
                LogFile.AddException("ApiRepo GetColorCode", ex.Message);
                Colorcode = new string[5];
            }
            return Colorcode;
        }
        #endregion

        #region Save ColorCode
        public bool SaveColorCode(int apiId, string Primary, string Secondary, string Supporting, string CategoryGroupColor, string CategoryColor)
        {
            bool _result = false;
            try
            {
                if (_db.APIColorCodes.Where(e => e.ColorName == "PrimaryColor" && e.APIID == apiId).Any())
                {
                    APIColorCode acc = _db.APIColorCodes.Where(e => e.ColorName == "PrimaryColor" && e.APIID == apiId).FirstOrDefault();
                    acc.ColorCode = Primary;
                    _db.Entry(acc).State = EntityState.Modified;
                }
                else
                {
                    _db.APIColorCodes.Add(new APIColorCode
                    {
                        APIID = apiId,
                        ColorCode = Primary,
                        ColorName = "PrimaryColor"
                    });
                }
                if (_db.APIColorCodes.Where(e => e.ColorName == "SecondaryColor" && e.APIID == apiId).Any())
                {
                    APIColorCode acc = _db.APIColorCodes.Where(e => e.ColorName == "SecondaryColor" && e.APIID == apiId).FirstOrDefault();
                    acc.ColorCode = Secondary;
                    _db.Entry(acc).State = EntityState.Modified;
                }
                else
                {
                    _db.APIColorCodes.Add(new APIColorCode
                    {
                        APIID = apiId,
                        ColorCode = Secondary,
                        ColorName = "SecondaryColor"
                    });
                }
                if (_db.APIColorCodes.Where(e => e.ColorName == "SupportingColor" && e.APIID == apiId).Any())
                {
                    APIColorCode acc = _db.APIColorCodes.Where(e => e.ColorName == "SupportingColor" && e.APIID == apiId).FirstOrDefault();
                    acc.ColorCode = Supporting;
                    _db.Entry(acc).State = EntityState.Modified;
                }
                else
                {
                    _db.APIColorCodes.Add(new APIColorCode
                    {
                        APIID = apiId,
                        ColorCode = Supporting,
                        ColorName = "SupportingColor"
                    });
                }
                if (_db.APIColorCodes.Where(e => e.ColorName == "CategoryGroupColor" && e.APIID == apiId).Any())
                {
                    APIColorCode acc = _db.APIColorCodes.Where(e => e.ColorName == "CategoryGroupColor" && e.APIID == apiId).FirstOrDefault();
                    acc.ColorCode = CategoryGroupColor;
                    _db.Entry(acc).State = EntityState.Modified;
                }
                else
                {
                    _db.APIColorCodes.Add(new APIColorCode
                    {
                        APIID = apiId,
                        ColorCode = CategoryGroupColor,
                        ColorName = "CategoryGroupColor"
                    });
                }
                if (_db.APIColorCodes.Where(e => e.ColorName == "CategoryColor" && e.APIID == apiId).Any())
                {
                    APIColorCode acc = _db.APIColorCodes.Where(e => e.ColorName == "CategoryColor" && e.APIID == apiId).FirstOrDefault();
                    acc.ColorCode = CategoryColor;
                    _db.Entry(acc).State = EntityState.Modified;
                }
                else
                {
                    _db.APIColorCodes.Add(new APIColorCode
                    {
                        APIID = apiId,
                        ColorCode = CategoryColor,
                        ColorName = "CategoryColor"
                    });
                }
                _db.SaveChanges();
                _result = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SaveColorCode", ex.Message);
                _result = false;
            }
            return _result;
        }
        #endregion

        /// <summary>
        /// SaveAPI
        /// </summary>
        /// <param name="apis">API Basic Detail</param>
        /// <param name="apidb">Database cloumn name for dynamic API </param>
        /// <param name="apicustom">Customized cloumn name for dynamic API </param>
        /// <param name="apiactivechk">Active cloumn name for dynamic API </param>
        /// <returns>true/false</returns>
        #region Add/Edit API
        public bool SaveAPI(APIModel apis, string apidb, string apicustom, string apiactivechk, string apitype, string apiSeq)
        {
            try
            {
                var api = _db.CustomerAPIs.Find(apis.APIId);
                List<string> apidblst = apidb.Split(',').ToList();
                List<string> apicustomlst = apicustom.Split(',').ToList();
                List<string> apiactivechklst = apiactivechk.Split(',').ToList();
                List<string> apitypelst = apitype.Split(',').ToList();
                List<string> apiSeqlst = apiSeq.Split(',').ToList();

                #region Add
                if (api == null)
                {
                    api = new CustomerAPI();
                    api.CustomerId = apis.CustomerId;
                    api.Name = apis.Name;
                    api.Description = apis.Description;
                    api.ProfileDefinitionId = apis.ProfileDefinitionId;
                    api.IsActive = apis.IsActive;
                    api.CreatedBy = apis.CustomerId;
                    api.ModifiedBy = apis.CustomerId;
                    api.CreatedDate = DateTime.Now;
                    api.ModifiedDate = DateTime.Now;
                    api.FromDate = apis.FromDate;
                    api.ToDate = apis.ToDate;
                    api.IsDelete = false;
                    api.Email = apis.Email;
                    api.AllowProviderID = apis.AllowProviderID;
                    api.APIKey = Guid.NewGuid().ToString();
                    api.PortalURL = apis.PortalURL;
                    api.UploadLogo = apis.UploadLogo;
                    api.TargetUrl = apis.TargetUrl;

                    api.WelcomeTitle = apis.WelcomeTitle;
                    api.Instruction = apis.Instruction;
                    api.ShowAdvancedfilters = apis.ShowAdvancedfilters;
                    api.DisplayCarematch = apis.DisplayCarematch;
                    api.ListingIntro = apis.ListingIntro;
                    api.TermsOfServiceType = apis.TermsOfServiceType;
                    api.PrivacyPolicyType = apis.PrivacyPolicyType;
                    api.TermsOfServiceValue = apis.TermsOfServiceValue;
                    api.PrivacyPolicyValue = apis.PrivacyPolicyValue;
                    api.ShowAwards = apis.ShowAwards;
                    api.IsMultiProfileMapping = apis.IsMultiProfileMapping;
                    api.WebBannerImage = General.ImagePath() + apis.WebBannerImage;
                    api.EpicId = apis.EpicId;
                    api.EpicFormat2017 = apis.EpicFormat2017;
                    api.EpicFormat2018 = apis.EpicFormat2018;
                    api.EpicFormat2018Plus = apis.EpicFormat2018Plus;
                    api.EpicSeries = apis.EpicSeries;
                    api.CategoryInstruction = apis.CategoryInstruction;
                    api.BottomTopTitle = apis.BottomTopTitle;
                    api.Disclaimer = apis.Disclaimer;
                    api.FontFamily = apis.FontFamily;
                    api.FooterLeft = apis.FooterLeft;
                    api.FooterRight = apis.FooterRight;
                    api.NumberOfColumns = apis.NumberOfColumns;
                    api.Without5005 = apis.Without5005;
                    api.DefaultSortType = apis.DefaultSortType;
                    api.Resources = apis.Resources;
                    api.Help = apis.Help;
                    api.IsDistanceShownPDF = apis.IsDistanceShownPDF;
                    api.IsReqContactProvider = apis.IsReqContactProvider;
                    api.IsReqShareReport = apis.IsReqShareReport;
                    api.IsDisplayCustomCategoryOnPortal = apis.IsDisplayCustomCategoryOnPortal;
                    api.SuppressQuotes = apis.SuppressQuotes;
                    api.ShowAdvancedfiltersRating = apis.ShowAdvancedfiltersRating;
                    api.ShowProviderRegistrationPage = apis.ShowProviderRegistrationPage;
                    api.ProviderRegistrationPageLogo = apis.ProviderRegistrationPageLogo;
                    api.ProviderRegistrationPageText = apis.ProviderRegistrationPageText;
                    api.SavePastHistory = apis.SavePastHistory;
                    api.Country = "1";
                    api.ShowNSP = apis.ShowNSP;
                    api.IsPublicAPIProviderEdit = apis.IsPublicAPIProviderEdit;
                    api.DefaultSearchDistance = apis.DefaultSearchDistance;
                    api.ShowBusinessDescription = apis.ShowBusinessDescription;
                    api.IsDemoSite = apis.IsDemoSite;
                    api.ProviderIdType = !string.IsNullOrEmpty(apis.ProviderIdType) ? apis.ProviderIdType : "Default";
                    api.IsProviderNameHyperlinked = apis.IsProviderNameHyperlinked;
                    _db.CustomerAPIs.Add(api);
                    _db.SaveChanges();


                    foreach (var states in apis.APIStateList)
                    {
                        APIState _state = new APIState();
                        _state.APIId = api.APIId;
                        _state.CreatedDate = DateTime.Now;
                        _state.IsActive = true;
                        _state.ModifiedDate = DateTime.Now;
                        _state.RegionDefinitionId = states;
                        _db.APIStates.Add(_state);
                    }
                    int CatCount = 0;
                    foreach (var category in apis.APICategoryList)
                    {
                        CatCount++;
                        APICategory _category = new APICategory();
                        _category.APIId = api.APIId;
                        _category.CreatedDate = DateTime.Now;
                        _category.IsActive = true;
                        _category.ModifiedDate = DateTime.Now;
                        _category.ProfileDefinitionId = category;
                        _category.SrNo = CatCount;
                        _db.APICategories.Add(_category);
                    }

                    #region MyRegion
                    if (apis.APIPhoneTypeList != null)
                    {
                        foreach (var phonetype in apis.APIPhoneTypeList)
                        {
                            APIPhoneMapping _phonetype = new APIPhoneMapping();
                            _phonetype.APIId = api.APIId;
                            _phonetype.PhoneTypeID = phonetype;
                            _db.APIPhoneMappings.Add(_phonetype);
                        }
                    }

                    if (apis.APIMembershipTypeList != null)
                    {
                        foreach (var membershiptype in apis.APIMembershipTypeList)
                        {
                            APIMembershipMapping _membershiptype = new APIMembershipMapping();
                            _membershiptype.APIId = api.APIId;
                            _membershiptype.MembershipTypeID = membershiptype;
                            _db.APIMembershipMappings.Add(_membershiptype);
                        }
                    }

                    if (apis.APIAddressTypeList != null)
                    {
                        foreach (var addresstype in apis.APIAddressTypeList)
                        {
                            APIAddressMapping _addresstype = new APIAddressMapping();
                            _addresstype.APIId = api.APIId;
                            _addresstype.AddressTypeID = addresstype;
                            _db.APIAddressMappings.Add(_addresstype);
                        }
                    }

                    if (apis.APIExcludedEpmtIdList != null)
                    {
                        foreach (var epmt in apis.APIExcludedEpmtIdList)
                        {
                            ExcludedEpmt _exEpmt = new ExcludedEpmt();
                            _exEpmt.ApiId = api.APIId;
                            _exEpmt.EmptId = epmt;
                            _exEpmt.CreatedDate = DateTime.Now;
                            _db.ExcludedEpmts.Add(_exEpmt);
                        }
                    }

                    if (apis.APIExcludedEpicMembershipIdList != null)
                    {
                        foreach (var epmt in apis.APIExcludedEpicMembershipIdList)
                        {
                            MembershipCustomerAPIMappingExcluded _exEpmt = new MembershipCustomerAPIMappingExcluded();
                            _exEpmt.APIId = api.APIId;
                            _exEpmt.MembershipId = epmt;
                            _exEpmt.CreatedDate = DateTime.Now;
                            _db.MembershipCustomerAPIMappingExcludeds.Add(_exEpmt);
                        }
                    }

                    #endregion

                    foreach (var que in apis.APIQuestionList)
                    {
                        APIQuestionMapping _que = new APIQuestionMapping();
                        _que.APIId = api.APIId;
                        _que.CreatedDate = DateTime.Now;
                        _que.IsActive = true;
                        _que.ModifiedDate = DateTime.Now;
                        _que.QuestionId = que.Split('_').Count() > 1 ? Convert.ToInt32(que.Split('_')[0]) : Convert.ToInt32(que);
                        _que.ProfileDefinitionId = que.Split('_').Count() > 1 ? Convert.ToInt32(que.Split('_')[1]) : 0;
                        _db.APIQuestionMappings.Add(_que);
                    }

                    for (int i = 0; i < apidblst.Count(); i++)
                    {
                        string DBColumn = apidblst[i];
                        string CustomColumn = apicustomlst[i];
                        string IsActive = apiactivechklst.Where(e => e == DBColumn).FirstOrDefault();
                        string ColumnType = apitypelst[i];
                        string Seq = apiSeqlst[i];
                        if (DBColumn.Contains("("))
                        {
                            IsActive = "true";
                        }

                        AddAPIColumn(DBColumn, CustomColumn, !string.IsNullOrEmpty(IsActive) ? true : false, api.APIId, ColumnType, Seq);
                    }

                    #region Save Epic Default mapping
                    try
                    {
                        if (!string.IsNullOrEmpty(api.APIKey))
                        {
                            var param = new DynamicParameters();
                            param.Add("@ApiKey", api.APIKey);
                            using (var conn = CommonDataOperations.GetConnection())
                            {
                                conn.Query("InsertEpicDefaultMapping", param, commandType: CommandType.StoredProcedure);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("APIRepository SaveAPI InsertEpicDefaultMapping", ex.Message);
                    }
                    #endregion

                    SavePortalDefaultItems(api.APIId);

                    APIPDFMapping _pdfMapping = new APIPDFMapping();
                    _pdfMapping.APIId = api.APIId;
                    _pdfMapping.DefaultLogoPath = apis.APIPDFMapping.DefaultLogoPath;
                    _pdfMapping.CentralLogoPath = apis.APIPDFMapping.CentralLogoPath;
                    _pdfMapping.FooterLogoPath = apis.APIPDFMapping.FooterLogoPath;
                    _pdfMapping.FooterURL = apis.APIPDFMapping.FooterURL;
                    _pdfMapping.WordingBeforeDate = apis.APIPDFMapping.WordingBeforeDate;
                    _pdfMapping.IsDefault = apis.APIPDFMapping.IsDefault;
                    _db.APIPDFMappings.Add(_pdfMapping);
                }
                #endregion
                else
                {
                    api.Name = apis.Name;
                    api.Description = apis.Description;
                    api.ProfileDefinitionId = apis.ProfileDefinitionId;
                    api.IsActive = apis.IsActive;
                    api.ModifiedBy = apis.CustomerId;
                    api.FromDate = apis.FromDate;
                    api.ToDate = apis.ToDate;
                    api.ModifiedDate = DateTime.Now;
                    api.IsDelete = false;
                    api.Email = apis.Email;
                    api.AllowProviderID = apis.AllowProviderID;
                    api.PortalURL = apis.PortalURL;
                    api.UploadLogo = apis.UploadLogo;
                    api.TargetUrl = apis.TargetUrl;
                    api.WelcomeTitle = apis.WelcomeTitle;
                    api.Instruction = apis.Instruction;
                    api.ShowAdvancedfilters = apis.ShowAdvancedfilters;
                    api.DisplayCarematch = apis.DisplayCarematch;
                    api.ListingIntro = apis.ListingIntro;
                    api.TermsOfServiceType = apis.TermsOfServiceType;
                    api.PrivacyPolicyType = apis.PrivacyPolicyType;
                    api.TermsOfServiceValue = apis.TermsOfServiceValue;
                    api.PrivacyPolicyValue = apis.PrivacyPolicyValue;
                    api.ShowAwards = apis.ShowAwards;
                    api.IsMultiProfileMapping = apis.IsMultiProfileMapping;
                    api.WebBannerImage = apis.WebBannerImage;
                    api.EpicId = apis.EpicId;
                    api.EpicFormat2017 = apis.EpicFormat2017;
                    api.EpicFormat2018 = apis.EpicFormat2018;
                    api.EpicFormat2018Plus = apis.EpicFormat2018Plus;
                    api.EpicSeries = apis.EpicSeries;
                    api.CategoryInstruction = apis.CategoryInstruction;
                    api.BottomTopTitle = apis.BottomTopTitle;
                    api.Disclaimer = apis.Disclaimer;
                    api.FontFamily = apis.FontFamily;
                    api.FooterLeft = apis.FooterLeft;
                    api.FooterRight = apis.FooterRight;
                    api.NumberOfColumns = apis.NumberOfColumns;
                    api.Without5005 = apis.Without5005;
                    api.DefaultSortType = apis.DefaultSortType;
                    api.Resources = apis.Resources;
                    api.Help = apis.Help;
                    api.IsDistanceShownPDF = apis.IsDistanceShownPDF;
                    api.IsReqContactProvider = apis.IsReqContactProvider;
                    api.IsReqShareReport = apis.IsReqShareReport;
                    api.IsDisplayCustomCategoryOnPortal = apis.IsDisplayCustomCategoryOnPortal;
                    api.SuppressQuotes = apis.SuppressQuotes;
                    api.ShowAdvancedfiltersRating = apis.ShowAdvancedfiltersRating;
                    api.ShowProviderRegistrationPage = apis.ShowProviderRegistrationPage;
                    api.ProviderRegistrationPageLogo = apis.ProviderRegistrationPageLogo;
                    api.ProviderRegistrationPageText = apis.ProviderRegistrationPageText;
                    api.SavePastHistory = apis.SavePastHistory;
                    api.ProviderIdType = !string.IsNullOrEmpty(apis.ProviderIdType) ? apis.ProviderIdType : "Default";
                    api.ShowNSP = apis.ShowNSP;
                    api.IsPublicAPIProviderEdit = apis.IsPublicAPIProviderEdit;
                    api.DefaultSearchDistance = apis.DefaultSearchDistance;
                    api.ShowBusinessDescription = apis.ShowBusinessDescription;
                    api.IsDemoSite = apis.IsDemoSite;
                    api.IsProviderNameHyperlinked = apis.IsProviderNameHyperlinked;
                    api.EpicCountryDisplay = apis.EpicCountryDisplay;
                    _db.Entry(api).State = EntityState.Modified;

                    List<APIState> deletedstate = _db.APIStates.Where(x => x.APIId == api.APIId).ToList();
                    foreach (var states in deletedstate)
                    {
                        _db.APIStates.Remove(states);
                    }

                    foreach (var states in apis.APIStateList)
                    {
                        APIState _state = new APIState();
                        _state.APIId = api.APIId;
                        _state.CreatedDate = DateTime.Now;
                        _state.IsActive = true;
                        _state.ModifiedDate = DateTime.Now;
                        _state.RegionDefinitionId = states;
                        _db.APIStates.Add(_state);
                    }

                    List<APICategory> deletedcategory = _db.APICategories.Where(x => x.APIId == api.APIId).ToList();
                    foreach (var category in deletedcategory)
                    {
                        _db.APICategories.Remove(category);
                    }

                    int CatCount = 0;
                    foreach (var category in apis.APICategoryList)
                    {
                        CatCount++;
                        APICategory _category = new APICategory();
                        _category.APIId = api.APIId;
                        _category.CreatedDate = DateTime.Now;
                        _category.IsActive = true;
                        _category.ModifiedDate = DateTime.Now;
                        _category.ProfileDefinitionId = category;
                        _category.SrNo = CatCount;
                        _db.APICategories.Add(_category);
                    }

                    #region MyRegion
                    List<APIPhoneMapping> deletedphonetype = _db.APIPhoneMappings.Where(x => x.APIId == api.APIId).ToList();
                    foreach (var phonetype in deletedphonetype)
                    {
                        _db.APIPhoneMappings.Remove(phonetype);
                    }
                    if (apis.APIPhoneTypeList != null)
                    {
                        foreach (var phonetype in apis.APIPhoneTypeList)
                        {
                            APIPhoneMapping _phonetype = new APIPhoneMapping();
                            _phonetype.APIId = api.APIId;
                            _phonetype.PhoneTypeID = phonetype;
                            _db.APIPhoneMappings.Add(_phonetype);
                        }
                    }

                    List<APIMembershipMapping> deletedmembershiptype = _db.APIMembershipMappings.Where(x => x.APIId == api.APIId).ToList();

                    foreach (var membershiptype in deletedmembershiptype)
                    {
                        _db.APIMembershipMappings.Remove(membershiptype);
                    }
                    if (apis.APIMembershipTypeList != null)
                    {
                        foreach (var membershiptype in apis.APIMembershipTypeList)
                        {
                            APIMembershipMapping _membershiptype = new APIMembershipMapping();
                            _membershiptype.APIId = api.APIId;
                            _membershiptype.MembershipTypeID = membershiptype;
                            _db.APIMembershipMappings.Add(_membershiptype);
                        }
                    }

                    List<APIAddressMapping> deletedaddresstype = _db.APIAddressMappings.Where(x => x.APIId == api.APIId).ToList();

                    foreach (var addresstype in deletedaddresstype)
                    {
                        _db.APIAddressMappings.Remove(addresstype);
                    }
                    if (apis.APIAddressTypeList != null)
                    {
                        foreach (var addresstype in apis.APIAddressTypeList)
                        {
                            APIAddressMapping _addresstype = new APIAddressMapping();
                            _addresstype.APIId = api.APIId;
                            _addresstype.AddressTypeID = addresstype;
                            _db.APIAddressMappings.Add(_addresstype);
                        }
                    }

                    List<ExcludedEpmt> deletedEpmt = _db.ExcludedEpmts.Where(x => x.ApiId == api.APIId).ToList();
                    foreach (var epmt in deletedEpmt)
                    {
                        _db.ExcludedEpmts.Remove(epmt);
                    }
                    if (apis.APIExcludedEpmtIdList != null)
                    {
                        foreach (var epmt in apis.APIExcludedEpmtIdList)
                        {
                            ExcludedEpmt _exEpmt = new ExcludedEpmt();
                            _exEpmt.ApiId = api.APIId;
                            _exEpmt.EmptId = epmt;
                            _exEpmt.CreatedDate = DateTime.Now;
                            _db.ExcludedEpmts.Add(_exEpmt);
                        }
                    }

                    List<MembershipCustomerAPIMappingExcluded> deletedEpicEpmt = _db.MembershipCustomerAPIMappingExcludeds.Where(x => x.APIId == api.APIId).ToList();
                    foreach (var epmt in deletedEpicEpmt)
                    {
                        _db.MembershipCustomerAPIMappingExcludeds.Remove(epmt);
                    }
                    if (apis.APIExcludedEpicMembershipIdList != null)
                    {
                        foreach (var epmt in apis.APIExcludedEpicMembershipIdList)
                        {
                            MembershipCustomerAPIMappingExcluded _exEpmt = new MembershipCustomerAPIMappingExcluded();
                            _exEpmt.APIId = api.APIId;
                            _exEpmt.MembershipId = epmt;
                            _exEpmt.CreatedDate = DateTime.Now;
                            _db.MembershipCustomerAPIMappingExcludeds.Add(_exEpmt);
                        }
                    }
                    #endregion

                    List<APIQuestionMapping> deletedque = _db.APIQuestionMappings.Where(x => x.APIId == api.APIId).ToList();

                    foreach (var que in deletedque)
                    {
                        _db.APIQuestionMappings.Remove(que);
                    }

                    foreach (var que in apis.APIQuestionList)
                    {
                        APIQuestionMapping _que = new APIQuestionMapping();
                        _que.APIId = api.APIId;
                        _que.CreatedDate = DateTime.Now;
                        _que.IsActive = true;
                        _que.ModifiedDate = DateTime.Now;
                        _que.QuestionId = que.Split('_').Count() > 1 ? Convert.ToInt32(que.Split('_')[0]) : Convert.ToInt32(que);
                        _que.ProfileDefinitionId = que.Split('_').Count() > 1 ? Convert.ToInt32(que.Split('_')[1]) : 0;
                        _db.APIQuestionMappings.Add(_que);
                    }


                    for (int i = 0; i < apidblst.Count(); i++)
                    {
                        string DBColumn = apidblst[i];
                        string CustomColumn = apicustomlst[i];
                        string IsActive = apiactivechklst.Where(e => e == DBColumn).FirstOrDefault();
                        string ColumnType = apitypelst[i];
                        string Seq = apiSeqlst[i];
                        if (DBColumn.Contains("("))
                        {
                            IsActive = "true";
                        }
                        AddAPIColumn(DBColumn, CustomColumn, !string.IsNullOrEmpty(IsActive) ? true : false, api.APIId, ColumnType, Seq);
                    }

                    #region Pdf Mapping
                    APIPDFMapping _pdfMapping = new APIPDFMapping();
                    _pdfMapping = _db.APIPDFMappings.FirstOrDefault(p => p.APIId == api.APIId);
                    if (_pdfMapping == null)
                    {
                        _pdfMapping = new APIPDFMapping();
                        _pdfMapping.APIId = api.APIId;
                        _pdfMapping.DefaultLogoPath = apis.APIPDFMapping.DefaultLogoPath;
                        _pdfMapping.CentralLogoPath = apis.APIPDFMapping.CentralLogoPath;
                        _pdfMapping.FooterLogoPath = apis.APIPDFMapping.FooterLogoPath;
                        _pdfMapping.FooterURL = apis.APIPDFMapping.FooterURL;
                        _pdfMapping.WordingBeforeDate = apis.APIPDFMapping.WordingBeforeDate;
                        _pdfMapping.IsDefault = apis.APIPDFMapping.IsDefault;
                        _pdfMapping.CreatedDate = DateTime.Now;
                        _db.APIPDFMappings.Add(_pdfMapping);
                    }
                    else
                    {
                        _pdfMapping.DefaultLogoPath = apis.APIPDFMapping.DefaultLogoPath;
                        _pdfMapping.CentralLogoPath = apis.APIPDFMapping.CentralLogoPath;
                        _pdfMapping.FooterLogoPath = apis.APIPDFMapping.FooterLogoPath;
                        _pdfMapping.FooterURL = apis.APIPDFMapping.FooterURL;
                        _pdfMapping.WordingBeforeDate = apis.APIPDFMapping.WordingBeforeDate;
                        _pdfMapping.IsDefault = apis.APIPDFMapping.IsDefault;
                        _pdfMapping.ModifiedDate = DateTime.Now;
                        //_db.Entry(_pdfMapping).State = EntityState.Modified;
                    }

                    #endregion
                }
                apis.APIKey = api.APIKey;
                apis.APIId = api.APIId;
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository SaveAPI", e.Message);
                return false;
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        #region Activate/Deactive Api
        public string SetActiveDeactive(int apiId)
        {
            try
            {
                var data = _db.CustomerAPIs.Find(apiId);
                var isActiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive)
                {
                    data.IsActive = false;
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.IsActive = true;
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                _db.SaveChanges();
                return isActiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository SetActiveDeactive", e.Message);
                return "";
            }
        }
        #endregion

        /// <summary>
        /// DeleteAPI
        /// </summary>
        /// <param name="apiId">apiId</param>
        /// <returns>true/false</returns>
        #region Delete api
        public bool DeleteAPI(int apiId)
        {
            try
            {
                var apiData = _db.CustomerAPIs.Find(apiId);
                if (apiData != null)
                {
                    apiData.ModifiedDate = DateTime.Now;
                    apiData.IsActive = false;
                    apiData.IsDelete = true;

                    List<APIState> deletedstate = _db.APIStates.Where(x => x.APIId == apiData.APIId).ToList();

                    foreach (var states in deletedstate)
                    {
                        _db.APIStates.Remove(states);
                    }

                    List<APICategory> deletedcategory = _db.APICategories.Where(x => x.APIId == apiData.APIId).ToList();

                    foreach (var category in deletedcategory)
                    {
                        _db.APICategories.Remove(category);
                    }

                    List<APIPhoneMapping> deletedphonetype = _db.APIPhoneMappings.Where(x => x.APIId == apiData.APIId).ToList();

                    foreach (var phonetype in deletedphonetype)
                    {
                        _db.APIPhoneMappings.Remove(phonetype);
                    }

                    List<APIMembershipMapping> deletedmembershiptype = _db.APIMembershipMappings.Where(x => x.APIId == apiData.APIId).ToList();

                    foreach (var membershiptype in deletedmembershiptype)
                    {
                        _db.APIMembershipMappings.Remove(membershiptype);
                    }

                    List<APIAddressMapping> deletedaddresstype = _db.APIAddressMappings.Where(x => x.APIId == apiData.APIId).ToList();

                    foreach (var addresstype in deletedaddresstype)
                    {
                        _db.APIAddressMappings.Remove(addresstype);
                    }

                    List<ExcludedEpmt> deletedEpmt = _db.ExcludedEpmts.Where(x => x.ApiId == apiData.APIId).ToList();
                    foreach (var epmt in deletedEpmt)
                    {
                        _db.ExcludedEpmts.Remove(epmt);
                    }

                    List<APIQuestionMapping> deletedque = _db.APIQuestionMappings.Where(x => x.APIId == apiData.APIId).ToList();

                    foreach (var que in deletedque)
                    {
                        _db.APIQuestionMappings.Remove(que);
                    }

                    _db.Entry(apiData).CurrentValues.SetValues(apiData);
                    _db.SaveChanges();
                }



                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository DeleteAPI", e.Message);
                return false;
            }
        }

        public bool DeleteAllAPI(string apis)
        {
            try
            {
                foreach (var item in apis.Split(','))
                {
                    var apiId = Convert.ToInt64(item);
                    var apiData = _db.CustomerAPIs.Find(apiId);
                    if (apiData != null)
                    {
                        apiData.ModifiedDate = DateTime.Now;
                        apiData.IsDelete = true;

                        List<APIState> deletedstate = _db.APIStates.Where(x => x.APIId == apiData.APIId).ToList();

                        foreach (var states in deletedstate)
                        {
                            _db.APIStates.Remove(states);
                        }

                        List<APICategory> deletedcategory = _db.APICategories.Where(x => x.APIId == apiData.APIId).ToList();

                        foreach (var category in deletedcategory)
                        {
                            _db.APICategories.Remove(category);
                        }

                        List<APIPhoneMapping> deletedphonetype = _db.APIPhoneMappings.Where(x => x.APIId == apiData.APIId).ToList();

                        foreach (var phonetype in deletedphonetype)
                        {
                            _db.APIPhoneMappings.Remove(phonetype);
                        }

                        List<APIMembershipMapping> deletedmembershiptype = _db.APIMembershipMappings.Where(x => x.APIId == apiData.APIId).ToList();

                        foreach (var membershiptype in deletedmembershiptype)
                        {
                            _db.APIMembershipMappings.Remove(membershiptype);
                        }

                        List<APIAddressMapping> deletedaddresstype = _db.APIAddressMappings.Where(x => x.APIId == apiData.APIId).ToList();

                        foreach (var addresstype in deletedaddresstype)
                        {
                            _db.APIAddressMappings.Remove(addresstype);
                        }

                        List<ExcludedEpmt> deletedEpmt = _db.ExcludedEpmts.Where(x => x.ApiId == apiData.APIId).ToList();
                        foreach (var epmt in deletedEpmt)
                        {
                            _db.ExcludedEpmts.Remove(epmt);
                        }

                        List<APIQuestionMapping> deletedque = _db.APIQuestionMappings.Where(x => x.APIId == apiData.APIId).ToList();

                        foreach (var que in deletedque)
                        {
                            _db.APIQuestionMappings.Remove(que);
                        }

                        _db.Entry(apiData).CurrentValues.SetValues(apiData);
                    }


                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository DeleteAllAPI", e.Message);
                return false;
            }
        }
        #endregion

        /// <summary>
        /// GetCustomer for Validate From and To Date in API Generator
        /// </summary>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>Customer Record</returns>
        #region GetCustomer
        public Customer GetCustomer(int CustomerID)
        {
            Customer _result = new Customer();
            try
            {
                _result = _db.Customers.Where(e => e.CustomerId == CustomerID).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogFile.AddException("ApiRepo GetCustomer", ex.Message);
            }
            return _result;
        }
        #endregion

        /// <summary>
        /// GetRegionList
        /// </summary>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>List of regions selected By Customer</returns>
        #region GetRegionList
        public List<ddllist> GetRegionList(int CustomerID)
        {
            List<ddllist> _regions = new List<ddllist>();
            try
            {
                var regions = _db.GetCustomerState(CustomerID).ToList();
                _regions = (from rm in regions
                            select new ddllist() { ID = rm.RegionDefinitionId, Name = rm.State }).Distinct().OrderBy(r => r.Name).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetRegionList", e.Message);
            }
            return _regions;
        }
        #endregion

        /// <summary>
        /// GetProfileList
        /// </summary>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>List of Profile Definitions selected By Customer</returns>
        #region GetProfileList
        public List<ddllist> GetProfileList(int CustomerID)
        {
            List<ddllist> _profiles = new List<ddllist>();
            try
            {
                _profiles = (from ccm in _db.CustomerCategoryMappings
                             join pd in _db.ProfileDefinitions on ccm.ProfileDefinitionId equals pd.ProfileDefinitionId
                             where ccm.CustomerId == CustomerID
                             select new ddllist() { ID = pd.ProfileDefinitionId, Name = pd.ProfileDefinitionName }).Distinct().OrderBy(r => r.Name).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetProfileList", e.Message);
            }
            return _profiles;
        }
        #endregion

        /// <summary>
        /// GetProfileDefinationList
        /// </summary>
        /// <returns>List of Profile Definitions </returns>
        #region GetProfileList
        public List<SelectListItem> GetProfileDefinationList()
        {
            List<SelectListItem> _profiles = new List<SelectListItem>();
            try
            {
                var profiles = _db.ProfileDefinitions.Where(e => e.IsCategory).ToList();
                _profiles = profiles.Select(pd => new SelectListItem() { Value = pd.ProfileDefinitionId.ToString(CultureInfo.InvariantCulture), Text = pd.ProfileDefinitionName }).Distinct().OrderBy(r => r.Text).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetProfileList", e.Message);
            }
            return _profiles;
        }
        #endregion

        /// <summary>
        /// GetPhoneTypeList
        /// </summary>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>List of Phonetypes selected By Customer</returns>
        #region GetPhoneTypeList
        public List<ddllist> GetPhoneTypeList(int CustomerID)
        {
            List<ddllist> _Phonetypes = new List<ddllist>();
            try
            {
                _Phonetypes = (from cpm in _db.CompanyPhoneMappings
                               join pt in _db.PhoneTypes on cpm.PhoneTypeId equals pt.PhoneTypeId
                               where cpm.CompanyId == CustomerID
                               select new ddllist() { ID = pt.PhoneTypeId, Name = pt.PhoneTypeName }).Distinct().OrderBy(pt => pt.Name).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetPhoneTypeList", e.Message);
            }
            return _Phonetypes;
        }
        #endregion

        /// <summary>
        /// GetMembershipTypeList
        /// </summary>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>List of Membershiptypes selected By Customer</returns>
        #region GetMembershipTypeList
        public List<ddllist> GetMembershipTypeList(int CustomerID)
        {
            List<ddllist> _Membershiptypes = new List<ddllist>();
            try
            {
                _Membershiptypes = (from cpm in _db.CompanyMembershipMappings
                                    join pt in _db.MembershipTypes on cpm.MembershipTypeId equals pt.MembershipTypeId
                                    where cpm.CompanyId == CustomerID
                                    select new ddllist() { ID = pt.MembershipTypeId, Name = pt.MembershipType1 }).Distinct().OrderBy(pt => pt.Name).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetMembershipTypeList", e.Message);
            }
            return _Membershiptypes;
        }
        #endregion

        /// <summary>
        /// GetAddressTypeList
        /// </summary>
        /// <param name="CustomerID">CustomerID</param>
        /// <returns>List of Addresstypes selected By Customer</returns>
        #region GetAddressTypeList
        public List<ddllist> GetAddressTypeList(int CustomerID)
        {
            List<ddllist> _Addresstypes = new List<ddllist>();
            try
            {
                _Addresstypes = (from cpm in _db.CompanyAddressMappings
                                 join pt in _db.AddressTypes on cpm.AddressTypeId equals pt.AddressTypeId
                                 where cpm.CompanyId == CustomerID
                                 select new ddllist() { ID = pt.AddressTypeId, Name = pt.AddressTypeName }).Distinct().OrderBy(pt => pt.Name).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetAddressTypeList", e.Message);
            }
            return _Addresstypes;
        }
        #endregion

        /// <summary>
        /// GetQuestionList
        /// </summary>
        /// <param name="idList">Region List</param>
        /// <param name="idListc">Profile List</param>
        /// <returns>List of Questions based on Category and State selected in API</returns>
        #region GetQuestionList
        public List<CategoryQiseQues> GetQuestionList(int[] idList, int[] idListc)
        {
            List<CategoryQiseQues> _question = new List<CategoryQiseQues>();
            try
            {
                var data = (from q in _db.Questions
                            join d in _db.ProfileDefinitions on q.ProfileDefinitionId equals d.ProfileDefinitionId
                            join p in _db.ProviderProfileProperties on q.QuestionId equals p.QuestionId
                            join pp in _db.ProviderProfiles on p.ProviderProfileId equals pp.ProviderProfileId
                            join r in _db.ProviderRegions on pp.ProviderId equals r.ProviderId
                            //join rd in _db.RegionDefinitions on r.RegionDefinitionId equals rd.RegionDefinitionId
                            //where idList.Contains(rd.RegionDefinitionId) && idListc.Contains(q.ProfileDefinitionId)
                            where idListc.Contains(q.ProfileDefinitionId) && pp.IsRemoved != true
                            orderby q.ModifiedDate descending
                            select new _QuestoinList { ID = q.QuestionId, Name = q.QuestionText, CategoryId = q.ProfileDefinitionId }).Distinct().ToList();

                _question = data.GroupBy(e => e.CategoryId).Select(e => new CategoryQiseQues { CategoryId = e.Key, Ques = e.ToList() }).ToList();
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetQuestionList", e.Message);
            }
            return _question;
        }
        #endregion

        /// <summary>
        /// GetQuestionList
        /// </summary>
        /// <param name="idList">Region List</param>
        /// <param name="idListc">Profile List</param>
        /// <returns>List of Questions based on Category and State selected in API</returns>
        #region GetQuestionListForApiGenerator
        public List<CategoryQiseQues> GetQuestionListForApiGenerator(string profileDefinitionIDstr)
        {
            List<CategoryQiseQues> _question = new List<CategoryQiseQues>();
            try
            {
                var data = new List<_QuestoinList>();

                var param = new DynamicParameters();
                param.Add("@ProfileDefinitionIDstr", profileDefinitionIDstr);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("GetQuestionListForGenerator", param, commandType: CommandType.StoredProcedure);
                    data = result.Read<_QuestoinList>().ToList();
                }

                if (data.Any())
                {
                    _question = data.GroupBy(e => e.CategoryId).Select(e => new CategoryQiseQues { CategoryId = e.Key, Ques = e.ToList() }).ToList();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepo GetQuestionList", e.Message);
            }
            return _question;
        }
        #endregion

        /// <summary>
        /// GetCustomColumns
        /// </summary>
        /// <param name="APIId">APIId</param>
        /// <returns>List of Customized Columns</returns>
        #region GetCustomColumns
        public List<DynamicQueryFields> GetCustomColumns(int APIId)
        {
            List<DynamicQueryFields> _result = new List<DynamicQueryFields>();
            try
            {
                _result = (from c in _db.APIDynamicColumns
                           where c.APIId == APIId
                           select new DynamicQueryFields
                           {
                               DBName = c.DBName,
                               CustomName = c.CustomName,
                               IsActive = c.IsActive,
                               ColumnType = c.ColumnType,
                               Seq = c.Seq
                           }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetCustomColumns", ex.Message);
            }
            return _result;
        }
        #endregion

        /// <summary>
        /// RemoveAPIColumnById
        /// </summary>
        /// <param name="dbColumn">dbColumn</param>
        /// <returns>true/false</returns>
        #region RemoveAPIColumnById
        public bool RemoveAPIColumnById(string dbColumn)
        {
            bool _result = false;
            try
            {
                APIDynamicColumn data = _db.APIDynamicColumns.Where(e => e.DBName == dbColumn).FirstOrDefault();
                _db.APIDynamicColumns.Remove(data);
                _db.SaveChanges();
                _result = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo RemoveAPIColumnById", ex.Message);
                _result = true;
            }
            return _result;
        }
        #endregion

        /// <summary>
        /// AddAPIColumn
        /// </summary>
        /// <param name="DBColumn">DBColumn</param>
        /// <param name="CustomColumn">CustomColumn</param>
        /// <param name="Active">Active</param>
        /// <param name="APIId">APIId</param>
        /// <returns>true/false</returns>
        #region AddAPIColumn
        public bool AddAPIColumn(string DBColumn, string CustomColumn, bool Active, int APIId, string ColumnType, string Seq)
        {
            bool _result = false;
            try
            {
                if (!string.IsNullOrEmpty(DBColumn) && !string.IsNullOrEmpty(CustomColumn))
                {
                    APIDynamicColumn data = _db.APIDynamicColumns.Where(e => e.DBName == DBColumn && e.APIId == APIId).FirstOrDefault();
                    if (data == null)
                    {
                        APIDynamicColumn _data = new APIDynamicColumn();
                        _data.CustomName = CustomColumn;
                        _data.APIId = APIId;
                        _data.DBName = DBColumn;
                        _data.IsActive = Active;
                        _data.ColumnType = !string.IsNullOrEmpty(ColumnType) ? ColumnType : "Field";
                        _data.Seq = Convert.ToDouble(!string.IsNullOrEmpty(Seq) ? Seq : "0");
                        _db.APIDynamicColumns.Add(_data);
                        _db.SaveChanges();
                        _result = true;
                    }
                    else
                    {
                        data.CustomName = CustomColumn;
                        data.ColumnType = !string.IsNullOrEmpty(ColumnType) ? ColumnType : "Field";
                        data.Seq = Convert.ToDouble(!string.IsNullOrEmpty(Seq) ? Seq : "0");
                        data.IsActive = Active;
                        _db.Entry(data).State = EntityState.Modified;
                        _db.SaveChanges();
                        _result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo AddAPIColumn", ex.Message);
                _result = false;
            }
            return _result;
        }
        #endregion

        #region Get Licence Type
        public List<ddllist> GetLicenceType(int? apiId)
        {
            List<ddllist> _licenceList = new List<ddllist>();
            try
            {
                var licenceList = _db.Sp_GetLicenceTypeByApiId(apiId).OrderBy(m => m.Abbreviation).ToList();
                _licenceList = licenceList.Select(e => new ddllist { Name = "(" + e.MembershipId.ToString(CultureInfo.InvariantCulture) + ") " + e.Abbreviation, ID = e.MembershipId }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetLicenceType", ex.Message);
            }
            return _licenceList;
        }
        #endregion

        #region Get Licence Type
        public List<ddllist> GetEpicMembershipeType(int? apiId)
        {
            List<ddllist> _licenceList = new List<ddllist>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ApiId", apiId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var licenceList = conn.Query<LicenceTypeByApiIdResult>("Sp_GetMembershipTypeByApiId", param, commandType: CommandType.StoredProcedure).ToList();
                    _licenceList = licenceList.Select(e => new ddllist { Name = "(" + e.MembershipId.ToString(CultureInfo.InvariantCulture) + ") " + e.Abbreviation, ID = e.MembershipId }).ToList();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetEpicMembershipeType", ex.Message);
            }
            return _licenceList;
        }
        #endregion

        #region GetPhoneTypeList
        //public List<ddllist> GetPhoneTypeList(int CustomerID)
        //{
        //    List<ddllist> _Phonetypes = new List<ddllist>();
        //    try
        //    {
        //        _Phonetypes = (from cpm in _db.CompanyPhoneMappings
        //                       join pt in _db.PhoneTypes on cpm.PhoneTypeId equals pt.PhoneTypeId
        //                       where cpm.CompanyId == CustomerID
        //                       select new ddllist() { ID = pt.PhoneTypeId, Name = pt.PhoneTypeName }).Distinct().OrderBy(pt => pt.Name).ToList();
        //    }
        //    catch (Exception e)
        //    {
        //        LogFile.AddException("APIRepo GetPhoneTypeList", e.Message);
        //    }
        //    return _Phonetypes;
        //}
        #endregion

        #region Custom Category
        public bool SaveReferralCategory(string groupName, string groupDescription, int displayOrder, int referralCategoryId, int apiId, int? columnNo)
        {
            try
            {
                if (apiId > 0)
                {
                    if (referralCategoryId > 0)
                    {
                        var refcatdata = _db.ReferralCategories.Find(referralCategoryId);
                        if (refcatdata != null)
                        {
                            refcatdata.ReferralCategoryName = groupName;
                            refcatdata.ReferralCategoryDescription = groupDescription;
                            refcatdata.DisplayOrder = displayOrder;
                            refcatdata.ModifiedDate = DateTime.UtcNow;
                            refcatdata.ColumnNumber = columnNo;
                            _db.Entry(refcatdata).State = EntityState.Modified;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        var ruleGroup = new ReferralCategory
                        {
                            ReferralCategoryName = groupName,
                            ReferralCategoryDescription = groupDescription,
                            DisplayOrder = displayOrder,
                            CreatedDate = DateTime.UtcNow,
                            ApiId = apiId,
                            ColumnNumber = columnNo
                        };
                        _db.ReferralCategories.Add(ruleGroup);
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SaveReferralCategory", ex.Message);
            }
            return false;
        }

        public APIReferralCategory GetCategoryGroupById(int referralCategoryId)
        {
            var catGroupData = new APIReferralCategory();
            try
            {
                if (referralCategoryId > 0)
                {
                    var refcatdata = _db.ReferralCategories.Find(referralCategoryId);
                    if (refcatdata != null)
                    {
                        catGroupData.ReferralCategoryName = refcatdata.ReferralCategoryName;
                        catGroupData.ReferralCategoryDescription = refcatdata.ReferralCategoryDescription;
                        catGroupData.DisplayOrder = refcatdata.DisplayOrder;
                        catGroupData.ReferralCategoryId = refcatdata.ReferralCategoryId;
                        catGroupData.ColumnNumber = refcatdata.ColumnNumber;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteReferralCategory", ex.Message);
            }
            return catGroupData;
        }

        public bool DeleteReferralCategory(int referralCategoryId)
        {
            try
            {
                if (referralCategoryId > 0)
                {
                    var refcatdata = _db.ReferralCategories.Find(referralCategoryId);
                    if (refcatdata != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM ProfileMapping WHERE ReferralTypeId IN (SELECT ReferralTypeId FROM ReferralType Where ReferralCategoryId=" + referralCategoryId + ")");
                        _db.Database.ExecuteSqlCommand("DELETE FROM ReferralType WHERE ReferralCategoryId=" + referralCategoryId);

                        _db.Entry(refcatdata).State = EntityState.Deleted;
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteReferralCategory", ex.Message);
            }
            return false;
        }

        public APIReferralType GetCustomCategoryById(int customCategoryId)
        {
            var catData = new APIReferralType();
            try
            {
                if (customCategoryId > 0)
                {
                    catData = (from s in _db.ReferralTypes
                               join c in _db.ReferralCategories on s.ReferralCategoryId equals c.ReferralCategoryId
                               where s.ReferralTypeId == customCategoryId
                               select new APIReferralType
                               {
                                   ReferralTypeId = s.ReferralTypeId,
                                   ReferralTypeName = s.ReferralTypeName,
                                   ReferralCategoryName = c.ReferralCategoryName,
                                   ReferralDescription = s.ReferralDescription,
                                   ReferralCategoryId = s.ReferralCategoryId,
                                   IsNSP = s.IsNSP,
                                   DisplayOrder = s.DisplayOrder,
                                   IsDisplay = s.IsDisplay
                               }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteReferralCategory", ex.Message);
            }
            return catData;
        }
        public bool SaveCustomCategory(string name, string description, int displayOrder, int refCatId, int referralTypeId, int apiId, bool isNsp, bool isDisplay)
        {
            try
            {
                if (apiId > 0)
                {
                    if (referralTypeId > 0)
                    {
                        var refcatdata = _db.ReferralTypes.Find(referralTypeId);
                        if (refcatdata != null)
                        {
                            refcatdata.ReferralTypeName = name;
                            refcatdata.ReferralDescription = description;
                            refcatdata.DisplayOrder = displayOrder;
                            refcatdata.IsNSP = isNsp;
                            refcatdata.ReferralCategoryId = refCatId;
                            refcatdata.IsDisplay = isDisplay;
                            refcatdata.ModifiedDate = DateTime.UtcNow;
                            _db.Entry(refcatdata).State = EntityState.Modified;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        var refType = new ReferralType
                        {
                            ReferralTypeName = name,
                            ReferralDescription = description,
                            DisplayOrder = displayOrder,
                            CreatedDate = DateTime.UtcNow,
                            ApiId = apiId,
                            ReferralCategoryId = refCatId,
                            IsNSP = isNsp,
                            IsDisplay = isDisplay
                        };
                        _db.ReferralTypes.Add(refType);
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SaveCustomCategory", ex.Message);
            }
            return false;
        }

        public bool DeleteCustomCategory(int referralTypeId)
        {
            try
            {
                if (referralTypeId > 0)
                {
                    var refcatdata = _db.ReferralTypes.Find(referralTypeId);
                    if (refcatdata != null)
                    {
                        _db.Database.ExecuteSqlCommand("Delete from ProfileMapping Where ReferralTypeId=" + referralTypeId);

                        _db.Entry(refcatdata).State = EntityState.Deleted;
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteCustomCategory", ex.Message);
            }
            return false;
        }

        public bool SaveCustomCategoryMapping(int apiId, int custCatId, List<int?> catIds)
        {
            try
            {
                if (apiId > 0 && custCatId > 0)
                {
                    _db.Database.ExecuteSqlCommand("Delete from ProfileMapping Where ApiId=" + apiId + " AND ReferralTypeId=" + custCatId);
                    int newMapped = 0;
                    if (catIds != null)
                    {
                        foreach (var item in catIds)
                        {
                            var profileMapping = new ProfileMapping
                            {
                                ReferralTypeId = custCatId,
                                ProfileDefinitionId = item,
                                CreatedDate = DateTime.UtcNow,
                                ApiId = apiId
                            };
                            _db.ProfileMappings.Add(profileMapping);
                            newMapped++;
                        }
                        if (newMapped > 0)
                        {
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SaveCustomCategoryMapping", ex.Message);
            }
            return false;
        }
        #endregion

        #region Portal
        public WebPortalContent GetPortalBottomById(int contentId)
        {
            var portalContent = new WebPortalContent();
            try
            {
                if (contentId > 0)
                {
                    var refcatdata = _db.WebPortalContents.Find(contentId);
                    if (refcatdata != null)
                    {
                        portalContent.Title_Text = refcatdata.Title_Text;
                        portalContent.Description = refcatdata.Description;
                        portalContent.Sequence_Num = refcatdata.Sequence_Num;
                        portalContent.Target_URL = refcatdata.Target_URL;
                        portalContent.Content_Image = refcatdata.Content_Image;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetPortalBottomById", ex.Message);
            }
            return portalContent;
        }

        public bool SavePortalBottom(int contentId, int apiId, string title, string targetUrl, int sequence, string contentImage, string contentType)
        {
            try
            {
                if (apiId > 0)
                {
                    if (contentId > 0)
                    {
                        var content = _db.WebPortalContents.Find(contentId);
                        if (content != null)
                        {
                            content.Title_Text = title;
                            content.Target_URL = targetUrl;
                            content.Sequence_Num = sequence;
                            content.Content_Image = contentImage;
                            content.ModifiedDate = DateTime.UtcNow;
                            _db.Entry(content).State = EntityState.Modified;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        var portalContent = new WebPortalContent
                        {
                            Title_Text = title,
                            Target_URL = targetUrl,
                            Sequence_Num = sequence,
                            Content_Image = contentImage,
                            APIID = apiId,
                            Content_Type = contentType,
                            IsDelete = false,
                            CreatedDate = DateTime.UtcNow
                        };
                        _db.WebPortalContents.Add(portalContent);
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SavePortalBottom", ex.Message);
            }
            return false;
        }

        public bool DeletePortalBottom(int contentId)
        {
            try
            {
                if (contentId > 0)
                {
                    var portalContent = _db.WebPortalContents.Find(contentId);
                    if (portalContent != null)
                    {
                        portalContent.IsDelete = true;
                        _db.Entry(portalContent).State = EntityState.Modified;
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeletePortalBottom", ex.Message);
            }
            return false;
        }
        #endregion

        #region Epic Filter
        public bool SaveEpicFilter(APIProviderLabel model)
        {
            try
            {
                var epicData = _db.APIProviderLabels.Find(model.ProviderLableID);
                var epicTable = new APIProviderLabel();
                if (epicData == null)
                {
                    epicTable.APIId = model.APIId;
                    epicTable.QuestionId = model.QuestionId;
                    epicTable.ResponseOptionId = model.ResponseOptionId;
                    epicTable.DisplayText = model.DisplayText;
                    epicTable.FontColorCode = model.FontColorCode;
                    epicTable.BackgroundColorName = model.BackgroundColorName;
                    epicTable.BackgroundColorCode = model.BackgroundColorCode;
                    epicTable.Icon = model.Icon;
                    epicTable.IsOnTop = model.IsOnTop;
                    epicTable.DisplayOrder = model.DisplayOrder;
                    epicTable.CreatedDate = DateTime.Now;
                    epicTable.CreatedBy = HttpContext.Current.Session["UserId"].ToString();
                    epicTable.CategoryId = model.CategoryId;
                    epicTable.Description = model.Description;
                    _db.APIProviderLabels.Add(epicTable);
                    _db.SaveChanges();
                }
                else
                {
                    epicData.APIId = model.APIId;
                    epicData.QuestionId = model.QuestionId;
                    epicData.ResponseOptionId = model.ResponseOptionId;
                    epicData.DisplayText = model.DisplayText;
                    epicData.FontColorCode = model.FontColorCode;
                    epicData.BackgroundColorName = model.BackgroundColorName;
                    epicData.BackgroundColorCode = model.BackgroundColorCode;
                    epicData.Icon = model.Icon;
                    epicData.IsOnTop = model.IsOnTop;
                    epicData.DisplayOrder = model.DisplayOrder;
                    epicData.CategoryId = model.CategoryId;
                    epicData.Description = model.Description;
                    epicData.ModifiedDate = DateTime.Now;
                    epicData.ModifiedBy = HttpContext.Current.Session["UserId"].ToString();
                    _db.Entry(epicData).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicRepository SaveEpicFilter", ex.Message);
            }
            return false;
        }

        public IEnumerable<EpicFilterList> GetEpicFilterList(string searchfilter, string sortCol, string sortOrder, int apiId)
        {
            try
            {
                IList<EpicFilterList> mappingList = new List<EpicFilterList>();
                var param = new DynamicParameters();
                param.Add("@ApiId", apiId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    mappingList = conn.Query<EpicFilterList>("GetEpicFilterList", param, commandType: CommandType.StoredProcedure).ToList();
                }
                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                {
                    mappingList = mappingList.Where(e => (!String.IsNullOrEmpty(e.QuestionText) && e.QuestionText.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                }
                #endregion

                return mappingList;
            }
            catch (Exception e)
            {
                LogFile.AddException("ApiRepository GetEpicFilterList", e.Message);
                return null;
            }
        }

        #region GetQuestionListForEpicFilter
        public List<QuestionListModel> GetQuestionListByApiId(int apiId, int categoryId)
        {
            List<QuestionListModel> _question = new List<QuestionListModel>();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ApiId", apiId);
                param.Add("@ProfileDefinitionId", categoryId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    _question = conn.Query<QuestionListModel>("GetQuestionListByApiId", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("Epic GetQuestionListByCategoryId", e.Message);
            }
            return _question;
        }
        #endregion

        public bool DeleteEpicFilter(int filterId)
        {
            try
            {
                _db.Database.ExecuteSqlCommand("Delete from APIProviderLabels where ProviderLableID = " + filterId);
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("Api Repository DeleteEpicFilter", e.Message);
                return false;
            }
        }
        #endregion

        #region PDF Question
        public bool SavePdfQuestion(APIPDFQuestionMapping model)
        {
            try
            {
                var epicData = _db.APIPDFQuestionMappings.Find(model.APIPDFQuestionMapId);
                var epicTable = new APIPDFQuestionMapping();
                if (epicData == null)
                {
                    epicTable.APIId = model.APIId;
                    epicTable.QuestionId = model.QuestionId;
                    epicTable.DisplayOrder = model.DisplayOrder;
                    epicTable.CreatedDate = DateTime.Now;
                    epicTable.CategoryId = model.CategoryId;
                    epicTable.IsActive = true;
                    _db.APIPDFQuestionMappings.Add(epicTable);
                    _db.SaveChanges();
                }
                else
                {
                    epicData.APIId = model.APIId;
                    epicData.QuestionId = model.QuestionId;
                    epicData.DisplayOrder = model.DisplayOrder;
                    epicData.CategoryId = model.CategoryId;
                    epicData.ModifiedDate = DateTime.Now;
                    _db.Entry(epicData).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ApiRepository SavePdfQuestion", ex.Message);
            }
            return false;
        }

        public IEnumerable<PdfQuestionList> GetPefQuestionList(string searchfilter, string sortCol, string sortOrder, int apiId)
        {
            try
            {
                IList<PdfQuestionList> mappingList = new List<PdfQuestionList>();
                var param = new DynamicParameters();
                param.Add("@ApiId", apiId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    mappingList = conn.Query<PdfQuestionList>("GetPdfQuestionList", param, commandType: CommandType.StoredProcedure).ToList();
                }
                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                {
                    mappingList = mappingList.Where(e => (!String.IsNullOrEmpty(e.QuestionText) && e.QuestionText.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                }
                #endregion

                return mappingList;
            }
            catch (Exception e)
            {
                LogFile.AddException("ApiRepository GetPefQuestionList", e.Message);
                return null;
            }
        }

        public bool DeletePdfQuestion(int filterId)
        {
            try
            {
                _db.Database.ExecuteSqlCommand("Delete from ApiPdfQuestionMapping where APIPDFQuestionMapId = " + filterId);
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("Api Repository DeletePdfQuestion", e.Message);
                return false;
            }
        }
        #endregion

        #region Portal Menu
        public bool SavePortalMenu(string menuName, int displayOrder, int menuId, int apiId)
        {
            try
            {
                if (apiId > 0)
                {
                    if (menuId > 0)
                    {
                        var portalMenudata = _db.APIMenus.Find(menuId);
                        if (portalMenudata != null)
                        {
                            portalMenudata.MenuName = menuName;
                            portalMenudata.DisplayOrder = displayOrder;
                            _db.Entry(portalMenudata).State = EntityState.Modified;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        var portalMenu = new APIMenu
                        {
                            MenuName = menuName,
                            DisplayOrder = displayOrder,
                            APIId = apiId
                        };
                        _db.APIMenus.Add(portalMenu);
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SavePortalMenu", ex.Message);
            }
            return false;
        }

        public APIMenu GetPortalMenuById(int menuId)
        {
            var portalMenuData = new APIMenu();
            try
            {
                if (menuId > 0)
                {
                    var data = _db.APIMenus.Find(menuId);
                    if (data != null)
                    {
                        portalMenuData.MenuName = data.MenuName;
                        portalMenuData.DisplayOrder = data.DisplayOrder;
                        portalMenuData.MenuID = data.MenuID;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetPortalMenuById", ex.Message);
            }
            return portalMenuData;
        }

        public bool DeletePortalMenu(int menuId)
        {
            try
            {
                if (menuId > 0)
                {
                    var data = _db.APIMenus.Find(menuId);
                    if (data != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM APISubMenu WHERE MenuID = " + menuId);
                        _db.Database.ExecuteSqlCommand("DELETE FROM APIMenu WHERE MenuID = " + menuId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeletePortalMenu", ex.Message);
            }
            return false;
        }
        #endregion

        #region Portal Sub Menu
        public bool SavePortalSubMenu(string menuName, string menuUrl, int displayOrder, int menuId, int subMenuId, bool isDisplay)
        {
            try
            {
                if (subMenuId > 0)
                {
                    var portalMenudata = _db.APISubMenus.Find(subMenuId);
                    if (portalMenudata != null)
                    {
                        portalMenudata.SubMenuName = menuName;
                        portalMenudata.MenuID = menuId;
                        portalMenudata.DisplayOrder = displayOrder;
                        portalMenudata.SubMenuUrl = menuUrl;
                        portalMenudata.VisibleInMenu = isDisplay;
                        _db.Entry(portalMenudata).State = EntityState.Modified;
                        _db.SaveChanges();
                        return true;
                    }
                }
                else
                {
                    var portalMenu = new APISubMenu
                    {
                        SubMenuName = menuName,
                        DisplayOrder = displayOrder,
                        MenuID = menuId,
                        SubMenuUrl = menuUrl,
                        VisibleInMenu = isDisplay
                    };
                    _db.APISubMenus.Add(portalMenu);
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SavePortalSubMenu", ex.Message);
            }
            return false;
        }

        public APISubMenu GetPortalSubMenuById(int menuId)
        {
            var portalMenuData = new APISubMenu();
            try
            {
                if (menuId > 0)
                {
                    var data = _db.APISubMenus.Find(menuId);
                    if (data != null)
                    {
                        portalMenuData.SubMenuName = data.SubMenuName;
                        portalMenuData.DisplayOrder = data.DisplayOrder;
                        portalMenuData.MenuID = data.MenuID;
                        portalMenuData.SubMenuUrl = data.SubMenuUrl;
                        portalMenuData.VisibleInMenu = data.VisibleInMenu;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetPortalSubMenuById", ex.Message);
            }
            return portalMenuData;
        }

        public bool DeletePortalSubMenu(int menuId)
        {
            try
            {
                if (menuId > 0)
                {
                    var data = _db.APISubMenus.Find(menuId);
                    if (data != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM APISubMenu WHERE SubMenuID = " + menuId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeletePortalSubMenu", ex.Message);
            }
            return false;
        }
        #endregion

        #region  Distance
        public bool SaveDistance(int distance, bool isActive, int distanceId, int apiId, bool isDefault)
        {
            try
            {
                if (apiId > 0)
                {
                    if (distanceId > 0)
                    {
                        var portalDistancedata = _db.APIDistances.Find(distanceId);
                        if (portalDistancedata != null)
                        {
                            portalDistancedata.Distances = distance;
                            portalDistancedata.IsActive = isActive;
                            portalDistancedata.IsDefault = isDefault;
                            portalDistancedata.ModifiedDate = DateTime.Now;
                            _db.Entry(portalDistancedata).State = EntityState.Modified;
                            _db.SaveChanges();

                            if (isDefault)
                            {
                                _db.Database.ExecuteSqlCommand("UPDATE APIDistances SET IsDefault = 0 WHERE APIId = " + apiId + " AND APIDistanceId <> " + distanceId);
                            }
                            else
                            {
                                SetDefaultIfNoneSet(apiId, distanceId);
                            }

                            return true;
                        }
                    }
                    else
                    {
                        var portalDistance = new APIDistance
                        {
                            Distances = distance,
                            IsActive = isActive,
                            APIId = apiId,
                            IsDefault = isDefault,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now
                        };
                        _db.APIDistances.Add(portalDistance);
                        _db.SaveChanges();

                        if (isDefault)
                        {
                            _db.Database.ExecuteSqlCommand("UPDATE APIDistances SET IsDefault = 0 WHERE APIId = " + apiId + " AND APIDistanceId <> " + portalDistance.APIDistanceId);
                        }
                        else
                        {
                            SetDefaultIfNoneSet(apiId, distanceId);
                        }


                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SaveDistance", ex.Message);
            }
            return false;
        }

        public APIDistance GetDistanceById(int distanceId)
        {
            var portalDistanceData = new APIDistance();
            try
            {
                if (distanceId > 0)
                {
                    var data = _db.APIDistances.Find(distanceId);
                    if (data != null)
                    {
                        portalDistanceData.Distances = data.Distances;
                        portalDistanceData.IsActive = data.IsActive;
                        portalDistanceData.IsDefault = data.IsDefault;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetDistanceById", ex.Message);
            }
            return portalDistanceData;
        }

        public void SetDefaultIfNoneSet(int apiId, int distanceId)
        {
            try
            {
                var portalDistancedata = _db.APIDistances.Where(a => a.APIId == apiId && a.IsDefault).ToList();
                if (portalDistancedata == null)
                {
                    _db.Database.ExecuteSqlCommand("UPDATE APIDistances SET IsDefault = 1 WHERE APIId = " + apiId + " AND APIDistanceId = " + distanceId);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SetDefaultIfNoneSet", ex.Message);
            }
        }

        public bool DeleteDistance(int distanceId)
        {
            try
            {
                if (distanceId > 0)
                {
                    var data = _db.APIDistances.Find(distanceId);
                    if (data != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM APIDistances WHERE APIDistanceId = " + distanceId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteDistance", ex.Message);
            }
            return false;
        }

        public bool SetDefaultDistance(int distanceId)
        {
            bool isUpdated = false;
            try
            {
                var data = _db.APIDistances.Find(distanceId);
                var isActiveMsg = (data.IsActive ? "remove default" : "default");
                if (data.IsDefault)
                {
                    data.IsDefault = false;
                    _db.Entry(data).CurrentValues.SetValues(data);
                    _db.SaveChanges();
                    SetDefaultIfNoneSet(data.APIId, distanceId);
                    isUpdated = true;
                }
                else
                {
                    data.IsDefault = true;
                    _db.Entry(data).CurrentValues.SetValues(data);
                    _db.SaveChanges();
                    _db.Database.ExecuteSqlCommand("UPDATE APIDistances SET IsDefault = 0 WHERE APIId = " + data.APIId + " AND APIDistanceId <> " + distanceId);
                    isUpdated = true;
                }
                return isUpdated;
            }
            catch (Exception e)
            {
                LogFile.AddException("APIRepository SetDefaultDistance", e.Message);
                return isUpdated;
            }
        }
        #endregion

        #region Portal Email
        public bool SavePortalEmail(APIEmail emailModel)
        {
            try
            {
                if (emailModel.APIId > 0)
                {
                    if (emailModel.APIEmailId > 0)
                    {
                        var portalEmaildata = _db.APIEmails.Find(emailModel.APIEmailId);
                        if (portalEmaildata != null)
                        {
                            portalEmaildata.Subject = emailModel.Subject;
                            portalEmaildata.Message = emailModel.Message;
                            portalEmaildata.IsActive = emailModel.IsActive;
                            portalEmaildata.ModifiedDate = DateTime.Now;
                            _db.Entry(portalEmaildata).State = EntityState.Modified;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        var portalEmail = new APIEmail
                        {
                            Subject = emailModel.Subject,
                            Message = emailModel.Message,
                            IsActive = emailModel.IsActive,
                            APIId = emailModel.APIId,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now
                        };
                        _db.APIEmails.Add(portalEmail);
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SavePortalEmail", ex.Message);
            }
            return false;
        }

        public APIEmail GetPortalEmailById(int emailId)
        {
            var portalEmailData = new APIEmail();
            try
            {
                if (emailId > 0)
                {
                    var data = _db.APIEmails.Find(emailId);
                    if (data != null)
                    {
                        portalEmailData.Subject = data.Subject;
                        portalEmailData.Message = data.Message;
                        portalEmailData.APIEmailId = data.APIEmailId;
                        portalEmailData.APIId = data.APIId;
                        portalEmailData.IsActive = data.IsActive;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetPortalEmailById", ex.Message);
            }
            return portalEmailData;
        }

        public bool DeletePortalEmail(int emailId)
        {
            try
            {
                if (emailId > 0)
                {
                    var data = _db.APIEmails.Find(emailId);
                    if (data != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM APIEmail WHERE APIEmailId = " + emailId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeletePortalEmail", ex.Message);
            }
            return false;
        }
        #endregion

        public void SavePortalDefaultItems(int apiId)
        {
            #region Save Portal Default Distances
            try
            {
                if (apiId > 0)
                {
                    var param = new DynamicParameters();
                    param.Add("@ApiId", apiId);
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        conn.Query("InsertPortalDefaults", param, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepository SaveAPI SavePortalDefaultItems", ex.Message);
            }
            #endregion
        }

        #region Portal Restricted Providers
        public bool SavePortalRestrictedProviders(string name, int categoryId, bool isActive, int providerId, int apiId)
        {
            try
            {
                if (apiId > 0)
                {
                    if (providerId > 0)
                    {
                        var portalRProviderdata = _db.APIRestrictedProviders.Find(providerId);
                        if (portalRProviderdata != null)
                        {
                            portalRProviderdata.DBAName = name;
                            portalRProviderdata.ProfileDefinitionId = categoryId;
                            portalRProviderdata.IsActive = isActive;
                            portalRProviderdata.ModifiedDate = DateTime.Now;
                            _db.Entry(portalRProviderdata).State = EntityState.Modified;
                            _db.SaveChanges();
                            return true;
                        }
                    }
                    else
                    {
                        var portalRProvider = new APIRestrictedProvider
                        {
                            DBAName = name,
                            ProfileDefinitionId = categoryId,
                            IsActive = isActive,
                            APIId = apiId,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now
                        };
                        _db.APIRestrictedProviders.Add(portalRProvider);
                        _db.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SavePortalRestrictedProviders", ex.Message);
            }
            return false;
        }

        public APIRestrictedProvider GetPortalRestrictedProviderById(int providerId)
        {
            var portalRProviderData = new APIRestrictedProvider();
            try
            {
                if (providerId > 0)
                {
                    var data = _db.APIRestrictedProviders.Find(providerId);
                    if (data != null)
                    {
                        portalRProviderData.DBAName = data.DBAName;
                        portalRProviderData.ProfileDefinitionId = data.ProfileDefinitionId;
                        portalRProviderData.IsActive = data.IsActive;
                        portalRProviderData.APIRestrictedProviderId = data.APIRestrictedProviderId;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetPortalRestrictedProviderById", ex.Message);
            }
            return portalRProviderData;
        }

        public bool DeletePortalRestrictedProvider(int providerId)
        {
            try
            {
                if (providerId > 0)
                {
                    var data = _db.APIRestrictedProviders.Find(providerId);
                    if (data != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM APIRestrictedProviders WHERE APIRestrictedProviderId = " + providerId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeletePortalRestrictedProvider", ex.Message);
            }
            return false;
        }

        public List<CategoryList> GetCategoryList(int apiId)
        {
            List<CategoryList> categoryList = new List<CategoryList>();
            categoryList = (from s in _db.APICategories
                            join ca in _db.CustomerAPIs on s.APIId equals ca.APIId
                            join ccm in _db.CustomerCategoryMappings on new { ca.CustomerId, s.ProfileDefinitionId } equals new { ccm.CustomerId, ccm.ProfileDefinitionId }
                            join pd in _db.ProfileDefinitions on s.ProfileDefinitionId equals pd.ProfileDefinitionId
                            where s.APIId == apiId && s.IsActive
                            orderby s.SrNo
                            select new CategoryList
                            {
                                Id = s.ProfileDefinitionId,
                                Name = pd.ProfileDefinitionName
                            }).ToList();
            return categoryList;
        }
        #endregion

        #region Filter Question
        public bool SaveFilterQuestion(int apiId, int questionId, int mappingId)
        {
            try
            {
                if (mappingId > 0)
                {
                    var questiondata = _db.APIFilterMappings.Find(mappingId);
                    if (questiondata != null)
                    {
                        questiondata.QuestionId = questionId;
                        _db.Entry(questiondata).State = EntityState.Modified;
                        _db.SaveChanges();
                        return true;
                    }
                }
                else
                {
                    var filterQue = new APIFilterMapping
                    {
                        APIId = apiId,
                        QuestionId = questionId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = Convert.ToString(HttpContext.Current.Session["UserId"])
                    };
                    _db.APIFilterMappings.Add(filterQue);
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo SaveFilterQuestion", ex.Message);
            }
            return false;
        }

        public APIFilterMapping GetFilterQuestionById(int mappingId)
        {
            var filterQuestionData = new APIFilterMapping();
            try
            {
                if (mappingId > 0)
                {
                    var data = _db.APIFilterMappings.Find(mappingId);
                    if (data != null)
                    {
                        filterQuestionData.QuestionId = data.QuestionId;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo GetFilterQuestionById", ex.Message);
            }
            return filterQuestionData;
        }

        public bool DeleteFilterQuestion(int mappingId)
        {
            try
            {
                if (mappingId > 0)
                {
                    var data = _db.APIFilterMappings.Find(mappingId);
                    if (data != null)
                    {
                        _db.Database.ExecuteSqlCommand("DELETE FROM ApiFilterMapping WHERE FilterMappingID = " + mappingId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteFilterQuestion", ex.Message);
            }
            return false;
        }

        public bool HasMappedQuestionForApi(int apiId)
        {
            try
            {
                if (apiId > 0)
                {
                    int data = _db.APIQuestionMappings.Count(p => p.APIId == apiId);
                    if (data > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIRepo DeleteFilterQuestion", ex.Message);
            }
            return false;
        }
        #endregion

        public int GetCMSUpdatedRecords(string beforeDate, string datetoupdate)
        {
            int updatedRecords = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@BeforeDate", beforeDate);
                param.Add("@DateToUpdate", datetoupdate);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    updatedRecords = conn.Query<int>("UpdateCmsModifiedDate", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("ApiRepository GetCMSUpdatedRecords", e.Message);
            }
            return updatedRecords;
        }

        #region Dispose
        private bool _disposed;

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    using (var db = new CarelikeThemeEntities())
                    {
                        db.Dispose();
                    }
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