using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class CompanyEmailMappingModel
    {
        public int CompanyEmailMapId { get; set; }
        public int CompanyId { get; set; }
        public int EmailTypeId { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}