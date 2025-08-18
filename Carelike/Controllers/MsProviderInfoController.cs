using Carelike.Helper;
using Carelike.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Http;
namespace Carelike.Controllers
{
    public class MsProviderInfoController : ApiController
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
                        var impProviderData = (from p in _db.ImporterProviders
                                               where p.LegacyProviderId == providerId
                                               select p).OrderByDescending(m => m.ModifiedDate).Take(1).ToList();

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
                            string partnerCare = "", partnerComprehensiveCare = "", paymentOptions = "", accessability = "", languages = "", briefOverview = "", hoursOperations = "", mSUniquePatientsSeenAnnually = "", specializedMSTraining = "";
                            bool? experienceWithMS = false, homeVisitsTelemedicineOffered = false;
                            foreach (var pitem in questionInfos)
                            {
                                if (!string.IsNullOrEmpty(pitem.QuestionText))
                                {
                                    switch (pitem.QuestionText.Trim())
                                    {
                                        case "Partners in Care":
                                            if (!string.IsNullOrEmpty(pitem.ResponseOptionText) && pitem.ResponseOptionText.Trim().ToLower().Contains("comprehensive"))
                                                partnerComprehensiveCare = "x";
                                            else
                                                partnerCare = "x";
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
                                        case "Please provide a brief overview of your services.":
                                            briefOverview = pitem.ResponseOptionText;
                                            break;
                                        case "What are your hours of operations?":
                                            hoursOperations = pitem.ResponseOptionText;
                                            break;
                                        case "Do you have experience working with individuals living with MS?":
                                            //experienceWithMS = qitem.PropertyBool;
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
                                            experienceWithMS = true;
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
                                ExperienceWithMS = experienceWithMS != null && experienceWithMS == true ? "Yes" : "No",
                                MSUniquePatientsSeenAnnually = !string.IsNullOrEmpty(mSUniquePatientsSeenAnnually) ? mSUniquePatientsSeenAnnually : "",
                                SpecializedMSTraining = !string.IsNullOrEmpty(specializedMSTraining) ? specializedMSTraining : "",
                                HomeVisitsTelemedicineOffered = homeVisitsTelemedicineOffered != null && homeVisitsTelemedicineOffered == true ? "Yes" : "No"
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
                                           where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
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

                        #region Membership Info
                        var memData = (from p in _db.Providers
                                       join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                                       join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                                       where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                                       select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate }).OrderBy(m => m.Issuer).ToList();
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
}