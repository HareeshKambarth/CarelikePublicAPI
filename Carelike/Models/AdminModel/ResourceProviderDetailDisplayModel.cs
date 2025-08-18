using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class ResourceProviderDetailDisplayModel
    {
        public int ResourceProviderId { get; set; }
        public int ResourceProviderDtlId { get; set; }

        public string CompanyName { get; set; }
        public string CompanyDescription { get; set; }

        public string ContentTitle { get; set; }
        public string ContentDescription { get; set; }
        public string FileName { get; set; }
        public string InactivateOn { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Filetype { get; set; }
        public string FileAccessId { get; set; }
        //public List<int> ProfileDefinitionId { get; set; }
        //public List<int> ContentTagId { get; set; }

    }
}