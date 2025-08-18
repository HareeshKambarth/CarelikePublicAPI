using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class NationwideServiceProviderController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        public NspProviderResult Get(int id = 0)
        {
            NspProviderResult _result = new NspProviderResult();
            try
            {
                if (id == 0)
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid id.";
                    LogFile.AddException("ProviderController Get", "Validation: Please insert Provider id");
                    return _result;
                }

                List<NspProviderData> providersLists = new List<NspProviderData>();
                var providerData = (from p in _db.NationwideServiceProviders
                                    where p.NationwideServiceProviderId == id
                                    select new
                                    {
                                        p.NationwideServiceProviderId,
                                        p.ProviderName,                                       
                                        p.PhoneNumber,                                                                                
                                        p.Description,
                                        p.Website,
                                        p.CreatedDate,
                                        p.ModifiedDate,
                                        p.ProfileMappingId
                                    }).ToList();

                //var providerData = _db.sp_NspProvider(id).ToList();

                if (providerData.Any())
                {
                    foreach (var item in providerData)
                    {
                        var providerId = item.NationwideServiceProviderId;

                        #region Provider Info
                        var model = new NspProviderData
                        {
                            NationwideServiceProviderId = item.NationwideServiceProviderId,
                            ProviderName = item.ProviderName,
                            Description = item.Description,                            
                            Phonenumber = item.PhoneNumber,
                            CreatedDate = item.CreatedDate,
                            ModifiedDate = item.ModifiedDate,
                            Website = item.Website,
                            ProfileMappingId = item.ProfileMappingId
                        };
                        #endregion

                        #region Profile Info
                        //var profileData = (from p in _db.Providers
                        //                   join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                   join pm in _db.ProfileMappings on pp.ProfileDefinitionId equals pm.ProfileDefinitionId
                        //                   join rt in _db.ReferralTypes on pm.ReferralTypeId equals rt.ReferralTypeId
                        //                   join rc in _db.ReferralCategories on rt.ReferralCategoryId equals rc.ReferralCategoryId
                        //                   where p. == providerId && (pp.IsRemoved == false || pp.IsRemoved == null)
                        //                   select new { rt.ReferralTypeId, rt.ReferralName, pp.CreatedDate, rc.ReferralCategoryName, rc.ReferralCategoryId, rt.ReferralDescription }).OrderBy(m => m.ReferralName).ToList();

                        var profileData = (from pm in _db.ProfileMappings
                                           join rt in _db.ReferralTypes on pm.ReferralTypeId equals rt.ReferralTypeId
                                           join rc in _db.ReferralCategories on rt.ReferralCategoryId equals rc.ReferralCategoryId
                                           where pm.ProfileMappingId == item.ProfileMappingId && pm.ApiId == 80
                                           select new { rt.ReferralTypeId, rt.IsNSP, rt.ReferralTypeName, rc.ReferralCategoryName, rc.ReferralCategoryId, rt.ReferralDescription }).OrderBy(m => m.ReferralTypeName).Distinct().ToList();

                        if (profileData.Any())
                        {
                            var profileList = new List<NspProviderProfile>();
                            foreach (var pItem in profileData)
                            {
                                var profile = new NspProviderProfile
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
    public class NspProviderResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<NspProviderData> ProvidersLists { get; set; }
    }

    public class NspProviderData
    {
        public int NationwideServiceProviderId { get; set; }
        public int ProfileMappingId { get; set; }
        public string ProviderName { get; set; }
        public string Phonenumber { get; set; }
        public string Website { get; set; }
        public string Description { get; set; }        
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public List<NspProviderProfile> Profiles { get; set; }
    }

    public class NspProviderProfile
    {
        public string CategoryName { get; set; }
        public string CategoryGroupName { get; set; }
        public int CategoryId { get; set; }
        public int ParentCategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public string CategoryIconAttribute { get; set; }
        public string CategoryButtonText { get; set; }
    }

    public class NspSearch
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Category { get; set; }
        public int? Miles { get; set; }
    }
    #endregion
}
