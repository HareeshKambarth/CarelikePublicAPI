using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class ResourceProviderRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();

        #region Get ResourceProviders List
        public IEnumerable<ResourceProviderModel> GetResourceProvidersList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<ResourceProviderModel> campaignlist = new List<ResourceProviderModel>();
                int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var myQuery = (from cm in _db.ResourceProviders
                               where cm.IsDelete == false && cm.CreatedBy == userId
                               select new { cm }).OrderByDescending(x => x.cm.CreatedDate).ToList().Distinct();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    myQuery = myQuery.Where(e => (!String.IsNullOrEmpty(e.cm.Name) && e.cm.Name.ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.cm.ResourcesCount)) && Convert.ToString(e.cm.ResourcesCount).ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.cm.HitsCurrentMo)) && Convert.ToString(e.cm.HitsCurrentMo).ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.cm.HitsYTD)) && Convert.ToString(e.cm.HitsYTD).ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.cm.IsActive)) && Convert.ToString(e.cm.IsActive).ToUpper().Contains(searchfilter.ToUpper()))
                     ).ToList();

                #endregion

                #region Sorting Acs/Desc

                /*------- First Name-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.Name).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.Name).ToList();
                    }
                }


                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.ResourcesCount).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.ResourcesCount).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.HitsCurrentMo).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.HitsCurrentMo).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.HitsYTD).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.HitsYTD).ToList();
                    }
                }


                /*-------Active-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.IsActive).ToList();
                    }
                }
                else
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.IsActive).ToList();
                    }
                }
                #endregion

                foreach (var data in myQuery)
                {
                    //var fileType = "";
                    //var splitFileName = data.cm.Uploadfile.Split('.');
                    //if (splitFileName.Length > 0)
                    //{
                    //    fileType = splitFileName[splitFileName.Length - 1];
                    //}
                    var resourceProviderData = new ResourceProviderModel();
                    {
                        resourceProviderData.ResourceProviderId = data.cm.ResourceProviderId;
                        resourceProviderData.Name = data.cm.Name;
                        resourceProviderData.Description = data.cm.Description;
                        resourceProviderData.ResourcesCount = data.cm.ResourcesCount;
                        resourceProviderData.UserId = data.cm.UserId;
                        resourceProviderData.IsActive = data.cm.IsActive;
                        resourceProviderData.IsDelete = data.cm.IsDelete;
                        resourceProviderData.ModifiedDate = data.cm.ModifiedDate;
                        resourceProviderData.HitsCurrentMo = data.cm.HitsCurrentMo;
                        resourceProviderData.HitsYtd = data.cm.HitsYTD;
                        resourceProviderData.CreatedDate = data.cm.CreatedDate;
                        campaignlist.Add(resourceProviderData);
                    }
                }

                return campaignlist;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository GetResourceProvidersList", e.Message);
                return null;
            }
        }
        #endregion

        #region Get ResourceProviders List
        public IEnumerable<ResourceProviderDtlModel> GetResourceProvidersDtlList(string ResourceProviderId, int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                int rspId = !string.IsNullOrEmpty(ResourceProviderId) ? Convert.ToInt32(ResourceProviderId) : 0;
                IList<ResourceProviderDtlModel> campaignlist = new List<ResourceProviderDtlModel>();
                int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var myQuery = (from cm in _db.ResourceProviderDtls
                               where cm.IsDelete == false && cm.ResourceProviderId == rspId
                               select new { cm }).OrderByDescending(x => x.cm.CreatedDate).ToList().Distinct();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    myQuery = myQuery.Where(e => (!String.IsNullOrEmpty(e.cm.ContentTitle) && e.cm.ContentTitle.ToUpper().Contains(searchfilter.ToUpper())) ||
                         (!String.IsNullOrEmpty(Convert.ToString(e.cm.InactivateOn)) && Convert.ToString(e.cm.InactivateOn).ToUpper().Contains(searchfilter.ToUpper())) ||
                         (!String.IsNullOrEmpty(e.cm.FileType) && e.cm.FileType.ToUpper().Contains(searchfilter.ToUpper())) ||
                         (!String.IsNullOrEmpty(Convert.ToString(e.cm.HitsCurrentMo)) && Convert.ToString(e.cm.HitsCurrentMo).ToUpper().Contains(searchfilter.ToUpper())) ||
                         (!String.IsNullOrEmpty(Convert.ToString(e.cm.HitsYTD)) && Convert.ToString(e.cm.HitsYTD).ToUpper().Contains(searchfilter.ToUpper())) ||
                         (!String.IsNullOrEmpty(Convert.ToString(e.cm.IsActive)) && Convert.ToString(e.cm.IsActive).ToUpper().Contains(searchfilter.ToUpper()))
                        ).ToList();
                #endregion

                #region Sorting Acs/Desc

                /*------- First Name-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.ContentTitle).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.ContentTitle).ToList();
                    }
                }


                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.CreatedDate).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.CreatedDate).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.FileType).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.FileType).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.HitsCurrentMo).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.HitsCurrentMo).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "4")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.HitsYTD).ToList();
                    }
                }
                else
                {
                    if (sortCol == "4")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.HitsYTD).ToList();
                    }
                }

                /*-------Active-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderBy(e => e.cm.IsActive).ToList();
                    }
                }
                else
                {
                    if (sortCol == "5")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.cm.IsActive).ToList();
                    }
                }
                #endregion

                foreach (var data in myQuery)
                {
                    //var fileType = "";
                    //var splitFileName = data.cm.Uploadfile.Split('.');
                    //if (splitFileName.Length > 0)
                    //{
                    //    fileType = splitFileName[splitFileName.Length - 1];
                    //}
                    var resourceProviderData = new ResourceProviderDtlModel();
                    {
                        resourceProviderData.ResourceProviderDtlId = data.cm.ResourceProviderDtlId;
                        resourceProviderData.ResourceProviderId = data.cm.ResourceProviderId;
                        resourceProviderData.ContentTitle = data.cm.ContentTitle;
                        resourceProviderData.FileType = data.cm.FileType;
                        resourceProviderData.HitsYtd = data.cm.HitsYTD;
                        resourceProviderData.HitsCurrentMo = data.cm.HitsCurrentMo;
                        resourceProviderData.ContentDescription = data.cm.ContentDescription;
                        resourceProviderData.Uploadfile = data.cm.Uploadfile;
                        resourceProviderData.InactivateOn = Convert.ToDateTime(data.cm.InactivateOn);
                        resourceProviderData.IsActive = data.cm.IsActive;
                        resourceProviderData.CreatedDate = data.cm.CreatedDate;
                        campaignlist.Add(resourceProviderData);
                    }
                }

                return campaignlist;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository GetResourceProvidersList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit ResourceProvider
        public bool SaveResourceProvider(ResourceProviderModel resourceProvider, string selectedCategories, string selectedTag, int userId)
        {
            try
            {
                var resourceProviderId = resourceProvider.ResourceProviderId;
                var resourceProviderDtlId = resourceProvider.ResourceProviderDtlId;


                #region Process Of Resource Provider Table
                var resourceProviderdata = _db.ResourceProviders.Find(resourceProvider.ResourceProviderId);
                var resourceProviderTable = new ResourceProvider();
                if (resourceProviderdata == null)
                {
                    resourceProviderTable.Name = resourceProvider.Name.Trim();
                    resourceProviderTable.Description = resourceProvider.Description;
                    resourceProviderTable.ResourcesCount = 0;
                    resourceProviderTable.HitsCurrentMo = 0;
                    resourceProviderTable.HitsYTD = 0;
                    resourceProviderTable.IsActive = true;
                    resourceProviderTable.UserId = resourceProvider.UserId;
                    resourceProviderTable.IsDelete = false;
                    resourceProviderTable.CreatedDate = DateTime.Now;
                    resourceProviderTable.CreatedBy = userId;
                    resourceProviderTable.ModifiedDate = DateTime.Now;
                    resourceProviderTable.ModifiedBy = userId;
                    _db.ResourceProviders.Add(resourceProviderTable);
                    _db.SaveChanges();
                    resourceProviderId = resourceProviderTable.ResourceProviderId;
                    //if (System.IO.Path.GetExtension(resourceProvider.Uploadfile) == ".ppt" || System.IO.Path.GetExtension(resourceProvider.Uploadfile) == ".pptx")
                    //{
                    //    ExtractPPT.fnExtractPPT(General.ImagePath() + "/Upload/ResourceProvider/" + resourceProvider.Uploadfile, resourceProviderTable.ResourceProviderId);
                    //}

                }
                else
                {
                    resourceProviderdata.ModifiedDate = DateTime.Now;
                    resourceProviderdata.ModifiedBy = userId;
                    resourceProviderdata.Name = resourceProvider.Name.Trim();
                    resourceProviderdata.Description = resourceProvider.Description;
                    _db.Entry(resourceProviderdata).State = EntityState.Modified;
                    
                    _db.SaveChanges();
                }
                #endregion

                #region Process Of Resource Provider Details Table
                var resourceProviderDtldata = _db.ResourceProviderDtls.Find(resourceProvider.ResourceProviderDtlId);
                if (resourceProviderDtldata == null)
                {


                    var resourceProviderDtlTable = new ResourceProviderDtl();
                    resourceProviderDtlTable.ResourceProviderId = resourceProviderId;
                    resourceProviderDtlTable.ContentTitle = resourceProvider.ContentTitle;
                    resourceProviderDtlTable.ContentDescription = resourceProvider.ContentDescription;
                    resourceProviderDtlTable.Uploadfile = resourceProvider.Uploadfile ?? resourceProviderDtlTable.Uploadfile;
                    resourceProviderDtlTable.FileAccessId = RandomString(6);
                    resourceProviderDtlTable.InactivateOn = resourceProvider.InactivateOn;
                    resourceProviderDtlTable.HitsCurrentMo = 0;
                    resourceProviderDtlTable.HitsYTD = 0;
                    #region FileType
                    if (resourceProvider.Uploadfile != null && !string.IsNullOrEmpty(resourceProvider.Uploadfile))
                    {
                        var splitFileName = resourceProvider.Uploadfile.Split('.');
                        if (splitFileName.Length > 0)
                        {
                            resourceProviderDtlTable.FileType = splitFileName[splitFileName.Length - 1];
                        }
                    }

                    #endregion
                    resourceProviderDtlTable.IsActive = true;
                    resourceProviderDtlTable.IsDelete = false;
                    resourceProviderDtlTable.CreatedDate = DateTime.Now;
                    resourceProviderDtlTable.CreatedBy = Convert.ToInt32(resourceProvider.UserId);
                    resourceProviderDtlTable.ModifiedDate = DateTime.Now;
                    resourceProviderDtlTable.ModifiedBy = Convert.ToInt32(resourceProvider.UserId);
                    _db.ResourceProviderDtls.Add(resourceProviderDtlTable);
                    _db.SaveChanges();
                    resourceProviderDtlId = resourceProviderDtlTable.ResourceProviderDtlId;
                    if (System.IO.Path.GetExtension(resourceProviderDtlTable.Uploadfile) == ".ppt" || System.IO.Path.GetExtension(resourceProviderDtlTable.Uploadfile) == ".pptx")
                    {
                        ExtractPPT.fnExtractPPT(General.ImagePath() + "/Upload/ResourceProvider/" + resourceProvider.Uploadfile, resourceProviderDtlTable.ResourceProviderDtlId);
                    }
                    try
                    {
                        _db.Database.ExecuteSqlCommand("update ResourceProvider set ResourcesCount = ResourcesCount+1 where ResourceProviderId='" + resourceProviderId + "'");
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("ResourceProviderRepository SaveResourceProvider", ex.Message);
                    }
                }
                else
                {
                    resourceProviderDtldata.ContentTitle = resourceProvider.ContentTitle;
                    resourceProviderDtldata.ContentDescription = resourceProvider.ContentDescription;
                    resourceProviderDtldata.Uploadfile = resourceProvider.Uploadfile;
                    resourceProviderDtldata.InactivateOn = resourceProvider.InactivateOn;
                    #region FileType
                    if (resourceProvider.Uploadfile != null && !string.IsNullOrEmpty(resourceProvider.Uploadfile))
                    {
                        var splitFileName = resourceProvider.Uploadfile.Split('.');
                        if (splitFileName.Length > 0)
                        {
                            resourceProviderDtldata.FileType = splitFileName[splitFileName.Length - 1];
                        }
                    }

                    #endregion

                    _db.Entry(resourceProviderDtldata).State = EntityState.Modified;
                    _db.SaveChanges();
                    if (System.IO.Path.GetExtension(resourceProviderDtldata.Uploadfile) == ".ppt" || System.IO.Path.GetExtension(resourceProviderDtldata.Uploadfile) == ".pptx")
                    {
                        ExtractPPT.fnExtractPPT(General.ImagePath() + "/Upload/ResourceProvider/" + resourceProvider.Uploadfile, resourceProviderDtldata.ResourceProviderDtlId);
                    }
                }

                #region Process Of Resource Provider Category Mapping Table
                SaveResourceProviderCategories(resourceProviderId, resourceProviderDtlId, selectedCategories);
                #endregion

                #region Process Of Resource Provider Tag Mapping Table
                SaveResourceProviderContentTag(resourceProviderId, resourceProviderDtlId, selectedTag);
                #endregion
                #endregion

                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository SaveResourceProvider", e.Message);
                return false;
            }
        }

        public bool SaveResourceProviderCategories(int resourceProviderId, int resourceProviderDtlId, string selectedCategories)
        {
            try
            {
                #region Update  ResourceProviderTagMapping

                if (!string.IsNullOrEmpty(selectedCategories))
                {
                    var profileDefinitionIdLst = selectedCategories.Split(',');
                    _db.Database.ExecuteSqlCommand("update ResourceProviderCategoryMapping set IsDeleted = 1 where ResourceProviderId='" + resourceProviderId + "' AND ResourceProviderDtlId='" + resourceProviderDtlId + "'");
                    foreach (var itm in profileDefinitionIdLst)
                    {
                        if (!string.IsNullOrEmpty(itm))
                        {
                            int mapprofileDefinitionIdId = Convert.ToInt32(itm);
                            var isData = (from rm in _db.ResourceProviderCategoryMappings
                                          where
                                              rm.ResourceProviderId == resourceProviderId &&
                                              rm.ResourceProviderDtlId == resourceProviderDtlId &&
                                              rm.ProfileDefinitionId == mapprofileDefinitionIdId
                                          select rm).FirstOrDefault();

                            if (isData != null)
                            {
                                isData.IsDeleted = false;
                                _db.Entry(isData).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var tblObj = new ResourceProviderCategoryMapping
                                {
                                    ResourceProviderDtlId = resourceProviderDtlId,
                                    ResourceProviderId = resourceProviderId,
                                    ProfileDefinitionId = mapprofileDefinitionIdId,
                                    UserId = Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                                    IsDeleted = false,
                                    CreatedDate = DateTime.Now,
                                };
                                _db.ResourceProviderCategoryMappings.Add(tblObj);
                                _db.SaveChanges();
                            }

                        }

                    }
                }

                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("ResourceProviderRepository SaveResourceProviderCategories", ex.Message);
                return false;
            }
            return false;
        }

        public bool SaveResourceProviderContentTag(int resourceProviderId, int resourceProviderDtlId, string contentTagId)
        {
            try
            {
                #region Update  ResourceProviderTagMapping

                if (!string.IsNullOrEmpty(contentTagId))
                {
                    var contentTagIdLst = contentTagId.Split(',');
                    _db.Database.ExecuteSqlCommand("update ResourceProviderTagMapping set IsDeleted = 1 where ResourceProviderId='" + resourceProviderId + "' AND ResourceProviderDtlId='" + resourceProviderDtlId + "'");
                    foreach (var itm in contentTagIdLst)
                    {
                        if (!string.IsNullOrEmpty(itm))
                        {
                            int mapContentTagId = Convert.ToInt32(itm);
                            var isData = (from rm in _db.ResourceProviderTagMappings
                                          where
                                              rm.ResourceProviderId == resourceProviderId &&
                                              rm.ResourceProviderDtlId == resourceProviderDtlId &&
                                              rm.ContentTagId == mapContentTagId
                                          select rm).FirstOrDefault();

                            if (isData != null)
                            {
                                isData.IsDeleted = false;
                                _db.Entry(isData).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            else
                            {
                                var tblObj = new ResourceProviderTagMapping
                                {
                                    ResourceProviderDtlId = resourceProviderDtlId,
                                    ResourceProviderId = resourceProviderId,
                                    ContentTagId = mapContentTagId,
                                    UserId = Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                                    IsDeleted = false,
                                    CreatedDate = DateTime.Now,
                                };
                                _db.ResourceProviderTagMappings.Add(tblObj);
                                _db.SaveChanges();
                            }

                        }

                    }
                }

                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("ResourceProviderRepository SaveResourceProviderContentTag", ex.Message);
                return false;
            }
            return false;
        }

        public string RandomString(int length)
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        //public bool SaveContentTopicTags(int resourceProviderId, int userId)
        //{
        //    try
        //    {
        //        var contentTags = _db.ResourceProviderDtls.Where(r => r.CreatedBy == userId && r.ResourceProviderId == null).ToList();
        //        if (contentTags.Any())
        //        {
        //            foreach (var resourceProviderDtl in contentTags)
        //            {
        //                resourceProviderDtl.ResourceProviderId = resourceProviderId;
        //                resourceProviderDtl.ModifiedBy = userId;
        //                _db.Entry(resourceProviderDtl).State = EntityState.Modified;
        //                _db.SaveChanges();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogFile.AddException("ResourceProviderRepository SaveResourceProviderCategories", ex.Message);
        //        return false;
        //    }
        //    return false;
        //}
        #endregion

        #region Activate/Deactive ResourceProvider
        public string SetActiveDeactive(int resourceProviderId)
        {
            try
            {
                var data = _db.ResourceProviders.Find(resourceProviderId);
                var isactiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive)
                {
                    data.IsActive = false;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.IsActive = true;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                _db.SaveChanges();
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Activate/Deactive ResourceProvider
        public string SetActiveDeactiveDtl(int resourceProviderDtlId)
        {
            try
            {
                var data = _db.ResourceProviderDtls.Find(resourceProviderDtlId);
                var isactiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive)
                {
                    data.IsActive = false;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.IsActive = true;
                    data.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                _db.SaveChanges();
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Get ResourceProvider By Id
        public ResourceProviderModel GetResourceProviderById(int resourceProviderId, string submit)
        {
            try
            {
                var objModel = new ResourceProviderModel();

                #region Resource Provider
                var dataRsPrv = (from m in _db.ResourceProviders
                                 where m.ResourceProviderId == resourceProviderId
                                 select new
                                 {
                                     m.ResourceProviderId,
                                     m.Name,
                                     m.Description,
                                     m.IsActive,
                                     m.IsDelete,
                                     m.CreatedDate,
                                     m.ModifiedDate,
                                     m.CreatedBy,
                                     m.ModifiedBy,
                                 }).FirstOrDefault();


                if (dataRsPrv != null)
                {
                    objModel.ResourceProviderId = dataRsPrv.ResourceProviderId;
                    objModel.Name = dataRsPrv.Name;
                    objModel.Description = dataRsPrv.Description;
                }
                #endregion

                #region Resource Provider Details

                if (submit != "submit")
                {
                    var dataRsPrvDtl = (from m in _db.ResourceProviderDtls
                                        where m.ResourceProviderId == resourceProviderId
                                        where m.IsDelete == false
                                        select new
                                        {
                                            m.ResourceProviderDtlId,
                                            m.ContentTitle,
                                            m.ContentDescription,
                                            m.Uploadfile,
                                            m.InactivateOn,
                                            m.CreatedDate,
                                        }).OrderByDescending(m => m.CreatedDate).FirstOrDefault();


                    if (dataRsPrvDtl != null)
                    {
                        objModel.ResourceProviderDtlId = dataRsPrvDtl.ResourceProviderDtlId;
                        objModel.ContentTitle = dataRsPrvDtl.ContentTitle;
                        objModel.ContentDescription = dataRsPrvDtl.ContentDescription;
                        objModel.Uploadfile = dataRsPrvDtl.Uploadfile ?? objModel.Uploadfile;
                        objModel.InactivateOn = Convert.ToDateTime(dataRsPrvDtl.InactivateOn);
                        objModel.ProfileDefinitionId =
                            _db.ResourceProviderCategoryMappings.Where(
                                e =>
                                    e.ResourceProviderId == resourceProviderId &&
                                    e.ResourceProviderDtlId == dataRsPrvDtl.ResourceProviderDtlId && e.IsDeleted==false)
                                .Select(e => e.ProfileDefinitionId)
                                .ToList();
                        objModel.ContentTagId =
                            _db.ResourceProviderTagMappings.Where(
                                e =>
                                    e.ResourceProviderId == resourceProviderId &&
                                    e.ResourceProviderDtlId == dataRsPrvDtl.ResourceProviderDtlId && e.IsDeleted == false)
                                .Select(e => e.ContentTagId)
                                .ToList();
                    }
                }

                #endregion

                return objModel;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository GetResourceProviderById", e.Message);
                return null;
            }
        }
        #endregion

        #region Delete ResourceProvider
        public bool DeleteResourceProvider(int resourceProviderId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var resourceProviderData = db.ResourceProviders.Find(resourceProviderId);
                if (resourceProviderData != null)
                {
                    resourceProviderData.ModifiedDate = DateTime.Now;
                    resourceProviderData.IsDelete = true;
                    resourceProviderData.IsActive = false;
                    resourceProviderData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    db.Entry(resourceProviderData).CurrentValues.SetValues(resourceProviderData);
                }

                var rsPrDtlData = db.ResourceProviderDtls.Where(m => m.ResourceProviderId == resourceProviderId);
                foreach (var item in rsPrDtlData)
                {
                    var resourceProviderDtlData = db.ResourceProviderDtls.Find(item.ResourceProviderDtlId);
                    if (resourceProviderDtlData != null)
                    {
                        resourceProviderDtlData.ModifiedDate = DateTime.Now;
                        resourceProviderDtlData.IsDelete = true;
                        resourceProviderDtlData.IsActive = false;
                        resourceProviderDtlData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        db.Entry(resourceProviderDtlData).CurrentValues.SetValues(resourceProviderDtlData);

                    }
                }

                var rsPrCatMapData = db.ResourceProviderCategoryMappings.Where(m => m.ResourceProviderId == resourceProviderId);
                foreach (var item in rsPrCatMapData)
                {
                    var resourceProviderCategoryMappingData = db.ResourceProviderCategoryMappings.Find(item.ResourceProviderCategoryMapId);
                    if (resourceProviderCategoryMappingData != null)
                    {
                        resourceProviderCategoryMappingData.IsDeleted = false;
                        db.Entry(resourceProviderCategoryMappingData).CurrentValues.SetValues(resourceProviderCategoryMappingData);

                    }
                }

                var rsPrTagMapData = db.ResourceProviderTagMappings.Where(m => m.ResourceProviderId == resourceProviderId);
                foreach (var item in rsPrTagMapData)
                {
                    var resourceProviderTagMappingData = db.ResourceProviderTagMappings.Find(item.ResourceProviderTagMapId);
                    if (resourceProviderTagMappingData != null)
                    {
                        resourceProviderTagMappingData.IsDeleted = false;
                        db.Entry(resourceProviderTagMappingData).CurrentValues.SetValues(resourceProviderTagMappingData);

                    }
                }

                db.SaveChanges();

                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository DeleteResourceProvider", e.Message);
                return false;
            }
        }

        public bool DeleteAllResourceProviders(string resourceProviderIds)
        {
            try
            {
                foreach (var item in resourceProviderIds.Split(','))
                {
                    var userId = Convert.ToInt64(item);
                    var resourceProviderData = _db.ResourceProviders.Find(userId);
                    if (resourceProviderData != null)
                    {
                        resourceProviderData.IsDelete = true;
                        resourceProviderData.ModifiedDate = DateTime.Now;
                        resourceProviderData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        _db.Entry(resourceProviderData).CurrentValues.SetValues(resourceProviderData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository DeleteAllRole", e.Message);
                return false;
            }
        }
        #endregion

        #region Delete DeleteResourceProviderDtl
        public bool DeleteResourceProviderDtl(int resourceProviderDtlId)
        {
            try
            {
                var db = new CareLikeDbEntities();
                var resourceProviderDtlData = db.ResourceProviderDtls.Find(resourceProviderDtlId);
                if (resourceProviderDtlData != null)
                {
                    resourceProviderDtlData.ModifiedDate = DateTime.Now;
                    resourceProviderDtlData.IsDelete = true;
                    resourceProviderDtlData.IsActive = false;
                    resourceProviderDtlData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    db.Entry(resourceProviderDtlData).CurrentValues.SetValues(resourceProviderDtlData);

                }

                var rsPrCatMapData = db.ResourceProviderCategoryMappings.Where(m => m.ResourceProviderId == resourceProviderDtlData.ResourceProviderId && m.ResourceProviderDtlId == resourceProviderDtlData.ResourceProviderDtlId);
                foreach (var item in rsPrCatMapData)
                {
                    var resourceProviderCategoryMappingData = db.ResourceProviderCategoryMappings.Find(item.ResourceProviderCategoryMapId);
                    if (resourceProviderCategoryMappingData != null)
                    {
                        resourceProviderCategoryMappingData.IsDeleted = false;
                        db.Entry(resourceProviderCategoryMappingData).CurrentValues.SetValues(resourceProviderCategoryMappingData);

                    }
                }

                var rsPrTagMapData = db.ResourceProviderTagMappings.Where(m => m.ResourceProviderId == resourceProviderDtlData.ResourceProviderId && m.ResourceProviderDtlId == resourceProviderDtlData.ResourceProviderDtlId);
                foreach (var item in rsPrTagMapData)
                {
                    var resourceProviderTagMappingData = db.ResourceProviderTagMappings.Find(item.ResourceProviderTagMapId);
                    if (resourceProviderTagMappingData != null)
                    {
                        resourceProviderTagMappingData.IsDeleted = false;
                        db.Entry(resourceProviderTagMappingData).CurrentValues.SetValues(resourceProviderTagMappingData);

                    }
                }

                db.SaveChanges();

                _db.Database.ExecuteSqlCommand("update ResourceProvider set ResourcesCount = ResourcesCount-1 where ResourceProviderId='" + resourceProviderDtlData.ResourceProviderId + "'");

                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("ResourceProviderRepository DeleteResourceProvider", e.Message);
                return false;
            }
        }
        #endregion

        #region Dispose
        private bool _disposed;

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}