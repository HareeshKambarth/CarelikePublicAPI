using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.Repository;
using Dapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class MsProviderController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        public SingleMsProviderResult Get(string id = "")
        {
            SingleMsProviderResult _result = new SingleMsProviderResult();
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid id.";
                    LogFile.AddException("ProviderController Get", "Validation: Please insert Provider id");
                    return _result;
                }

                List<SingleMsProviderData> providersLists = new List<SingleMsProviderData>();                
                var providerData = _db.sp_MsProvider(id).ToList();

                if (providerData.Any())
                {
                    foreach (var item in providerData)
                    {
                        var providerId = item.ProviderId;
                        #region Provider Info
                        var model = new SingleMsProviderData
                        {
                            ProviderId = item.ProviderId,
                            ProviderName = item.DBAName,
                            Address = item.Address,
                            City = item.City,
                            State = item.State,
                            Zip = item.Zip,
                            Phonenumber = item.PhoneNumber,
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate,
                            Email = item.Email,
                            Website = item.WebsiteUrl,
                            Pictures = item.Photos
                        };
                        #endregion

                        #region Importer Provider Details
                        //var impProviderData = (from p in _db.ImporterProviders
                        //                       where p.LegacyProviderId == providerId
                        //                       select p).OrderByDescending(m => m.ModifiedDate).Take(1).ToList();

                        var questionInfos = new List<QuestionInfo>();

                        var param = new DynamicParameters();
                        param.Add("@ProviderId", providerId);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            var result = conn.QueryMultiple("GetQuestionResponseByProviderId", param, commandType: CommandType.StoredProcedure);
                            questionInfos = result.Read<QuestionInfo>().ToList();
                        }

                        if (questionInfos.Any())
                        {
                            var importerProviderList = new List<SingleMsImporterProviderData>();
                            string partnerCare = "", partnerComprehensiveCare = "", paymentOptions = "", accessability = "", languages = "", briefOverview = "", hoursOperations = "", mSUniquePatientsSeenAnnually = "", specializedMSTraining = "", ga = "", np = "", experienceWithMS = "";
                            bool? homeVisitsTelemedicineOffered = false;
                            foreach (var pitem in questionInfos)
                            {
                                if (!string.IsNullOrEmpty(pitem.QuestionText))
                                {
                                    switch (pitem.QuestionText.Trim().ToLower())
                                    {
                                        case "partners in care":
                                            if (!string.IsNullOrEmpty(pitem.ResponseOptionText) && pitem.ResponseOptionText.Trim().ToLower().Contains("comprehensive"))
                                            {
                                                partnerComprehensiveCare = "x";
                                            }   
                                            else
                                            {                                                
                                                partnerCare = "x";
                                            }   
                                            break;
                                        case "please list all types of insurance accepted.":
                                            paymentOptions += pitem.ResponseOptionText;
                                            break;
                                        case "what forms of payment do you accept?":
                                            paymentOptions += pitem.ResponseOptionText;
                                            break;
                                        case "to what extent is your office accessible to persons with disabilities?":
                                            accessability += pitem.ResponseOptionText;
                                            break;
                                        case "languages spoken":
                                            languages += pitem.ResponseOptionText;
                                            break;
                                        case "please provide a brief overview of your services.":case "please provide a brief overview of your business.": // HL-2721 - Added alternate case for business overview
                                            briefOverview = pitem.ResponseOptionText;
                                            break;
                                        case "what are your hours of operations?":
                                            hoursOperations = pitem.ResponseOptionText;
                                            break;
                                        case "do you have experience working with individuals living with ms?":
                                            //experienceWithMS = pitem.ResponseOptionText;
                                            break;
                                        case "approximate number of unique patients (unduplicated) with ms seen annually.":
                                            mSUniquePatientsSeenAnnually = pitem.ResponseOptionText;
                                            break;
                                        case "please describe any specialized training you or your staff have received on ms.":
                                            specializedMSTraining = pitem.ResponseOptionText;
                                            break;
                                        case "are home visits or telemedicine offered?":
                                            homeVisitsTelemedicineOffered = true;
                                            break;
                                        case "do you have experience working with patients with multiple sclerosis?":
                                            experienceWithMS = pitem.ResponseOptionText;
                                            break;
                                        case "group affiliation":
                                            ga = pitem.ResponseOptionText;
                                            break;
                                        case "what network plans are offered?":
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

                            var questionList = new List<MsImporterProviderQuestionData>();
                            var queData = new MsImporterProviderQuestionData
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

                            var impdata = new SingleMsImporterProviderData
                            {
                                PartnerComprehensiveCare = partnerComprehensiveCare,
                                PartnerCare = partnerCare,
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
                        #endregion

                        #region Profile Info
                        var profileData = (from p in _db.Providers
                                           join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                           join pm in _db.ProfileMappings on pp.ProfileDefinitionId equals pm.ProfileDefinitionId
                                           join rt in _db.ReferralTypes on pm.ReferralTypeId equals rt.ReferralTypeId
                                           join rc in _db.ReferralCategories on rt.ReferralCategoryId equals rc.ReferralCategoryId
                                           where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pm.ApiId == 80
                                           select new { rt.ReferralTypeId, rt.ReferralTypeName, pp.CreatedDate, rc.ReferralCategoryName, rc.ReferralCategoryId, rt.ReferralDescription }).OrderBy(m => m.ReferralTypeName).Distinct().ToList();

                        if (profileData.Any())
                        {
                            var profileList = new List<MsCategories>();
                            foreach (var pItem in profileData)
                            {
                                var profile = new MsCategories
                                {
                                    CategoryGroupName = pItem.ReferralCategoryName,
                                    CategoryName = pItem.ReferralTypeName,
                                    CategoryId = pItem.ReferralTypeId,
                                    ParentCategoryId = pItem.ReferralCategoryId,
                                    CategoryDescription = pItem.ReferralDescription,
                                    CategoryIconAttribute = "",
                                    CategoryButtonText = ""
                                };
                                profileList.Add(profile);
                            }
                            model.Profiles = profileList;
                        }
                        else
                        {
                            var profileData1 = (from p in _db.Providers
                                                join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                                join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                                join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                                where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                                                select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).Distinct().ToList();

                            if (profileData1.Any())
                            {
                                var profileList = new List<MsCategories>();
                                foreach (var pItem in profileData1)
                                {
                                    var profile = new MsCategories
                                    {
                                        CategoryGroupName = pItem.CategoryGroupName,
                                        CategoryName = pItem.ProfileDefinitionName,
                                        CategoryId = pItem.ProfileDefinitionId,
                                        ParentCategoryId = pItem.CategoryGroupId,
                                        CategoryDescription = pItem.ProfileDefinitionDescription,
                                        CategoryIconAttribute = "",
                                        CategoryButtonText = ""
                                    };
                                    profileList.Add(profile);
                                }
                                model.Profiles = profileList;
                            }
                        }
                        #endregion

                        #region Question
                        QuestionList _obj = new QuestionList();
                        model.Questions = _obj.GetQuestionList(providerId);
                        #endregion

                        #region Membership Info
                        var memData = (from p in _db.Providers
                                       join pu in _db.ProviderUsers on p.ProviderId equals pu.ProviderId
                                       join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                                       join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                                       where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                                       select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pu.CreatedDate }).OrderBy(m => m.Issuer).ToList();
                        if (memData.Any())
                        {
                            var memList = new List<SingleMsProviderMembership>();
                            foreach (var memItem in memData)
                            {
                                var mem = new SingleMsProviderMembership
                                {
                                    Issuer = memItem.Issuer,
                                    Abbreviation = memItem.Abbreviation,
                                    MembershipNumber = !string.IsNullOrEmpty(memItem.MembershipNumber) ? memItem.MembershipNumber : "",
                                    MembershipCreatedDate = memItem.CreatedDate
                                };
                                memList.Add(mem);
                            }

                            model.Memberships = memList;
                        }
                        #endregion

                        providersLists.Add(model);
                    }
                }
                _result.Flag = true;
                _result.ProvidersLists = providersLists;
                _result.Message = providersLists.Any() ? "Successfully retrieved provider data." : "No provider found for this is.";
            }
            catch (Exception ex)
            {
                _result.Flag = false;
                _result.ProvidersLists = null;
                _result.Message = "Please provide valid id., Error: " + ex.Message;
                LogFile.AddException("ProviderController Get", ex.Message);
            }
            return _result;
        }
    }

    #region Class
    public class SingleMsProviderResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<SingleMsProviderData> ProvidersLists { get; set; }
    }

    public class SingleMsProviderData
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
        public List<SingleMsImporterProviderData> ImporterProviderDetails { get; set; }
        public List<MsCategories> Profiles { get; set; }
        public List<QuestionModel> Questions { get; set; }
        public List<SingleMsProviderMembership> Memberships { get; set; }
    }

    public class SingleMsProviderProfile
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

    public class SingleMsProviderMembership
    {
        public string MembershipNumber { get; set; }
        public string Issuer { get; set; }
        public string Abbreviation { get; set; }
        public DateTime? MembershipCreatedDate { get; set; }
    }

    public class SingleMsSearch
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Category { get; set; }
        public int? Miles { get; set; }
    }

    public class SingleMsImporterProviderData
    {   
        public string PartnerComprehensiveCare { get; set; }
        public string PartnerCare { get; set; }
        public string Accessability { get; set; }
        public string Languages { get; set; }
        public string PaymentOptions { get; set; }
        public string GroupAffiliation { get; set; }
        public string NetworkPlan { get; set; }
        public List<MsImporterProviderQuestionData> Questions { get; set; }
    }

    public class MsImporterProviderQuestionData
    {
        public string BriefOverview { get; set; }
        public string HoursOperations { get; set; }
        public string ExperienceWithMS { get; set; }
        public string MSUniquePatientsSeenAnnually { get; set; }
        public string SpecializedMSTraining { get; set; }
        public string HomeVisitsTelemedicineOffered { get; set; }
    }

    public class MsCategories
    {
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

    public class QuestionInfo
    {
        public int QuestionTypeId { get; set; }
        public string QuestionText { get; set; }
        public string ResponseOptionText { get; set; }
    }
    #endregion
}
