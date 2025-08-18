using Carelike.Helper;
using Carelike.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class MsProvidersListController : ApiController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        [HttpGet]
        [Authorize]
        public async Task<MsProvidersListResult> Get(string name = "", string address = "", string state = "", string zip = "", string phone = "", string category = "", int? miles = null, string parentCategory = "", string partnerComprehensiveCare = "", string partnerCare = "", string groupaffiliation = "", string networkplan = "")
        {
            MsProvidersListResult _result = new MsProvidersListResult();
            int? categoryId = null;
            int? parentCategoryId = null;
            bool? isPartnerComprehensiveCare = false, isPartnerCare = false, isGroupaffiliation = false, isNetworkPlan = false;
            try
            {
                if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(address) && string.IsNullOrEmpty(state) && string.IsNullOrEmpty(zip) && string.IsNullOrEmpty(phone) && string.IsNullOrEmpty(category) && string.IsNullOrEmpty(parentCategory) && string.IsNullOrEmpty(partnerComprehensiveCare) && string.IsNullOrEmpty(partnerCare) && string.IsNullOrEmpty(groupaffiliation) && string.IsNullOrEmpty(networkplan))
                {
                    _result.Flag = false;
                    _result.ProvidersLists = null;
                    _result.Message = "Please provide valid search criteria.";
                    LogFile.AddException("ProvidersDetailController SearchProvider Get", "Validation: Please insert Provider name");
                    return _result;
                }

                var providerData = new List<MsProviderListData>();
                #region Category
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
                #endregion

                #region ParentCategoty
                if (!string.IsNullOrEmpty(parentCategory))
                {
                    try
                    {
                        parentCategoryId = Convert.ToInt32(parentCategory);
                        parentCategory = "";
                    }
                    catch
                    {
                        parentCategoryId = null;
                    }
                }
                #endregion

                #region PartnerComprehensiveCare
                if (!string.IsNullOrEmpty(partnerComprehensiveCare) && partnerComprehensiveCare.ToLower() == "x")
                {
                    isPartnerComprehensiveCare = true;
                }
                #endregion

                #region PartnerCare
                if (!string.IsNullOrEmpty(partnerCare))
                {
                    isPartnerCare = true;
                }
                #endregion

                #region groupaffiliation
                if (!string.IsNullOrEmpty(groupaffiliation))
                {
                    isGroupaffiliation = groupaffiliation.ToLower() == "true" || groupaffiliation.ToLower() == "1" ? true : false;
                }
                #endregion

                #region networkplan
                if (!string.IsNullOrEmpty(networkplan))
                {
                    isNetworkPlan = networkplan.ToLower() == "true" || networkplan.ToLower() == "1" ? true : false;
                }
                #endregion

                #region Get List of Providers
                NoProviderFound:
                //var providerData = _db.SearchMsApiParty(name, address, state, zip, phone, category, miles, categoryId, parentCategoryId, isPartnerComprehensiveCare, isPartnerCare, isGroupaffiliation, isNetworkPlan).ToList();                
                var param = new DynamicParameters();
                param.Add("@Name", name);
                param.Add("@Address", address);
                param.Add("@State", state);
                param.Add("@Zip", zip);
                param.Add("@Phone", phone);
                param.Add("@Category", category);
                param.Add("@Radius", miles);
                param.Add("@CategoryId", categoryId);
                param.Add("@ParentCategotyId", parentCategoryId);
                param.Add("@PartnerComprehensiveCare", isPartnerComprehensiveCare);
                param.Add("@PartnerCare", isPartnerCare);
                param.Add("@GroupAffiliation", isGroupaffiliation);
                param.Add("@NetworkPlan", isNetworkPlan);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("SearchMsApiPartyList", param, null, 0, commandType: CommandType.StoredProcedure);
                    //var result = conn.QueryMultiple("FastSearchMsApiParty_Test", param, commandType: CommandType.StoredProcedure);
                    providerData = result.Read<MsProviderListData>().ToList();

                    #region If Result not found in this radius then Again search with increase of 25 miles upto 100 miles
                    if (!providerData.Any())
                    {
                        if (miles < 100)
                        {
                            miles += 25;
                            goto NoProviderFound;
                        }
                    }
                    #endregion
                }

                if (providerData.Any())
                {
                    if (isPartnerComprehensiveCare == true && isPartnerCare == true)
                    {
                        if (isPartnerCare == true)
                        {
                            providerData = providerData.Where(p => p.IsComprehensiveCare == true || p.IsPartnerInCare == true).ToList();
                        }
                    }
                    else
                    {
                        if (isPartnerComprehensiveCare == true)
                        {
                            providerData = providerData.Where(p => p.IsComprehensiveCare == true).ToList();
                        }
                        if (isPartnerCare == true)
                        {
                            providerData = providerData.Where(p => p.IsComprehensiveCare == true || p.IsPartnerInCare == true).ToList();
                        }
                    }

                    //if (isGroupaffiliation == true)
                    //{
                    //    providerData = providerData.Where(p => p.GroupAffiliation != null && p.GroupAffiliation != "").ToList();
                    //}
                }
                #endregion
                _result.Flag = true;
                _result.ProvidersLists = providerData;
                _result.Message = providerData.Any() ? "Successfully retrieved provider list." : "No provider found for selected criteria.";
            }
            catch (Exception ex)
            {
                _result.Flag = false;
                _result.ProvidersLists = null;
                _result.Message = "Geeting an error while searchprovider, Error: " + ex.Message;
                LogFile.AddException("ProvidersDetailController SearchProvider", ex.Message);
            }
            //return _result;
            return await Task.FromResult(_result);
        }
    }

    #region Class
    public class MsProvidersListResult
    {
        public bool Flag { get; set; }
        public string Message { get; set; }
        public List<MsProviderListData> ProvidersLists { get; set; }
    }

    public class MsProviderListData
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phonenumber { get; set; }
        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
        //public string GroupAffiliation { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UntilDate { get; set; }
        public decimal? DistanceInMiles { get; set; }
    }
    #endregion
}