using System;
using System.Collections.Generic;
 

namespace Carelike.Models.AdminModel
{
    public class ContentTagModel
    {
        public ContentTagModel()
        {
            LstContentTagModels = new List<ContentTagModel>();  
        }
        public int ContentTagId { get; set; }
        public string ContentTagName { get; set; }
        public string ContentTagDesc { get; set; }
        public bool? IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }

        public List<ContentTagModel> LstContentTagModels { get; set; }
    }
}