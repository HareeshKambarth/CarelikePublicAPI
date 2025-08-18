using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class AnalyticsAllbusinessModel
    {
        public int AnalyticalControlId { get; set; }
        public bool ProfileViews { get; set; }
        public bool AppSearch { get; set; }
        public bool AppCareMatches { get; set; }
        public bool ProfileSaves { get; set; }
        public bool WebsiteClicks { get; set; }
        public bool PhoneNumberReveals { get; set; }
        public bool MessageSent { get; set; }
        public bool ReviewsReceived { get; set; }
        public bool SummaryGraph { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int UserId { get; set; }
    }
}