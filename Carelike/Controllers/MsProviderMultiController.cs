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
    public class MsProviderMultiController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        public MultiMsProviderResult Get(string id = "")
        {
            MultiMsProviderResult _result = new MultiMsProviderResult();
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

                List<MultiMsProviderData> providersLists = new List<MultiMsProviderData>();
                var providerData = _db.sp_MsProvider(id).ToList();

                if (providerData.Any())
                {
                    foreach (var item in providerData)
                    {
                        var providerId = item.ProviderId;
                        string multiPd = "";
                        #region Provider Info
                        var model = new MultiMsProviderData
                        {
                            ProviderId = item.ProviderId,
                            ProviderName = item.DBAName,
                            Phonenumber = item.PhoneNumber,
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate,
                            Email = item.Email,
                            Website = item.WebsiteUrl,
                            Pictures = item.Photos
                        };
                        #endregion

                        #region GetProviderData
                        var addressList = new List<MultiMsProviderAddress>();
                        var impProviderData = new List<MsImporterProvider>();
                        var memData = new List<SingleMsProviderMembership>();
                        var param = new DynamicParameters();
                        param.Add("@ProviderId", providerId);
                        param.Add("@PartyName", item.DBAName);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            var result = conn.QueryMultiple("MsProviderDetail", param, commandType: CommandType.StoredProcedure);
                            addressList = result.Read<MultiMsProviderAddress>().ToList();
                            impProviderData = result.Read<MsImporterProvider>().ToList();
                            memData = result.Read<SingleMsProviderMembership>().ToList();
                        }
                        #endregion

                        #region Addresses
                        if (addressList.Any())
                            model.Addresses = addressList;
                        #endregion

                        #region Importer Provider Details
                        //var impProviderData = (from p in _db.ImporterProviders
                        //                       where p.LegacyProviderId == providerId
                        //                       select p).OrderByDescending(m => m.ModifiedDate).Take(1).ToList();

                        if (impProviderData.Any())
                        {
                            var importerProviderList = new List<SingleMsImporterProviderData>();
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
                                    languages = languages.TrimEnd(',').Replace(",", ", ");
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

                                if (!string.IsNullOrEmpty(pitem.ProfileDefinitionId_Multi))
                                {
                                    multiPd = pitem.ProfileDefinitionId_Multi;
                                }

                                var impdata = new SingleMsImporterProviderData
                                {
                                    PartnerComprehensiveCare = pitem.IsComprehensiveCare,
                                    PartnerCare = pitem.IsPartnerInCare,
                                    Accessability = accessability,
                                    PaymentOptions = paymentOptions,
                                    Languages = languages,
                                    Questions = questionList
                                };
                                importerProviderList.Add(impdata);
                            }
                            model.ImporterProviderDetails = importerProviderList;
                        }
                        #endregion

                        #region Profile Info
                        if (!string.IsNullOrEmpty(multiPd))
                        {
                            #region Profile Info
                            var profileData2 = new List<GetMultiProfile>();
                            var param1 = new DynamicParameters();
                            param1.Add("@ProfileDefinitionId", multiPd);
                            using (var conn = CommonDataOperations.GetConnection())
                            {
                                var result = conn.QueryMultiple("GetMultiProfile", param1, commandType: CommandType.StoredProcedure);
                                profileData2 = result.Read<GetMultiProfile>().ToList();
                            }
                            if (profileData2.Any())
                            {
                                var profileList = new List<MsCategories>();
                                foreach (var pItem in profileData2)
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
                            #endregion
                        }
                        else
                        {
                            var profileData = (from p in _db.Providers
                                               join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                               join pm in _db.ProfileMappings on pp.ProfileDefinitionId equals pm.ProfileDefinitionId
                                               join rt in _db.ReferralTypes on pm.ReferralTypeId equals rt.ReferralTypeId
                                               join rc in _db.ReferralCategories on rt.ReferralCategoryId equals rc.ReferralCategoryId
                                               where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                                               select new { rt.ReferralTypeId, rt.ReferralTypeName, pp.CreatedDate, rc.ReferralCategoryName, rc.ReferralCategoryId, rt.ReferralDescription }).OrderBy(m => m.ReferralTypeName).ToList();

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
                                                    select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).ToList();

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
                        }
                        if (model.Profiles == null)
                        {
                            var profileData1 = (from p in _db.Providers
                                                join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                                join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                                join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                                where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                                                select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).ToList();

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
                        //var memData = (from p in _db.Providers
                        //               join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                        //               join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                        //               where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                        //               select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate }).OrderBy(m => m.Issuer).ToList();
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
                                    MembershipCreatedDate = memItem.MembershipCreatedDate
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

    #region Classes

    public class MultiMsProviderResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<MultiMsProviderData> ProvidersLists { get; set; }
    }

    public class MultiMsProviderData
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Phonenumber { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Pictures { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UntilDate { get; set; }
        public List<MultiMsProviderAddress> Addresses { get; set; }
        public List<SingleMsImporterProviderData> ImporterProviderDetails { get; set; }
        public List<MsCategories> Profiles { get; set; }
        public List<SingleMsProviderMembership> Memberships { get; set; }
    }
    #endregion

    public class MultiMsProviderAddress
    {
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
    }

    public class MsImporterProvider
    {
        public int ImporterProviderId { get; set; }
        public int FileId { get; set; }
        public int TempId { get; set; }
        public string DBAName { get; set; }
        public string FKAName { get; set; }
        public string LAName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public System.DateTime ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public bool NewFlag { get; set; }
        public bool DuplicateFlag { get; set; }
        public bool MergeFlag { get; set; }
        public bool UpdateFlag { get; set; }
        public bool CancelFlag { get; set; }
        public bool ApprovedFlag { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApprovedDate { get; set; }
        public bool PartialActive { get; set; }
        public bool ActiveFlag { get; set; }
        public string FacilityId { get; set; }
        public string County { get; set; }
        public string StateLicensedBeds { get; set; }
        public string MedicareLicensedBeds { get; set; }
        public string LicenseNumber { get; set; }
        public string ProfileDefinition { get; set; }
        public bool RejectFlag { get; set; }
        public bool IsEscasalte { get; set; }
        public string LegacyProviderId { get; set; }
        public bool IsManualFeed { get; set; }
        public Nullable<int> ManualFeedBy { get; set; }
        public string WebsiteUrl { get; set; }
        public bool IsDataFieldEscasalte { get; set; }
        public string LicenceExpiryDate { get; set; }
        public string LicenceType { get; set; }
        public string LicenceId { get; set; }
        public bool IsLegacyData { get; set; }
        public int ProfileDefinitionId { get; set; }
        public string NPI { get; set; }
        public string EpmId { get; set; }
        public string EpmtId { get; set; }
        public Nullable<decimal> OverallRating { get; set; }
        public Nullable<decimal> HealthInsapectionRating { get; set; }
        public Nullable<decimal> QMRating { get; set; }
        public Nullable<decimal> StaffingRating { get; set; }
        public Nullable<decimal> RNStaffRating { get; set; }
        public string GroupAffiliation { get; set; }
        public string NetworkPlan { get; set; }
        public string ServiceArea { get; set; }
        public string CMSqualityofpatientcarerating { get; set; }
        public string CMSfootnotestoQualityofpatientcarerating { get; set; }
        public string SkilledNursingCareService { get; set; }
        public string PhysicalherapyService { get; set; }
        public string OccupationalTherapyService { get; set; }
        public string MedicalSocialService { get; set; }
        public string HomeHealthAideService { get; set; }
        public string SpeechTherapyService { get; set; }
        public string CriticalAccessHospital { get; set; }
        public string Taxonomy_Code { get; set; }
        public string Taxonomy_Type { get; set; }
        public string Taxonomy_Classification { get; set; }
        public string Taxonomy_Specialization { get; set; }
        public string PrimaryService { get; set; }
        public string ProviderHashId { get; set; }
        public string Medicare { get; set; }
        public string Medicaid { get; set; }
        public string DualEligible { get; set; }
        public string PrivateInsurance { get; set; }
        public string PrivatePay { get; set; }
        public string VABenefits { get; set; }
        public string TRICARE { get; set; }
        public string WheelchairAccessible { get; set; }
        public string AutomaticDoor { get; set; }
        public string EntranceRamp { get; set; }
        public string AccessibleParking { get; set; }
        public string OfficeontheGF { get; set; }
        public string ElevatorAccessible { get; set; }
        public string AccessibleRestrooms { get; set; }
        public string English { get; set; }
        public string Arabic { get; set; }
        public string Cantonese { get; set; }
        public string Czech { get; set; }
        public string Dutch { get; set; }
        public string Farsi { get; set; }
        public string French { get; set; }
        public string German { get; set; }
        public string Greek { get; set; }
        public string Hebrew { get; set; }
        public string Hindi { get; set; }
        public string Italian { get; set; }
        public string Japanese { get; set; }
        public string Korean { get; set; }
        public string Mandarin { get; set; }
        public string Polish { get; set; }
        public string Portuguese { get; set; }
        public string Romanian { get; set; }
        public string Russian { get; set; }
        public string SignLanguage { get; set; }
        public string Spanish { get; set; }
        public string Tagalog { get; set; }
        public string Thai { get; set; }
        public string Vietnamese { get; set; }
        public string ProviderNotes { get; set; }
        public string IsComprehensiveCare { get; set; }
        public string IsPartnerInCare { get; set; }
        public string ProfileDefinitionId_Multi { get; set; }
        public string BriefOverview { get; set; }
        public string HoursOperations { get; set; }
        public string ExperienceWithMS { get; set; }
        public string MSUniquePatientsSeenAnnually { get; set; }
        public string SpecializedMSTraining { get; set; }
        public string HomeVisitsTelemedicineOffered { get; set; }
        public string IsNeurologistMS { get; set; }
        public bool IsMsFile { get; set; }
        public bool HasMultiAddress { get; set; }
    }

    public class GetMultiProfile
    {
        public int? ReferralTypeId { get; set; }
        public bool? IsNSP { get; set; }
        public string ReferralTypeName { get; set; }
        public string ReferralCategoryName { get; set; }
        public int? ReferralCategoryId { get; set; }
        public string ReferralDescription { get; set; }
        public string ReferralCategoryDescription { get; set; }
        public string ParentCategoryImage { get; set; }
    }
}