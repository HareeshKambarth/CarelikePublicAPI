using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Carelike.Controllers
{
    //private readonly CareLikeDbEntities _db = DbContext.DbEntities();

    //[HttpGet]
    //[Authorize]
    public class NspDetailController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        public NspProviderResult Get(string categoryId = "", string parentCategory = "")
        {
            NspProviderResult _result = new NspProviderResult();
            try
            {
                if (string.IsNullOrEmpty(categoryId) && string.IsNullOrEmpty(parentCategory))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid id.";
                    LogFile.AddException("ProviderController Get", "Validation: Please insert Provider id");
                    return _result;
                }
                //int[] multiCat = categoryId.Split(',').Select(n => int.Parse(n)).ToArray();
                List<NspProviderData> providersLists = new List<NspProviderData>();
                int parentCategoryId = 0;
                if (!string.IsNullOrEmpty(parentCategory))
                {
                    try
                    {
                        parentCategoryId = Convert.ToInt32(parentCategory);
                        categoryId = "";
                    }
                    catch {

                    }
                }
                var providerData = _db.GetNspSearch(categoryId, parentCategoryId).ToList();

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
}
