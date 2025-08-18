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
    public class MsProviderWithQAController : ApiController
    {
        
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        public SingleNonMsProviderResult Get(string id = "")
        {
            SingleNonMsProviderResult _result = new SingleNonMsProviderResult();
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

                List<SingleNonMsProviderData> providersLists = new List<SingleNonMsProviderData>();
                var providerData = _db.sp_MsProvider(id).ToList();


                var prodList = new List<SingleNonMsProviderData>();
                var profListWithId = new List<ProviderProfileWithId>();
                //var membershipListWithId = new List<ProviderMembershipWithId>();

                var param = new DynamicParameters();
                //param.Add("@ProviderId", id);
                //using (var conn = CommonDataOperations.GetConnection())
                //{
                //    var result = conn.QueryMultiple("sp_MsProvider", param, commandType: CommandType.StoredProcedure);
                //    prodList = result.Read<SingleNonMsProviderData>().ToList();
                //    profListWithId = result.Read<ProviderProfileWithId>().ToList();
                //    membershipListWithId = result.Read<ProviderMembershipWithId>().ToList();
                //}

                if (providerData.Any())
                {
                    foreach (var item in providerData)
                    {
                        var providerId = item.ProviderId;
                        #region Provider Info
                        var model = new SingleNonMsProviderData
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

                        var questionInfos = new List<QuestionInfo>();
                        param.Add("@ProviderId", providerId);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            var result = conn.QueryMultiple("GetQuestionResponseByProviderId", param, commandType: CommandType.StoredProcedure);
                            questionInfos = result.Read<QuestionInfo>().ToList();
                        }

                        if (questionInfos.Any())
                        {
                            var importerProviderList = new List<SingleImporterProviderData>();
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
                                        case "what payment sources are accepted?":
                                            paymentOptions += pitem.ResponseOptionText;
                                            break;
                                        case "to what extent is your office accessible to persons with disabilities?":
                                            accessability += pitem.ResponseOptionText;
                                            break;
                                        case "languages spoken":
                                            languages += pitem.ResponseOptionText;
                                            break;
                                        case "please provide a brief overview of your services.":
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
                                HomeVisitsTelemedicineOffered = homeVisitsTelemedicineOffered != null && homeVisitsTelemedicineOffered == true ? "Yes" : "",
                                
                            };
                            questionList.Add(queData);
                            #endregion

                            var impdata = new SingleImporterProviderData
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
                                           join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                           join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId                                           
                                           where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pd.IsCategory == true && pp.ProfileDefinitionId != 83 
                                           select new { cg.CategoryGroupName, pp.CreatedDate, pd.ProfileDefinitionName, pd.ProfileDefinitionId, cg.CategoryGroupId, pd.ProfileKey, pd.ProfileDefinitionDescription}).OrderBy(m => m.ProfileDefinitionName).Distinct().ToList();

                        if (profileData.Any())
                        {
                            var profileList = new List<SingleProviderProfile>();
                            foreach (var pItem in profileData)
                            {
                                var profile = new SingleProviderProfile
                                {
                                    CategoryGroupName = pItem.CategoryGroupName,
                                    ProfileCreatedDate = pItem.CreatedDate,
                                    CategoryName = pItem.ProfileDefinitionName,
                                    CategoryId = pItem.ProfileDefinitionId,
                                    ParentCategoryId = pItem.CategoryGroupId,
                                    ProfileKey = pItem.ProfileKey,
                                    ProfileDescription = pItem.ProfileDefinitionDescription
                                };
                                profileList.Add(profile);
                            }
                            model.Profiles = profileList;
                        }
                        else
                        {
                            break;
                        }

                        #endregion

                        #region Question
                        QuestionList _obj = new QuestionList();
                        model.Questions = _obj.GetNonMSQuestionList(providerId, "https://pptrinity.providerdata.com/");
                        #endregion

                        //#region Membership Info
                        //if (membershipListWithId.Any())
                        //{
                        //    var memData = membershipListWithId.Where(p => p.ProviderId == id).ToList();
                        //    if (memData.Any())
                        //    {
                        //        var memList = new List<SingleProviderMembership>();
                        //        foreach (var memItem in memData)
                        //        {
                        //            var mem = new SingleProviderMembership
                        //            {
                        //                TypeId = memItem.MembershipTypeId,
                        //                Issuer = memItem.Issuer,
                        //                Abbreviation = memItem.Abbreviation,
                        //                MembershipNumber = !string.IsNullOrEmpty(memItem.MembershipNumber) ? memItem.MembershipNumber : "",
                        //                MembershipCreatedDate = memItem.MembershipCreatedDate
                        //            };
                        //            memList.Add(mem);
                        //        }

                        //        model.Memberships = memList;
                        //    }
                        //    else
                        //    {
                        //        break;
                        //    }
                        //}
                        //else
                        //{
                        //    break;
                        //}
                        //#endregion

                        //#region ProviderProperties
                        //var propertyList = new ProviderProperties()
                        //{
                        //    Accessability = "",
                        //    Languages = "",
                        //    PaymentOptions = "",
                        //    NetworkPlan = "",
                        //    BriefOverview = "",
                        //    HoursOperations = ""
                        //};
                        //model.Properties = propertyList;
                        //#endregion
                        #region Membership Info
                        var memData = (from p in _db.Providers
                                       join pu in _db.ProviderUsers on p.ProviderId equals pu.ProviderId
                                       join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                                       join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                                       where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                                       select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pu.CreatedDate }).OrderBy(m => m.Issuer).ToList();
                        if (memData.Any())
                        {
                            var memList = new List<SingleProviderMembership>();
                            foreach (var memItem in memData)
                            {
                                var mem = new SingleProviderMembership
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
        public class SingleNonMsProviderResult
        {
            public bool Flag { get; set; }
            public string Message { get; set; }
            public List<SingleNonMsProviderData> ProvidersLists { get; set; }
        }
        //public class SingleNonMsProviderData
        //{
        //    public string ProviderId { get; set; }
        //    public int? PartyId { get; set; }
        //    public string ProviderName { get; set; }
        //    public string Address { get; set; }
        //    public string City { get; set; }
        //    public string State { get; set; }
        //    public string Zip { get; set; }
        //    public string CountryCode { get; set; }
        //    public string Phonenumber { get; set; }
        //    public string Email { get; set; }
        //    public string Website { get; set; }
        //    public string Pictures { get; set; }
        //    public string PanoramicImages { get; set; }
        //    public bool IsActive { get; set; }
        //    public DateTime? CreatedDate { get; set; }
        //    public DateTime? UntilDate { get; set; }

        //    public List<SingleImporterProviderData> ImporterProviderDetails { get; set; }
        //    public List<SingleProviderProfile> Profiles { get; set; }
        //    public List<SingleProviderMembership> Memberships { get; set; }
        //    public ProviderProperties Properties { get; set; }
        //    public List<QuestionModel> Questions { get; set; }
        //}
        public class SingleNonMsProviderData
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
            public List<SingleImporterProviderData> ImporterProviderDetails { get; set; }
            public List<SingleProviderProfile> Profiles { get; set; }
            public List<QuestionModel> Questions { get; set; }
            public List<SingleProviderMembership> Memberships { get; set; }
        }
        public class SingleImporterProviderData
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
    }
}