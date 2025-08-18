using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class LicenseModel
    {
        public int LicenseId { get; set; } // int

        public string FirstName { get; set; } // Max 50 varchar
        public string LastName { get; set; } // Max 50 varchar
        public string Address1 { get; set; } // Max 500 varchar
        public string Address2 { get; set; } // Max 500 varchar
        public string Pincode { get; set; } // Max 50 varchar
        public string State { get; set; } // Max 50 varchar
        public string Country { get; set; } // Max 50 varchar
        public string Phone { get; set; } // Max 50 varchar
        public string Fax { get; set; } // Max 50 varchar
        public string Email { get; set; } // Max 100 varchar
        public string WebSite { get; set; } // Max 500 varchar

        public int CategoryGroupId { get; set; } //int
        public string CategoryGroupName { get; set; } // Relationship table
        public int ProfileDefinitionId { get; set; } //int
        public string ProfileDefinitionName { get; set; } // Relationship table
        

        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}

 
	