using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class SearchPartyRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly CarelikeThemeEntities _tDb = new CarelikeThemeEntities();

        #region Search Party
        #region Search Party List
        public List<SearchedPartyModel> GetSearchedList(SearchPartyModel model)
        {
            var searchedData = new List<SearchedPartyModel>();
            try
            {
                var db = new CareLikeDbEntities();
                var dbcontextadapter = (IObjectContextAdapter)db;
                dbcontextadapter.ObjectContext.CommandTimeout = 180;
                if (!string.IsNullOrEmpty(model.SearchText))
                {
                    if (model.SearchType != Convert.ToString((int)SearchType.Address))
                    {
                        model.SearchText = model.SearchText.TrimStart().TrimEnd().Replace("  ", " ").Replace(".", "");
                    }
                    else
                    {
                        model.SearchText = model.SearchText.TrimStart().TrimEnd().Replace("  ", " ");
                    }
                }

                //var data = db.SearchParty(model.SearchType, model.SearchText, model.SearchState).ToList();
                var userType = GetUserType();
                bool isMsUser = false;
                try
                {
                    if (userType == (int)WhitelistUserType.MsSociety)
                    {
                        isMsUser = true;
                    }
                }
                catch { }

                var resultList = new List<SearchResult>();
                var param = new DynamicParameters();
                param.Add("@SearchType", model.SearchType);
                param.Add("@SearchText", model.SearchText);
                param.Add("@SearchState", model.SearchState);
                param.Add("@IsMs", isMsUser);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("SearchParty", param, commandType: CommandType.StoredProcedure);
                    resultList = result.Read<SearchResult>().ToList();
                }

                if (resultList.Any())
                {
                    //var distData = data.GroupBy(m => new { m.PartyId, m.PartyName, m.Address, m.PhoneNumber, m.UntilDate, m.DuplicateCount }).Select(m => new { m.Key.PartyId, m.Key.PartyName, m.Key.Address, m.Key.PhoneNumber, m.Key.UntilDate, m.Key.DuplicateCount }).ToList();
                    foreach (var item in resultList)
                    {
                        //var isexp = false;
                        //if (item.UntilDate != null && item.UntilDate < DateTime.Now)
                        //{
                        //    isexp = true;
                        //}
                        var searchData = new SearchedPartyModel
                        {
                            PartyId = item.PartyId,
                            PartyName = !string.IsNullOrEmpty(item.PartyName) ? item.PartyName : "",
                            Address = !string.IsNullOrEmpty(item.Address) ? item.Address : "",
                            City = !string.IsNullOrEmpty(item.City) ? item.City : "",
                            State = !string.IsNullOrEmpty(item.State) ? item.State : "",
                            Zip = !string.IsNullOrEmpty(item.Zip) ? item.Zip : "",
                            Phone = !string.IsNullOrEmpty(item.PhoneNumber) ? item.PhoneNumber : "",
                            IsExpired = false,
                            IsRemoveRequestSent = IsRemoveRequest(item.PartyId),
                            IsPartnerInCare = item.IsPartnerInCare,
                            IsComprehensiveCare = item.IsComprehensiveCare,
                            UserType = userType
                        };
                        searchedData.Add(searchData);
                    }
                }
                if (searchedData.Any())
                    searchedData = searchedData.ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository GetSearchedList ", ex.Message);
            }
            return searchedData;
        }

        private bool IsRemoveRequest(string providerId)
        {
            var res = false;
            try
            {
                var data = _db.Tbl_ProviderRemoval.FirstOrDefault(p => p.ProviderId == providerId);
                if (data != null)
                {
                    res = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository IsRemoveRequest ", ex.Message);
            }
            return res;
        }
        #endregion

        #region Get Searched Party Data
        public SearchedPartyData GetPartyDetails(string partyId)
        {
            var party = new SearchedPartyData();
            try
            {
                #region Basic Info
                var basicData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                if (basicData != null)
                {
                    party.ProviderId = !string.IsNullOrEmpty(basicData.ProviderId) ? basicData.ProviderId : "";
                    party.ProviderName = !string.IsNullOrEmpty(basicData.DBAName) ? basicData.DBAName : "";
                    party.DisplayOnMs = basicData.DisplayOnMs;
                    //party.DisplayOnEpic = basicData.DisplayOnEpic;
                    //party.DisplayInEpicDownload = basicData.DisplayInEpicDownload;
                }
                party.UserType = GetUserType();

                var showparam = new DynamicParameters();
                showparam.Add("@ProviderId", partyId);
                showparam.Add("@UserType", party.UserType);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query<EpicShowHide>("GetEpicDisplayValue", showparam, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (result != null)
                    {
                        party.ShowInPortal = !string.IsNullOrEmpty(result.PortalApiKey) ? false : true;
                        party.ShowInDownload = !string.IsNullOrEmpty(result.DownloadApiKey) ? false : true;
                    }
                }

                var param = new DynamicParameters();
                param.Add("@ProviderId", partyId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query<PartyPartnerCare>("GetPartnerCareValue", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (result != null)
                    {
                        party.IsPartnerInCare = result.IsPartnerInCare;
                        party.IsComprehensiveCare = result.IsComprehensiveCare;
                    }
                }
                #endregion

                #region Address
                var addressData = new List<TblProviderAddress>();
                using (var conn = CommonDataOperations.GetConnection())
                {
                    addressData = conn.Query<TblProviderAddress>("Select * FROM ProviderAddress WHERE ProviderId = '" + partyId + "'").ToList();
                }
                //var addressData = _db.ProviderAddresses.Where(m => m.ProviderId == partyId).ToList();
                if (addressData.Any())
                {
                    var phyData = addressData.FirstOrDefault(m => m.AddressTypeId == 1);
                    if (phyData != null)
                    {
                        party.PAddressId = !string.IsNullOrEmpty(phyData.AddressId) ? phyData.AddressId : "";
                        party.PAddress = !string.IsNullOrEmpty(phyData.Address) ? phyData.Address.TrimEnd(' ') : "";
                        party.PSuite = !string.IsNullOrEmpty(phyData.AptOrSuite) ? phyData.AptOrSuite.TrimEnd(' ') : "";
                        party.PCity = !string.IsNullOrEmpty(phyData.City) ? phyData.City.TrimEnd(' ') : "";
                        party.PState = !string.IsNullOrEmpty(phyData.State) ? phyData.State.TrimEnd(' ') : "";
                        party.PCounty = !string.IsNullOrEmpty(phyData.County) ? phyData.County.TrimEnd(' ') : "";
                        party.PZip = !string.IsNullOrEmpty(phyData.PostalCode) ? phyData.PostalCode.TrimEnd(' ') : "";
                        party.PIsStandard = !string.IsNullOrEmpty(phyData.IsStandard.ToString()) ? phyData.IsStandard : false;
                        party.PIsStageData = true;
                    }
                    var mailingData = addressData.FirstOrDefault(m => m.AddressTypeId == 2);
                    if (mailingData != null)
                    {
                        party.MAddressId = !string.IsNullOrEmpty(mailingData.AddressId) ? mailingData.AddressId : "";
                        party.MAddress = !string.IsNullOrEmpty(mailingData.Address) ? mailingData.Address.TrimEnd(' ') : "";
                        party.MSuite = !string.IsNullOrEmpty(mailingData.AptOrSuite) ? mailingData.AptOrSuite.TrimEnd(' ') : "";
                        party.MCity = !string.IsNullOrEmpty(mailingData.City) ? mailingData.City.TrimEnd(' ') : "";
                        party.MState = !string.IsNullOrEmpty(mailingData.State) ? mailingData.State.TrimEnd(' ') : "";
                        party.MCounty = !string.IsNullOrEmpty(mailingData.County) ? mailingData.County.TrimEnd(' ') : "";
                        party.MZip = !string.IsNullOrEmpty(mailingData.PostalCode) ? mailingData.PostalCode.TrimEnd(' ') : "";
                        party.MIsStandard = !string.IsNullOrEmpty(mailingData.IsStandard.ToString()) ? mailingData.IsStandard : false;
                        party.MIsStageData = true;
                    }
                }
                #endregion

                #region Phone Data
                var phoneList = new List<PartyPhoneList>();
                var phoneData = (from sm in _db.ProviderPhones
                                 join mt in _db.PhoneTypes on sm.PhoneTypeId equals mt.PhoneTypeId
                                 where sm.ProviderId == partyId
                                 select new { sm.Extension, mt.PhoneTypeName, sm.PhoneTypeId, sm.PhoneId, sm.PhoneNumber }).ToList();
                if (phoneData.Any())
                {
                    foreach (var item in phoneData)
                    {
                        var phone = new PartyPhoneList
                        {
                            Extension = item.Extension,
                            PhoneId = item.PhoneId,
                            PhoneNumber = item.PhoneNumber,
                            PhoneType = item.PhoneTypeName,
                            PhoneTypeId = item.PhoneTypeId
                        };
                        phoneList.Add(phone);
                    }
                }
                party.PhoneList = phoneList;
                #endregion

                #region Email Data
                var emailList = new List<PartyEmailList>();
                var emailData = (from sm in _db.ProviderEmails
                                 join mt in _db.EmailTypes on sm.EmailTypeId equals mt.EmailTypeId
                                 where sm.ProviderId == partyId && mt.EmailTypeId == 1
                                 select new { sm.EmailAddress, mt.EmailTypeName, sm.EmailTypeId, sm.EmailId }).ToList();
                if (emailData.Any())
                {
                    foreach (var item in emailData)
                    {
                        var email = new PartyEmailList
                        {
                            EmailId = item.EmailId,
                            EmailAddress = item.EmailAddress,
                            EmailType = item.EmailTypeName,
                            EmailTypeId = item.EmailTypeId
                        };
                        emailList.Add(email);
                    }
                }
                party.EmailList = emailList;
                #endregion

                #region Website Data
                var WebsiteList = new List<PartyWebsiteList>();
                var webData = (from sm in _db.ProviderSocialMedias
                               join mt in _db.SocialMediaTypes on sm.SocialMediaTypeId equals mt.SocialMediaTypeId
                               where sm.ProviderId == partyId && mt.SocialMediaTypeId == 1
                               select new { sm.SocialMediaLink, mt.SocialMediaTypeName, sm.SocialMediaTypeId, sm.SocialMediaId }).ToList();
                if (webData.Any())
                {
                    foreach (var item in webData)
                    {
                        var website = new PartyWebsiteList
                        {
                            WebsiteId = item.SocialMediaId,
                            WebsiteAddress = item.SocialMediaLink,
                            WebsiteType = item.SocialMediaTypeName,
                            WebsiteTypeId = item.SocialMediaTypeId
                        };
                        WebsiteList.Add(website);
                    }
                }
                party.WebsiteList = WebsiteList;
                #endregion

                #region Photo Data
                var photoList = new List<PartyPhotoList>();
                var photoData = (from pp in _db.ProviderPhotoes
                                 join pt in _db.PhotoTypes on pp.PhotoTypeId equals pt.PhotoTypeId
                                 where pp.ProviderId == partyId
                                 select new { pt.PhotoTypeName, pp.PhotoTypeId, pp.Portrait, pp.ProviderPhotoId, pp.ImagePath, pp.ImageOrder, pp.ImageCaption }).OrderBy(m => m.ImageOrder).ToList();
                foreach (var item in photoData)
                {
                    var photo = new PartyPhotoList
                    {
                        PhotoId = item.ProviderPhotoId,
                        ImageCaption = item.ImageCaption,
                        ImageOrder = item.ImageOrder,
                        ImagePath = item.ImagePath,
                        IsPortrait = item.Portrait,
                        PhotoType = item.PhotoTypeName,
                        PhotoTypeId = item.PhotoTypeId
                    };
                    photoList.Add(photo);
                }
                party.PhotoList = photoList;
                #endregion

                #region Licenses
                var licensesList = new List<PartyMemberShipList>();
                var licenses = (from pm in _db.ProviderMemberships
                                join p in _db.Memberships on pm.MembershipId equals p.MembershipId
                                where pm.ProviderId == partyId
                                select new PartyMemberShipList()
                                {
                                    ProviderMembershipId = pm.ProviderMembershipId,
                                    MembershipId = pm.MembershipId,
                                    MembershipNumber = pm.MembershipNumber,
                                    Issuer = p.Issuer,
                                    MemberShip = p.FullName
                                }).ToList();
                foreach (var item in licenses)
                {
                    var license = new PartyMemberShipList
                    {
                        ProviderMembershipId = item.ProviderMembershipId,
                        MembershipId = item.MembershipId,
                        MembershipNumber = item.MembershipNumber,
                        Issuer = item.Issuer,
                        MemberShip = item.MemberShip
                    };
                    licensesList.Add(license);
                }
                party.Licenses = licensesList;
                #endregion

                #region Profiles
                var profileList = new List<PartyProfileList>();
                var profileData = (from pp in _db.ProviderProfiles
                                   join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                   where pp.ProviderId == partyId && pd.IsCategory == true
                                   select new { pp.ProviderProfileId, pd.ProfileDefinitionDescription, pd.ProfileDefinitionName, pp.UntilDate, pd.ProfileDefinitionId }).ToList();
                if (profileData.Any())
                {
                    foreach (var item in profileData)
                    {
                        var profile = new PartyProfileList
                        {
                            ProviderProfileId = item.ProviderProfileId,
                            ProfileDefinitionId = item.ProfileDefinitionId,
                            ProfileDefinitionName = item.ProfileDefinitionName,
                            ProfileDefinitionDescription = item.ProfileDefinitionDescription,
                            UntilDate = !string.IsNullOrEmpty(item.UntilDate.ToString()) ? Convert.ToDateTime(item.UntilDate) : (DateTime?)null,
                            Effective = (DateTime?)null
                        };
                        profileList.Add(profile);
                    }
                }
                party.Profiles = profileList;
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository GetPartyDetails ", ex.Message);
            }
            return party;
        }
        #endregion

        #region Delete

        #region Phone
        public bool DeletePhone(string partyId, string phoneId, string phoneNumber, bool isStaged)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                if (isStaged == false)
                {
                    var partyData = _db.Tbl_EditedPartyDetails.Where(m => m.FieldId == phoneId && m.IsCommitted == false && m.IsRejected == false).ToList();
                    if (partyData.Any())
                    {
                        foreach (var item in partyData)
                        {
                            var id = item.Id;
                            var party = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.Id == id);
                            if (party != null)
                            {
                                _db.Entry(party).State = EntityState.Deleted;
                                _db.SaveChanges();
                            }
                        }
                    }
                }
                else
                {
                    var model = new Tbl_EditedPartyDetails
                    {
                        ProviderId = partyId,
                        FieldName = "PhoneNumber",
                        OldValue = phoneNumber.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", ""),
                        NewValue = "",
                        FieldId = phoneId,
                        IsNew = false,
                        CreatedDate = DateTime.Now,
                        CreatedBy = userId,
                        IsToDelete = true,
                        IsRejected = false,
                        IsCommitted = false,
                        EditedBy = editedBy
                    };
                    _db.Tbl_EditedPartyDetails.Add(model);
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository DeletePhone ", ex.Message);
            }
            return flag;
        }
        #endregion

        #region Email
        public bool DeleteEmail(string partyId, string emailId, string emailAddress, bool isStaged)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                if (isStaged == false)
                {
                    var partyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == emailId && m.IsCommitted == false && m.IsRejected == false);
                    if (partyData != null)
                    {
                        _db.Entry(partyData).State = EntityState.Deleted;
                        _db.SaveChanges();
                    }
                }
                else
                {
                    var model = new Tbl_EditedPartyDetails
                    {
                        ProviderId = partyId,
                        FieldName = "EmailAddress",
                        OldValue = emailAddress,
                        NewValue = "",
                        FieldId = emailId,
                        IsNew = false,
                        CreatedDate = DateTime.Now,
                        CreatedBy = userId,
                        IsToDelete = true,
                        IsCommitted = false,
                        IsRejected = false,
                        EditedBy = editedBy
                    };
                    _db.Tbl_EditedPartyDetails.Add(model);
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository DeleteEmail ", ex.Message);
            }
            return flag;
        }
        #endregion

        #region Website
        public bool DeleteWebsite(string partyId, string websiteId, string webUrl, bool isStaged)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                if (isStaged == false)
                {
                    var partyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == websiteId && m.IsCommitted == false && m.IsRejected == false);
                    if (partyData != null)
                    {
                        _db.Entry(partyData).State = EntityState.Deleted;
                        _db.SaveChanges();
                    }
                }
                else
                {
                    var model = new Tbl_EditedPartyDetails
                    {
                        ProviderId = partyId,
                        FieldName = "Website",
                        OldValue = webUrl,
                        NewValue = "",
                        FieldId = websiteId,
                        IsNew = false,
                        CreatedDate = DateTime.Now,
                        CreatedBy = userId,
                        IsToDelete = true,
                        IsCommitted = false,
                        IsRejected = false,
                        EditedBy = editedBy
                    };
                    _db.Tbl_EditedPartyDetails.Add(model);
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository DeleteWebsite ", ex.Message);
            }
            return flag;
        }
        #endregion

        #region Physical Address
        public bool DeletePhysicalAddress(string partyId, string addressId, bool isStaged)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                if (isStaged)
                {
                    var addressData = (from pa in _db.ProviderAddresses
                                       join at in _db.AddressTypes on pa.AddressTypeId equals at.AddressTypeId
                                       where pa.AddressId == addressId
                                       select new { pa.Address, pa.AptOrSuite, pa.City, pa.State, pa.County, pa.PostalCode, pa.Latitude, pa.Longitude, at.AddressTypeName }).FirstOrDefault();
                    if (addressData != null)
                    {
                        var address = "";
                        if (!string.IsNullOrEmpty(addressData.Address))
                            address = "Address: " + addressData.Address;
                        if (!string.IsNullOrEmpty(addressData.AptOrSuite))
                            address = " ,Apt or Suite: " + addressData.AptOrSuite;
                        if (!string.IsNullOrEmpty(addressData.City))
                            address = " ,City: " + addressData.City;
                        if (!string.IsNullOrEmpty(addressData.State))
                            address = " ,State: " + addressData.State;
                        if (!string.IsNullOrEmpty(addressData.County))
                            address = " ,County: " + addressData.County;
                        if (!string.IsNullOrEmpty(addressData.PostalCode))
                            address = " ,PostalCode: " + addressData.PostalCode;

                        var model = new Tbl_EditedPartyDetails
                        {
                            ProviderId = partyId,
                            FieldName = "PhysicalAddress",
                            OldValue = address,
                            NewValue = "",
                            FieldId = addressId,
                            IsNew = false,
                            CreatedDate = DateTime.Now,
                            CreatedBy = userId,
                            IsToDelete = true,
                            IsCommitted = false,
                            IsRejected = false,
                            EditedBy = editedBy
                        };
                        _db.Tbl_EditedPartyDetails.Add(model);
                        _db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository DeletePhysicalAddress ", ex.Message);
            }
            return flag;
        }
        #endregion

        #region Mailing Address
        public bool DeleteMailingAddress(string partyId, string addressId, bool isStaged)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                if (isStaged)
                {
                    var addressData = (from pa in _db.ProviderAddresses
                                       join at in _db.AddressTypes on pa.AddressTypeId equals at.AddressTypeId
                                       where pa.AddressId == addressId
                                       select new { pa.Address, pa.AptOrSuite, pa.City, pa.State, pa.County, pa.PostalCode, pa.Latitude, pa.Longitude, at.AddressTypeName }).FirstOrDefault();
                    if (addressData != null)
                    {
                        var address = "";
                        if (!string.IsNullOrEmpty(addressData.Address))
                            address = "Address: " + addressData.Address;
                        if (!string.IsNullOrEmpty(addressData.AptOrSuite))
                            address = " ,Apt or Suite: " + addressData.AptOrSuite;
                        if (!string.IsNullOrEmpty(addressData.City))
                            address = " ,City: " + addressData.City;
                        if (!string.IsNullOrEmpty(addressData.State))
                            address = " ,State: " + addressData.State;
                        if (!string.IsNullOrEmpty(addressData.County))
                            address = " ,County: " + addressData.County;
                        if (!string.IsNullOrEmpty(addressData.PostalCode))
                            address = " ,PostalCode: " + addressData.PostalCode;
                        var model = new Tbl_EditedPartyDetails
                        {
                            ProviderId = partyId,
                            FieldName = "MailingAddress",
                            OldValue = address,
                            NewValue = "",
                            FieldId = addressId,
                            IsNew = false,
                            CreatedDate = DateTime.Now,
                            CreatedBy = userId,
                            IsToDelete = true,
                            IsCommitted = false,
                            IsRejected = false,
                            EditedBy = editedBy
                        };
                        _db.Tbl_EditedPartyDetails.Add(model);
                        _db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository DeleteMailingAddress ", ex.Message);
            }
            return flag;
        }
        #endregion

        #endregion

        #region Save
        public PartyPhoneList SavePhone(string partyId, int type, string phoneNumber, string extension)
        {
            var phoneData = new PartyPhoneList();
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                var Id = Guid.NewGuid().ToString();

                phoneData.PhoneNumber = phoneNumber;
                phoneData.PhoneType = "";
                phoneData.PhoneTypeId = type;
                phoneData.Extension = extension;
                phoneData.PhoneId = Id;

                #region Phone Number
                var numberModel = new Tbl_EditedPartyDetails
                {
                    ProviderId = partyId,
                    FieldName = "PhoneNumber",
                    OldValue = "",
                    NewValue = phoneNumber,
                    FieldId = Id,
                    IsNew = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    IsToDelete = false,
                    IsCommitted = false,
                    IsRejected = false,
                    EditedBy = editedBy
                };
                _db.Tbl_EditedPartyDetails.Add(numberModel);
                _db.SaveChanges();
                #endregion

                #region Type
                var numberTypeModel = new Tbl_EditedPartyDetails
                {
                    ProviderId = partyId,
                    FieldName = "PhoneNumberType",
                    OldValue = "",
                    NewValue = type.ToString(),
                    FieldId = Id,
                    IsNew = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    IsToDelete = false,
                    IsCommitted = false,
                    IsRejected = false,
                    EditedBy = editedBy
                };
                _db.Tbl_EditedPartyDetails.Add(numberTypeModel);
                _db.SaveChanges();
                #endregion

                #region Extension
                if (!string.IsNullOrEmpty(extension))
                {
                    var numberExtModel = new Tbl_EditedPartyDetails
                    {
                        ProviderId = partyId,
                        FieldName = "PhoneNumberExtension",
                        OldValue = "",
                        NewValue = extension,
                        FieldId = Id,
                        IsNew = true,
                        CreatedDate = DateTime.Now,
                        CreatedBy = userId,
                        IsToDelete = false,
                        IsCommitted = false,
                        IsRejected = false,
                        EditedBy = editedBy
                    };
                    _db.Tbl_EditedPartyDetails.Add(numberExtModel);
                    _db.SaveChanges();
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SavePhone ", ex.Message);
            }
            return phoneData;
        }

        public PartyEmailList SaveEmail(string partyId, string email)
        {
            var emailData = new PartyEmailList();
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                var Id = Guid.NewGuid().ToString();

                emailData.EmailAddress = email;
                emailData.EmailType = "General";
                emailData.EmailTypeId = 1;
                emailData.EmailId = Id;

                #region Email Address
                var numberModel = new Tbl_EditedPartyDetails
                {
                    ProviderId = partyId,
                    FieldName = "EmailAddress",
                    OldValue = "",
                    NewValue = email,
                    FieldId = Id,
                    IsNew = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    IsToDelete = false,
                    IsCommitted = false,
                    IsRejected = false,
                    EditedBy = editedBy
                };
                _db.Tbl_EditedPartyDetails.Add(numberModel);
                _db.SaveChanges();
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SaveEmail ", ex.Message);
            }
            return emailData;
        }

        public PartyWebsiteList SaveWebsite(string partyId, string website)
        {
            var websiteData = new PartyWebsiteList();
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                var Id = Guid.NewGuid().ToString();

                websiteData.WebsiteAddress = website;
                websiteData.WebsiteType = "Website";
                websiteData.WebsiteTypeId = 1;
                websiteData.WebsiteId = Id;

                #region Website
                var numberModel = new Tbl_EditedPartyDetails
                {
                    ProviderId = partyId,
                    FieldName = "Website",
                    OldValue = "",
                    NewValue = website,
                    FieldId = Id,
                    IsNew = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    IsToDelete = false,
                    IsCommitted = false,
                    IsRejected = false,
                    EditedBy = editedBy
                };
                _db.Tbl_EditedPartyDetails.Add(numberModel);
                _db.SaveChanges();
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SaveWebsite ", ex.Message);
            }
            return websiteData;
        }
        #endregion

        #region Edit Party Details
        public bool EditParty(EditedPartyData partyData)
        {
            var flag = false;
            try
            {
                var partyId = partyData.ProviderId;
                var prevData = GetPartyDetails(partyId);
                if (prevData != null)
                {
                    var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                    var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                    #region Remove
                    //var editedData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId);
                    //if (editedData != null)
                    //{
                    //    _db.Database.ExecuteSqlCommand("Delete from Tbl_EditedPartyDetails Where ProviderId = '" + partyId + "'");
                    //    _db.SaveChanges();
                    //}

                    var editedData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.NewValue == null);
                    if (editedData != null)
                    {
                        try
                        {
                            _db.Database.ExecuteSqlCommand("Delete from Tbl_EditedPartyDetails Where ProviderId = '" + partyId + "' and NewValue IS NULL");
                            _db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("SearchPartyRepository EditParty ", ex.Message);
                        }
                    }
                    #endregion

                    #region Basic Info.
                    //// ProviderName
                    //if (prevData.ProviderName != partyData.ProviderName)
                    //{
                    //    var Id = Guid.NewGuid().ToString();
                    //    var nameModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "ProviderName",
                    //        OldValue = prevData.ProviderName,
                    //        NewValue = partyData.ProviderName,
                    //        FieldId = Id,
                    //        IsNew = false,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //    _db.SaveChanges();
                    //}
                    #endregion

                    #region Address

                    //#region Physical Address
                    //if (partyData.PIsStageData)
                    //{
                    //    var Id = prevData.PAddressId;

                    //    // Address
                    //    if (prevData.PAddress != partyData.PAddress)
                    //    {
                    //        var nameModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "PhysicalAddress:Address",
                    //            OldValue = prevData.PAddress,
                    //            NewValue = partyData.PAddress,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // Apt or Suite
                    //    if (prevData.PSuite != partyData.PSuite)
                    //    {
                    //        var nameModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "PhysicalAddress:AptOrSuite",
                    //            OldValue = prevData.PSuite,
                    //            NewValue = partyData.PSuite,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // City
                    //    if (prevData.PCity != partyData.PCity)
                    //    {
                    //        var nameModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "PhysicalAddress:City",
                    //            OldValue = prevData.PCity,
                    //            NewValue = partyData.PCity,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // State
                    //    if (prevData.PState != partyData.PState)
                    //    {
                    //        var stateModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "PhysicalAddress:State",
                    //            OldValue = prevData.PState,
                    //            NewValue = partyData.PState,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(stateModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // County
                    //    if (prevData.PCounty != partyData.PCounty)
                    //    {
                    //        var countyModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "PhysicalAddress:County",
                    //            OldValue = prevData.PCounty,
                    //            NewValue = partyData.PCounty,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(countyModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // PostalCode
                    //    if (prevData.PZip != partyData.PZip)
                    //    {
                    //        var countyModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "PhysicalAddress:PostalCode",
                    //            OldValue = prevData.PZip,
                    //            NewValue = partyData.PZip,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(countyModel);
                    //        _db.SaveChanges();
                    //    }
                    //}
                    //else
                    //{
                    //    var Id = Guid.NewGuid().ToString();

                    //    // Address
                    //    var addressModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "PhysicalAddress:Address",
                    //        OldValue = "",
                    //        NewValue = partyData.PAddress,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(addressModel);
                    //    _db.SaveChanges();

                    //    // AptOrSuite
                    //    var suiteModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "PhysicalAddress:AptOrSuite",
                    //        OldValue = "",
                    //        NewValue = partyData.PSuite,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(suiteModel);
                    //    _db.SaveChanges();

                    //    // City
                    //    var cityModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "PhysicalAddress:City",
                    //        OldValue = "",
                    //        NewValue = partyData.PCity,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(cityModel);
                    //    _db.SaveChanges();

                    //    // State
                    //    var stateModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "PhysicalAddress:State",
                    //        OldValue = "",
                    //        NewValue = partyData.PState,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(stateModel);
                    //    _db.SaveChanges();

                    //    // County
                    //    var countyModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "PhysicalAddress:County",
                    //        OldValue = "",
                    //        NewValue = partyData.PCounty,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(countyModel);
                    //    _db.SaveChanges();

                    //    // PostalCode
                    //    var postalCodeModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "PhysicalAddress:PostalCode",
                    //        OldValue = "",
                    //        NewValue = partyData.PZip,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(postalCodeModel);
                    //    _db.SaveChanges();
                    //}
                    //#endregion

                    //#region Mailing Address
                    //if (partyData.MIsStageData)
                    //{
                    //    var Id = prevData.MAddressId;

                    //    // Address
                    //    if (prevData.MAddress != partyData.MAddress)
                    //    {
                    //        var nameModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "MailingAddress:Address",
                    //            OldValue = prevData.MAddress,
                    //            NewValue = partyData.MAddress,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // Apt or Suite
                    //    if (prevData.MSuite != partyData.MSuite)
                    //    {
                    //        var nameModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "MailingAddress:AptOrSuite",
                    //            OldValue = prevData.MSuite,
                    //            NewValue = partyData.MSuite,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // City
                    //    if (prevData.MCity != partyData.MCity)
                    //    {
                    //        var nameModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "MailingAddress:City",
                    //            OldValue = prevData.MCity,
                    //            NewValue = partyData.MCity,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // State
                    //    if (prevData.MState != partyData.MState)
                    //    {
                    //        var stateModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "MailingAddress:State",
                    //            OldValue = prevData.MState,
                    //            NewValue = partyData.MState,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(stateModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // County
                    //    if (prevData.MCounty != partyData.MCounty)
                    //    {
                    //        var countyModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "MailingAddress:County",
                    //            OldValue = prevData.MCounty,
                    //            NewValue = partyData.MCounty,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(countyModel);
                    //        _db.SaveChanges();
                    //    }

                    //    // PostalCode
                    //    if (prevData.MZip != partyData.MZip)
                    //    {
                    //        var countyModel = new Tbl_EditedPartyDetails
                    //        {
                    //            ProviderId = partyId,
                    //            FieldName = "MailingAddress:PostalCode",
                    //            OldValue = prevData.MZip,
                    //            NewValue = partyData.MZip,
                    //            FieldId = Id,
                    //            IsNew = false,
                    //            CreatedDate = DateTime.Now,
                    //            CreatedBy = userId,
                    //            IsToDelete = false,
                    //            IsCommitted = false,
                    //            IsRejected = false,
                    //            EditedBy = editedBy
                    //        };
                    //        _db.Tbl_EditedPartyDetails.Add(countyModel);
                    //        _db.SaveChanges();
                    //    }
                    //}
                    //else
                    //{
                    //    var Id = Guid.NewGuid().ToString();

                    //    // Address
                    //    var addressModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "MailingAddress:Address",
                    //        OldValue = "",
                    //        NewValue = partyData.MAddress,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(addressModel);
                    //    _db.SaveChanges();

                    //    // AptOrSuite
                    //    var suiteModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "MailingAddress:AptOrSuite",
                    //        OldValue = "",
                    //        NewValue = partyData.MSuite,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(suiteModel);
                    //    _db.SaveChanges();

                    //    // City
                    //    var cityModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "MailingAddress:City",
                    //        OldValue = "",
                    //        NewValue = partyData.MCity,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(cityModel);
                    //    _db.SaveChanges();

                    //    // State
                    //    var stateModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "MailingAddress:State",
                    //        OldValue = "",
                    //        NewValue = partyData.MState,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(stateModel);
                    //    _db.SaveChanges();

                    //    // County
                    //    var countyModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "MailingAddress:County",
                    //        OldValue = "",
                    //        NewValue = partyData.MCounty,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(countyModel);
                    //    _db.SaveChanges();

                    //    // PostalCode
                    //    var postalCodeModel = new Tbl_EditedPartyDetails
                    //    {
                    //        ProviderId = partyId,
                    //        FieldName = "MailingAddress:PostalCode",
                    //        OldValue = "",
                    //        NewValue = partyData.MZip,
                    //        FieldId = Id,
                    //        IsNew = true,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedBy = userId,
                    //        IsToDelete = false,
                    //        IsCommitted = false,
                    //        IsRejected = false,
                    //        EditedBy = editedBy
                    //    };
                    //    _db.Tbl_EditedPartyDetails.Add(postalCodeModel);
                    //    _db.SaveChanges();
                    //}
                    //#endregion

                    #endregion

                    #region Phone Numbers
                    //if (partyData.PhoneList != null && partyData.PhoneList.Any())
                    //{
                    //    foreach (var phoneItem in partyData.PhoneList)
                    //    {
                    //        var phoneStaged = phoneItem.IsStageData;
                    //        if (phoneStaged)
                    //        {
                    //            var phoneId = phoneItem.PhoneId;
                    //            if (prevData.PhoneList.Any())
                    //            {
                    //                var phoneData = prevData.PhoneList.FirstOrDefault(m => m.PhoneId == phoneId);
                    //                if (phoneData != null)
                    //                {
                    //                    var Id = phoneData.PhoneId;

                    //                    // PhoneNumber
                    //                    if (phoneData.PhoneNumber != phoneItem.PhoneNumber.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""))
                    //                    {
                    //                        var nameModel = new Tbl_EditedPartyDetails
                    //                        {
                    //                            ProviderId = partyId,
                    //                            FieldName = "PhoneNumber",
                    //                            OldValue = phoneData.PhoneNumber,
                    //                            NewValue = phoneItem.PhoneNumber,
                    //                            FieldId = Id,
                    //                            IsNew = false,
                    //                            CreatedDate = DateTime.Now,
                    //                            CreatedBy = userId,
                    //                            IsToDelete = false,
                    //                            IsCommitted = false,
                    //                            IsRejected = false,
                    //                            EditedBy = editedBy
                    //                        };
                    //                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //                        _db.SaveChanges();
                    //                    }

                    //                    // PhoneTypeId
                    //                    if (phoneData.PhoneTypeId != phoneItem.PhoneTypeId)
                    //                    {
                    //                        var nameModel = new Tbl_EditedPartyDetails
                    //                        {
                    //                            ProviderId = partyId,
                    //                            FieldName = "PhoneTypeId",
                    //                            OldValue = phoneData.PhoneTypeId.ToString(),
                    //                            NewValue = phoneItem.PhoneTypeId.ToString(),
                    //                            FieldId = Id,
                    //                            IsNew = false,
                    //                            CreatedDate = DateTime.Now,
                    //                            CreatedBy = userId,
                    //                            IsToDelete = false,
                    //                            IsCommitted = false,
                    //                            IsRejected = false,
                    //                            EditedBy = editedBy
                    //                        };
                    //                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //                        _db.SaveChanges();
                    //                    }

                    //                    // Extension
                    //                    if (phoneData.Extension != phoneItem.Extension)
                    //                    {
                    //                        var nameModel = new Tbl_EditedPartyDetails
                    //                        {
                    //                            ProviderId = partyId,
                    //                            FieldName = "Extension",
                    //                            OldValue = phoneData.Extension,
                    //                            NewValue = phoneItem.Extension,
                    //                            FieldId = Id,
                    //                            IsNew = false,
                    //                            CreatedDate = DateTime.Now,
                    //                            CreatedBy = userId,
                    //                            IsToDelete = false,
                    //                            IsCommitted = false,
                    //                            IsRejected = false,
                    //                            EditedBy = editedBy
                    //                        };
                    //                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //                        _db.SaveChanges();
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion

                    #region Email Addresses
                    //if (partyData.EmailList != null && partyData.EmailList.Any())
                    //{
                    //    foreach (var emailItem in partyData.EmailList)
                    //    {
                    //        var emailStaged = emailItem.IsStageData;
                    //        if (emailStaged)
                    //        {
                    //            var emailId = emailItem.EmailId;
                    //            if (prevData.EmailList.Any())
                    //            {
                    //                var emailData = prevData.EmailList.FirstOrDefault(m => m.EmailId == emailId);
                    //                if (emailData != null)
                    //                {
                    //                    var Id = emailData.EmailId;

                    //                    // EmailAddress
                    //                    if (emailData.EmailAddress != emailItem.EmailAddress)
                    //                    {
                    //                        var nameModel = new Tbl_EditedPartyDetails
                    //                        {
                    //                            ProviderId = partyId,
                    //                            FieldName = "EmailAddress",
                    //                            OldValue = emailData.EmailAddress,
                    //                            NewValue = emailItem.EmailAddress,
                    //                            FieldId = Id,
                    //                            IsNew = false,
                    //                            CreatedDate = DateTime.Now,
                    //                            CreatedBy = userId,
                    //                            IsToDelete = false,
                    //                            IsCommitted = false,
                    //                            IsRejected = false,
                    //                            EditedBy = editedBy
                    //                        };
                    //                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //                        _db.SaveChanges();
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion

                    #region Websites
                    //if (partyData.WebsiteList != null && partyData.WebsiteList.Any())
                    //{
                    //    foreach (var websiteItem in partyData.WebsiteList)
                    //    {
                    //        var websiteStaged = websiteItem.IsStageData;
                    //        if (websiteStaged)
                    //        {
                    //            var websiteId = websiteItem.WebsiteId;
                    //            if (prevData.WebsiteList.Any())
                    //            {
                    //                var websiteData = prevData.WebsiteList.FirstOrDefault(m => m.WebsiteId == websiteId);
                    //                if (websiteData != null)
                    //                {
                    //                    var Id = websiteData.WebsiteId;

                    //                    // WebsiteAddress
                    //                    if (websiteData.WebsiteAddress != websiteItem.WebsiteAddress)
                    //                    {
                    //                        var nameModel = new Tbl_EditedPartyDetails
                    //                        {
                    //                            ProviderId = partyId,
                    //                            FieldName = "Website",
                    //                            OldValue = websiteData.WebsiteAddress,
                    //                            NewValue = websiteItem.WebsiteAddress,
                    //                            FieldId = Id,
                    //                            IsNew = false,
                    //                            CreatedDate = DateTime.Now,
                    //                            CreatedBy = userId,
                    //                            IsToDelete = false,
                    //                            IsCommitted = false,
                    //                            IsRejected = false,
                    //                            EditedBy = editedBy
                    //                        };
                    //                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                    //                        _db.SaveChanges();
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion

                    #region Save Provider Profile
                    if (partyData.Profiles != null && partyData.Profiles.Any())
                    {
                        foreach (var profileItem in partyData.Profiles)
                        {
                            if (!string.IsNullOrEmpty(profileItem.ProviderProfileId))
                            {
                                var profileDefId = profileItem.ProfileDefinitionId;
                                var profileId = profileItem.ProviderProfileId;
                                string tempProfileDefId = profileDefId.ToString();
                                string profileDefName = profileItem.ProfileDefinitionName;
                                var nameModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MemoryCare",
                                    OldValue = "",
                                    NewValue = profileDefName,
                                    FieldId = profileId,
                                    IsNew = false,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(nameModel);
                                _db.SaveChanges();
                            }
                        }
                    }
                    #endregion

                    #region Save Partner Care & Comprehensive Care
                    if (partyData.IsComprehensiveCare != null)
                    {
                        if (partyData.IsComprehensiveCare != prevData.IsComprehensiveCare)
                        {
                            var partnerCareModel = new Tbl_EditedPartyDetails
                            {
                                ProviderId = partyId,
                                FieldName = "IsComprehensiveCare",
                                OldValue = prevData.IsComprehensiveCare.ToString(),
                                NewValue = partyData.IsComprehensiveCare.ToString(),
                                FieldId = Guid.NewGuid().ToString(),
                                IsNew = prevData.IsPartnerInCare == false && prevData.IsComprehensiveCare == false ? true : false,
                                CreatedDate = DateTime.Now,
                                CreatedBy = userId,
                                IsToDelete = false,
                                IsCommitted = false,
                                IsRejected = false,
                                EditedBy = editedBy
                            };
                            _db.Tbl_EditedPartyDetails.Add(partnerCareModel);
                            _db.SaveChanges();
                        }
                    }
                    if (partyData.IsPartnerInCare != null)
                    {
                        if (partyData.IsPartnerInCare != prevData.IsPartnerInCare)
                        {
                            var partnerCareModel = new Tbl_EditedPartyDetails
                            {
                                ProviderId = partyId,
                                FieldName = "IsPartnerInCare",
                                OldValue = prevData.IsPartnerInCare.ToString(),
                                NewValue = partyData.IsPartnerInCare.ToString(),
                                FieldId = Guid.NewGuid().ToString(),
                                IsNew = prevData.IsPartnerInCare == false && prevData.IsComprehensiveCare == false ? true : false,
                                CreatedDate = DateTime.Now,
                                CreatedBy = userId,
                                IsToDelete = false,
                                IsCommitted = false,
                                IsRejected = false,
                                EditedBy = editedBy
                            };
                            _db.Tbl_EditedPartyDetails.Add(partnerCareModel);
                            _db.SaveChanges();
                        }
                    }

                    if ((partyData.DisplayOnMs != prevData.DisplayOnMs) && editedBy.Contains("nmss.org"))
                    {
                        var msrecordModel = new Tbl_EditedPartyDetails
                        {
                            ProviderId = partyId,
                            FieldName = "DisplayOnMs",
                            OldValue = prevData.DisplayOnMs.ToString(),
                            NewValue = partyData.DisplayOnMs.ToString(),
                            FieldId = Guid.NewGuid().ToString(),
                            IsNew = prevData.DisplayOnMs == false && prevData.DisplayOnMs == false ? true : false,
                            CreatedDate = DateTime.Now,
                            CreatedBy = userId,
                            IsToDelete = false,
                            IsCommitted = false,
                            IsRejected = false,
                            EditedBy = editedBy
                        };
                        _db.Tbl_EditedPartyDetails.Add(msrecordModel);
                        _db.SaveChanges();
                    }

                    if (partyData.ShowInPortal != prevData.ShowInPortal)
                    {
                        var msrecordModel = new Tbl_EditedPartyDetails
                        {
                            ProviderId = partyId,
                            FieldName = "ShowInPortal",
                            OldValue = prevData.DisplayOnEpic.ToString(),
                            NewValue = partyData.DisplayOnEpic.ToString(),
                            FieldId = Guid.NewGuid().ToString(),
                            IsNew = prevData.DisplayOnEpic == false && prevData.DisplayOnEpic == false ? true : false,
                            CreatedDate = DateTime.Now,
                            CreatedBy = userId,
                            IsToDelete = false,
                            IsCommitted = false,
                            IsRejected = false,
                            EditedBy = editedBy
                        };
                        _db.Tbl_EditedPartyDetails.Add(msrecordModel);
                        _db.SaveChanges();
                    }

                    if (partyData.ShowInDownload != prevData.ShowInDownload)
                    {
                        var msrecordModel = new Tbl_EditedPartyDetails
                        {
                            ProviderId = partyId,
                            FieldName = "ShowInDownload",
                            OldValue = prevData.DisplayInEpicDownload.ToString(),
                            NewValue = partyData.DisplayInEpicDownload.ToString(),
                            FieldId = Guid.NewGuid().ToString(),
                            IsNew = prevData.DisplayInEpicDownload == false && prevData.DisplayInEpicDownload == false ? true : false,
                            CreatedDate = DateTime.Now,
                            CreatedBy = userId,
                            IsToDelete = false,
                            IsCommitted = false,
                            IsRejected = false,
                            EditedBy = editedBy
                        };
                        _db.Tbl_EditedPartyDetails.Add(msrecordModel);
                        _db.SaveChanges();
                    }
                    #endregion

                    #region Check Changes for Only Partner Care / Comprehensive Care
                    bool hasOtherField = false;
                    var check = _db.Tbl_EditedPartyDetails.Where(p => p.ProviderId == partyId && p.EditedBy == editedBy).ToList();
                    if (check.Any())
                    {
                        //var hasCare = check.Where(p => p.FieldName == "IsPartnerInCare" || p.FieldName == "IsComprehensiveCare").Count();
                        //if(hasCare > 0)
                        //{
                        //    var notcmpcare = check.Where(p => p.FieldName != "IsComprehensiveCare").Count();
                        //}
                        //else
                        //{
                        //    hasOtherField = true;
                        //}

                        foreach (var item in check)
                        {
                            if (item.FieldName != "IsComprehensiveCare" && item.FieldName != "IsPartnerInCare" && item.FieldName != "DisplayOnMs" && item.FieldName != "ShowInPortal" && item.FieldName != "ShowInDownload")
                            {
                                hasOtherField = true;
                            }
                        }

                        if (hasOtherField == false)
                        {
                            bool updated = false;
                            #region Insert/Update Partner Care
                            foreach (var item in check)
                            {
                                #region Partner In Care and Comprehensive Care
                                //if (updated == false)
                                //{ 
                                if (item.FieldName == "IsComprehensiveCare")
                                {
                                    bool isUpdate = false;
                                    if (item.NewValue.ToString().ToLower() == "true")
                                    {
                                        isUpdate = true;
                                    }
                                    var param = new DynamicParameters();
                                    param.Add("@ProviderId", partyId);
                                    param.Add("@FieldName", item.FieldName);
                                    param.Add("@Update", isUpdate);
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        conn.Query("MSProviderInsertUpdate_PartnerCare", param, commandType: CommandType.StoredProcedure);
                                        updated = true;
                                    }
                                }

                                if (item.FieldName == "IsPartnerInCare")
                                {
                                    bool isUpdate = false;
                                    if (item.NewValue.ToString().ToLower() == "true")
                                    {
                                        isUpdate = true;
                                    }
                                    var param = new DynamicParameters();
                                    param.Add("@ProviderId", partyId);
                                    param.Add("@FieldName", item.FieldName);
                                    param.Add("@Update", isUpdate);
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        conn.Query("MSProviderInsertUpdate_PartnerCare", param, commandType: CommandType.StoredProcedure);
                                        updated = true;
                                    }
                                }

                                if (item.FieldName == "DisplayOnMs")
                                {
                                    bool isUpdate = false;
                                    if (item.NewValue.ToString().ToLower() == "true")
                                    {
                                        isUpdate = true;
                                    }

                                    var profileData = _db.Providers.FirstOrDefault(p => p.ProviderId == partyId);
                                    if (profileData != null)
                                    {
                                        profileData.DisplayOnMs = isUpdate;
                                        profileData.ModifiedDate = DateTime.UtcNow;
                                        profileData.ModifiedBy = editedBy;
                                        _db.Entry(profileData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                        updated = true;
                                    }
                                }

                                if (item.FieldName == "ShowInPortal")
                                {
                                    if (partyData.ShowInPortal != prevData.ShowInPortal)
                                    {
                                        UpdateEpicDisplay(partyId, partyData.ShowInPortal, prevData.UserType, "ShowInPortal");
                                        updated = true;
                                    }
                                }

                                if (item.FieldName == "ShowInDownload")
                                {
                                    if (partyData.ShowInDownload != prevData.ShowInDownload)
                                    {
                                        UpdateEpicDisplay(partyId, partyData.ShowInDownload, prevData.UserType, "ShowInDownload");
                                        updated = true;
                                    }
                                }
                                //}
                                #endregion
                            }
                            #endregion

                            #region Delete from PartyDetail(Temp) Table
                            if (updated)
                            {
                                _db.Database.ExecuteSqlCommand("Delete From Tbl_EditedPartyDetails Where ProviderId = '" + partyId + "' AND EditedBy = '" + editedBy + "'");
                                _db.SaveChanges();
                            }
                            #endregion
                        }
                    }
                    else
                    {
                        hasOtherField = true;
                    }
                    #endregion

                    #region Save Comment
                    if (hasOtherField == true)
                    {
                        if (!string.IsNullOrEmpty(partyData.Comment))
                        {
                            var commentModel = new Tbl_EditedPartyDetails
                            {
                                ProviderId = partyId,
                                FieldName = "Comment",
                                OldValue = "",
                                NewValue = partyData.Comment,
                                FieldId = Guid.NewGuid().ToString(),
                                IsNew = false,
                                CreatedDate = DateTime.Now,
                                CreatedBy = userId,
                                IsToDelete = false,
                                IsCommitted = false,
                                IsRejected = false,
                                EditedBy = editedBy
                            };
                            _db.Tbl_EditedPartyDetails.Add(commentModel);
                            _db.SaveChanges();
                        }
                    }
                    #endregion

                    flag = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository EditParty ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion
        #endregion

        #region Save Tabs
        public bool SaveDbaName(string providerId, string dbaName)
        {
            bool flag = true;
            try
            {
                var partyId = providerId;
                #region Basic Info
                var editedData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "ProviderName" && p.NewValue == dbaName);
                if (editedData == null)
                {
                    var basicData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                    if (basicData != null)
                    {
                        var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                        var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();
                        var existingDbaName = !string.IsNullOrEmpty(basicData.DBAName) ? basicData.DBAName : "";

                        // ProviderName
                        if (existingDbaName != dbaName)
                        {
                            var Id = Guid.NewGuid().ToString();
                            var nameModel = new Tbl_EditedPartyDetails
                            {
                                ProviderId = partyId,
                                FieldName = "ProviderName",
                                OldValue = existingDbaName,
                                NewValue = dbaName,
                                FieldId = Id,
                                IsNew = false,
                                CreatedDate = DateTime.Now,
                                CreatedBy = userId,
                                IsToDelete = false,
                                IsCommitted = false,
                                IsRejected = false,
                                EditedBy = editedBy
                            };
                            _db.Tbl_EditedPartyDetails.Add(nameModel);
                            _db.SaveChanges();
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SaveDbaName ", ex.Message);
                flag = false;
            }
            return flag;
        }

        public bool SavePartyAddress(EditedProviderAddressData providerData)
        {
            bool flag = false;
            try
            {
                var partyId = providerData.ProviderId;

                #region Address
                var basicData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                if (basicData != null)
                {
                    var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                    var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                    var party = new SearchedPartyData();
                    //var addressData = _db.ProviderAddresses.Where(m => m.ProviderId == partyId).ToList();
                    var addressData = new List<TblProviderAddress>();
                    using (var conn = CommonDataOperations.GetConnection())
                    {
                        addressData = conn.Query<TblProviderAddress>("Select * FROM ProviderAddress WHERE ProviderId = '" + partyId + "'").ToList();
                    }
                    if (addressData.Any())
                    {
                        var phyData = addressData.FirstOrDefault(m => m.AddressTypeId == 1 && m.IsSecondary == false);
                        if (phyData != null)
                        {
                            party.PAddressId = !string.IsNullOrEmpty(phyData.AddressId) ? phyData.AddressId : "";
                            party.PAddress = !string.IsNullOrEmpty(phyData.Address) ? phyData.Address.TrimEnd(' ') : "";
                            party.PSuite = !string.IsNullOrEmpty(phyData.AptOrSuite) ? phyData.AptOrSuite.TrimEnd(' ') : "";
                            party.PCity = !string.IsNullOrEmpty(phyData.City) ? phyData.City.TrimEnd(' ') : "";
                            party.PState = !string.IsNullOrEmpty(phyData.State) ? phyData.State.TrimEnd(' ') : "";
                            party.PCounty = !string.IsNullOrEmpty(phyData.County) ? phyData.County.TrimEnd(' ') : "";
                            party.PZip = !string.IsNullOrEmpty(phyData.PostalCode) ? phyData.PostalCode.TrimEnd(' ') : "";
                            party.PIsStandard = !string.IsNullOrEmpty(phyData.IsStandard.ToString()) ? phyData.IsStandard : false;
                            party.PIsStageData = true;

                            #region Physical Address
                            if (providerData.PIsStageData)
                            {
                                var Id = party.PAddressId;

                                #region If Staged
                                // Address
                                var editedPAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:Address" && p.NewValue == providerData.PAddress);
                                if (editedPAddressData == null)
                                {
                                    if (party.PAddress != providerData.PAddress)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhysicalAddress:Address",
                                            OldValue = party.PAddress,
                                            NewValue = providerData.PAddress,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // Apt or Suite
                                var editedPAptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:AptOrSuite" && p.NewValue == providerData.PSuite);
                                if (editedPAptOrSuiteData == null)
                                {
                                    if (party.PSuite != providerData.PSuite)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhysicalAddress:AptOrSuite",
                                            OldValue = party.PSuite,
                                            NewValue = providerData.PSuite,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // City
                                var editedPCityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:City" && p.NewValue == providerData.PCity);
                                if (editedPCityData == null)
                                {
                                    if (party.PCity != providerData.PCity)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhysicalAddress:City",
                                            OldValue = party.PCity,
                                            NewValue = providerData.PCity,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // State
                                var editedPStateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:State" && p.NewValue == providerData.PState);
                                if (editedPStateData == null)
                                {
                                    if (party.PState != providerData.PState)
                                    {
                                        var stateModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhysicalAddress:State",
                                            OldValue = party.PState,
                                            NewValue = providerData.PState,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(stateModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // County
                                var editedPCountyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:County" && p.NewValue == providerData.PCounty);
                                if (editedPCountyData == null)
                                {
                                    if (party.PCounty != providerData.PCounty)
                                    {
                                        var countyModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhysicalAddress:County",
                                            OldValue = party.PCounty,
                                            NewValue = providerData.PCounty,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(countyModel);
                                        _db.SaveChanges();
                                    }
                                }

                                //PostalCode
                                var editedPZipData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:PostalCode" && p.NewValue == providerData.PZip);
                                if (editedPZipData == null)
                                {
                                    if (party.PZip != providerData.PZip)
                                    {
                                        var countyModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhysicalAddress:PostalCode",
                                            OldValue = party.PZip,
                                            NewValue = providerData.PZip,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(countyModel);
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                var Id = Guid.NewGuid().ToString();

                                #region If Not Staged
                                // Address
                                var editedPAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:Address" && p.NewValue == providerData.PAddress);
                                if (editedPAddressData == null)
                                {
                                    var addressModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "PhysicalAddress:Address",
                                        OldValue = "",
                                        NewValue = providerData.PAddress,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(addressModel);
                                    _db.SaveChanges();
                                }

                                // AptOrSuite
                                var editedPAptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:AptOrSuite" && p.NewValue == providerData.PSuite);
                                if (editedPAptOrSuiteData == null)
                                {
                                    var suiteModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "PhysicalAddress:AptOrSuite",
                                        OldValue = "",
                                        NewValue = providerData.PSuite,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(suiteModel);
                                    _db.SaveChanges();
                                }

                                // City
                                var editedPCityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:City" && p.NewValue == providerData.PCity);
                                if (editedPCityData == null)
                                {
                                    var cityModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "PhysicalAddress:City",
                                        OldValue = "",
                                        NewValue = providerData.PCity,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(cityModel);
                                    _db.SaveChanges();
                                }

                                // State
                                var editedPStateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:State" && p.NewValue == providerData.PState);
                                if (editedPStateData == null)
                                {
                                    var stateModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "PhysicalAddress:State",
                                        OldValue = "",
                                        NewValue = providerData.PState,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(stateModel);
                                    _db.SaveChanges();
                                }

                                // County
                                var editedPCountyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:County" && p.NewValue == providerData.PCounty);
                                if (editedPCountyData == null)
                                {
                                    var countyModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "PhysicalAddress:County",
                                        OldValue = "",
                                        NewValue = providerData.PCounty,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(countyModel);
                                    _db.SaveChanges();
                                }

                                // PostalCode
                                var editedPZipData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:PostalCode" && p.NewValue == providerData.PZip);
                                if (editedPZipData == null)
                                {
                                    var postalCodeModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "PhysicalAddress:PostalCode",
                                        OldValue = "",
                                        NewValue = providerData.PZip,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(postalCodeModel);
                                    _db.SaveChanges();
                                }
                                #endregion
                            }
                            #endregion
                        }
                        else if (phyData != null && providerData.PAddress != null && providerData.PAddress != "")
                        {
                            var Id = Guid.NewGuid().ToString();
                            #region New Physical Address
                            // Address
                            var editedPAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:Address" && p.NewValue == providerData.PAddress);
                            if (editedPAddressData == null)
                            {
                                var addressModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "PhysicalAddress:Address",
                                    OldValue = "",
                                    NewValue = providerData.PAddress,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(addressModel);
                                _db.SaveChanges();
                            }

                            // AptOrSuite
                            var editedPAptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:AptOrSuite" && p.NewValue == providerData.PSuite);
                            if (editedPAptOrSuiteData == null)
                            {
                                var suiteModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "PhysicalAddress:AptOrSuite",
                                    OldValue = "",
                                    NewValue = providerData.PSuite,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(suiteModel);
                                _db.SaveChanges();
                            }

                            // City
                            var editedPCityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:City" && p.NewValue == providerData.PCity);
                            if (editedPCityData == null)
                            {
                                var cityModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "PhysicalAddress:City",
                                    OldValue = "",
                                    NewValue = providerData.PCity,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(cityModel);
                                _db.SaveChanges();
                            }

                            // State
                            var editedPStateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:State" && p.NewValue == providerData.PState);
                            if (editedPStateData == null)
                            {
                                var stateModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "PhysicalAddress:State",
                                    OldValue = "",
                                    NewValue = providerData.PState,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(stateModel);
                                _db.SaveChanges();
                            }

                            // County
                            var editedPCountyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:County" && p.NewValue == providerData.PCounty);
                            if (editedPCountyData == null)
                            {
                                var countyModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "PhysicalAddress:County",
                                    OldValue = "",
                                    NewValue = providerData.PCounty,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(countyModel);
                                _db.SaveChanges();
                            }

                            // PostalCode
                            var editedPZipData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhysicalAddress:PostalCode" && p.NewValue == providerData.PZip);
                            if (editedPZipData == null)
                            {
                                var postalCodeModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "PhysicalAddress:PostalCode",
                                    OldValue = "",
                                    NewValue = providerData.PZip,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(postalCodeModel);
                                _db.SaveChanges();
                            }
                            #endregion
                        }

                        var mailingData = addressData.FirstOrDefault(m => m.AddressTypeId == 2);
                        if (mailingData != null)
                        {
                            party.MAddressId = !string.IsNullOrEmpty(mailingData.AddressId) ? mailingData.AddressId : "";
                            party.MAddress = !string.IsNullOrEmpty(mailingData.Address) ? mailingData.Address.TrimEnd(' ') : "";
                            party.MSuite = !string.IsNullOrEmpty(mailingData.AptOrSuite) ? mailingData.AptOrSuite.TrimEnd(' ') : "";
                            party.MCity = !string.IsNullOrEmpty(mailingData.City) ? mailingData.City.TrimEnd(' ') : "";
                            party.MState = !string.IsNullOrEmpty(mailingData.State) ? mailingData.State.TrimEnd(' ') : "";
                            party.MCounty = !string.IsNullOrEmpty(mailingData.County) ? mailingData.County.TrimEnd(' ') : "";
                            party.MZip = !string.IsNullOrEmpty(mailingData.PostalCode) ? mailingData.PostalCode.TrimEnd(' ') : "";
                            party.MIsStandard = !string.IsNullOrEmpty(mailingData.IsStandard.ToString()) ? mailingData.IsStandard : false;
                            party.MIsStageData = true;

                            #region Mailing Address
                            if (providerData.MIsStageData)
                            {
                                var Id = party.MAddressId;
                                #region If Staged
                                // Address
                                var editedMAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:Address" && p.NewValue == providerData.MAddress);
                                if (editedMAddressData == null)
                                {
                                    if (party.MAddress != providerData.MAddress)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "MailingAddress:Address",
                                            OldValue = party.MAddress,
                                            NewValue = providerData.MAddress,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // Apt or Suite
                                var editedMAptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:AptOrSuite" && p.NewValue == providerData.MSuite);
                                if (editedMAptOrSuiteData == null)
                                {
                                    if (party.MSuite != providerData.MSuite)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "MailingAddress:AptOrSuite",
                                            OldValue = party.MSuite,
                                            NewValue = providerData.MSuite,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }


                                // City
                                var editedMCityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:City" && p.NewValue == providerData.MCity);
                                if (editedMCityData == null)
                                {
                                    if (party.MCity != providerData.MCity)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "MailingAddress:City",
                                            OldValue = party.MCity,
                                            NewValue = providerData.MCity,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // State
                                var editedMStateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:State" && p.NewValue == providerData.MState);
                                if (editedMStateData == null)
                                {
                                    if (party.MState != providerData.MState)
                                    {
                                        var stateModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "MailingAddress:State",
                                            OldValue = party.MState,
                                            NewValue = providerData.MState,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(stateModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // County
                                var editedMCountyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:County" && p.NewValue == providerData.MCounty);
                                if (editedMCountyData == null)
                                {
                                    if (party.MCounty != providerData.MCounty)
                                    {
                                        var countyModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "MailingAddress:County",
                                            OldValue = party.MCounty,
                                            NewValue = providerData.MCounty,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(countyModel);
                                        _db.SaveChanges();
                                    }
                                }

                                // PostalCode
                                var editedMZipData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:PostalCode" && p.NewValue == providerData.MZip);
                                if (editedMZipData == null)
                                {
                                    if (party.MZip != providerData.MZip)
                                    {
                                        var countyModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "MailingAddress:PostalCode",
                                            OldValue = party.MZip,
                                            NewValue = providerData.MZip,
                                            FieldId = Id,
                                            IsNew = false,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(countyModel);
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                var Id = Guid.NewGuid().ToString();
                                #region If Not Staged
                                // Address
                                var editedMAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:Address" && p.NewValue == providerData.MAddress);
                                if (editedMAddressData == null)
                                {
                                    var addressModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "MailingAddress:Address",
                                        OldValue = "",
                                        NewValue = providerData.MAddress,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(addressModel);
                                    _db.SaveChanges();
                                }

                                // AptOrSuite
                                var editedMAptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:AptOrSuite" && p.NewValue == providerData.MSuite);
                                if (editedMAptOrSuiteData == null)
                                {
                                    var suiteModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "MailingAddress:AptOrSuite",
                                        OldValue = "",
                                        NewValue = providerData.MSuite,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(suiteModel);
                                    _db.SaveChanges();
                                }

                                // City
                                var editedMCityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:City" && p.NewValue == providerData.MCity);
                                if (editedMCityData == null)
                                {
                                    var cityModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "MailingAddress:City",
                                        OldValue = "",
                                        NewValue = providerData.MCity,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(cityModel);
                                    _db.SaveChanges();
                                }

                                // State
                                var editedMStateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:State" && p.NewValue == providerData.MState);
                                if (editedMStateData == null)
                                {
                                    var stateModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "MailingAddress:State",
                                        OldValue = "",
                                        NewValue = providerData.MState,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(stateModel);
                                    _db.SaveChanges();
                                }

                                // County
                                var editedMCountyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:County" && p.NewValue == providerData.MCounty);
                                if (editedMCountyData == null)
                                {
                                    var countyModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "MailingAddress:County",
                                        OldValue = "",
                                        NewValue = providerData.MCounty,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(countyModel);
                                    _db.SaveChanges();
                                }

                                // PostalCode
                                var editedMZipData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:PostalCode" && p.NewValue == providerData.MZip);
                                if (editedMZipData == null)
                                {
                                    var postalCodeModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "MailingAddress:PostalCode",
                                        OldValue = "",
                                        NewValue = providerData.MZip,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(postalCodeModel);
                                    _db.SaveChanges();
                                }
                                #endregion
                            }
                            #endregion
                        }
                        else if (mailingData == null && providerData.MAddress != null && providerData.MAddress != "")
                        {
                            var Id = Guid.NewGuid().ToString();
                            #region New Mailing Data
                            // Address
                            var editedMAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:Address" && p.NewValue == providerData.MAddress);
                            if (editedMAddressData == null)
                            {
                                var addressModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MailingAddress:Address",
                                    OldValue = "",
                                    NewValue = providerData.MAddress,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(addressModel);
                                _db.SaveChanges();
                            }

                            // AptOrSuite
                            var editedMAptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:AptOrSuite" && p.NewValue == providerData.MSuite);
                            if (editedMAptOrSuiteData == null)
                            {
                                var suiteModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MailingAddress:AptOrSuite",
                                    OldValue = "",
                                    NewValue = providerData.MSuite,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(suiteModel);
                                _db.SaveChanges();
                            }

                            // City
                            var editedMCityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:City" && p.NewValue == providerData.MCity);
                            if (editedMCityData == null)
                            {
                                var cityModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MailingAddress:City",
                                    OldValue = "",
                                    NewValue = providerData.MCity,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(cityModel);
                                _db.SaveChanges();
                            }

                            // State
                            var editedMStateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:State" && p.NewValue == providerData.MState);
                            if (editedMStateData == null)
                            {
                                var stateModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MailingAddress:State",
                                    OldValue = "",
                                    NewValue = providerData.MState,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(stateModel);
                                _db.SaveChanges();
                            }

                            // County
                            var editedMCountyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:County" && p.NewValue == providerData.MCounty);
                            if (editedMCountyData == null)
                            {
                                var countyModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MailingAddress:County",
                                    OldValue = "",
                                    NewValue = providerData.MCounty,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(countyModel);
                                _db.SaveChanges();
                            }

                            // PostalCode
                            var editedMZipData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "MailingAddress:PostalCode" && p.NewValue == providerData.MZip);
                            if (editedMZipData == null)
                            {
                                var postalCodeModel = new Tbl_EditedPartyDetails
                                {
                                    ProviderId = partyId,
                                    FieldName = "MailingAddress:PostalCode",
                                    OldValue = "",
                                    NewValue = providerData.MZip,
                                    FieldId = Id,
                                    IsNew = true,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = userId,
                                    IsToDelete = false,
                                    IsCommitted = false,
                                    IsRejected = false,
                                    EditedBy = editedBy
                                };
                                _db.Tbl_EditedPartyDetails.Add(postalCodeModel);
                                _db.SaveChanges();
                            }
                            #endregion
                        }
                    }
                }
                #endregion
                flag = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SavePartyAddress ", ex.Message);
                flag = false;
            }
            return flag;
        }

        public bool SavePhoneEmail(EditedProviderPhoneEmailData partyData)
        {
            bool flag = false;
            try
            {
                var partyId = partyData.ProviderId;

                #region Get party info and save
                var basicData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                if (basicData != null)
                {
                    var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                    var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                    var party = new SearchedPartyData();

                    #region Get Phone Data
                    var phoneList = new List<PartyPhoneList>();
                    var phoneExistingData = (from sm in _db.ProviderPhones
                                             join mt in _db.PhoneTypes on sm.PhoneTypeId equals mt.PhoneTypeId
                                             where sm.ProviderId == partyId
                                             select new { sm.Extension, mt.PhoneTypeName, sm.PhoneTypeId, sm.PhoneId, sm.PhoneNumber }).ToList();
                    if (phoneExistingData.Any())
                    {
                        foreach (var item in phoneExistingData)
                        {
                            var phone = new PartyPhoneList
                            {
                                Extension = item.Extension,
                                PhoneId = item.PhoneId,
                                PhoneNumber = item.PhoneNumber,
                                PhoneType = item.PhoneTypeName,
                                PhoneTypeId = item.PhoneTypeId
                            };
                            phoneList.Add(phone);
                        }
                    }
                    party.PhoneList = phoneList;
                    #endregion

                    #region Save Phone Numbers
                    if (partyData.PhoneList != null && partyData.PhoneList.Any())
                    {
                        foreach (var phoneItem in partyData.PhoneList)
                        {
                            var phoneStaged = phoneItem.IsStageData;
                            if (phoneStaged)
                            {
                                var phoneId = phoneItem.PhoneId;
                                if (party.PhoneList.Any())
                                {
                                    var phoneData = party.PhoneList.FirstOrDefault(m => m.PhoneId == phoneId);
                                    if (phoneData != null)
                                    {
                                        var Id = phoneData.PhoneId;

                                        // PhoneNumber
                                        var editedPhoneData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhoneNumber" && p.NewValue == phoneItem.PhoneNumber.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""));
                                        if (editedPhoneData == null)
                                        {
                                            if (phoneData.PhoneNumber != phoneItem.PhoneNumber.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", ""))
                                            {
                                                var nameModel = new Tbl_EditedPartyDetails
                                                {
                                                    ProviderId = partyId,
                                                    FieldName = "PhoneNumber",
                                                    OldValue = phoneData.PhoneNumber,
                                                    NewValue = phoneItem.PhoneNumber,
                                                    FieldId = Id,
                                                    IsNew = false,
                                                    CreatedDate = DateTime.Now,
                                                    CreatedBy = userId,
                                                    IsToDelete = false,
                                                    IsCommitted = false,
                                                    IsRejected = false,
                                                    EditedBy = editedBy
                                                };
                                                _db.Tbl_EditedPartyDetails.Add(nameModel);
                                                _db.SaveChanges();
                                            }
                                        }

                                        // PhoneTypeId
                                        var typeId = phoneItem.PhoneTypeId.ToString();
                                        var editedPhoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhoneTypeId" && p.NewValue == typeId);
                                        if (editedPhoneTypeData == null)
                                        {
                                            if (phoneData.PhoneTypeId != phoneItem.PhoneTypeId)
                                            {
                                                var nameModel = new Tbl_EditedPartyDetails
                                                {
                                                    ProviderId = partyId,
                                                    FieldName = "PhoneTypeId",
                                                    OldValue = phoneData.PhoneTypeId.ToString(),
                                                    NewValue = phoneItem.PhoneTypeId.ToString(),
                                                    FieldId = Id,
                                                    IsNew = false,
                                                    CreatedDate = DateTime.Now,
                                                    CreatedBy = userId,
                                                    IsToDelete = false,
                                                    IsCommitted = false,
                                                    IsRejected = false,
                                                    EditedBy = editedBy
                                                };
                                                _db.Tbl_EditedPartyDetails.Add(nameModel);
                                                _db.SaveChanges();
                                            }
                                        }

                                        // Extension
                                        var editedExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "Extension" && p.NewValue == phoneItem.Extension);
                                        if (editedExtensionData == null)
                                        {
                                            if (phoneData.Extension != phoneItem.Extension)
                                            {
                                                var nameModel = new Tbl_EditedPartyDetails
                                                {
                                                    ProviderId = partyId,
                                                    FieldName = "Extension",
                                                    OldValue = phoneData.Extension,
                                                    NewValue = phoneItem.Extension,
                                                    FieldId = Id,
                                                    IsNew = false,
                                                    CreatedDate = DateTime.Now,
                                                    CreatedBy = userId,
                                                    IsToDelete = false,
                                                    IsCommitted = false,
                                                    IsRejected = false,
                                                    EditedBy = editedBy
                                                };
                                                _db.Tbl_EditedPartyDetails.Add(nameModel);
                                                _db.SaveChanges();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        var Id = Guid.NewGuid().ToString();
                                        var existsPhoneNumber = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.NewValue == phoneItem.PhoneNumber && m.ProviderId == partyId && m.FieldName == "PhoneNumber");
                                        if (existsPhoneNumber == null)
                                        {
                                            // PhoneNumber
                                            var nameModel = new Tbl_EditedPartyDetails
                                            {
                                                ProviderId = partyId,
                                                FieldName = "PhoneNumber",
                                                OldValue = "",
                                                NewValue = phoneItem.PhoneNumber,
                                                FieldId = Id,
                                                IsNew = true,
                                                CreatedDate = DateTime.Now,
                                                CreatedBy = userId,
                                                IsToDelete = false,
                                                IsCommitted = false,
                                                IsRejected = false,
                                                EditedBy = editedBy
                                            };
                                            _db.Tbl_EditedPartyDetails.Add(nameModel);
                                            _db.SaveChanges();
                                        }
                                        else
                                        {
                                            Id = existsPhoneNumber.FieldId;
                                        }

                                        var typeId = phoneItem.PhoneTypeId.ToString();
                                        var existsPhoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhoneTypeId" && p.NewValue == typeId);
                                        if (existsPhoneTypeData == null)
                                        {
                                            // PhoneTypeId
                                            var nameModelTypeId = new Tbl_EditedPartyDetails
                                            {
                                                ProviderId = partyId,
                                                FieldName = "PhoneTypeId",
                                                OldValue = "",
                                                NewValue = phoneItem.PhoneTypeId.ToString(),
                                                FieldId = Id,
                                                IsNew = true,
                                                CreatedDate = DateTime.Now,
                                                CreatedBy = userId,
                                                IsToDelete = false,
                                                IsCommitted = false,
                                                IsRejected = false,
                                                EditedBy = editedBy
                                            };
                                            _db.Tbl_EditedPartyDetails.Add(nameModelTypeId);
                                            _db.SaveChanges();
                                        }

                                        var existsExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "Extension" && p.NewValue == phoneItem.Extension);
                                        if (existsExtensionData == null)
                                        {
                                            // Extension
                                            var nameModelEx = new Tbl_EditedPartyDetails
                                            {
                                                ProviderId = partyId,
                                                FieldName = "Extension",
                                                OldValue = "",
                                                NewValue = phoneItem.Extension,
                                                FieldId = Id,
                                                IsNew = true,
                                                CreatedDate = DateTime.Now,
                                                CreatedBy = userId,
                                                IsToDelete = false,
                                                IsCommitted = false,
                                                IsRejected = false,
                                                EditedBy = editedBy
                                            };
                                            _db.Tbl_EditedPartyDetails.Add(nameModelEx);
                                            _db.SaveChanges();
                                        }
                                    }
                                }
                                else
                                {
                                    var Id = Guid.NewGuid().ToString();

                                    var existsPhoneNumber = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.NewValue == phoneItem.PhoneNumber && m.ProviderId == partyId && m.FieldName == "PhoneNumber");
                                    if (existsPhoneNumber == null)
                                    {
                                        // PhoneNumber
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhoneNumber",
                                            OldValue = "",
                                            NewValue = phoneItem.PhoneNumber,
                                            FieldId = Id,
                                            IsNew = true,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                    else
                                    {
                                        Id = existsPhoneNumber.FieldId;

                                    }

                                    var typeId = phoneItem.PhoneTypeId.ToString();
                                    var existsPhoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "PhoneTypeId" && p.NewValue == typeId);
                                    if (existsPhoneTypeData == null)
                                    {
                                        // PhoneTypeId
                                        var nameModelTypeId = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "PhoneTypeId",
                                            OldValue = "",
                                            NewValue = phoneItem.PhoneTypeId.ToString(),
                                            FieldId = Id,
                                            IsNew = true,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModelTypeId);
                                        _db.SaveChanges();
                                    }

                                    var existsExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "Extension" && p.NewValue == phoneItem.Extension);
                                    if (existsExtensionData == null)
                                    {
                                        // Extension
                                        var nameModelEx = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "Extension",
                                            OldValue = "",
                                            NewValue = phoneItem.Extension,
                                            FieldId = Id,
                                            IsNew = true,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModelEx);
                                        _db.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                    #region Get Email Data
                    var emailList = new List<PartyEmailList>();
                    var emailExistData = (from sm in _db.ProviderEmails
                                          join mt in _db.EmailTypes on sm.EmailTypeId equals mt.EmailTypeId
                                          where sm.ProviderId == partyId && mt.EmailTypeId == 1
                                          select new { sm.EmailAddress, mt.EmailTypeName, sm.EmailTypeId, sm.EmailId }).ToList();
                    if (emailExistData.Any())
                    {
                        foreach (var item in emailExistData)
                        {
                            var email = new PartyEmailList
                            {
                                EmailId = item.EmailId,
                                EmailAddress = item.EmailAddress,
                                EmailType = item.EmailTypeName,
                                EmailTypeId = item.EmailTypeId
                            };
                            emailList.Add(email);
                        }
                    }
                    party.EmailList = emailList;
                    #endregion

                    #region Save Email Addresses
                    if (partyData.EmailList != null && partyData.EmailList.Any())
                    {
                        foreach (var emailItem in partyData.EmailList)
                        {
                            var emailStaged = emailItem.IsStageData;
                            if (emailStaged)
                            {
                                var emailId = emailItem.EmailId;
                                if (party.EmailList.Any())
                                {
                                    var emailData = party.EmailList.FirstOrDefault(m => m.EmailId == emailId);
                                    if (emailData != null)
                                    {
                                        var Id = emailData.EmailId;

                                        // EmailAddress
                                        var editedEmailAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "EmailAddress" && p.NewValue == emailItem.EmailAddress);
                                        if (editedEmailAddressData == null)
                                        {
                                            if (emailData.EmailAddress != emailItem.EmailAddress)
                                            {
                                                var nameModel = new Tbl_EditedPartyDetails
                                                {
                                                    ProviderId = partyId,
                                                    FieldName = "EmailAddress",
                                                    OldValue = emailData.EmailAddress,
                                                    NewValue = emailItem.EmailAddress,
                                                    FieldId = Id,
                                                    IsNew = !string.IsNullOrEmpty(emailData.EmailAddress) ? false : true,
                                                    CreatedDate = DateTime.Now,
                                                    CreatedBy = userId,
                                                    IsToDelete = false,
                                                    IsCommitted = false,
                                                    IsRejected = false,
                                                    EditedBy = editedBy
                                                };
                                                _db.Tbl_EditedPartyDetails.Add(nameModel);
                                                _db.SaveChanges();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var Id = Guid.NewGuid().ToString();

                                    // EmailAddress
                                    var editedEmailAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "EmailAddress" && p.NewValue == emailItem.EmailAddress);
                                    if (editedEmailAddressData == null)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "EmailAddress",
                                            OldValue = "",
                                            NewValue = emailItem.EmailAddress,
                                            FieldId = Id,
                                            IsNew = true,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }
                            }
                            else
                            {
                                var Id = Guid.NewGuid().ToString();

                                // EmailAddress
                                var editedEmailAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "EmailAddress" && p.NewValue == emailItem.EmailAddress);
                                if (editedEmailAddressData == null)
                                {
                                    var nameModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "EmailAddress",
                                        OldValue = "",
                                        NewValue = emailItem.EmailAddress,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(nameModel);
                                    _db.SaveChanges();
                                }
                            }
                        }
                    }
                    #endregion

                    #region Get Website Data
                    var WebsiteList = new List<PartyWebsiteList>();
                    var webExistData = (from sm in _db.ProviderSocialMedias
                                        join mt in _db.SocialMediaTypes on sm.SocialMediaTypeId equals mt.SocialMediaTypeId
                                        where sm.ProviderId == partyId && mt.SocialMediaTypeId == 1
                                        select new { sm.SocialMediaLink, mt.SocialMediaTypeName, sm.SocialMediaTypeId, sm.SocialMediaId }).ToList();
                    if (webExistData.Any())
                    {
                        foreach (var item in webExistData)
                        {
                            var website = new PartyWebsiteList
                            {
                                WebsiteId = item.SocialMediaId,
                                WebsiteAddress = item.SocialMediaLink,
                                WebsiteType = item.SocialMediaTypeName,
                                WebsiteTypeId = item.SocialMediaTypeId
                            };
                            WebsiteList.Add(website);
                        }
                    }
                    party.WebsiteList = WebsiteList;
                    #endregion

                    #region Save Websites
                    if (party.WebsiteList != null && partyData.WebsiteList.Any())
                    {
                        foreach (var websiteItem in partyData.WebsiteList)
                        {
                            var websiteStaged = websiteItem.IsStageData;
                            if (websiteStaged)
                            {
                                var websiteId = websiteItem.WebsiteId;
                                if (party.WebsiteList.Any())
                                {
                                    var websiteData = party.WebsiteList.FirstOrDefault(m => m.WebsiteId == websiteId);
                                    if (websiteData != null)
                                    {
                                        var Id = websiteData.WebsiteId;

                                        // WebsiteAddress
                                        var editedEmailAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "Website" && p.NewValue == websiteItem.WebsiteAddress);
                                        if (editedEmailAddressData == null)
                                        {
                                            if (websiteData.WebsiteAddress != websiteItem.WebsiteAddress)
                                            {
                                                var nameModel = new Tbl_EditedPartyDetails
                                                {
                                                    ProviderId = partyId,
                                                    FieldName = "Website",
                                                    OldValue = websiteData.WebsiteAddress,
                                                    NewValue = websiteItem.WebsiteAddress,
                                                    FieldId = Id,
                                                    IsNew = !string.IsNullOrEmpty(websiteData.WebsiteAddress) ? false : true,
                                                    CreatedDate = DateTime.Now,
                                                    CreatedBy = userId,
                                                    IsToDelete = false,
                                                    IsCommitted = false,
                                                    IsRejected = false,
                                                    EditedBy = editedBy
                                                };
                                                _db.Tbl_EditedPartyDetails.Add(nameModel);
                                                _db.SaveChanges();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var Id = websiteItem.WebsiteId;

                                    // WebsiteAddress
                                    var editedEmailAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "Website" && p.NewValue == websiteItem.WebsiteAddress);
                                    if (editedEmailAddressData == null)
                                    {
                                        var nameModel = new Tbl_EditedPartyDetails
                                        {
                                            ProviderId = partyId,
                                            FieldName = "Website",
                                            OldValue = "",
                                            NewValue = websiteItem.WebsiteAddress,
                                            FieldId = Id,
                                            IsNew = true,
                                            CreatedDate = DateTime.Now,
                                            CreatedBy = userId,
                                            IsToDelete = false,
                                            IsCommitted = false,
                                            IsRejected = false,
                                            EditedBy = editedBy
                                        };
                                        _db.Tbl_EditedPartyDetails.Add(nameModel);
                                        _db.SaveChanges();
                                    }
                                }
                            }
                            else
                            {
                                var Id = websiteItem.WebsiteId;
                                // WebsiteAddress
                                var editedEmailAddressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(p => p.ProviderId == partyId && p.FieldName == "Website" && p.NewValue == websiteItem.WebsiteAddress);
                                if (editedEmailAddressData == null)
                                {
                                    var nameModel = new Tbl_EditedPartyDetails
                                    {
                                        ProviderId = partyId,
                                        FieldName = "Website",
                                        OldValue = "",
                                        NewValue = websiteItem.WebsiteAddress,
                                        FieldId = Id,
                                        IsNew = true,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = userId,
                                        IsToDelete = false,
                                        IsCommitted = false,
                                        IsRejected = false,
                                        EditedBy = editedBy
                                    };
                                    _db.Tbl_EditedPartyDetails.Add(nameModel);
                                    _db.SaveChanges();
                                }
                            }
                        }
                    }
                    #endregion
                    flag = true;
                }
                #endregion
            }
            catch (Exception ex)
            {
                var innerexcep = ex.InnerException.ToString();
                LogFile.AddException("SearchPartyRepository SavePhoneEmail ", ex.Message + ", InnerException: " + innerexcep);
                flag = false;
            }
            return flag;
        }

        public bool SaveProfile(EditedProvideProfileData partyData)
        {
            bool flag = false;
            try
            {
                var partyId = partyData.ProviderId;
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                #region Delete Old Values
                var prevData = _db.Tbl_EditedPartyDetails.Where(d => d.ProviderId == partyId && d.FieldName == "MemoryCare").ToList();
                if (prevData.Any())
                {
                    foreach (var item in prevData)
                    {
                        var data = _db.Tbl_EditedPartyDetails.Find(item.Id);
                        if (data != null)
                        {
                            _db.Entry(partyData).State = EntityState.Deleted;
                            _db.SaveChanges();
                        }
                    }
                }
                #endregion

                #region Profile Info
                if (partyData.ProviderProfileDataList != null && partyData.ProviderProfileDataList.Any())
                {
                    foreach (var profileItem in partyData.ProviderProfileDataList)
                    {
                        if (!string.IsNullOrEmpty(profileItem.ProviderProfileId))
                        {
                            var profileDefId = profileItem.ProfileDefinitionId;
                            var profileId = profileItem.ProviderProfileId;
                            var questionId = 0;

                            //Question
                            #region Save Question
                            var questions = _db.Questions.FirstOrDefault(p => p.ProfileDefinitionId == profileDefId && p.QuestionKey == "memory-care");
                            if (questions == null)
                            {
                                var questionModel = new Question
                                {
                                    QuestionText = "Memory care",
                                    QuestionDescription = "Memory care",
                                    QuestionTypeId = 9,
                                    AllowsMultiSelect = false,
                                    TextMaxLength = null,
                                    Required = false,
                                    Active = true,
                                    ProfileDefinitionId = profileDefId,
                                    TypeformQuestionId = null,
                                    SubSectionId = 1,
                                    MinValue = null,
                                    MaxValue = null,
                                    DisplayOrder = null,
                                    QuestionDisplayText = null,
                                    CareseekerDisplayText = null,
                                    QuestionKey = "memory-care",
                                    IsReadOnly = null,
                                    SNAP_PropertyName = null,
                                    CreatedDate = DateTime.Now
                                };
                                _db.Questions.Add(questionModel);
                                _db.SaveChanges();
                                questionId = questionModel.QuestionId;
                            }
                            else
                            {
                                questionId = questions.QuestionId;
                            }
                            #endregion

                            //ProviderProfile Property
                            #region ProviderProfile Property
                            var providerProperty = _db.ProviderProfileProperties.FirstOrDefault(p => p.ProviderProfileId == profileId && p.QuestionId == questionId);
                            if (providerProperty == null)
                            {
                                var providerPropertyModel = new ProviderProfileProperty
                                {
                                    ProviderProfilePropertyId = Guid.NewGuid().ToString().ToUpper(),
                                    QuestionId = questionId,
                                    PropertyBool = true,
                                    PropertyDateTime = null,
                                    PropertyDecimal = null,
                                    PropertyInt = null,
                                    PropertyLongText = null,
                                    PropertyShortText = null,
                                    PropertyMultiOption = null,
                                    ProviderProfileId = profileId,
                                    CreatedDate = DateTime.UtcNow
                                };
                                _db.ProviderProfileProperties.Add(providerPropertyModel);
                                _db.SaveChanges();
                            }
                            else
                            {
                                providerProperty.PropertyBool = true;
                                _db.Entry(providerProperty).State = EntityState.Modified;
                                _db.SaveChanges();
                            }
                            #endregion

                            // Save Edit Party Detail
                            #region Save Provider Profile
                            string tempProfileDefId = profileDefId.ToString();
                            string profileDefName = profileItem.ProfileDefinitionName;
                            var nameModel = new Tbl_EditedPartyDetails
                            {
                                ProviderId = partyId,
                                FieldName = "MemoryCare",
                                OldValue = "",
                                NewValue = profileDefName,
                                FieldId = profileId,
                                IsNew = false,
                                CreatedDate = DateTime.Now,
                                CreatedBy = userId,
                                IsToDelete = false,
                                IsCommitted = false,
                                IsRejected = false,
                                EditedBy = editedBy
                            };
                            _db.Tbl_EditedPartyDetails.Add(nameModel);
                            _db.SaveChanges();
                            #endregion
                        }
                    }
                }
                #endregion

                flag = true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SaveDbaName ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Send Removal Request
        public bool SendRemovealRequest(string providerId, int reason, string description)
        {
            bool flag = false;
            try
            {
                if (!string.IsNullOrEmpty(providerId))
                {
                    #region Basic Info
                    var basicData = _db.Tbl_ProviderRemoval.FirstOrDefault(p => p.ProviderId == providerId);
                    if (basicData == null)
                    {
                        //if(reason == 2)
                        //{
                        var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"]);
                        var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();
                        var Id = Guid.NewGuid().ToString();
                        var nameModel = new Tbl_ProviderRemoval
                        {
                            ProviderId = providerId,
                            ContactNo = "",
                            ReasonType = reason,
                            Description = description,
                            CreatedDate = DateTime.Now,
                            CreatedBy = userId,
                            ModifiedDate = DateTime.Now,
                            RequestCreateBy = editedBy
                        };
                        _db.Tbl_ProviderRemoval.Add(nameModel);
                        _db.SaveChanges();
                        flag = true;
                        //}
                        //else
                        //{
                        //    flag = true;
                        //}
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository SaveDbaName ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Continue

        #region Continue Party List
        public IEnumerable<EditedParty> EditedPartyList(string searchfilter, string sortCol, string sortOrder)
        {
            var partyList = new List<EditedParty>();
            try
            {
                var roleId = Convert.ToInt32(HttpContext.Current.Session["WhitelistRoleId"].ToString());
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                var query = (from ed in _db.Tbl_EditedPartyDetails
                             join p in _db.Providers on ed.ProviderId equals p.ProviderId
                             where ed.IsCommitted == false && ed.IsRejected == false && ed.EditedBy == editedBy && ed.NewValue != null
                             select new { p.ProviderId, p.DBAName, ed.EditedBy, ed.CreatedDate }).ToList();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    query = query.Where(e => (!String.IsNullOrEmpty(e.DBAName) && e.DBAName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.ProviderId.ToString()) && e.ProviderId.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.CreatedDate.ToString()) && e.CreatedDate.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.EditedBy) && e.EditedBy.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc
                /*------- Party Id-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        query = query.OrderBy(e => e.ProviderId).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        query = query.OrderByDescending(e => e.ProviderId).ToList();
                    }
                }

                /*------- Party Name-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        query = query.OrderBy(e => e.DBAName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        query = query.OrderByDescending(e => e.DBAName).ToList();
                    }
                }

                /*------- Edited By-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        query = query.OrderBy(e => e.EditedBy).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        query = query.OrderByDescending(e => e.EditedBy).ToList();
                    }
                }

                /*------- Created Date-----------*/
                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        query = query.OrderBy(e => e.CreatedDate).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        query = query.OrderByDescending(e => e.CreatedDate).ToList();
                    }
                }
                #endregion

                foreach (var data in query)
                {
                    var providerId = data.ProviderId;
                    var count = partyList.Where(m => m.ProviderId == providerId).ToList().Count;
                    if (count == 0)
                    {
                        var partyData = new EditedParty
                        {
                            ProviderId = data.ProviderId,
                            PartyName = data.DBAName,
                            EditedBy = data.EditedBy,
                            CreatedDate = data.CreatedDate
                        };
                        partyList.Add(partyData);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository EditedPartyList ", ex.Message);
            }
            return partyList;
        }
        #endregion

        #region ContinueEdit
        public ContinuePartyEditList ContinueEdit(string partyId)
        {
            var editData = new ContinuePartyEditList
            {
                PartyId = partyId
            };
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserId"].ToString());
                var roleId = Convert.ToInt32(HttpContext.Current.Session["WhitelistRoleId"].ToString());
                var editedBy = HttpContext.Current.Session["WhitelistName"].ToString();

                var partyDetails = GetPartyDetails(partyId);
                if (partyDetails != null)
                {
                    editData.PartyName = partyDetails.ProviderName;
                    editData.RoleId = roleId;
                    if (partyDetails.EmailList.Any())
                    {
                        foreach (var item in partyDetails.EmailList)
                        {
                            editData.PartyEmails += item.EmailAddress + ";";
                        }
                    }
                    editData.PartyEmails += editedBy + ";";

                    if (!string.IsNullOrEmpty(editData.PartyEmails))
                        editData.PartyEmails = editData.PartyEmails.TrimEnd(';');
                }
                var partyEditData = new List<ContinuePartyData>();

                var fieldData = _db.Tbl_EditedPartyDetails.Where(m => m.ProviderId == partyId && m.EditedBy == editedBy && m.IsCommitted == false && m.IsRejected == false && m.FieldName != "Comment").Select(m => m.FieldId).Distinct().ToList();
                foreach (var fieldItem in fieldData)
                {
                    var fieldId = fieldItem;
                    var partyData = new ContinuePartyData()
                    {
                        FieldId = fieldId
                    };

                    var partyEditList = new List<ContinuePartyEdit>();
                    var editList = _db.Tbl_EditedPartyDetails.Where(m => m.ProviderId == partyId && m.EditedBy == editedBy && m.FieldId == fieldId && m.IsCommitted == false && m.IsRejected == false).ToList();
                    foreach (var editListItem in editList)
                    {
                        if (string.IsNullOrEmpty(editListItem.NewValue) && string.IsNullOrEmpty(editListItem.OldValue))
                        {

                        }
                        else
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = editListItem.Id,
                                FieldName = editListItem.FieldName,
                                OldValue = editListItem.OldValue,
                                NewValue = editListItem.FieldName == "PhoneNumberType" || editListItem.FieldName == "PhoneTypeId" ? editListItem.NewValue.Replace("2", "Phone").Replace("3", "Mobile").Replace("4", "Fax").Replace("5", "Intake Fax") : editListItem.NewValue,
                                IsNew = editListItem.IsNew,
                                IsToDelete = editListItem.IsToDelete,
                            };
                            partyEditList.Add(eParty);
                        }
                    }
                    partyData.PartyEditList = partyEditList;
                    if (partyData.PartyEditList.Any())
                        partyEditData.Add(partyData);
                }

                editData.PartyEditData = partyEditData;
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository ContinueEdit ", ex.Message);
            }
            return editData;
        }
        #endregion

        #endregion

        #region GetUserType
        public int GetUserType()
        {
            int userType = (int)WhitelistUserType.Carelike;
            if (HttpContext.Current.Session["WhitelistUserType"] != null && !string.IsNullOrEmpty(HttpContext.Current.Session["WhitelistUserType"].ToString()))
            {
                try
                {
                    userType = Convert.ToInt32(HttpContext.Current.Session["WhitelistUserType"].ToString());
                }
                catch { }
            }
            return userType;
        }
        #endregion

        public void UpdateEpicDisplay(string partyId, bool isChecked, int userType, string updateFor)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProviderId", partyId);
                param.Add("@UserType", userType);
                param.Add("@UpdateFor", updateFor);
                param.Add("@IsChecked", isChecked);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("UpdateEpicDisplay", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("SearchPartyRepository UpdateEpicDisplay ", ex.Message);
            }
        }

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