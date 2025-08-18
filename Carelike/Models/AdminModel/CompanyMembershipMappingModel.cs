using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class CompanyMembershipMappingModel
    {
        public int CompanyMembershipMapId { get; set; }
        public int CompanyId { get; set; }
        public int MembershipTypeId { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}