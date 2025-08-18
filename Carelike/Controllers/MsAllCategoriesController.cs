using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
namespace Carelike.Controllers
{
    public class MsAllCategoriesController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        [HttpGet]
        [Authorize]
        public ProfileDefinitionResult Get()
        {
            ProfileDefinitionResult _result = new ProfileDefinitionResult();
            try
            {
                #region Profile Info
                var profileData = (from pm in _db.ProfileMappings
                                   join rt in _db.ReferralTypes on pm.ReferralTypeId equals rt.ReferralTypeId
                                   join rc in _db.ReferralCategories on rt.ReferralCategoryId equals rc.ReferralCategoryId
                                   where rc.ApiId == 80 && rt.ApiId == 80 && pm.ApiId == 80
                                   select new {
                                       rt.ReferralTypeId,
                                       rt.IsNSP,
                                       rt.ReferralTypeName,
                                       rc.ReferralCategoryName,
                                       rc.ReferralCategoryId,
                                       rt.ReferralDescription,
                                       rc.ReferralCategoryDescription,
                                       rc.ParentCategoryImage
                                   }).OrderBy(m => m.ReferralTypeName).Distinct().ToList();

                if (profileData.Any())
                {
                    var profileList = new List<Categories>();
                    foreach (var pItem in profileData)
                    {
                        var profile = new Categories
                        {
                            CategoryGroupName = pItem.ReferralCategoryName,
                            CategoryName = pItem.ReferralTypeName,
                            CategoryId = pItem.ReferralTypeId,
                            ParentCategoryId = pItem.ReferralCategoryId,
                            CategoryDescription = pItem.ReferralDescription,
                            CategoryIconAttribute = "",
                            CategoryButtonText = "",
                            ParentCategoryDescription = pItem.ReferralCategoryDescription,
                            ParentCategoryIconAttribute = pItem.ParentCategoryImage != null ? pItem.ParentCategoryImage : ""
                        };
                        profileList.Add(profile);
                    }
                    _result.CategoryLists = profileList;
                    _result.Flag = true;
                    _result.Message = profileList.Any() ? "Successfully retrieved category list." : "No category found.";
                }
                #endregion
            }
            catch (Exception ex)
            {
                _result.Flag = false;
                _result.CategoryLists = null;
                _result.Message = "Geeting an error while searchcategories, Error: " + ex.Message;
                LogFile.AddException("AllCategoriesController Get", ex.Message);
            }
            return _result;
        }

        public class ProfileDefinitionResult
        {
            public bool Flag { get; set; }
            public string Message { get; set; }
            public List<Categories> CategoryLists { get; set; }
        }
        public class Categories
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public string CategoryGroupName { get; set; }
            public int ParentCategoryId { get; set; }
            public string CategoryDescription { get; set; }
            public string CategoryIconAttribute { get; set; }
            public string CategoryButtonText { get; set; }
            public string ParentCategoryDescription { get; set; }
            public string ParentCategoryIconAttribute { get; set; }
        }
    }
}
