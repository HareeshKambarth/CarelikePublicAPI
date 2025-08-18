using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Carelike.Models.Repository
{
    public class ReadApiRepository
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        #region Search Party List
        public List<SearchedPartyModel> GetSearchedList(SearchPartyModel model)
        {
            var searchedData = new List<SearchedPartyModel>();
            try
            {
                #region Create Api Request Url
                string restRequest = "";
                Stream ResponseReaderFile = null;
                int searchtype = Convert.ToInt32(model.SearchType);
                switch (searchtype)
                {
                    case (int)SearchType.DbaName:
                        restRequest += @"?name=" + Uri.EscapeDataString(model.SearchText);
                        break;
                    case (int)SearchType.Address:
                        restRequest += @"?address=" + Uri.EscapeDataString(model.SearchText);
                        break;
                    case (int)SearchType.PhoneNumber:
                        restRequest += @"?phone=" + Uri.EscapeDataString(model.SearchText);
                        break;
                }

                if (!string.IsNullOrEmpty(model.SearchState) && model.SearchState.Length == 2)
                {
                    restRequest += @"&state=" + Uri.EscapeDataString(model.SearchState);
                }
                if (string.IsNullOrEmpty(model.SearchState))
                {
                    restRequest += @"&state=All";                    
                }

                restRequest = @"https://publicapi.carelike.com/api/ProvidersDetail" + restRequest;
                #endregion

                #region Send Api Request
                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    HttpWebRequest WebRequestObject = (HttpWebRequest)HttpWebRequest.Create(restRequest);
                    WebRequestObject.Method = "GET";
                    WebRequestObject.Headers.Add("CarelikeApiKey", "Bearer:68BCAABA-7E7C-4EE8-AFD2-4F507AC0F664");
                    WebRequestObject.ContentType = "application/json;";
                    WebResponse Response = WebRequestObject.GetResponse();
                    ResponseReaderFile = Response.GetResponseStream();

                    StreamReader Reader = new StreamReader(ResponseReaderFile, Encoding.UTF8);
                    String ResponseString = Reader.ReadToEnd();
                    ProviderResult routes_list = JsonConvert.DeserializeObject<ProviderResult>(ResponseString);
                    SearchedPartyModel providerAddress = new SearchedPartyModel();
                    foreach(var item in routes_list.ProvidersLists)
                    {
                        var searchData = new SearchedPartyModel
                        {
                            PartyId = item.ProviderId,
                            PartyName = !string.IsNullOrEmpty(item.ProviderName) ? item.ProviderName : "",
                            Address = !string.IsNullOrEmpty(item.Address) ? item.Address : "",
                            City = !string.IsNullOrEmpty(item.City) ? item.City : "",
                            State = !string.IsNullOrEmpty(item.State) ? item.State : "",
                            Zip = !string.IsNullOrEmpty(item.Zip) ? item.Zip : "",
                            Phone = !string.IsNullOrEmpty(item.Phonenumber) ? item.Phonenumber : "",
                            IsExpired = false
                        };
                        searchedData.Add(searchData);
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("ReadApiRepository ApiRequest", ex.Message);
                    return null;
                }
                #endregion

                if (searchedData.Any())
                    searchedData = searchedData.ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReadApiRepository GetSearchedList ", ex.Message);
            }
            return searchedData;
        }
        #endregion

        #region Class
        public class ProviderResult
        {
            public bool Flag { get; set; }
            public string Message { get; set; }
            public List<ProviderData> ProvidersLists { get; set; }
        }

        public class ProviderData
        {
            public string ProviderId { get; set; }
            public string ProviderName { get; set; }
            public string Address { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string Zip { get; set; }
            public string Phonenumber { get; set; }
            public DateTime? CreatedDate { get; set; }
            public DateTime? UntilDate { get; set; }
            public List<ProviderProfile> Profiles { get; set; }
            public List<ProviderMembership> Memberships { get; set; }
            public decimal? DistanceInMiles { get; set; }
        }

        public class ProviderProfile
        {
            public string CategoryName { get; set; }
            public DateTime? ProfileCreatedDate { get; set; }
            public string CategoryGroupName { get; set; }
            public int CategoryId { get; set; }
            public int ParentCategoryId { get; set; }
            public string CategoryDescription { get; set; }
            public string CategoryIconAttribute { get; set; }
            public string CategoryButtonText { get; set; }
        }

        public class ProviderMembership
        {
            public string MembershipNumber { get; set; }
            public string Issuer { get; set; }
            public string Abbreviation { get; set; }
            public DateTime? MembershipCreatedDate { get; set; }
        }
        #endregion
    }
}