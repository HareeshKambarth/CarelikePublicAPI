using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class ResourceProviderModel
    {
        public int ResourceProviderId { get; set; }
        public int ResourceProviderDtlId { get; set; }
        
        public string Name { get; set; }
        public string Description { get; set; }
        public int? ResourcesCount { get; set; }
         //public int ContentTagId { get; set; }
        
        public string ContentTitle { get; set; }
        public string ContentDescription { get; set; }
        public string Uploadfile { get; set; }
        public DateTime InactivateOn { get; set; }
        public int? UserId { get; set; }
        public int? HitsYtd { get; set; }
        public int? HitsCurrentMo { get; set; }

        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }

        public string Filetype { get; set; }
        public string FileAccessId { get; set; }

        public List<int> ProfileDefinitionId { get; set; }
        public List<int> ContentTagId { get; set; }

        public List<ResourceProviderDtlModel> ContentTagsList { get; set; }    
    }

    public class ResourceProviderDtlModel
    {
        public int ResourceProviderDtlId { get; set; }
        public int? ResourceProviderId { get; set; }
        public string ContentTitle { get; set; }
        public string ContentDescription { get; set; }
        public string Uploadfile { get; set; }
        public string FileType { get; set; }
        public string FileAccessId { get; set; }
        public DateTime InactivateOn { get; set; }
        public int? HitsYtd { get; set; }
        public int? HitsCurrentMo { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
    }
}