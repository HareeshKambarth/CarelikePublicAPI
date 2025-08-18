using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class CompanyAddressMappingModel
    {
        public int CompanyAddressMapId { get; set; }
        public int CompanyId { get; set; }
        public int AddressTypeId { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}