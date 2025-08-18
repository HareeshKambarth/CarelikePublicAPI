using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class FilterResult
    {
        public string Name { get; set; }
        public int FileId { get; set; }
        public string DBAName { get; set; }        
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public int PartyId { get; set; }
        public string SpAddress { get; set; }
        public string SpCity { get; set; }
        public string SpState { get; set; }
        public string SpZip { get; set; }
        public string SmAddress { get; set; }
        public string SmCity { get; set; }
        public string SmState { get; set; }
        public string SmZip { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public bool IsEscalate { get; set; }
        public bool IsNew { get; set; }
        public bool IsDuplicate { get; set; }
        public bool IsMerge { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public bool UpdateFlag { get; set; }
        public Nullable<int> Reviewed { get; set; }
        public string EmailAddress { get; set; }
        public string LicenceExpiryDate { get; set; }
        public string LicenceId { get; set; }
        public string LicenseNumber { get; set; }
    }
}