using System;
using System.ComponentModel.DataAnnotations;

namespace Carelike.Models.AdminModel
{
    public class ProviderDetailedViewModel
    {
        [Key]
        public long DetailedViewId { get; set; }
        public string PortalURL { get; set; }
        public string IPAddress { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ProviderId { get; set; }
    }

    public class ProviderDetailedViewModelLog
    {
        public string CreatedDate { get; set; }
        public int LogCount { get; set; }
    }
}
