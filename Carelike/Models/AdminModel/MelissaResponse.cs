using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class MelissaResponse
    {
        public List<Records> Records;
        public string TotalRecords;
        public string TransmissionReference;
        public string TransmissionResults;
        public string Version;
    }


    public class Records
    {
        public string AddressExtras;
        public string AddressKey;
        public string AddressLine1;
        public string AddressLine2;
        public string City;
        public string CompanyName;
        public string EmailAddress;
        public double? Latitude;
        public double? Longitude;
        public string MelissaAddressKey;
        public string MelissaAddressKeyBase;
        public string NameFull;
        public string PhoneNumber;
        public string PostalCode;
        public string RecordExtras;
        public string RecordID;
        public string Reserved;
        public string Results;
        public string State;
        public string Suite;        
        public string CountyName;
        public string Plus4;
    }

    public class VerifiedResponse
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
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}