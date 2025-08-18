using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class ProviderClaimImportLogModel
    {
        public string ProviderId { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string FacilityType { get; set; }
        public string State { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}