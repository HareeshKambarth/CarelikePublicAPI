using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Dapper;
using System.Data;

namespace Carelike.Controllers
{
    public class NspListController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        [HttpGet]
        [Authorize]
        // GET api/<controller>
        public NspProviderResult Get(int id, string categoryId = "", string parentCategory = "")
        {
            NspProviderResult _result = new NspProviderResult();
            try
            {
                if (string.IsNullOrEmpty(categoryId) && string.IsNullOrEmpty(parentCategory))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid Category Id or Parent Category.";
                    LogFile.AddException("ProviderController Get", "Validation: Please insert Provider id");
                    return _result;
                }

                if(id > 0)
                {
                    List<NspProviderData> providersLists = new List<NspProviderData>();
                    int parentCategoryId = 0;
                    if (!string.IsNullOrEmpty(parentCategory))
                    {
                        try
                        {
                            parentCategoryId = Convert.ToInt32(parentCategory);
                            categoryId = "";
                        }
                        catch{}
                    }

                    List<NspSearchResult> providerData = new List<NspSearchResult>();
                    var param = new DynamicParameters();
                    param.Add("@ApiId", id);
                    param.Add("@CategoryId", categoryId);
                    param.Add("@ParentCategory", parentCategory);
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        providerData = conn.Query<NspSearchResult>("GetNspList", param, commandType: CommandType.StoredProcedure).ToList();
                    }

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
                else
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid id.";
                    LogFile.AddException("ProviderController Get", "Validation: Please insert Provider id");
                    return _result;
                }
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

    public class NspSearchResult
    {
        public int NationwideServiceProviderId { get; set; }
        public string ProviderName { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }
        public string Website { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public int ProfileMappingId { get; set; }
    }
}