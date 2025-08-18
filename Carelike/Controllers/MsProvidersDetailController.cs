using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class MsProvidersDetailController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        [HttpGet]
        [Authorize]
        public MsProviderResult Get(string name = "", string address = "", string state = "", string zip = "", string phone = "", string category = "", int? miles = null, string parentCategory = "", string partnerComprehensiveCare = "", string partnerCare = "", string groupaffiliation = "", string networkplan = "")
        {
            MsProviderResult _result = new MsProviderResult();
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
                
                List<MsProviderData> providersLists = new List<MsProviderData>();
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
                var providerData = _db.SearchMsApiParty(name, address, state, zip, phone, category, miles, categoryId, parentCategoryId, isPartnerComprehensiveCare, isPartnerCare, isGroupaffiliation, isNetworkPlan).ToList();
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
                    foreach (var item in providerData)
                    {
                        var providerId = item.PartyId;
                        string multiPd = "";
                        #region Provider Info
                        var model = new MsProviderData
                        {
                            ProviderId = item.PartyId,
                            ProviderName = item.PartyName,
                            Address = item.Address,
                            City = item.City,
                            State = item.State,
                            Zip = item.Zip,
                            Phonenumber = item.PhoneNumber,
                            Website = item.WebsiteUrl,
                            Email = item.Email,
                            Pictures = item.Photos,
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate,
                            DistanceInMiles = item.DistInMiles
                        };
                        #endregion
                            
                        #region Importer Provider Details
                        var impProviderData = (from p in _db.ImporterProviders
                                               where p.LegacyProviderId == providerId && p.DBAName.Contains(item.PartyName)
                                               select p).OrderByDescending(m => m.ImporterProviderId).Take(1).ToList();

                        if (impProviderData.Any())
                        {
                            var importerProviderList = new List<MsImporterProviderData>();
                            foreach (var pitem in impProviderData)
                            {
                                #region PaymentOptions                                
                                string paymentOptions = "";
                                if (!string.IsNullOrEmpty(pitem.Medicare))
                                {
                                    paymentOptions += "Medicare,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Medicaid))
                                {
                                    paymentOptions += "Medicaid,";
                                }
                                if (!string.IsNullOrEmpty(pitem.DualEligible))
                                {
                                    paymentOptions += "Dual Eligible,";
                                }
                                if (!string.IsNullOrEmpty(pitem.PrivatePay))
                                {
                                    paymentOptions += "Private Pay,";
                                }
                                if (!string.IsNullOrEmpty(pitem.PrivateInsurance))
                                {
                                    paymentOptions += "Private Insurance,";
                                }
                                if (!string.IsNullOrEmpty(pitem.VABenefits))
                                {
                                    paymentOptions += "VA Benefits,";
                                }
                                if (!string.IsNullOrEmpty(pitem.TRICARE))
                                {
                                    paymentOptions += "TRICARE,";
                                }

                                if (!string.IsNullOrEmpty(paymentOptions))
                                    paymentOptions = paymentOptions.TrimEnd(',').Replace(",", ", ");
                                #endregion

                                #region Accessability                                
                                string accessability = "";
                                if (!string.IsNullOrEmpty(pitem.WheelchairAccessible))
                                {
                                    accessability += "Wheelchair Accessible,";
                                }
                                if (!string.IsNullOrEmpty(pitem.AutomaticDoor))
                                {
                                    accessability += "Automatic Door,";
                                }
                                if (!string.IsNullOrEmpty(pitem.EntranceRamp))
                                {
                                    accessability += "Entrance Ramp,";
                                }
                                if (!string.IsNullOrEmpty(pitem.AccessibleParking))
                                {
                                    accessability += "Accessible Parking,";
                                }
                                if (!string.IsNullOrEmpty(pitem.OfficeontheGF))
                                {
                                    accessability += "Officeonthe GF,";
                                }
                                if (!string.IsNullOrEmpty(pitem.ElevatorAccessible))
                                {
                                    accessability += "Elevator Accessible,";
                                }
                                if (!string.IsNullOrEmpty(pitem.AccessibleRestrooms))
                                {
                                    accessability += "Accessible Restrooms,";
                                }

                                if (!string.IsNullOrEmpty(accessability))
                                    accessability = accessability.TrimEnd(',').Replace(",", ", ");
                                #endregion

                                #region Languages                                
                                string languages = "";
                                if (!string.IsNullOrEmpty(pitem.English))
                                {
                                    languages += "English,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Arabic))
                                {
                                    languages += "Arabic,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Cantonese))
                                {
                                    languages += "Cantonese,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Czech))
                                {
                                    languages += "Czech,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Dutch))
                                {
                                    languages += "Dutch,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Farsi))
                                {
                                    languages += "Farsi,";
                                }
                                if (!string.IsNullOrEmpty(pitem.French))
                                {
                                    languages += "French,";
                                }
                                if (!string.IsNullOrEmpty(pitem.German))
                                {
                                    languages += "German,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Greek))
                                {
                                    languages += "Greek,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Hebrew))
                                {
                                    languages += "Hebrew,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Hindi))
                                {
                                    languages += "Hindi,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Italian))
                                {
                                    languages += "Italian,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Japanese))
                                {
                                    languages += "Japanese,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Korean))
                                {
                                    languages += "Korean,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Mandarin))
                                {
                                    languages += "Mandarin,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Polish))
                                {
                                    languages += "Polish,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Portuguese))
                                {
                                    languages += "Portuguese,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Romanian))
                                {
                                    languages += "Romanian,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Russian))
                                {
                                    languages += "Russian,";
                                }
                                if (!string.IsNullOrEmpty(pitem.SignLanguage))
                                {
                                    languages += "SignLanguage,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Spanish))
                                {
                                    languages += "Spanish,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Tagalog))
                                {
                                    languages += "Tagalog,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Thai))
                                {
                                    languages += "Thai,";
                                }
                                if (!string.IsNullOrEmpty(pitem.Vietnamese))
                                {
                                    languages += "Vietnamese,";
                                }

                                if (!string.IsNullOrEmpty(languages))
                                    languages = languages.TrimEnd(',').Replace(",",", ");
                                #endregion

                                #region Questions
                                var questionData = _db.Ms_GetQuestionAndAnswer(providerId).ToList();
                                string briefOverview = "", hoursOperations = "", mSUniquePatientsSeenAnnually = "", specializedMSTraining = "";
                                bool? experienceWithMS = false, homeVisitsTelemedicineOffered = false;
                                foreach (var qitem in questionData)
                                {
                                    switch (qitem.QuestionText)
                                    {
                                        case "Please provide a brief overview of your services.":
                                            briefOverview = qitem.PropertyLongText;
                                            break;
                                        case "What are your hours of operations?":
                                            hoursOperations = qitem.PropertyLongText;
                                            break;
                                        case "Do you have experience working with individuals living with MS?":
                                            //experienceWithMS = qitem.PropertyBool;
                                            break;
                                        case "Approximate number of unique patients (unduplicated) with MS seen annually.":
                                            mSUniquePatientsSeenAnnually = qitem.PropertyLongText;
                                            break;
                                        case "Please describe any specialized training you or your staff have received on MS.":
                                            specializedMSTraining = qitem.PropertyLongText;
                                            break;
                                        case "Are Home visits or telemedicine offered?":
                                            homeVisitsTelemedicineOffered = qitem.PropertyBool;
                                            break;
                                        case "What forms of payment do you accept?":
                                            //homeVisitsTelemedicineOffered = qitem.PropertyLongText;
                                            break;
                                        case "Please list all types of insurance accepted.":
                                            //briefOverview = qitem.PropertyLongText;
                                            break;
                                        case "To what extent is your office accessible to persons with disabilities?":
                                            //briefOverview = qitem.PropertyLongText;
                                            break;
                                        case "Do you have experience working with patients with multiple sclerosis?":
                                            experienceWithMS = qitem.PropertyBool;
                                            break;
                                    }
                                }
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

                                #region NetworkPlan & Group Affil
                                string gpa = "", np = "";
                                if (!string.IsNullOrEmpty(item.GroupAffiliation))
                                {
                                    gpa = item.GroupAffiliation;
                                }

                                if (!string.IsNullOrEmpty(item.NetworkPlan))
                                {
                                    np = item.NetworkPlan;
                                }
                                #endregion

                                if (!string.IsNullOrEmpty(pitem.ProfileDefinitionId_Multi))
                                {
                                    multiPd = pitem.ProfileDefinitionId_Multi;
                                }

                                var impdata = new MsImporterProviderData
                                {
                                    PartnerComprehensiveCare = item.IsComprehensiveCare,
                                    PartnerCare = item.IsPartnerInCare,
                                    Accessability = accessability,
                                    PaymentOptions = paymentOptions,
                                    Languages = languages,
                                    //GroupAffiliation = gpa,
                                    NetworkPlan = np,
                                    Questions = questionList
                                };
                                importerProviderList.Add(impdata);
                            }
                            model.ImporterProviderDetails = importerProviderList;
                        }
                        #endregion

                        #region Profile Info
                        //if (!string.IsNullOrEmpty(multiPd))
                        //{
                        //    #region Profile Info                            
                        //    var profileData2 = _db.GetMultiProfile(multiPd).ToList();

                        //    if (profileData2.Any())
                        //    {
                        //        var profileList = new List<MsCategories>();
                        //        foreach (var pItem in profileData2)
                        //        {
                        //            var profile = new MsCategories
                        //            {
                        //                CategoryGroupName = pItem.ReferralCategoryName,
                        //                CategoryName = pItem.ReferralName,
                        //                CategoryId = pItem.ReferralTypeId,
                        //                ParentCategoryId = pItem.ReferralCategoryId,
                        //                CategoryDescription = pItem.ReferralDescription,
                        //                CategoryIconAttribute = "",
                        //                CategoryButtonText = "",
                        //                ParentCategoryDescription = pItem.ReferralCategoryDescription,
                        //                ParentCategoryIconAttribute = pItem.ParentCategoryImage
                        //            };
                        //            profileList.Add(profile);
                        //        }
                        //        model.Profiles = profileList;
                        //    }
                        //    #endregion
                        //}
                        //else
                        //{
                            var profileData = (from p in _db.Providers
                                               join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                               join pm in _db.ProfileMappings on pp.ProfileDefinitionId equals pm.ProfileDefinitionId
                                               join rt in _db.ReferralTypes on pm.ReferralTypeId equals rt.ReferralTypeId
                                               join rc in _db.ReferralCategories on rt.ReferralCategoryId equals rc.ReferralCategoryId
                                               where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pm.ApiId == 80
                                               select new { rt.ReferralTypeId, rt.ReferralTypeName, rc.ReferralCategoryName, rc.ReferralCategoryId, rt.ReferralDescription, rc.ReferralCategoryDescription, rc.ParentCategoryImage }).OrderBy(m => m.ReferralTypeName).Distinct().ToList();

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
                                        CategoryButtonText = "",
                                        ParentCategoryDescription = pItem.ReferralCategoryDescription,
                                        ParentCategoryIconAttribute = pItem.ParentCategoryImage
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
                                                    where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pd.IsCategory == true
                                                    select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).Distinct().ToList();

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
                                            CategoryButtonText = "",
                                            ParentCategoryDescription = "",
                                            ParentCategoryIconAttribute = ""
                                        };
                                        profileList.Add(profile);
                                    }
                                    model.Profiles = profileList;
                                }
                            }
                        //}

                        if (model.Profiles == null)
                        {
                            var profileData1 = (from p in _db.Providers
                                                join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                                join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                                join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                                where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null) && pd.IsCategory == true                                                
                                                select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).Distinct().ToList();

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
                                        CategoryButtonText = "",
                                        ParentCategoryDescription = "",
                                        ParentCategoryIconAttribute = ""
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
                                       join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                                       join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                                       where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                                       select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate }).OrderBy(m => m.Issuer).ToList();
                        if (memData.Any())
                        {
                            var memList = new List<MsProviderMembership>();
                            foreach (var memItem in memData)
                            {
                                var mem = new MsProviderMembership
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
    public class MsProviderResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<MsProviderData> ProvidersLists { get; set; }
    }

    public class MsProviderData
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
        public List<MsImporterProviderData> ImporterProviderDetails { get; set; }
        public List<MsCategories> Profiles { get; set; }
        public List<QuestionModel> Questions { get; set; }
        public List<MsProviderMembership> Memberships { get; set; }
        public decimal? DistanceInMiles { get; set; }
    }

    public class MsProviderProfile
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

    public class MsProviderMembership
    {
        public string MembershipNumber { get; set; }
        public string Issuer { get; set; }
        public string Abbreviation { get; set; }
        public DateTime? MembershipCreatedDate { get; set; }
    }

    public class MsSearch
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

    public class MsImporterProviderData
    {
        public string PartnerComprehensiveCare { get; set; }
        public string PartnerCare { get; set; }
        public string Accessability { get; set; }
        public string Languages { get; set; }
        public string PaymentOptions { get; set; }
        //public string GroupAffiliation { get; set; }
        public string NetworkPlan { get; set; }
        public List<MsImporterProviderQuestionData> Questions { get; set; }
    }
    #endregion
}
