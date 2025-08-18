using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class ManageLicenceModel
    {
        public string ProviderId { get; set; }
        public string Provider { get; set; }
        public string Status { get; set; }
        public string LicenceNumber { get; set; }
        public string ExpiryDate { get; set; }
        public int? LicenceCount { get; set; }
        public string LastAction { get; set; }
    }

    public class ProviderDetail
    {
        public string ProviderId { get; set; }
        public string Provider { get; set; }
        public string Attention { get; set; }
        public string Address { get; set; }
        public string AptOrSuite { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public List<LicenceData> LicenceDataList { get; set; }
        public List<UserActions> UserActionsList { get; set; }
    }

    public class ImporterProviderDetail
    {
        public string ProviderId { get; set; }
        public string Provider { get; set; }
        public string Attention { get; set; }
        public string Address { get; set; }
        public string AptOrSuite { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public string EmailId { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string ExpiryDate { get; set; }
        public string LicenceNo { get; set; }

        public string MAddress { get; set; }
        public string MCity { get; set; }
        public string MPostalCode { get; set; }
        public string MState { get; set; }
        public string EmptId { get; set; }
        public string Category { get; set; }
        public string CategoryId { get; set; }
        public string Issuer { get; set; }
        public string Abbreviation { get; set; }
        public string Action { get; set; }
        public int ActionId { get; set; }
        public List<LicenceData> LicenceDataList { get; set; }

        public bool IsClaimed { get; set; }

        public List<PartyMembership> PartyMembershipList { get; set; }
        public List<PartyProfile> PartyProfileList { get; set; }
        public string AllEmptIds { get; set; }
        public string AllCategoryIds { get; set; }
    }

    public class LicenceData
    {
        public int EpmtId { get; set; }
        public string Membsership { get; set; }
        public string Issuer { get; set; }
        public string MembsershipNumber { get; set; }
    }

    public class UserActions
    {
        public string ActionBy { get; set; }
        public string Comment { get; set; }
        public string Action { get; set; }
        public string ActionDate { get; set; }
    }

    public class PartyMembership
    {
        public int MembershipId { get; set; }
        public string Issuer { get; set; }
        public string FullName { get; set; }
        public string Abbreviation { get; set; }
        public string MembershipNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class PartyProfile
    {
        public string ProviderProfileId { get; set; }
        public int ProfileDefinitionId { get; set; }
        public string ProfileDefinitionName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? UntilDate { get; set; }
    }
}