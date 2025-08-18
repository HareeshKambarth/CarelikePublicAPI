using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class MsProvidersDetailV2Controller : ApiController
    {
        // GET api/<controller>
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        // GET api/<controller>
        [HttpGet]
        [Authorize]
        public ListMsProviderResult Get(string name = "", string address = "", string state = "", string zip = "", string phone = "", string category = "", int? miles = null, string parentCategory = "", string partnerComprehensiveCare = "", string partnerCare = "", string groupaffiliation = "", string networkplan = "")
        {
            ListMsProviderResult _result = new ListMsProviderResult();
            int? categoryId = null;
            int? parentCategoryId = null;
            bool? isPartnerComprehensiveCare = false, isPartnerCare = false, isGroupaffiliation = false, isNetworkPlan = false;
            try
            {
                if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(address) && string.IsNullOrEmpty(state) && string.IsNullOrEmpty(zip) && string.IsNullOrEmpty(phone) && string.IsNullOrEmpty(category) && string.IsNullOrEmpty(parentCategory) && string.IsNullOrEmpty(partnerComprehensiveCare) && string.IsNullOrEmpty(partnerCare) && string.IsNullOrEmpty(groupaffiliation) && string.IsNullOrEmpty(networkplan))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid search criteria.";
                    LogFile.AddException("ProvidersDetailController SearchProvider Get", "Validation: Please insert Provider name");
                    return _result;
                }

                List<ListMsProviderData> providersLists = new List<ListMsProviderData>();
                #region Category
                if (!string.IsNullOrEmpty(category))
                {
                    try
                    {
                        categoryId = Convert.ToInt32(category);
                        category = "";
                    }
                    catch
                    {
                        categoryId = null;
                    }
                }
                #endregion

                #region ParentCategoty
                if (!string.IsNullOrEmpty(parentCategory))
                {
                    try
                    {
                        parentCategoryId = Convert.ToInt32(parentCategory);
                        parentCategory = "";
                    }
                    catch
                    {
                        parentCategoryId = null;
                    }
                }
                #endregion

                #region PartnerComprehensiveCare
                if (!string.IsNullOrEmpty(partnerComprehensiveCare) && partnerComprehensiveCare.ToLower() == "x")
                {
                    isPartnerComprehensiveCare = true;
                }
                #endregion

                #region PartnerCare
                if (!string.IsNullOrEmpty(partnerCare))
                {
                    isPartnerCare = true;
                }
                #endregion

                #region groupaffiliation
                if (!string.IsNullOrEmpty(groupaffiliation))
                {
                    isGroupaffiliation = groupaffiliation.ToLower() == "true" || groupaffiliation.ToLower() == "1" ? true : false;
                }
                #endregion

                #region networkplan
                if (!string.IsNullOrEmpty(networkplan))
                {
                    isNetworkPlan = networkplan.ToLower() == "true" || networkplan.ToLower() == "1" ? true : false;
                }
                #endregion

                NoProviderFound:
                //var providerData = _db.SearchMsApiParty(name, address, state, zip, phone, category, miles, categoryId, parentCategoryId, isPartnerComprehensiveCare, isPartnerCare, isGroupaffiliation, isNetworkPlan).ToList();

                var providerData = new List<ProData>();
                var listquestionInfos = new List<ListQuestionInfo>();
                var listprofileList = new List<ListMsCategories>();
                var listAwardInfo = new List<ListAwardInfo>();

                var param = new DynamicParameters();
                param.Add("@Name", name);
                param.Add("@Address", address);
                param.Add("@State", state);
                param.Add("@Zip", zip);
                param.Add("@Phone", phone);
                param.Add("@Category", category);
                param.Add("@Radius", miles);
                param.Add("@CategoryId", categoryId);
                param.Add("@ParentCategotyId", parentCategoryId);
                param.Add("@PartnerComprehensiveCare", isPartnerComprehensiveCare);
                param.Add("@PartnerCare", isPartnerCare);
                param.Add("@GroupAffiliation", isGroupaffiliation);
                param.Add("@NetworkPlan", isNetworkPlan);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("SearchMsApiPartyV2", param, null, commandTimeout: 0, commandType: CommandType.StoredProcedure);
                    providerData = result.Read<ProData>().ToList();
                    listquestionInfos = result.Read<ListQuestionInfo>().ToList();
                    listprofileList = result.Read<ListMsCategories>().ToList();
                    listAwardInfo = result.Read<ListAwardInfo>().ToList();
                }

                if (!providerData.Any())
                {
                    if (miles < 100)
                    {
                        miles += 25;
                        goto NoProviderFound;
                    }
                }

                if (providerData.Any())
                {
                    if(isPartnerComprehensiveCare == true && isPartnerCare == true)
                    {
                        if (isPartnerCare == true)
                        {
                            providerData = providerData.Where(p => p.IsComprehensiveCare == true || p.IsPartnerInCare == true).ToList();
                        }
                    }
                    else
                    {
                        if (isPartnerComprehensiveCare == true)
                        {
                            providerData = providerData.Where(p => p.IsComprehensiveCare == true).ToList();
                        }
                        if (isPartnerCare == true)
                        {
                            providerData = providerData.Where(p => p.IsComprehensiveCare == true || p.IsPartnerInCare == true).ToList();
                        }
                    }
                    
                    if (isGroupaffiliation == true)
                    {
                        providerData = providerData.Where(p => p.GroupAffiliation != null && p.GroupAffiliation != "").ToList();
                    }

                    foreach (var item in providerData)
                    {
                        var providerId = item.ProviderId;
                        #region Provider Info
                        var model = new ListMsProviderData
                        {
                            ProviderId = item.ProviderId,
                            ProviderName = item.ProviderName,
                            Address = item.Address,
                            City = item.City,
                            State = item.State,
                            Zip = item.Zip,
                            Phonenumber = item.Phonenumber,
                            Website = "",
                            Email = "",
                            Pictures = "",
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate,
                            DistanceInMiles = item.DistanceInMiles
                        };
                        #endregion

                        #region Importer Provider Details
                        if (listquestionInfos.Any())
                        {
                            var questionInfos = listquestionInfos.Where(p => p.ProviderId == providerId).ToList();
                            if (questionInfos.Any())
                            {
                                var importerProviderList = new List<ListMsImporterProviderData>();
                                string pCare = "", pComprehensiveCare = "", paymentOptions = "", accessability = "", languages = "", briefOverview = "", hoursOperations = "", mSUniquePatientsSeenAnnually = "", specializedMSTraining = "", ga = "", np = "", experienceWithMS = "";
                                bool? homeVisitsTelemedicineOffered = false;

                                foreach (var pitem in questionInfos)
                                {
                                    if (!string.IsNullOrEmpty(pitem.QuestionText))
                                    {
                                        switch (pitem.QuestionText.Trim())
                                        {
                                            case "Partners in Care":
                                                if (!string.IsNullOrEmpty(pitem.ResponseOptionText) && pitem.ResponseOptionText.Trim().ToLower().Contains("comprehensive"))
                                                {
                                                    pComprehensiveCare = "x";
                                                }   
                                                else
                                                {                                                    
                                                    pCare = "x";
                                                }   
                                                break;
                                            case "Please list all types of insurance accepted.":
                                                paymentOptions += pitem.ResponseOptionText;
                                                break;
                                            case "What forms of payment do you accept?":
                                                paymentOptions += pitem.ResponseOptionText;
                                                break;
                                            case "To what extent is your office accessible to persons with disabilities?":
                                                accessability += pitem.ResponseOptionText;
                                                break;
                                            case "Languages spoken":
                                                languages += pitem.ResponseOptionText;
                                                break;
                                            case "Please provide a brief overview of your services.":case "Please provide a brief overview of your business.": // HL-2536 included question text for Id 206 
                                                briefOverview = pitem.ResponseOptionText;
                                                break;
                                            case "What are your hours of operations?":
                                                hoursOperations = pitem.ResponseOptionText;
                                                break;
                                            case "Do you have experience working with individuals living with MS?":
                                                //experienceWithMS = pitem.ResponseOptionText;
                                                break;
                                            case "Approximate number of unique patients (unduplicated) with MS seen annually.":
                                                mSUniquePatientsSeenAnnually = pitem.ResponseOptionText;
                                                break;
                                            case "Please describe any specialized training you or your staff have received on MS.":
                                                specializedMSTraining = pitem.ResponseOptionText;
                                                break;
                                            case "Are Home visits or telemedicine offered?":
                                                homeVisitsTelemedicineOffered = true;
                                                break;
                                            case "Do you have experience working with patients with multiple sclerosis?":
                                                experienceWithMS = pitem.ResponseOptionText;
                                                break;
                                            case "Group Affiliation":
                                                ga = pitem.ResponseOptionText;
                                                break;
                                            case "What Network Plans are offered?":
                                                np = pitem.ResponseOptionText;
                                                break;
                                        }
                                    }
                                }

                                #region PaymentOptions                               
                                if (!string.IsNullOrEmpty(paymentOptions))
                                {
                                    paymentOptions = paymentOptions.TrimEnd(',');
                                    try
                                    {
                                        List<string> uniqueValues = paymentOptions.Split(',').Distinct().ToList();
                                        paymentOptions = string.Join(",", uniqueValues);
                                    }
                                    catch { }
                                }

                                #endregion

                                #region Accessability
                                if (!string.IsNullOrEmpty(accessability))
                                    accessability = accessability.TrimEnd(',').Replace(",", ", ");
                                #endregion

                                #region Languages
                                if (!string.IsNullOrEmpty(languages))
                                    languages = languages.TrimEnd(',').Replace(",", ", ");
                                #endregion

                                #region Questions
                                var questionList = new List<ListMsImporterProviderQuestionData>();
                                var queData = new ListMsImporterProviderQuestionData
                                {
                                    BriefOverview = !string.IsNullOrEmpty(briefOverview) ? briefOverview : "",
                                    HoursOperations = !string.IsNullOrEmpty(hoursOperations) ? hoursOperations : "",
                                    ExperienceWithMS = !string.IsNullOrEmpty(experienceWithMS) ? experienceWithMS : "",
                                    MSUniquePatientsSeenAnnually = !string.IsNullOrEmpty(mSUniquePatientsSeenAnnually) ? mSUniquePatientsSeenAnnually : "",
                                    SpecializedMSTraining = !string.IsNullOrEmpty(specializedMSTraining) ? specializedMSTraining : "",
                                    HomeVisitsTelemedicineOffered = homeVisitsTelemedicineOffered != null && homeVisitsTelemedicineOffered == true ? "Yes" : ""
                                };
                                questionList.Add(queData);
                                #endregion

                                var impdata = new ListMsImporterProviderData
                                {
                                    PartnerComprehensiveCare = pComprehensiveCare,
                                    PartnerCare = pCare,
                                    Accessability = accessability,
                                    PaymentOptions = paymentOptions,
                                    Languages = languages,
                                    GroupAffiliation = ga,
                                    NetworkPlan = np,
                                    Questions = questionList
                                };

                                importerProviderList.Add(impdata);

                                model.ImporterProviderDetails = importerProviderList;
                            }
                        }
                        #endregion

                        #region Profile Info
                        if (listprofileList.Any())
                        {
                            var profileList = listprofileList.Where(p => p.ProviderId == providerId).ToList();
                            if (profileList.Any())
                            {
                                model.Profiles = profileList;
                            }
                            else
                            {
                                //var profileData1 = (from p in _db.Providers
                                //                    join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                //                    join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                //                    join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                //                    where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pd.IsCategory == true
                                //                    select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).Distinct().ToList();

                                //if (profileData1.Any())
                                //{
                                //    var nonmsprofileList = new List<ListMsCategories>();
                                //    foreach (var pItem in profileData1)
                                //    {
                                //        var profile = new ListMsCategories
                                //        {
                                //            CategoryGroupName = pItem.CategoryGroupName,
                                //            CategoryName = pItem.ProfileDefinitionName,
                                //            CategoryId = pItem.ProfileDefinitionId,
                                //            ParentCategoryId = pItem.CategoryGroupId,
                                //            CategoryDescription = pItem.ProfileDefinitionDescription,
                                //            CategoryIconAttribute = "",
                                //            CategoryButtonText = "",
                                //            ParentCategoryDescription = "",
                                //            ParentCategoryIconAttribute = ""
                                //        };
                                //        nonmsprofileList.Add(profile);
                                //    }
                                //    model.Profiles = nonmsprofileList;
                                //}
                            }
                            if (model.Profiles == null)
                            {
                                //var profileData1 = (from p in _db.Providers
                                //                    join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                //                    join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                //                    join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                //                    where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pd.IsCategory == true
                                //                    select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).Distinct().ToList();

                                //if (profileData1.Any())
                                //{
                                //    var nonmsprofileList = new List<ListMsCategories>();
                                //    foreach (var pItem in profileData1)
                                //    {
                                //        var profile = new ListMsCategories
                                //        {
                                //            CategoryGroupName = pItem.CategoryGroupName,
                                //            CategoryName = pItem.ProfileDefinitionName,
                                //            CategoryId = pItem.ProfileDefinitionId,
                                //            ParentCategoryId = pItem.CategoryGroupId,
                                //            CategoryDescription = pItem.ProfileDefinitionDescription,
                                //            CategoryIconAttribute = "",
                                //            CategoryButtonText = "",
                                //            ParentCategoryDescription = "",
                                //            ParentCategoryIconAttribute = ""
                                //        };
                                //        nonmsprofileList.Add(profile);
                                //    }
                                //    model.Profiles = profileList;
                                //}
                            }
                        }
                        #endregion

                        #region Question
                        QuestionList _obj = new QuestionList();
                        model.Questions = _obj.GetQuestionList(providerId);
                        #endregion

                        #region Award Info
                        if (listAwardInfo.Any())
                        {
                            var awardList = listAwardInfo.Where(p => p.ProviderId == providerId).ToList();
                            if (awardList.Any())
                            {
                                model.Awards = awardList;
                            }
                        }
                        #endregion

                        providersLists.Add(model);
                    }
                }
                _result.Flag = true;
                _result.ProvidersLists = providersLists;
                _result.Message = providersLists.Any() ? "Successfully retrieved provider list." : "No provider found for selected criteria.";
            }
            catch (Exception ex)
            {
                _result.Flag = false;
                _result.ProvidersLists = null;
                _result.Message = "Geeting an error while searchprovider, Error: " + ex.Message;
                LogFile.AddException("ProvidersDetailController SearchProvider", ex.Message);
            }
            return _result;
        }
    }

    #region Class
    public class ListMsProviderResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<ListMsProviderData> ProvidersLists { get; set; }
    }
    public class ListMsProviderData
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phonenumber { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Pictures { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UntilDate { get; set; }
        public List<ListMsImporterProviderData> ImporterProviderDetails { get; set; }
        public List<ListMsCategories> Profiles { get; set; }
        public List<QuestionModel> Questions { get; set; }
        public List<ListAwardInfo> Awards { get; set; }
        public decimal? DistanceInMiles { get; set; }
    }
    public class ProData
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phonenumber { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Pictures { get; set; }
        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
        public string GroupAffiliation { get; set; }        
        public DateTime? CreatedDate { get; set; }
        public DateTime? UntilDate { get; set; }
        public decimal? DistanceInMiles { get; set; }
    }
    public class ListMsProviderProfile
    {
        public string CategoryName { get; set; }
        public DateTime? ProfileCreatedDate { get; set; }
        public string CategoryGroupName { get; set; }
        public int CategoryId { get; set; }
        public int ParentCategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public string CategoryIconAttribute { get; set; }
        public string CategoryButtonText { get; set; }
    }
    public class ListMsSearch
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Category { get; set; }
        public int? Miles { get; set; }
        public int? CategoryId { get; set; }
    }
    public class ListMsImporterProviderData
    {
        public string PartnerComprehensiveCare { get; set; }
        public string PartnerCare { get; set; }
        public string Accessability { get; set; }
        public string Languages { get; set; }
        public string PaymentOptions { get; set; }
        public string GroupAffiliation { get; set; }
        public string NetworkPlan { get; set; }
        public List<ListMsImporterProviderQuestionData> Questions { get; set; }
    }
    public class ListMsImporterProviderQuestionData
    {
        public string BriefOverview { get; set; }
        public string HoursOperations { get; set; }
        public string ExperienceWithMS { get; set; }
        public string MSUniquePatientsSeenAnnually { get; set; }
        public string SpecializedMSTraining { get; set; }
        public string HomeVisitsTelemedicineOffered { get; set; }
    }
    public class ListMsCategories
    {
        public string ProviderId { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryGroupName { get; set; }
        public int? ParentCategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public string CategoryIconAttribute { get; set; }
        public string CategoryButtonText { get; set; }
        public string ParentCategoryDescription { get; set; }
        public string ParentCategoryIconAttribute { get; set; }
    }
    public class ListQuestionInfo
    {
        public string ProviderId { get; set; }
        public int QuestionTypeId { get; set; }
        public string QuestionText { get; set; }
        public string ResponseOptionText { get; set; }
    }
    public class ListAwardInfo
    {
        public string ProviderId { get; set; }
        public int AwardId { get; set; }        
        public string PreTitle { get; set; }
        public string Title { get; set; }
        public string AwardImage { get; set; }
        public string Color { get; set; }
        public string EarnedDate { get; set; }
        public string AwardYear { get; set; }
    }
    #endregion
}