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
    public class ProviderController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        public SingleProviderResult Get(string id = "")
        {
            SingleProviderResult _result = new SingleProviderResult();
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

                List<SingleProviderData> providersLists = new List<SingleProviderData>();

                //var providerData = _db.sp_MsProvider(id).ToList();

                var prodList = new List<SingleProviderData>();
                var profListWithId = new List<ProviderProfileWithId>();
                var membershipListWithId = new List<ProviderMembershipWithId>();

                var param = new DynamicParameters();
                param.Add("@ProviderId", id);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("sp_NonMsProvider", param, commandType: CommandType.StoredProcedure);
                    prodList = result.Read<SingleProviderData>().ToList();
                    profListWithId = result.Read<ProviderProfileWithId>().ToList();
                    membershipListWithId = result.Read<ProviderMembershipWithId>().ToList();
                }

                if (prodList.Any())
                {
                    foreach (var item in prodList)
                    {
                        var providerId = item.ProviderId;
                        #region Provider Info
                        var model = new SingleProviderData
                        {
                            ProviderId = item.ProviderId,
                            PartyId = item.PartyId,
                            ProviderName = item.ProviderName,
                            Address = item.Address,
                            City = item.City,
                            State = item.State,
                            Zip = item.Zip,
                            CountryCode = "",
                            Phonenumber = item.Phonenumber,
                            Email = item.Email,
                            Website = item.Website,
                            Pictures = item.Pictures,
                            PanoramicImages = "",
                            IsActive = true,
                            CreatedDate = item.CreatedDate,
                            UntilDate = item.UntilDate                            
                        };
                        #endregion

                        #region Profile Info
                        if (profListWithId.Any())
                        {   
                            var profileData = profListWithId.Where(p => p.ProviderId == id).ToList();
                            if (profileData.Any())
                            {
                                var profileList = new List<SingleProviderProfile>();
                                foreach (var pItem in profileData)
                                {
                                    var profile = new SingleProviderProfile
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
                            else
                            {
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                        #endregion

                        #region Membership Info
                        if (membershipListWithId.Any())
                        {
                            var memData = membershipListWithId.Where(p => p.ProviderId == id).ToList();
                            if (memData.Any())
                            {
                                var memList = new List<SingleProviderMembership>();
                                foreach (var memItem in memData)
                                {
                                    var mem = new SingleProviderMembership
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
                            else
                            {
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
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

                #region Commented Code                
                //if (providerData.Any())
                //{
                //foreach (var item in providerData)
                //{
                //    var providerId = item.ProviderId;

                //    #region Provider Info
                //    var model = new SingleProviderData
                //    {
                //        ProviderId = item.ProviderId,
                //        ProviderName = item.DBAName,
                //        Address = item.Address,
                //        City = item.City,
                //        State = item.State,
                //        Zip = item.Zip,
                //        Phonenumber = item.PhoneNumber,
                //        CreatedDate = item.CreatedDate,
                //        UntilDate = item.UntilDate,
                //        Email = item.Email,
                //        Website = item.WebsiteUrl,
                //        Pictures = item.Photos
                //    };
                //    #endregion

                //    #region Profile Info
                //    var profileData = (from p in _db.Providers
                //                       join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                //                       join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                //                       join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                //                       where p.ProviderId == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                //                       select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, pp.CreatedDate, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).ToList();

                //    if (profileData.Any())
                //    {
                //        var profileList = new List<SingleProviderProfile>();
                //        foreach (var pItem in profileData)
                //        {
                //            var profile = new SingleProviderProfile
                //            {
                //                CategoryGroupName = pItem.CategoryGroupName,
                //                ProfileCreatedDate = pItem.CreatedDate,
                //                CategoryName = pItem.ProfileDefinitionName,
                //                CategoryId = pItem.ProfileDefinitionId,
                //                ParentCategoryId = pItem.CategoryGroupId,
                //                CategoryDescription = pItem.ProfileDefinitionDescription,
                //                CategoryIconAttribute = "",
                //                CategoryButtonText = ""
                //            };
                //            profileList.Add(profile);
                //        }
                //        model.Profiles = profileList;
                //    }
                //    #endregion

                //    #region Membership Info
                //    var memData = (from p in _db.Providers
                //                   join pm in _db.ProviderMemberships on p.ProviderId equals pm.ProviderId
                //                   join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                //                   where p.ProviderId == providerId && (pm.IsRemoved == false || pm.IsRemoved == null)
                //                   select new { m.Issuer, m.Abbreviation, pm.MembershipNumber, pm.CreatedDate }).OrderBy(m => m.Issuer).ToList();
                //    if (memData.Any())
                //    {
                //        var memList = new List<SingleProviderMembership>();
                //        foreach (var memItem in memData)
                //        {
                //            var mem = new SingleProviderMembership
                //            {
                //                Issuer = memItem.Issuer,
                //                Abbreviation = memItem.Abbreviation,
                //                MembershipNumber = !string.IsNullOrEmpty(memItem.MembershipNumber) ? memItem.MembershipNumber : "",
                //                MembershipCreatedDate = memItem.CreatedDate
                //            };
                //            memList.Add(mem);
                //        }

                //        model.Memberships = memList;
                //    }
                //    #endregion

                //    providersLists.Add(model);
                //}
                //}
                #endregion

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
    public class SingleProviderResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<SingleProviderData> ProvidersLists { get; set; }
    }

    public class SingleProviderData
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
        public List<SingleProviderProfile> Profiles { get; set; }
        public List<SingleProviderMembership> Memberships { get; set; }
        public ProviderProperties Properties { get; set; }
    }

    public class SingleProviderProfile
    {
        public string CategoryName { get; set; }
        public DateTime? ProfileCreatedDate { get; set; }
        public string CategoryGroupName { get; set; }
        public int CategoryId { get; set; }
        public int ParentCategoryId { get; set; }
        public string ProfileKey { get; set; }
        public string ProfileDescription { get; set; }
    }

    public class SingleProviderMembership
    {
        public int TypeId { get; set; }
        public string MembershipNumber { get; set; }
        public string Issuer { get; set; }
        public string Abbreviation { get; set; }
        public DateTime? MembershipCreatedDate { get; set; }
    }

    public class SingleSearch
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Category { get; set; }
        public int? Miles { get; set; }
    }

    public class ProviderProfileWithId
    {
        public string ProviderId { get; set; }
        public string CategoryName { get; set; }
        public DateTime? ProfileCreatedDate { get; set; }
        public string CategoryGroupName { get; set; }
        public int CategoryId { get; set; }
        public int ParentCategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public string CategoryIconAttribute { get; set; }
        public string CategoryButtonText { get; set; }
        public string ProfileKey { get; set; }
    }

    public class ProviderMembershipWithId
    {
        public string ProviderId { get; set; }
        public int MembershipTypeId { get; set; }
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
    #endregion
}
