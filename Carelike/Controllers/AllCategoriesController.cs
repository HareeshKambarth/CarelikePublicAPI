using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class AllCategoriesController : ApiController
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
                var profileData = (from pd in _db.ProfileDefinitions 
                                   join cg in _db.CategoryGroups on pd.CategoryGroupId equals cg.CategoryGroupId
                                   where pd.IsCategory == true && (pd.CategoryGroupId != 10 || pd.CategoryGroupId != 11)
                                   select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, cg.CategoryGroupName, cg.CategoryGroupId, pd.ProfileDefinitionDescription }).OrderBy(m => m.ProfileDefinitionName).ToList();
                
                if (profileData.Any())
                {
                    var profileList = new List<Categories>();
                    foreach (var pItem in profileData)
                    {
                        var profile = new Categories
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
    }
}
