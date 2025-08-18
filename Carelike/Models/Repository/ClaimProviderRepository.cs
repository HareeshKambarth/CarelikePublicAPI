using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;

namespace Carelike.Models.Repository
{
    public class ClaimProviderRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly CarelikeThemeEntities _tDb = new CarelikeThemeEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region Registered Provider List
        public IEnumerable<RegisterProviderModel> RegisteredProviderList(string searchfilter, string sortCol, string sortOrder, int pagenumber, int pagesize)
        {
            var partyList = new List<RegisterProviderModel>();
            try
            {
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var roleId = (int)UserRole.ImporterCompany;
                    if (HttpContext.Current.Session["RoleId"] != null)
                    {
                        roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"]);
                    }

                    var param = new DynamicParameters();
                    param.Add("@PageSize", pagesize);
                    param.Add("@PageNumber", pagenumber);
                    param.Add("@RoleId", roleId);
                    var query = conn.Query<RegisterProviderModel>("Sp_GetRegisterdProviders", param, commandType: CommandType.StoredProcedure).ToList();
                    if (query.Any())
                    {
                        #region Searching
                        if (!string.IsNullOrEmpty(searchfilter))
                            query = query.Where(e => (!String.IsNullOrEmpty(e.DBAName) && e.DBAName.ToUpper().Contains(searchfilter.ToUpper()))
                                || (!String.IsNullOrEmpty(e.ProviderId.ToString()) && e.ProviderId.ToString().ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                        #endregion

                        #region Sorting Acs/Desc
                        if (sortOrder == "asc")
                        {
                            switch (sortCol)
                            {
                                case "0": /*-------Party Id-----------*/
                                    query = query.OrderByDescending(e => e.ProviderId).ToList();
                                    break;
                                case "1": /*-------Party Name-----------*/
                                    query = query.OrderBy(e => e.DBAName).ToList();
                                    break;
                            }
                        }
                        else
                        {
                            switch (sortCol)
                            {
                                case "0": /*-------Party Id-----------*/
                                    query = query.OrderByDescending(e => e.ProviderId).ToList();
                                    break;
                                case "1": /*-------Party Name-----------*/
                                    query = query.OrderByDescending(e => e.DBAName).ToList();
                                    break;
                            }
                        }
                        #endregion

                        partyList = query;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository RegisteredProviderList ", ex.Message);
            }
            return partyList;
        }
        #endregion

        public CompareProviderModel GetCompareData(string partyId, int userId, string nextPartyId)
        {
            try
            {
                var cmpData = new CompareProviderModel();
                var stageList = new List<StageProviderModel>();
                var legacyList = new List<LegacyProviderModel>();
                var claimDate = DateTime.Now;
                var data = new RegisterProviderModel();
                var param = new DynamicParameters();
                param.Add("@ProviderId", partyId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var query = conn.Query<RegisterProviderModel>("Sp_GetRegisterdProviderById", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (query != null)
                    {
                        data = query;
                    }
                }
                userId = GetCompanyUserId(userId);
                if (data != null)
                {
                    var szip = SplitZip(data.PostalCode);
                    #region Address Standrization
                    if (data.IsMelissaVerified == false && !string.IsNullOrEmpty(data.Address))
                    {
                        data = IsMelissaVerified(data);
                    }
                    #endregion

                    #region Staging Data
                    var stageData = new StageProviderModel
                    {
                        PartyId = data.ProviderId,
                        Name = data.DBAName,
                        SpAddress = !string.IsNullOrEmpty(data.Address) ? data.Address : "",
                        SpCity = !string.IsNullOrEmpty(data.City) ? data.City : "",
                        SpState = !string.IsNullOrEmpty(data.State) ? data.State : "",
                        SpZip = !string.IsNullOrEmpty(szip) ? szip : "",
                        Phone = !string.IsNullOrEmpty(data.PhoneNumber) ? data.PhoneNumber : "",
                        Fax = !string.IsNullOrEmpty(data.Fax) ? data.Fax : "",
                        Email = data.EmailId,
                        Category = !string.IsNullOrEmpty(data.CategoryName) ? data.CategoryName : "",
                        IsMelissaVerified = data.IsMelissaVerified,
                        SpCounty = data.County,
                        AptOrSuite = data.AptOrSuite,
                        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Assigning webiste value getting from the db table for the registered provider to the variable Website]
                        Website=data.Website
                    };
                    #endregion

                    stageList.Add(stageData);
                    cmpData.StageDataList = stageList;

                    #region Legacy Data
                    var lData = new List<GetLegacyDataByRules>();
                    //var lData = _db.GetLegacyDataByRules("", "", "", data.DBAName.Replace("'", "''").Replace("  ", " ").TrimStart(' ').TrimEnd(' '), "", "", "", "", "", "", "", "").Distinct().ToList();
                    var lparam1 = new DynamicParameters();
                    lparam1.Add("@ProfileDefinitionName", "");
                    lparam1.Add("@State", "");
                    lparam1.Add("@Rule", "");
                    lparam1.Add("@Name", data.DBAName.Replace("'", "''").Replace("  ", " ").TrimStart(' ').TrimEnd(' '));
                    lparam1.Add("@PAddress", "");
                    lparam1.Add("@PZip", "");
                    lparam1.Add("@MAddress", "");
                    lparam1.Add("@MZip", "");
                    lparam1.Add("@Phone", "");
                    lparam1.Add("@Fax", "");
                    lparam1.Add("@Email", "");
                    lparam1.Add("@LicenseNumber", "");
                    lparam1.Add("@FileId", 0);
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        //Added for handling connection time out in dev environment
                        var db = new CareLikeDbEntities();
                        var dbcontextadapter = (IObjectContextAdapter)db;
                        dbcontextadapter.ObjectContext.CommandTimeout = 3600;
                        lData = conn.Query<GetLegacyDataByRules>("GetLegacyDataByRules", lparam1, commandType: CommandType.StoredProcedure).Distinct().ToList();
                    }

                    if (lData.Any())
                    {
                        #region Set Order
                        try
                        {
                            if (stageData != null)
                            {
                                if (!string.IsNullOrEmpty(stageData.Phone))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Phone.IndexOf(!string.IsNullOrEmpty(l.LPhone) ? l.LPhone : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LPhone) ? l.LPhone : ""; var index = indexData.IndexOf(stageData.Phone); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Fax))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Fax.IndexOf(!string.IsNullOrEmpty(l.Fax) ? l.Fax : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.Fax) ? l.Fax : ""; var index = indexData.IndexOf(stageData.Fax); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Email))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Email.IndexOf(!string.IsNullOrEmpty(l.LEmail) ? l.LEmail : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LEmail) ? l.LEmail : ""; var index = indexData.IndexOf(stageData.Email); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.Name))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Name.IndexOf(!string.IsNullOrEmpty(l.LName) ? l.LName : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LName) ? l.LName : ""; var index = indexData.IndexOf(stageData.Name); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpAddress))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpAddress.IndexOf(!string.IsNullOrEmpty(l.LpAddress) ? l.LpAddress : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpAddress) ? l.LpAddress : ""; var index = indexData.IndexOf(stageData.SpAddress); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpCity))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpCity.IndexOf(!string.IsNullOrEmpty(l.LpCity) ? l.LpCity : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpCity) ? l.LpCity : ""; var index = indexData.IndexOf(stageData.SpCity); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpState))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpState.IndexOf(!string.IsNullOrEmpty(l.LpState) ? l.LpState : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpState) ? l.LpState : ""; var index = indexData.IndexOf(stageData.SpState); return index == -1 ? int.MaxValue : index; }).ToList();
                                }

                                if (!string.IsNullOrEmpty(stageData.SpZip))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.SpZip.IndexOf(!string.IsNullOrEmpty(l.LpZip) ? l.LpZip : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LpZip) ? l.LpZip : ""; var index = indexData.IndexOf(stageData.SpZip); return index == -1 ? int.MaxValue : index; }).ToList();
                                }
                                //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals 
                                if (!string.IsNullOrEmpty(stageData.Website))
                                {
                                    lData = lData.OrderBy(l => { var index = stageData.Website.IndexOf(!string.IsNullOrEmpty(l.LWebsiteUrl) ? l.LWebsiteUrl : ""); return index == -1 ? int.MaxValue : index; }).ToList();
                                    lData = lData.OrderBy(l => { var indexData = !string.IsNullOrEmpty(l.LWebsiteUrl) ? l.LWebsiteUrl : ""; var index = indexData.IndexOf(stageData.Website); return index == -1 ? int.MaxValue : index; }).ToList();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("ClaimProviderRepository GetCompareData Set Order region", ex.Message);
                        }
                        #endregion

                        foreach (var matchData in lData)
                        {
                            bool isExpired = false;
                            if (matchData != null)
                            {
                                try
                                {
                                    if (!string.IsNullOrEmpty(matchData.UntilDate.ToString()) && matchData.UntilDate < DateTime.Now)
                                    {
                                        isExpired = true;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogFile.AddException("ClaimProviderRepository GetCompareData isExpired", ex.Message + " Value- UntilDate: " + matchData.UntilDate.ToString());
                                }

                                var pzip = SplitZip(matchData.LpZip);
                                var legacyData = new LegacyProviderModel
                                {
                                    LPartyId = matchData.LPartyId,
                                    LName = !string.IsNullOrEmpty(matchData.LName) ? matchData.LName : "",
                                    LpAddress = !string.IsNullOrEmpty(matchData.LpAddress) ? matchData.LpAddress : "",
                                    LpCity = !string.IsNullOrEmpty(matchData.LpCity) ? matchData.LpCity : "",
                                    LpState = !string.IsNullOrEmpty(matchData.LpState) ? matchData.LpState : "",
                                    LpZip = !string.IsNullOrEmpty(pzip) ? pzip : "",
                                    LpCounty = !string.IsNullOrEmpty(matchData.LpCounty) ? matchData.LpCounty : "",
                                    LPhone = !string.IsNullOrEmpty(matchData.LPhone) ? matchData.LPhone : "",
                                    LCategory = !string.IsNullOrEmpty(matchData.LCategory) ? matchData.LCategory : "",
                                    LEmail = !string.IsNullOrEmpty(matchData.LEmail) ? matchData.LEmail : "",
                                    LFax = !string.IsNullOrEmpty(matchData.Fax) ? matchData.Fax : "",
                                    IsClaimed = !string.IsNullOrEmpty(matchData.ClaimedStatus),
                                    //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals (Adding Legacy Website field to the model) 
                                    LWebsite= !string.IsNullOrEmpty(matchData.LWebsiteUrl) ? matchData.LWebsiteUrl : "",
                                    ClaimDate = claimDate,
                                    IsExpired = isExpired
                                };

                                legacyList.Add(legacyData);
                            }
                        }
                    }
                    cmpData.LegacyDataList = legacyList;
                    #endregion
                    return cmpData;
                }
                return null;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository GetCompareData", ex.Message + ", InnerException: " + ex.InnerException + ", StakeTrace: " + ex.StackTrace);
                return null;
            }
        }

        public List<SearchedLegacyProviderModel> GetSearchedList(SearchFeed model)
        {
            var searchedData = new List<SearchedLegacyProviderModel>();
            try
            {
                //var db = new CareLikeDbEntities();
                //var dbcontextadapter = (IObjectContextAdapter)db;
                //dbcontextadapter.ObjectContext.CommandTimeout = 180;
                //var data = db.GetLegacyDataBySearch(model.SearchProviderName, model.SearchProviderId, model.SearchAddress, model.SearchCity, model.SearchState, model.SearchCounty, model.SearchZip, model.SearchPhone, model.SearchFax, model.SearchEmail, model.SearchWebsite, model.SearchLicenceId, model.SearchLicenceNumber).ToList();
                var data = new List<GetLegacyDataResult>();
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("@Id", model.SearchProviderId);
                    param.Add("@Name", model.SearchProviderName);
                    param.Add("@Address", model.SearchAddress);
                    param.Add("@Zip", model.SearchZip);
                    param.Add("@Phone", model.SearchPhone);
                    param.Add("@City", model.SearchCity);
                    param.Add("@State", model.SearchState);
                    param.Add("@Fax", model.SearchFax);
                    param.Add("@County", model.SearchCounty);
                    data = conn.Query<GetLegacyDataResult>("GetLegacyDataBySearch_Claim", param, commandType: CommandType.StoredProcedure).ToList();

                    if (data.Any())
                    {
                        foreach (var item in data)
                        {
                            var pzip = SplitZip(item.LpZip);
                            bool isExpired = false;
                            try
                            {
                                if (!string.IsNullOrEmpty(item.UntilDate.ToString()) && item.UntilDate < DateTime.Now)
                                {
                                    isExpired = true;
                                }
                            }
                            catch { }
                            var searchData = new SearchedLegacyProviderModel
                            {
                                PartyId = item.LPartyId,
                                Name = !string.IsNullOrEmpty(item.LName) ? item.LName : "",
                                PAddress = !string.IsNullOrEmpty(item.LpAddress) ? item.LpAddress : "",
                                PCity = !string.IsNullOrEmpty(item.LpCity) ? item.LpCity : "",
                                PState = !string.IsNullOrEmpty(item.LpState) ? item.LpState : "",
                                PZip = !string.IsNullOrEmpty(pzip) ? pzip : "",
                                PCounty = !string.IsNullOrEmpty(item.LpCounty) ? item.LpCounty : "",
                                Phone = !string.IsNullOrEmpty(item.LPhone) ? item.LPhone : "",
                                Category = !string.IsNullOrEmpty(item.LCategory) ? item.LCategory : "",
                                Email = !string.IsNullOrEmpty(item.LEmail) ? item.LEmail : "",
                                ExpiredDate = !string.IsNullOrEmpty(item.UntilDate.ToString()) ? Convert.ToDateTime(item.UntilDate) : (DateTime?)null,
                                IsExpired = isExpired,
                                IsClaimed = item.IsClaimed
                            };
                            searchedData.Add(searchData);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository GetSearchedList ", ex.Message);
            }
            return searchedData;
        }

        public string SplitZip(string postalCode)
        {
            var zip = postalCode;
            try
            {
                if (postalCode.Contains('-'))
                {
                    zip = postalCode.Split('-')[0];
                }
            }
            catch
            {
                zip = postalCode;
            }
            return zip;
        }

        public int GetCompanyUserId(int? userId)
        {
            int uid = 0;
            try
            {
                var adminUserData = _dbTheme.Tbl_AdminPanelUserMaster.Find(userId);
                if (adminUserData != null)
                {
                    if (adminUserData.ImporterUserId != null)
                    {
                        if (adminUserData.CreatedBy != null) uid = (int)adminUserData.CreatedBy;
                    }
                }
            }
            catch { }

            if (uid == 0)
            {
                uid = (int)userId;
            }
            return uid;
        }

        #region Save Feed Action
        public bool SaveFeed(FeedProvider feedData)
        {
            try
            {
                var roleId = (int)UserRole.ImporterCompany;
                if (HttpContext.Current.Session["RoleId"] != null)
                {
                    roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"]);
                }
                var importProviderId = feedData.ImporterProviderId;
                if (feedData.ActionId == (int)FeedAction.Commit)
                {
                    #region Update Merge
                    string QueryString = "";
                    var isUpdated = false;
                    var legacyProviderId = feedData.LegacyProviderId;
                    string aptoursuit = "", createdBy = "";
                    double? latitude = null, longitude = null;
                    var registeredData = _db.RegisterProviders.FirstOrDefault(p => p.ProviderId == importProviderId);
                    if (registeredData != null)
                    {
                        latitude = registeredData.Latitude;
                        longitude = registeredData.Longitude;
                        aptoursuit = registeredData.AptOrSuite;
                        createdBy = registeredData.CreatedBy;
                    }
                    var hasData = _db.Providers.FirstOrDefault(p => p.ProviderId == feedData.LegacyProviderId);
                    if (hasData != null)
                    {
                        legacyProviderId = hasData.ProviderId;
                        if (!string.IsNullOrEmpty(feedData.EName) && hasData.DBAName != feedData.EName)
                        {
                            hasData.DBAName = feedData.EName;
                            hasData.ModifiedDate = DateTime.Now;
                            _db.Entry(hasData).State = EntityState.Modified;
                            _db.SaveChanges();
                            isUpdated = true;
                            //QueryString += "  Update [dbo].[Provider] SET [DBAName] = '" + feedData.EName + "', ModifiedDate = Getdate() where [ProviderId]='" + legacyProviderId + "'  ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EPhysicalAddress))
                        {
                            string geolocation = "", legacyAddressQuery = "";
                            geolocation = " Declare @GeoLocation geography    SET @GeoLocation= geography::Point(" + latitude + ", " + longitude + ", 4326)  ";
                            legacyAddressQuery = "  Update top(1) [dbo].[ProviderAddress] SET [Address] = '" + feedData.EPhysicalAddress + "', [City] = '" + feedData.EPhysicalCity + "',  [State] = '" + feedData.EPhysicalState + "',  [PostalCode] = '" + feedData.EPhysicalZip + "', [County] = '" + feedData.EPhysicalCounty + "', [AptOrSuite] = '" + aptoursuit + "', Latitude = " + latitude + ", Longitude = " + longitude + ", GeoLocation = @GeoLocation, ModifiedDate = Getdate() where [ProviderId]='" + legacyProviderId + "' and AddressTypeId = " + (int)Enum.ProviderAddressTypeEnum.Physical_Address + "; ";
                            QueryString += geolocation + legacyAddressQuery + "   ";
                            //QueryString += "  Update top(1) [dbo].[ProviderAddress] SET [Address] = '" + feedData.EPhysicalAddress + "', [City] = '" + feedData.EPhysicalCity + "',  [State] = '" + feedData.EPhysicalState + "',  [PostalCode] = '" + feedData.EPhysicalZip + "', [County] = '" + feedData.EPhysicalCounty + "', ModifiedDate = Getdate() where [ProviderId]='" + legacyProviderId + "' and AddressTypeId = " + (int)Enum.ProviderAddressTypeEnum.Physical_Address + "; ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EEmail))
                        {
                            var hasEmailData = _db.ProviderEmails.FirstOrDefault(p => p.ProviderId == legacyProviderId && p.EmailTypeId == 1);
                            if (hasEmailData != null)
                                QueryString += "  Update Top(1) [dbo].[ProviderEmail] SET [EmailAddress] = '" + feedData.EEmail + "', ModifiedDate = Getdate() where [ProviderId]='" + legacyProviderId + "' and EmailTypeId=1; ";
                            else
                                QueryString += " INSERT INTO [dbo].[ProviderEmail]([EmailId],[ProviderId],[EmailTypeId],[EmailAddress],[CreatedDate])" +
                                " VALUES ('" + Guid.NewGuid().ToString() + "','" + legacyProviderId + "',1,'" + feedData.EEmail + "',Getdate()); ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EPhone))
                        {
                            var hasFaxData = _db.ProviderPhones.FirstOrDefault(p => p.ProviderId == legacyProviderId && p.PhoneTypeId == 2);
                            if (hasFaxData != null)
                                QueryString += "  Update Top(1) [dbo].[ProviderPhone] SET [PhoneNumber] = '" + feedData.EPhone.ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', ModifiedDate = Getdate() where [ProviderId]='" + legacyProviderId + "' and PhoneTypeId=" + (int)Enum.ProviderPhoneTypeEnum.Phone + "; ";
                            else
                                QueryString += "  INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                           " VALUES('" + Guid.NewGuid().ToString() + "','" + legacyProviderId + "'," + (int)ProviderPhoneTypeEnum.Phone + ",'" + feedData.EPhone.ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',GetDate()); ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EFax))
                        {
                            var hasFaxData = _db.ProviderPhones.FirstOrDefault(p => p.ProviderId == legacyProviderId && p.PhoneTypeId == 4);
                            if (hasFaxData != null)
                                QueryString += "  Update Top(1) [dbo].[ProviderPhone] SET [PhoneNumber] = '" + feedData.EFax.ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "', ModifiedDate = GetDate() where [ProviderId]='" + legacyProviderId + "' and PhoneTypeId=" + (int)Enum.ProviderPhoneTypeEnum.Fax + "; ";
                            else
                                QueryString += "  INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                           " VALUES ('" + Guid.NewGuid().ToString() + "','" + legacyProviderId + "'," + (int)ProviderPhoneTypeEnum.Fax + ",'" + feedData.EFax.ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',GetDate()); ";
                        }

                        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Saving or Updating Provider WebsiteURL details to the ProviderSocialMedia table] (Start)
                        if (!string.IsNullOrEmpty(feedData.EWebsite))
                        {
                            var hasEmailData = _db.ProviderSocialMedias.FirstOrDefault(p => p.ProviderId == legacyProviderId && p.SocialMediaTypeId == 1);
                            if (hasEmailData != null)
                                QueryString += "  Update Top(1) [dbo].[ProviderSocialMedia] SET [SocialMediaLink] = '" + feedData.EWebsite + "', ModifiedDate = Getdate() where [ProviderId]='" + legacyProviderId + "' and SocialMediaTypeId=1; ";
                            else
                                QueryString += " INSERT INTO [dbo].[ProviderSocialMedia]([SocialMediaId],[ProviderId],[SocialMediaTypeId],[SocialMediaLink],[CreatedDate])" +
                                " VALUES ('" + Guid.NewGuid().ToString() + "','" + legacyProviderId + "',1,'" + feedData.EWebsite.Trim() + "',Getdate()); ";
                        }
                        //End
                    }
                    if (!string.IsNullOrEmpty(QueryString))
                    {
                        try
                        {
                            var res = _db.Database.ExecuteSqlCommand(QueryString);
                            isUpdated = true;
                        }
                        catch (Exception ex)
                        {
                            //isUpdated = false;
                            LogFile.AddException("ClaimProviderRepository SaveFeed Update", ex.Message);
                        }
                    }
                    if (isUpdated)
                    {
                        #region Save Profile and Subscription
                        try
                        {
                            var param = new DynamicParameters();
                            param.Add("@ClaimProviderId", importProviderId);
                            param.Add("@LegacyProviderId", legacyProviderId);
                            param.Add("@Type", "Update");
                            using (var conn = CommonDataOperations.GetConnection())
                            {
                                //Added for handling connection time out in dev environment
                                var db = new CareLikeDbEntities();
                                var dbcontextadapter = (IObjectContextAdapter)db;
                                dbcontextadapter.ObjectContext.CommandTimeout = 3600;
                                var query = conn.Query("SpSaveClaimProviderProfile", param, commandType: CommandType.StoredProcedure);
                            }
                        }
                        catch (Exception ex) { LogFile.AddException("ClaimProviderRepository SaveFeed Save ProviderProfile", ex.Message); }
                        #endregion

                        try
                        {
                            string updateQuery = "Update RegisterProvider set IsApproved = 1, ModifiedDate = GETDATE() where ProviderId = '" + importProviderId + "'";
                            _db.Database.ExecuteSqlCommand(updateQuery);
                        }
                        catch (Exception ex) { LogFile.AddException("ClaimProviderRepository SaveFeed Update RegisterProvider", ex.Message); }

                        #region Send Email
                        string emails = "carelikebacklog@gmail.com";
                        if (!string.IsNullOrEmpty(feedData.EEmail))
                        {
                            emails = feedData.EEmail;
                        }
                        //string providerEmail = GetEmailOfProvider(importProviderId);
                        //if (!string.IsNullOrEmpty(providerEmail))
                        //{
                        //    emails += providerEmail + ";";
                        //}
                        string partyName = "";
                        var registredUser = GetEmailOfProvider(importProviderId);
                        if (registredUser != null)
                        {
                            partyName = registredUser.PartyName;
                            if (string.IsNullOrEmpty(feedData.EEmail) && !string.IsNullOrEmpty(registredUser.Email))
                            {
                                emails = registredUser.Email;
                            }
                        }
                        if (string.IsNullOrEmpty(partyName))
                        {
                            partyName = feedData.EName;
                        }

                        string emailBody = "Update";
                        try
                        {
                            if (roleId == (int)UserRole.MsSociety)
                            {
                                emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\MsClaimApproved.html"));
                            }
                            else if (roleId == (int)UserRole.AutismSpeaks) // HL-1029 condition added  for setting  As claim approved email template  
                            {
                                emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\AsClaimApproved.html"));
                            } // HL-1029 Ends 
                            else
                            {
                                emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\ClaimApproved.html"));
                            }
                            emailBody = emailBody.Replace("{RegisteredName}", partyName);
                            emailBody = emailBody.Replace("{Commnet}", !string.IsNullOrEmpty(feedData.Comment) ? feedData.Comment : "");
                        }
                        catch (Exception ex) { LogFile.AddException("ClaimProviderRepository SaveFeed update emailBody", ex.Message); }
                        if (roleId == (int)UserRole.AutismSpeaks) // HL-1029 condition added for As claim approve mail subject
                        {
                            IsSentReviewEmail("Your Approved Listing with Autism Speaks", emails, emailBody);
                        }
                        else // HL-1029 condition added for other claim  mail subject
                        {
                            IsSentReviewEmail("Your Approved claim listing with Carelike", emails, emailBody);
                        }
                        return true;
                        #endregion
                    }
                }
                #endregion

                else if (feedData.ActionId == (int)FeedAction.New)
                {
                    #region Insert New
                    var isInserted = false;
                    string aptoursuit = "", createdBy = "";
                    double? latitude = null, longitude = null;
                    var registeredData = _db.RegisterProviders.FirstOrDefault(p => p.ProviderId == importProviderId);
                    if (registeredData != null)
                    {
                        latitude = registeredData.Latitude;
                        longitude = registeredData.Longitude;
                        aptoursuit = registeredData.AptOrSuite;
                        createdBy = registeredData.CreatedBy;
                    }

                    
                    var hasData = _db.Providers.FirstOrDefault(p => p.ProviderId == importProviderId);
                    if (hasData == null)
                    {
                        if (!string.IsNullOrEmpty(feedData.EName))
                        {
                            GoToNewClaimProvider:
                            try
                            {
                                var epicbaseproviderMax = _db.Providers.Where(b => b.EpicBaseProviderId != null).Max(p => p.EpicBaseProviderId);
                                if (epicbaseproviderMax != null && epicbaseproviderMax >= 0)
                                {
                                    epicbaseproviderMax = epicbaseproviderMax + 1;
                                    var provider = new Provider
                                    {
                                        ProviderId = feedData.ImporterProviderId,
                                        DBAName = feedData.EName,
                                        IsRemoved = false,
                                        CreatedDate = DateTime.Now,
                                        DisplayOnMs = true,
                                        CreatedBy = createdBy,
                                        EpicBaseProviderId = epicbaseproviderMax
                                    };
                                    _db.Providers.Add(provider);
                                    _db.SaveChanges();
                                    feedData.LegacyProviderId = provider.ProviderId;
                                    isInserted = true;
                                }
                                else
                                {
                                    goto GoToNewClaimProvider;
                                }
                            }
                            catch
                            {
                                goto GoToNewClaimProvider;
                            }
                        }

                        string commonQuery = "";
                        if (!string.IsNullOrEmpty(feedData.EPhysicalAddress))
                        {
                            string geolocation = "", legacyAddressQuery = "";
                            if (latitude != null && longitude != null)
                            {
                                geolocation = " Declare @GeoLocation geography    SET @GeoLocation= geography::Point(" + latitude + ", " + longitude + ", 4326)  ";
                                legacyAddressQuery = geolocation + "  INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],AptOrSuite,Latitude,Longitude,GeoLocation,[CreatedDate]) " +
                                " VALUES ('" + Guid.NewGuid().ToString() + "','" + importProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Physical_Address + ",'" + feedData.EPhysicalAddress + "','" + feedData.EPhysicalZip + "','" + feedData.EPhysicalCity + "','" + feedData.EPhysicalState + "','','" + aptoursuit + "'," + latitude + "," + longitude + ",@GeoLocation,Getdate());  ";
                            }
                            else
                            {
                                legacyAddressQuery = " INSERT INTO [dbo].[ProviderAddress]([AddressId],[ProviderId],[AddressTypeId],[Address],[PostalCode],[City],[State],[County],AptOrSuite,[CreatedDate]) " +
                                " VALUES ('" + Guid.NewGuid().ToString() + "','" + importProviderId + "'," + (int)Enum.ProviderAddressTypeEnum.Physical_Address + ",'" + feedData.EPhysicalAddress + "','" + feedData.EPhysicalZip + "','" + feedData.EPhysicalCity + "','" + feedData.EPhysicalState + "','" + feedData.EPhysicalCounty + "','" + aptoursuit + "',Getdate());  ";
                            }
                            commonQuery += legacyAddressQuery + "   ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EPhone))
                        {
                            string legacyPhoneQuery = " INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                   " VALUES ('" + Guid.NewGuid().ToString() + "','" + importProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.Phone + ",'" + feedData.EPhone.ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',Getdate()); ";

                            commonQuery += legacyPhoneQuery + "   ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EFax))
                        {
                            string legacyPhoneQuery = " INSERT INTO [dbo].[ProviderPhone]([PhoneId],[ProviderId],[PhoneTypeId],[PhoneNumber],[CreatedDate]) " +
                                   " VALUES ('" + Guid.NewGuid().ToString() + "','" + importProviderId + "'," + (int)Enum.ProviderPhoneTypeEnum.Fax + ",'" + feedData.EFax.ToString().Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "") + "',Getdate()); ";
                            commonQuery += legacyPhoneQuery + "   ";
                        }
                        if (!string.IsNullOrEmpty(feedData.EEmail))
                        {
                            string legacyEmailQuery = " INSERT INTO [dbo].[ProviderEmail]([EmailId],[ProviderId],[EmailTypeId],[EmailAddress],[CreatedDate])" +
                                " VALUES ('" + Guid.NewGuid().ToString() + "','" + importProviderId + "',1,'" + feedData.EEmail + "',Getdate()); ";
                            commonQuery += legacyEmailQuery + "   ";
                        }

                        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Saving Provider WebsiteURL details to the ProviderSocialMedia table]
                        if (!string.IsNullOrEmpty(feedData.EWebsite))
                        {
                           

                            string legacyEmailQuery = " INSERT INTO [dbo].[ProviderSocialMedia]([SocialMediaId],[ProviderId],[SocialMediaTypeId],[SocialMediaLink],[CreatedDate])" +
                                " VALUES ('" + Guid.NewGuid().ToString() + "','" + importProviderId + "',1,'" + feedData.EWebsite.Trim() + "',Getdate()); ";
                            commonQuery += legacyEmailQuery + "   ";
                        }
                        //End

                        if (!string.IsNullOrEmpty(commonQuery))
                        {
                            try
                            {
                                _db.Database.ExecuteSqlCommand(commonQuery);
                                isInserted = true;
                                using (var conn = CommonDataOperations.GetConnection())
                                {
                                    var query = conn.Query("Select ProviderId from ProviderAddress Where ProviderId = '" + feedData.LegacyProviderId + "' and AddressTypeId = 1 and IsSecondary = 0").FirstOrDefault();
                                    if (query != null)
                                    {
                                        isInserted = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                //isInserted = false;
                                LogFile.AddException("ClaimProviderRepository SaveFeed Update RegisterProvider", ex.Message);
                            }

                            if (isInserted == true)
                            {
                                try
                                {
                                    string updateQuery = "Update RegisterProvider set IsApproved = 1, ModifiedDate = GETDATE() where ProviderId = '" + importProviderId + "'";
                                    _db.Database.ExecuteSqlCommand(updateQuery);
                                }
                                catch { }
                            }

                            #region Save Profile and Subscription
                            try
                            {
                                var param = new DynamicParameters();
                                param.Add("@ClaimProviderId", importProviderId);
                                param.Add("@LegacyProviderId", importProviderId);
                                param.Add("@Type", "New");
                                using (var conn = CommonDataOperations.GetConnection())
                                {
                                    //Added for handling connection time out in dev environment
                                    var db = new CareLikeDbEntities();
                                    var dbcontextadapter = (IObjectContextAdapter)db;
                                    dbcontextadapter.ObjectContext.CommandTimeout = 3600;
                                    var query = conn.Query("SpSaveClaimProviderProfile", param, commandType: CommandType.StoredProcedure);
                                }
                            }
                            catch (Exception ex) { LogFile.AddException("ClaimProviderRepository SaveFeed Save ProviderProfile", ex.Message); }
                            #endregion
                        }
                    }

                    if (isInserted)
                    {
                        string emails = "carelikebacklog@gmail.com";
                        if (!string.IsNullOrEmpty(feedData.EEmail))
                        {
                            emails = feedData.EEmail;
                        }

                        //string providerEmail = GetEmailOfProvider(importProviderId);
                        //if (!string.IsNullOrEmpty(providerEmail))
                        //{
                        //    emails += providerEmail + ";";
                        //}
                        string partyName = "";
                        var registredUser = GetEmailOfProvider(importProviderId);
                        if (registredUser != null)
                        {
                            partyName = registredUser.PartyName;
                            if (string.IsNullOrEmpty(feedData.EEmail) && !string.IsNullOrEmpty(registredUser.Email))
                            {
                                emails = registredUser.Email;
                            }
                        }

                        

                        if (string.IsNullOrEmpty(partyName))
                        {
                            partyName = feedData.EName;
                        }

                        #region Send Email
                        string emailBody = "New";
                        try
                        {
                            if (roleId == (int)UserRole.MsSociety)
                            {
                                emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\MsClaimApproved.html"));
                            }
                            else if (roleId == (int)UserRole.AutismSpeaks) // HL-1029 condition added  for setting  As claim approved email template  
                            {
                                emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\AsClaimApproved.html"));
                            }
                            // HL-1029 ends     
                            else
                            {
                                emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\ClaimApproved.html"));
                            }
                            emailBody = emailBody.Replace("{RegisteredName}", partyName);
                            emailBody = emailBody.Replace("{Commnet}", !string.IsNullOrEmpty(feedData.Comment) ? feedData.Comment : "");
                        }
                        catch (Exception ex) { LogFile.AddException("ClaimProviderRepository SaveFeed New emailBody", ex.Message); }
                        if (roleId == (int)UserRole.AutismSpeaks) // HL-1029 condition added for As claim approve mail subject
                        {
                            IsSentReviewEmail("Your Approved Listing with Autism Speaks", emails, emailBody);
                        }
                        else // HL-1029 condition added for other claim  mail subject
                        {
                            IsSentReviewEmail("Your Approved claim listing with Carelike", emails, emailBody);
                        }
                        return true;
                        #endregion
                    }
                    #endregion
                }
                else if (feedData.ActionId == (int)FeedAction.Reject)
                {
                    #region Reject Party
                    string updateQuery = "Update RegisterProvider set IsApproved = 0 where ProviderId = '" + importProviderId + "'";
                    _db.Database.ExecuteSqlCommand(updateQuery);

                    string emails = "carelikebacklog@gmail.com";
                    if (!string.IsNullOrEmpty(feedData.EEmail))
                    {
                        emails = feedData.EEmail;
                    }

                    string partyName = "";
                    var registredUser = GetEmailOfProvider(importProviderId);
                    if (registredUser != null)
                    {
                        partyName = registredUser.PartyName;
                        if (string.IsNullOrEmpty(feedData.EEmail) && !string.IsNullOrEmpty(registredUser.Email))
                        {
                            emails = registredUser.Email;
                        }
                    }
                    if (string.IsNullOrEmpty(partyName))
                    {
                        partyName = feedData.EName;
                    }
                    #endregion

                    #region Send Email
                    string emailBody = "Rejected";
                    try
                    {
                        if (roleId == (int)UserRole.MsSociety)
                        {
                            emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\MsClaimRejected.html"));
                        }
                        else if (roleId == (int)UserRole.AutismSpeaks) // HL-1029 condition added  for setting  As claim reject email template  
                        {
                            emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\AsClaimRejected.html"));
                        } // HL-1029 Ends  
                        else
                        {
                            emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\ClaimRejected.html"));
                        }
                        emailBody = emailBody.Replace("{RegisteredName}", partyName);
                        emailBody = emailBody.Replace("{Commnet}", !string.IsNullOrEmpty(feedData.Comment) ? feedData.Comment : "");
                    }
                    catch { }
                    if (roleId == (int)UserRole.AutismSpeaks) // HL-1029 condition added for As claim reject mail subject
                    {
                        IsSentReviewEmail("Your Listing with Autism Speaks", emails, emailBody);
                    }
                    else // HL-1029 condition added for other claim  mail subject
                    {
                        IsSentReviewEmail("Your Carelike Directory", emails, emailBody);
                    }
                    return true;
                    #endregion
                }
                else if (feedData.ActionId == (int)FeedAction.Escalate)
                {
                    #region Escalate Party to Ms People
                    var registeredData = _db.RegisterProviders.FirstOrDefault(p => p.ProviderId == importProviderId);
                    if (registeredData != null)
                    {
                        //registeredData.IsEscalated = true;
                        //registeredData.ModifiedDate = DateTime.Now;
                        //_db.Entry(registeredData).State = EntityState.Modified;
                        //_db.SaveChanges();

                        string updateQuery = "Update RegisterProvider set IsEscalated = 1, ModifiedDate = GETDATE() where ProviderId = '" + importProviderId + "'";
                        _db.Database.ExecuteSqlCommand(updateQuery);
                    }
                    return true;
                    #endregion
                }
                return false;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository SaveFeed ", ex.Message);
                return false;
            }
        }
        #endregion

        #region Get Creator Email
        public RegistredUserInfo GetEmailOfProvider(string partyId)
        {
            RegistredUserInfo registredUser = new RegistredUserInfo();
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProviderId", partyId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var query = conn.Query<RegistredUserInfo>("GetEmailOfRegisteredProvider", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (query != null)
                    {
                        registredUser = query;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository SaveFeed ", ex.Message);
                return registredUser;
            }
            return registredUser;
        }
        #endregion

        #region Send Email
        public bool IsSentReviewEmail(string subject, string toEmail, string emailBody)
        {
            LogFile.PrintLog("Start Sending Review Email for Claim Parties");
            bool isSend = false;
            try
            {
                var mailData = _tDb.Tbl_MailSettings.FirstOrDefault();
                if (mailData != null)
                {
                    #region Email Method


                    var userId = mailData.FromEmail;
                    var password = mailData.Password;

                 


                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var msg = new MailMessage
                    {
                        From = new MailAddress(userId, mailData.FromName),
                        Subject = subject,
                        Body = emailBody,
                        IsBodyHtml = true
                    };
                    msg.To.Add(toEmail);
                    var smtp = new SmtpClient
                    {
                        Host = mailData.ServerHost,
                        Port = (int)mailData.ServerPort,
                        Credentials = new NetworkCredential(userId, password),
                        EnableSsl = mailData.SSL
                    };
                    try
                    {
                        smtp.Send(msg);
                        LogFile.PrintLog("Email successfully send to: " + toEmail);
                        isSend = true;
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LogFile.PrintLog("Error while Sending Review Email for Claim Parties, Error: " + ex.Message + ", Inner Exception: " + ex.InnerException.ToString());
                        //return false;
                    }
                    #endregion                    
                }
                if (mailData != null && isSend == false)
                {
                    const string userId = "carelikebacklog@gmail.com";
                    const string password = "Carelike123$@!";
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var msg = new MailMessage
                    {
                        From = new MailAddress(userId, "CareLike Support"),
                        Subject = subject,
                        Body = emailBody,
                        IsBodyHtml = true
                    };
                    msg.To.Add(toEmail);
                    //try
                    //{
                    //    if (toEmail.Contains(";"))
                    //    {
                    //        var mailarr = toEmail.Split(';');
                    //        foreach (var item in mailarr)
                    //        {
                    //            if (!string.IsNullOrEmpty(item))
                    //            {
                    //                msg.To.Add(item.Replace(";", ""));
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        msg.To.Add(toEmail.Replace(";", ""));
                    //    }
                    //}
                    //catch
                    //{
                    //    if (toEmail.Contains(";"))
                    //    {
                    //        toEmail = toEmail.Split(';')[0];
                    //        msg.To.Add(toEmail.Replace(";", ""));
                    //    }
                    //}
                    var smtp = new SmtpClient
                    {
                        Host = "smtp.gmail.com",
                        Port = 587,
                        Credentials = new NetworkCredential(userId, password),
                        EnableSsl = true,
                        DeliveryMethod = SmtpDeliveryMethod.Network
                    };
                    smtp.Send(msg);
                    LogFile.PrintLog("End Sending Review Email for Claim Parties");
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository IsSentReviewEmail ", ex.Message + ", EmailAddresses: " + toEmail);
                return false;
            }
            return false;
        }
        #endregion

        #region Melissa Verification
        public RegisterProviderModel IsMelissaVerified(RegisterProviderModel registerProvider)
        {
            string partyId = "", partyName = "", address1 = "", city = "", state = "", postalCode = "";
            //double? latitude = null, longitude = null;
            try
            {
                partyId = registerProvider.ProviderId;
                partyName = registerProvider.DBAName;
                address1 = registerProvider.Address;
                city = registerProvider.City;
                state = registerProvider.State;
                postalCode = SplitZip(registerProvider.PostalCode);

                #region Old Code
                //var phyPostData = new MelissadataModel.PostData
                //{
                //    Actions = "Check",
                //    Columns = "Plus4,Suite,CountyName,Latitude,Longitude",
                //    TransmissionReference = "Sample",
                //    CustomerId = "114725804"
                //};

                //var recordList = new List<MelissadataModel.Records>();
                //if (!string.IsNullOrEmpty(address1))
                //{
                //    var phyRecord = new MelissadataModel.Records
                //    {
                //        RecordId = 1,
                //        CompanyName = partyName,
                //        AddressLine1 = address1,
                //        AddressLine2 = address2,
                //        City = city,
                //        State = state,
                //        PostalCode = postalCode
                //    };
                //    recordList.Add(phyRecord);
                //}

                //phyPostData.RecordsList = recordList;

                //if (phyPostData.RecordsList.Any())
                //{
                //    LogFile.PrintLog("Melissa Api for Party " + partyId);
                //    bool isVerified = false;
                //    var mData = Api.PersonatorApi(phyPostData, out isVerified);
                //    if (mData.Any() && isVerified)
                //    {
                //        var apiData = mData.FirstOrDefault(m => m.RecordId == "1");
                //        if (apiData != null)
                //        {
                //            var apiAddress1 = !string.IsNullOrEmpty(apiData.AddressLine1) ? apiData.AddressLine1 : "";
                //            var apiAddress2 = !string.IsNullOrEmpty(apiData.AddressLine2) ? apiData.AddressLine2 : "";
                //            var apiCity = !string.IsNullOrEmpty(apiData.City) ? apiData.City : "";
                //            var apiState = !string.IsNullOrEmpty(apiData.State) ? apiData.State : "";
                //            var apiAptOrSuite = !string.IsNullOrEmpty(apiData.Suite) ? apiData.Suite : "";
                //            var apiZipCode = !string.IsNullOrEmpty(apiData.PostalCode) ? apiData.PostalCode : "";

                //            var apiLatitude = !string.IsNullOrEmpty(apiData.Latitude) ? apiData.Latitude : "";
                //            var apiLongitude = !string.IsNullOrEmpty(apiData.Longitude) ? apiData.Longitude : "";
                //            try
                //            {
                //                if (!string.IsNullOrEmpty(apiLatitude))
                //                {
                //                    latitude = Convert.ToDouble(apiLatitude);
                //                }
                //                if (!string.IsNullOrEmpty(apiLongitude))
                //                {
                //                    longitude = Convert.ToDouble(apiLongitude);
                //                }
                //            }
                //            catch { }

                //            registerProvider.Address = apiAddress1;
                //            registerProvider.City = apiCity;
                //            registerProvider.State = apiState;
                //            registerProvider.PostalCode = apiZipCode;
                //            registerProvider.County = !string.IsNullOrEmpty(apiData.County) ? apiData.County : "";
                //            registerProvider.AptOrSuite = apiAptOrSuite;
                //            registerProvider.Latitude = latitude;
                //            registerProvider.Longitude = longitude;
                //            registerProvider.IsMelissaVerified = true;

                //            #region Update Melissa Physical Address
                //            try
                //            {
                //                var importerAdd = _db.RegisterProviders.FirstOrDefault(p => p.ProviderId == partyId);
                //                if (importerAdd != null)
                //                {
                //                    var param = new DynamicParameters();
                //                    param.Add("@ProviderId", partyId);
                //                    param.Add("@Address", apiAddress1);
                //                    param.Add("@City", city);
                //                    param.Add("@State", state);
                //                    param.Add("@PostalCode", apiZipCode);
                //                    param.Add("@AptOrSuite", apiAptOrSuite);
                //                    param.Add("@IsMelissaVerified", true);
                //                    param.Add("@Latitude", latitude);
                //                    param.Add("@Longitude", longitude);
                //                    using (var conn = CommonDataOperations.GetConnection())
                //                    {
                //                        conn.Query("UpdateRegisterProvider", param, commandType: CommandType.StoredProcedure);
                //                    }
                //                }
                //            }
                //            catch (Exception ex)
                //            {
                //                LogFile.AddException("Update Melissa Physical Address For partyId: " + partyId, ex.Message);
                //            }
                //            #endregion
                //        }
                //    }
                //}
                #endregion

                Melissa melissa = new Melissa();
                var verifiedAddress = melissa.MelissaVerifiedApi(address1, city, state, postalCode);
                if (verifiedAddress != null)
                {
                    registerProvider.Address = verifiedAddress.AddressLine1;
                    registerProvider.City = verifiedAddress.City;
                    registerProvider.State = verifiedAddress.State;
                    registerProvider.PostalCode = verifiedAddress.PostalCode;
                    registerProvider.County = !string.IsNullOrEmpty(verifiedAddress.County) ? verifiedAddress.County : "";
                    registerProvider.AptOrSuite = verifiedAddress.Suite;
                    registerProvider.Latitude = verifiedAddress.Latitude;
                    registerProvider.Longitude = verifiedAddress.Longitude;
                    registerProvider.IsMelissaVerified = true;

                    #region Update Melissa Physical Address
                    try
                    {
                        using (CareLikeDbEntities dbIum = new CareLikeDbEntities())
                        {
                            var importerAdd = dbIum.RegisterProviders.FirstOrDefault(p => p.ProviderId == partyId);
                            if (importerAdd != null)
                            {
                                var param = new DynamicParameters();
                                param.Add("@ProviderId", partyId);
                                param.Add("@Address", verifiedAddress.AddressLine1);
                                param.Add("@City", verifiedAddress.City);
                                param.Add("@State", verifiedAddress.State);
                                param.Add("@PostalCode", verifiedAddress.PostalCode);
                                param.Add("@AptOrSuite", verifiedAddress.Suite);
                                param.Add("@IsMelissaVerified", true);
                                param.Add("@Latitude", verifiedAddress.Latitude);
                                param.Add("@Longitude", verifiedAddress.Longitude);
                                using (var conn = CommonDataOperations.GetConnection())
                                {
                                    conn.Query("UpdateRegisterProvider", param, commandType: CommandType.StoredProcedure);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Update Melissa Physical Address For partyId: " + partyId, ex.Message);
                    }
                    #endregion
                }

            }
            catch (Exception ex)
            {
                LogFile.AddException("ClaimProviderRepository Update Melissa Physical Address For partyId: " + partyId, ex.Message + ", Detail-" + ex.InnerException + " , " + ex.StackTrace.ToString());
            }
            return registerProvider;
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