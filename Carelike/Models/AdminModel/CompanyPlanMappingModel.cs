using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class CompanyPlanMappingModel
    {
        public int CompanyPlanMapId { get; set; }
        public int CompanyId { get; set; }
        public int PlanTypeId { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}