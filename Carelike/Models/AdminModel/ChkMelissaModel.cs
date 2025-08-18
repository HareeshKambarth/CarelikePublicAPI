using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class ChkMelissaModel
    {
        public string FileName { get; set; }
        public int ImporterProviderId { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string AddressType { get; set; }
    }

    public class MelissaLog
    {
        public int? FileId { get; set; }
        public string FileName { get; set; }
        public string ProviderName { get; set; }
        public int? ImporterProviderId { get; set; }
        public string AddressType { get; set; }
        public string FileAddress { get; set; }
        public string FileCity { get; set; }
        public string FileState { get; set; }
        public string FilePostalCode { get; set; }
        public string FileCounty { get; set; }
        public string ProdAddress { get; set; }
        public string ProdCity { get; set; }
        public string ProdState { get; set; }
        public string ProdPostalCode { get; set; }
        public string ProdCounty { get; set; }
        public string CreatedDate { get; set; }
    }
}