using System;
using Spire.License;

namespace Carelike.Models.AdminModel
{
    public class MembershipModel
    {
        public int MembershipId { get; set; }
        public int MembershipTypeId { get; set; }

        public string MembershipType { get; set; }
        public string Issuer { get; set; }
        public string Description { get; set; }
        public string FullName { get; set; }
        public string Abbreviation { get; set; }
        public string LogoPath { get; set; }
        public string MoreInfoURL { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}