using System;
using System.ComponentModel.DataAnnotations;

namespace Carelike.Models.AdminModel
{
    public class ContactProviderModel
    {
        [Key]
        public long ContactProviderId { get; set; }
        public string PortalURL { get; set; }
        public string IPAddress { get; set; }
        public string FromName { get; set; }
        public string FromEmail { get; set; }
        public string FromPhone { get; set; }
        public string Subject { get; set; }
        public string MessageToProvider { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ProviderId { get; set; }
    }

    public class ContactProviderModelLog
    {
        public string CreatedDate { get; set; }
        public int LogCount { get; set; }
    }
}
