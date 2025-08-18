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
    public class ResourceProviderDetailDisplayRepository
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();

        #region Get ResourceProviders List
        public IEnumerable<ResourceProviderDetailDisplayModel> GetDataList(string searchContent,int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                if (!string.IsNullOrEmpty(searchContent))
                {
                    searchContent = searchContent.Trim();
                }

                IList<ResourceProviderDetailDisplayModel> campaignlist = new List<ResourceProviderDetailDisplayModel>();
                var myQuery = (from rp in _db.ResourceProviders
                    join rpd in _db.ResourceProviderDtls on rp.ResourceProviderId equals rpd.ResourceProviderId
                    where rp.IsDelete == false && rp.IsActive == true && rpd.IsDelete == false && rpd.IsActive == true &&
                    rp.Name==searchContent
                    select new
                    {
                        ResourceProviderId = rp.ResourceProviderId,
                        ResourceProviderDtlId = rpd.ResourceProviderDtlId,
                        ResourceProviderName = rp.Name,
                        ContentTitle = rpd.ContentTitle,
                        ContentDescription = rpd.ContentDescription,
                        FileName = rpd.Uploadfile,
                        FileType = rpd.FileType,
                        FileAccessId = rpd.FileAccessId,
                        InactivateOn = rpd.InactivateOn,
                        CreatedDate = rpd.CreatedDate
                    }).OrderByDescending(x => x.ContentTitle).ToList().Distinct();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    myQuery = myQuery.Where(e => (!String.IsNullOrEmpty(e.ContentTitle) && e.ContentTitle.ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.ContentDescription)) && Convert.ToString(e.ContentDescription).ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.FileName)) && Convert.ToString(e.FileName).ToUpper().Contains(searchfilter.ToUpper())) ||
                      (!String.IsNullOrEmpty(Convert.ToString(e.InactivateOn)) && Convert.ToString(e.InactivateOn).ToUpper().Contains(searchfilter.ToUpper()))
                     ).ToList();

                #endregion

                #region Sorting Acs/Desc

                /*------- First Name-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        myQuery = myQuery.OrderBy(e => e.ContentTitle).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.ContentTitle).ToList();
                    }
                }


                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderBy(e => e.FileName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.FileName).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderBy(e => e.FileType).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.FileType).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderBy(e => e.CreatedDate).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        myQuery = myQuery.OrderByDescending(e => e.CreatedDate).ToList();
                    }
                }

                #endregion

                foreach (var data in myQuery)
                {
                    //var fileType = "";
                    //var splitFileName = data.FileName.Split('.');
                    //if (splitFileName.Length > 0)
                    //{
                    //    fileType = splitFileName[splitFileName.Length - 1];
                    //}
                    var modelObj = new ResourceProviderDetailDisplayModel();
                    {
                        modelObj.ResourceProviderId = data.ResourceProviderId;
                        modelObj.ResourceProviderDtlId = data.ResourceProviderDtlId;
                        modelObj.CompanyName = data.ResourceProviderName;
                        modelObj.ContentTitle = data.ContentTitle;
                        modelObj.ContentDescription = data.ContentDescription;
                        modelObj.FileName = data.FileName;
                        modelObj.FileAccessId = data.FileAccessId;
                        modelObj.InactivateOn = Convert.ToDateTime(data.InactivateOn).ToShortDateString();
                        modelObj.Filetype = data.FileType;
                        modelObj.CreatedDate = data.CreatedDate;
                        campaignlist.Add(modelObj);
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