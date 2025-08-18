using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class RegisterProviderModel
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public string Address { get; set; }
        public string AptOrSuite { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryIds { get; set; }
        public string EmailId { get; set; }
        public string CategoryName { get; set; }
        public bool? IsApproved { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public bool IsMelissaVerified { get; set; }
        public string County { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool IsEscalated { get; set; }
        public int TotalRecords { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists]
        public string Website { get; set; }
    }

    public class CompareProviderModel
    {
        public List<StageProviderModel> StageDataList { get; set; }
        public List<LegacyProviderModel> LegacyDataList { get; set; }
    }

    public class StageProviderModel
    {
        public string PartyId { get; set; }
        public string Name { get; set; }
        public string SpAddress { get; set; }
        public string SpCity { get; set; }
        public string SpState { get; set; }
        public string SpZip { get; set; }
        public string SpCounty { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Category { get; set; }
        public bool IsRejected { get; set; }
        public bool IsNew { get; set; }
        public bool IsMerge { get; set; }
        public string County { get; set; }
        public string AptOrSuite { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Comment { get; set; }
        public int Reviews { get; set; }
        public bool IsMelissaVerified { get; set; }
        public string NextPartyId { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists]
        public string Website { get; set; }
    }

    public class LegacyProviderModel
    {
        public string LPartyId { get; set; }
        public string LName { get; set; }
        public string LpAddress { get; set; }
        public string LpCity { get; set; }
        public string LpState { get; set; }
        public string LpZip { get; set; }
        public string LpCounty { get; set; }
        public string LPhone { get; set; }
        public string LFax { get; set; }
        public string LCategory { get; set; }
        public string LEmail { get; set; }
        public bool IsClaimed { get; set; }
        public DateTime ClaimDate { get; set; }
        public bool IsExpired { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists]
        public string LWebsite { get; set; }
    }

    public class SearchedLegacyProviderModel
    {
        public string PartyId { get; set; }
        public string Name { get; set; }
        public string PAddress { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PZip { get; set; }
        public string PCounty { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Category { get; set; }
        public string Email { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public bool IsExpired { get; set; }
        public bool IsClaimed { get; set; }
        public DateTime ClaimDate { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists]
        public string Website { get; set; }
    }

    public partial class GetLegacyDataResult
    {
        public string LPartyId { get; set; }
        public string LName { get; set; }
        public string LpAddress { get; set; }
        public string LpCity { get; set; }
        public string LpState { get; set; }
        public string LpZip { get; set; }
        public string LpCounty { get; set; }
        public string LPhone { get; set; }
        public string Fax { get; set; }
        public string LCategory { get; set; }
        public string LEmail { get; set; }
        public bool IsClaimed { get; set; }
        public DateTime? UntilDate { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists]
        public string LWebsite { get; set; }
    }

    public class FeedProvider
    {
        public int UserId { get; set; }
        public string ImporterProviderId { get; set; }
        public int ActionId { get; set; }
        public string Comment { get; set; }

        public string SName { get; set; }
        public string SPhysicalAddress { get; set; }
        public string SPhysicalCity { get; set; }
        public string SPhysicalState { get; set; }
        public string SPhysicalZip { get; set; }
        public string SPhysicalCounty { get; set; }
        public string SPhone { get; set; }
        public string SFax { get; set; }
        public string SEmail { get; set; }
        public string SCategory { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists] [26072023]
        public string SWebsite { get; set; }

        public string EName { get; set; }
        public string EPhysicalAddress { get; set; }
        public string EPhysicalCity { get; set; }
        public string EPhysicalState { get; set; }
        public string EPhysicalZip { get; set; }
        public string EPhysicalCounty { get; set; }
        public string EPhone { get; set; }
        public string EFax { get; set; }
        public string EEmail { get; set; }
        public string ECategory { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists] [26072023]
        public string EWebsite { get; set; }

        public string LName { get; set; }
        public string LPhysicalAddress { get; set; }
        public string LPhysicalCity { get; set; }
        public string LPhysicalState { get; set; }
        public string LPhysicalZip { get; set; }
        public string LPhysicalCounty { get; set; }
        public string LPhone { get; set; }
        public string LFax { get; set; }
        public string LEmail { get; set; }
        public string LCategory { get; set; }
        public string LegacyProviderId { get; set; }

        //HL-704 [CRND] Add Website to New Listing Creation Screen for all Claims Portals [Add Website field here, so that Website can bind in claim page, if exists]
        public string LWebsite { get; set; }
    }

    public class RegistredUserInfo
    {
        public string Email { get; set; }
        public string PartyName { get; set; }
    }
}