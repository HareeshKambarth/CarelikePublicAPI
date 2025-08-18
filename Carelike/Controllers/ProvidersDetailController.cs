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
    public class ProvidersDetailController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        [HttpGet]
        [Authorize]
        public ProviderResult Get(string name = "", string address = "", string state = "", string zip = "", string phone = "", string category = "", int? miles = null)
        {
            ProviderResult _result = new ProviderResult();
            int? categoryId = null;
            try
            {
                if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(address) && string.IsNullOrEmpty(state) && string.IsNullOrEmpty(zip) && string.IsNullOrEmpty(phone) && string.IsNullOrEmpty(category))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid search criteria.";
                    LogFile.AddException("ProvidersDetailController SearchProvider Get", "Validation: Please insert Provider name");
                    return _result;
                }

                List<ProviderData> providersLists = new List<ProviderData>();
                var profListWithId = new List<ProviderProfileWithId>();
                var membershipListWithId = new List<ProviderMembershipWithId>();
                //var questionsListWithId = new List<ProviderQuestionsWithId>();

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
                //if (string.IsNullOrEmpty(state) && (string.IsNullOrEmpty(category) || categoryId == null))
                // on 10june2021 TT& RM found this condition is wrong and we changed to and conditions

                if (string.IsNullOrEmpty(state) && (string.IsNullOrEmpty(category) && categoryId == null))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid search criteria.";
                    LogFile.AddException("ProvidersDetailController SearchProvider Get", "Validation: Please insert category name/category id");
                    return _result;
                }

                if(state == "All")
                {
                    state = "";
                }

            NoProviderFound:
                var providerData = new List<SearchApiPartyGeneric>();
                //var providerData = _db.SearchApiParty(name, address, state, zip, phone, category, miles, categoryId).ToList();
                var param = new DynamicParameters();
                param.Add("@Name", name);
                param.Add("@Address", address);
                param.Add("@State", state);
                param.Add("@Zip", zip);
                param.Add("@Phone", phone);
                param.Add("@Category", category);
                param.Add("@Radius", miles);
                param.Add("@CategoryId", categoryId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    //providerData = conn.Query<SearchApiPartyGeneric>("SearchApiParty_Generic_Check", param, commandType: CommandType.StoredProcedure).ToList();
                    var result = conn.QueryMultiple("SearchApiParty_Generic_Check", param, commandType: CommandType.StoredProcedure);
                    providerData = result.Read<SearchApiPartyGeneric>().ToList();
                    profListWithId = result.Read<ProviderProfileWithId>().ToList();
                    membershipListWithId = result.Read<ProviderMembershipWithId>().ToList();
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
                    foreach (var item in providerData)
                    {
                        var providerId = item.ProviderId;

                        #region Provider Info
                        var model = new ProviderData
                        {
                            ProviderId = item.ProviderId,
                            PartyId = item.PartyId,
                            ProviderName = item.PartyName,
                            Address = item.Address,
                            City = item.City,
                            State = item.State,
                            Zip = item.Zip,
                            CountryCode = "",
                            Phonenumber = item.PhoneNumber,
                            Email = !string.IsNullOrEmpty(item.Email) ? item.Email : "",
                            Website = !string.IsNullOrEmpty(item.Website) ? item.Website : "",
                            Pictures = !string.IsNullOrEmpty(item.Pictures) ? item.Pictures : "",
                            PanoramicImages = "",
                            IsActive = true,
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate,
                            DistanceInMiles = item.DistInMiles
                        };
                        #endregion

                        #region Profile and Membership
                        //var profListWithId = new List<ProviderProfileWithId>();
                        //var membershipListWithId = new List<ProviderMembershipWithId>();
                        //var param1 = new DynamicParameters();
                        //param1.Add("@ProviderId", providerId);
                        //using (var conn = CommonDataOperations.GetConnection())
                        //{
                        //    var result = conn.QueryMultiple("sp_NonMsProviderProfileAndMembership", param1, commandType: CommandType.StoredProcedure);
                        //    profListWithId = result.Read<ProviderProfileWithId>().ToList();
                        //    membershipListWithId = result.Read<ProviderMembershipWithId>().ToList();
                        //}

                        #region Profile Info
                        //var profileData = (from p in _db.Providers
                        //                   join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                   join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                   join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                        //                   where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                        //                   select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).ToList();

                        var profileData = profListWithId.Where(p => p.ProviderId == providerId).ToList();
                        if (profileData.Any())
                        {
                            var profileList = new List<ProviderProfile>();
                            foreach (var pItem in profileData)
                            {
                                var profile = new ProviderProfile
                                {
                                    CategoryGroupName = pItem.CategoryGroupName,
                                    ProfileCreatedDate = pItem.ProfileCreatedDate,
                                    CategoryName = pItem.CategoryName,
                                    CategoryId = pItem.CategoryId,
                                    ParentCategoryId = pItem.ParentCategoryId,
                                    ProfileKey = pItem.ProfileKey,
                                    ProfileDescription = pItem.CategoryDescription
                                };
                                profileList.Add(profile);
                            }
                            model.Profiles = profileList;
                        }

                        //if (!string.IsNullOrEmpty(category) && profListWithId.Any())
                        //{
                        //    profListWithId = profListWithId.Where(m => m.CategoryName.Contains(category) || category.Contains(m.CategoryName)).ToList();
                        //}
                        //if (profListWithId.Any())
                        //{
                        //    var profileList = new List<ProviderProfile>();
                        //    foreach (var pItem in profListWithId)
                        //    {
                        //        var profile = new ProviderProfile
                        //        {
                        //            CategoryGroupName = pItem.CategoryGroupName,
                        //            ProfileCreatedDate = pItem.ProfileCreatedDate,
                        //            CategoryName = pItem.CategoryName,
                        //            CategoryId = pItem.CategoryId,
                        //            ParentCategoryId = pItem.ParentCategoryId,
                        //            ProfileKey = pItem.ProfileKey,
                        //            ProfileDescription = pItem.CategoryDescription
                        //        };
                        //        profileList.Add(profile);
                        //    }
                        //    model.Profiles = profileList;
                        //}
                        //else
                        //{
                        //    break;
                        //}
                        #endregion

                        #region Membership Info
                        //var memData = (from p in _db.Providers
                        //               join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                        //               join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                        //               where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                        //               select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate }).OrderBy(m => m.Issuer).ToList();

                        var membershipData = membershipListWithId.Where(p => p.ProviderId == providerId).ToList();
                        if (membershipData.Any())
                        {
                            var memList = new List<ProviderMembership>();
                            foreach (var memItem in membershipData)
                            {
                                var mem = new ProviderMembership
                                {
                                    TypeId = memItem.MembershipTypeId,
                                    Issuer = memItem.Issuer,
                                    Abbreviation = memItem.Abbreviation,
                                    MembershipNumber = !string.IsNullOrEmpty(memItem.MembershipNumber) ? memItem.MembershipNumber : "",
                                    MembershipCreatedDate = memItem.MembershipCreatedDate
                                };
                                memList.Add(mem);
                            }

                            model.Memberships = memList;
                        }

                        //if (membershipListWithId.Any())
                        //{
                        //    var memList = new List<ProviderMembership>();
                        //    foreach (var memItem in membershipListWithId)
                        //    {
                        //        var mem = new ProviderMembership
                        //        {
                        //            TypeId = memItem.MembershipTypeId,
                        //            Issuer = memItem.Issuer,
                        //            Abbreviation = memItem.Abbreviation,
                        //            MembershipNumber = !string.IsNullOrEmpty(memItem.MembershipNumber) ? memItem.MembershipNumber : "",
                        //            MembershipCreatedDate = memItem.MembershipCreatedDate
                        //        };
                        //        memList.Add(mem);
                        //    }

                        //    model.Memberships = memList;
                        //}
                        //else
                        //{
                        //    break;
                        //}
                        #endregion
                        #endregion

                        #region Questions List
                        //var questionData = questionsListWithId.Where(p => p.ProviderId == providerId).ToList();
                        //if (questionData.Any())
                        //{
                        //    var queList = new List<ProviderQuestions>();
                        //    foreach (var memItem in questionData)
                        //    {
                        //        var que = new ProviderQuestions
                        //        {
                        //            QuestionId = memItem.QuestionId,
                        //            QuestionText = memItem.QuestionText,
                        //            QuestionType = memItem.QuestionType,
                        //            Answer = memItem.Answer
                        //        };
                        //        queList.Add(que);
                        //    }
                        //    model.Questions = queList;
                        //}
                        #endregion

                        #region ProviderProperties
                        var propertyList = new ProviderProperties()
                        {
                            Accessability = "",
                            Languages = "",
                            PaymentOptions = "",
                            NetworkPlan = "",
                            BriefOverview = "",
                            HoursOperations = ""
                        };
                        model.Properties = propertyList;
                        #endregion

                        providersLists.Add(model);
                    }
                }
                _result.Flag = true;
                _result.ProvidersLists = providersLists;
                _result.Message = providersLists.Any() ? "Successfully retrieved providers list." : "No provider found for selected criteria.";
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

        [HttpPost]
        [Authorize]
        public ProviderResult Post(Search search)
        {
            ProviderResult _result = new ProviderResult();
            try
            {
                if (string.IsNullOrEmpty(search.Name) && string.IsNullOrEmpty(search.Address) && string.IsNullOrEmpty(search.State) && string.IsNullOrEmpty(search.Zip) && string.IsNullOrEmpty(search.Phone) && string.IsNullOrEmpty(search.Category))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid search criteria.";
                    LogFile.AddException("ProvidersDetailController SearchProvider Post", "Validation: Please insert Provider name");
                    return _result;
                }

                List<ProviderData> providersLists = new List<ProviderData>();
                var providerData = _db.SearchApiParty(search.Name, search.Address, search.State, search.Zip, search.Phone, search.Category, search.Miles, search.CategoryId).ToList();
                if (providerData.Any())
                {
                    foreach (var item in providerData)
                    {
                        var providerId = item.PartyId;
                        var category = search.Category;

                        #region Provider Info
                        var model = new ProviderData
                        {
                            ProviderId = item.PartyId,
                            ProviderName = item.PartyName,
                            Address = item.Address,
                            City = item.City,
                            State = item.State,
                            Zip = item.Zip,
                            Phonenumber = item.PhoneNumber,
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate,
                            DistanceInMiles = item.DistInMiles
                        };
                        #endregion

                        #region Profile Info
                        var profileData = (from p in _db.Providers
                                           join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                                           join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                           join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                           where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                                           select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription, pd.ProfileKey }).OrderBy(m => m.ProfileDefinitionName).ToList();
                        if (!string.IsNullOrEmpty(category) && profileData.Any())
                        {
                            profileData = profileData.Where(m => m.ProfileDefinitionName.Contains(category) || category.Contains(m.ProfileDefinitionName)).ToList();
                        }

                        if (profileData.Any())
                        {
                            var profileList = new List<ProviderProfile>();
                            foreach (var pItem in profileData)
                            {
                                var profile = new ProviderProfile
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
                        #endregion

                        #region Membership Info
                        var memData = (from p in _db.Providers
                                       join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                                       join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                                       where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                                       select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate }).OrderBy(m => m.Issuer).ToList();
                        if (memData.Any())
                        {
                            var memList = new List<ProviderMembership>();
                            foreach (var memItem in memData)
                            {
                                var mem = new ProviderMembership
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
                _result.Message = "Some error occurred. Please try again.";
                LogFile.AddException("ProvidersDetailController SearchProvider", ex.Message);
            }
            return _result;
        }

        #region Class
        public class ProviderResult
        {
            public bool Flag { get; set; }
            public string Message { get; set; }
            public List<ProviderData> ProvidersLists { get; set; }
        }

        public class ProviderData
        {
            public string ProviderId { get; set; }
            public int? PartyId { get; set; }
            public string ProviderName { get; set; }
            public string Address { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string Zip { get; set; }
            public string CountryCode { get; set; }
            public string Phonenumber { get; set; }
            public string Email { get; set; }
            public string Website { get; set; }
            public string Pictures { get; set; }
            public string PanoramicImages { get; set; }
            public bool IsActive { get; set; }
            public DateTime? CreatedDate { get; set; }
            public DateTime? UntilDate { get; set; }
            public List<ProviderProfile> Profiles { get; set; }
            public List<ProviderMembership> Memberships { get; set; }
            //public List<ProviderQuestions> Questions { get; set; }
            public ProviderProperties Properties { get; set; }
            public decimal? DistanceInMiles { get; set; }
        }

        public partial class SearchApiPartyGeneric
        {
            public string ProviderId { get; set; }
            public int? PartyId { get; set; }
            public string PartyName { get; set; }
            public string Address { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string Zip { get; set; }
            public string PhoneNumber { get; set; }
            public string Email { get; set; }
            public string Website { get; set; }
            public string Pictures { get; set; }
            public System.DateTime CreatedDate { get; set; }
            public Nullable<System.DateTime> UntilDate { get; set; }
            public Nullable<decimal> DistInMiles { get; set; }
        }

        public class ProviderProfile
        {
            public string CategoryName { get; set; }
            public DateTime? ProfileCreatedDate { get; set; }
            public string CategoryGroupName { get; set; }
            public int CategoryId { get; set; }
            public int ParentCategoryId { get; set; }
            public string ProfileKey { get; set; }
            public string ProfileDescription { get; set; }
        }

        public class ProviderMembership
        {
            public int TypeId { get; set; }
            public string MembershipNumber { get; set; }
            public string Issuer { get; set; }
            public string Abbreviation { get; set; }
            public DateTime? MembershipCreatedDate { get; set; }
        }

        public class ProviderProperties
        {
            public string Accessability { get; set; }
            public string Languages { get; set; }
            public string PaymentOptions { get; set; }
            public string NetworkPlan { get; set; }
            public string BriefOverview { get; set; }
            public string HoursOperations { get; set; }
        }

        public class Search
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

        public class ProviderQuestionsWithId
        {
            public string ProviderId { get; set; }
            public int QuestionId { get; set; }
            public string QuestionText { get; set; }
            public string QuestionType { get; set; }
            public string Answer { get; set; }
        }

        public class ProviderQuestions
        {
            public int QuestionId { get; set; }
            public string QuestionText { get; set; }
            public string QuestionType { get; set; }
            public string Answer { get; set; }
            public List<ProviderAnswers> Answers { get; set; }
        }

        public class ProviderAnswers
        {
            public string AnswerOption { get; set; }
        }
        #endregion
    }
}