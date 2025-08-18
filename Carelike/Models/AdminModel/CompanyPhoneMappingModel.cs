using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class CompanyPhoneMappingModel
    {
        public int CompanyPhoneMapId { get; set; }
        public int CompanyId { get; set; }
        public int PhoneTypeId { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}