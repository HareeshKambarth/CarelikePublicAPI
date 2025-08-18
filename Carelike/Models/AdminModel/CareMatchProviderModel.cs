using System;
using System.ComponentModel.DataAnnotations;

namespace Carelike.Models.AdminModel
{
    public class CareMatchProviderModel
    {
        [Key]
        public long CareMatchProviderId { get; set; }
        public string PortalURL { get; set; }
        public string IPAddress { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ProviderId { get; set; }
    }

    public class CareMatchProviderModelLog
    {
        public string CreatedDate { get; set; }
        public int LogCount { get; set; }
    }
}
