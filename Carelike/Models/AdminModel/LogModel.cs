using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class LogModel
    {
    }

    public class LogMetadata
    {
        public string RequestContentType { get; set; }
        public string RequestUri { get; set; }
        public string RequestMethod { get; set; }
        public DateTime? RequestTimestamp { get; set; }
        public string ResponseContentType { get; set; }
        public HttpStatusCode ResponseStatusCode { get; set; }
        public DateTime? ResponseTimestamp { get; set; }
        public string RequestUserIp { get; set; }
        public string RequestParameters { get; set; }
    }

    public class ApiParameters
    {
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
        public string CategoryId { get; set; }
        public string ProviderId { get; set; }
    }
}