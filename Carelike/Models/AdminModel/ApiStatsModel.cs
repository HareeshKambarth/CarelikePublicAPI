using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class ApiStatsModel
    {
        public string RequestUrl { get; set; }
        public string RequestUserIp { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Category { get; set; }
        public string Miles { get; set; }
        public string ParentCategory { get; set; }
        public string PartnerComprehensiveCare { get; set; }
        public string PartnerCare { get; set; }
        public string GroupAffiliation { get; set; }
        public string NetworkPlan { get; set; }
        public string ProviderId { get; set; }
        public string CategoryId { get; set; }
        public string ParentCategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ParentCategoryName { get; set; }
        public DateTime RequestTime { get; set; }
        public int TotalRecords { get; set; }
    }

    public class MsCategoryBoxModel
    {   
        public string CategoryName { get; set; }
        public string CategoryGroupName { get; set; }
        public int SearchCount { get; set; }
    }

    public class MsCategoryGroupBoxModel
    {
        public string CategoryGroupName { get; set; }
        public int GroupSearchCount { get; set; }
    }
}