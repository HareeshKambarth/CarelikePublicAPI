using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public static class MelissadataModel
    {
        public class PostData
        {
            public string TransmissionReference { get; set; }
            public string CustomerId { get; set; }
            public string Actions { get; set; }
            public string Columns { get; set; }
            public IList<Records> RecordsList { get; set; } 
        }

        public class Records
        {
            public int RecordId { get; set; }
            public string CompanyName { get; set; }
            public string FullName { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public string Suite { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string PostalCode { get; set; }
        }

        public class Response
        {
            public string AddressKey { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public string City { get; set; }
            public string County { get; set; }
            public string CompanyName { get; set; }
            public string EmailAddress { get; set; }
            public string MelissaAddressKey { get; set; }
            public string MelissaAddressKeyBase { get; set; }
            public string NameFull { get; set; }
            public string PhoneNumber { get; set; }
            public string Plus4 { get; set; }
            public string PostalCode { get; set; }
            public string RecordExtras { get; set; }
            public string RecordId { get; set; }
            public string Reserved { get; set; }
            public string Suite { get; set; }
            public string State { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
        }
    }
}