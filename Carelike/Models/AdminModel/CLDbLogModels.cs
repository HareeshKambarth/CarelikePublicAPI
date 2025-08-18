using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class CldbLogModels
    {
        public IList<CareMatchProviderModel> GetCareMatchLogs { get; set; }
        public IList<ContactProviderModel> GetContactProviderLogs { get; set; }
        public IList<ProviderDetailedViewModel> GetProviderDetailedViewlogs { get; set; }
        public IList<SavedProvidersModel> GetSavedProviderLogs { get; set; }
        public IList<SearchModel> GetSearchLogs { get; set; }
        public IList<WebsiteProviderModel> GetWebsiteProviderLogs { get; set; }
        public IList<ContactProviderModel> GetContactProviderLogsForPhones { get; set; }

        public IList<CareMatchProviderModelLog> GetCareMatchLog { get; set; }
        public IList<ContactProviderModelLog> GetContactProviderLog { get; set; }
        public IList<ProviderDetailedViewModelLog> GetProviderDetailedViewLog { get; set; }
        public IList<SavedProvidersModelLog> GetSavedProviderLog { get; set; }
        public IList<SearchModelLog> GetSearchLog { get; set; }
        public IList<WebsiteProviderModelLog> GetWebsiteProviderLog { get; set; }
        public IList<ContactProviderModelLog> GetContactProviderPhoneLog { get; set; }

        public int GetCareMatchLogsCount { get; set; }
        public int GetContactProviderLogsCount { get; set; }
        public int GetProviderDetailedViewlogsCount { get; set; }
        public int GetSavedProviderLogsCount { get; set; }
        public int GetSearchLogsCount { get; set; }
        public int GetWebsiteProviderLogsCount { get; set; }
        public int GetContactProviderLogsForPhonesCount { get; set; }
    }
}