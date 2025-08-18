using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class SearchPartyModel
    {
        public string SearchType { get; set; }
        public string SearchText { get; set; }
        public string SearchState { get; set; }
    }

    public class SearchedPartyModel
    {
        public string PartyId { get; set; }
        public string PartyName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public bool IsExpired { get; set; }
        public bool IsRemoveRequestSent { get; set; }
        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
        public int UserType { get; set; }
    }

    public class SearchResult
    {
        public string PartyId { get; set; }
        public string PartyName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
    }
    public class SearchedPartyData
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? UntillDate { get; set; }
        public string ListingViewerLink { get; set; }

        public string PAddressId { get; set; }
        public string PAddress { get; set; }
        public string PSuite { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PCounty { get; set; }
        public string PZip { get; set; }
        public bool? PIsStandard { get; set; }
        public bool? PIsStageData { get; set; }

        public string MAddressId { get; set; }
        public string MAddress { get; set; }
        public string MSuite { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MCounty { get; set; }
        public string MZip { get; set; }
        public bool? MIsStandard { get; set; }
        public bool? MIsStageData { get; set; }

        public string NpiId { get; set; }

        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
        public int UserType { get; set; }
        public bool DisplayOnMs { get; set; }
        public bool DisplayOnEpic { get; set; }
        public bool DisplayInEpicDownload { get; set; }
        public bool ShowInPortal { get; set; }
        public bool ShowInDownload { get; set; }


        public List<PartyPhoneList> PhoneList { get; set; }
        public List<PartyEmailList> EmailList { get; set; }
        public List<PartyWebsiteList> WebsiteList { get; set; }
        public List<PartyPhotoList> PhotoList { get; set; }
        public List<PartyMemberShipList> Licenses { get; set; }
        public List<PartyProfileList> Profiles { get; set; }
    }

    public class PartyPhoneList
    {
        public string PhoneId { get; set; }
        public string PhoneNumber { get; set; }
        public int PhoneTypeId { get; set; }
        public string PhoneType { get; set; }
        public string Extension { get; set; }
        public bool IsStageData { get; set; }
        public bool IsPreferred { get; set; }
    }

    public class PartyEmailList
    {
        public string EmailId { get; set; }
        public string EmailAddress { get; set; }
        public int EmailTypeId { get; set; }
        public string EmailType { get; set; }
        public bool IsStageData { get; set; }
        public bool IsPreferred { get; set; }
    }

    public class PartyWebsiteList
    {
        public string WebsiteId { get; set; }
        public string WebsiteAddress { get; set; }
        public int WebsiteTypeId { get; set; }
        public string WebsiteType { get; set; }
        public bool IsStageData { get; set; }
        public bool IsPreferred { get; set; }
    }

    public class PartyPhotoList
    {
        public int PhotoId { get; set; }
        public string ImagePath { get; set; }
        public string ImageCaption { get; set; }
        public int? ImageOrder { get; set; }
        public bool? IsPortrait { get; set; }
        public int PhotoTypeId { get; set; }
        public string PhotoType { get; set; }
    }

    public class PartyMemberShipList
    {
        public int ProviderMembershipId { get; set; }
        public int MembershipId { get; set; }
        public string MemberShip { get; set; }
        public string Issuer { get; set; }
        public string MembershipNumber { get; set; }
        public bool IsStageData { get; set; }
    }

    public class PartyProfileList
    {
        public string ProviderProfileId { get; set; }
        public string ProfileDefinitionName { get; set; }
        public string ProfileDefinitionDescription { get; set; }
        public int ProfileDefinitionId { get; set; }
        public DateTime? Effective { get; set; }
        public DateTime? UntilDate { get; set; }
        public bool DisplayOnMs { get; set; }
        public bool DisplayOnEpic { get; set; }
        public bool DisplayInEpicDownload { get; set; }
        public bool ShowInPortal { get; set; }
        public bool ShowInDownload { get; set; }
    }

    public class EditedPartyData
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? UntillDate { get; set; }
        public string ListingViewerLink { get; set; }

        public string PAddressId { get; set; }
        public string PAddress { get; set; }
        public string PSuite { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PCounty { get; set; }
        public string PZip { get; set; }
        public bool? PIsStandard { get; set; }
        public bool PIsStageData { get; set; }

        public string MAddressId { get; set; }
        public string MAddress { get; set; }
        public string MSuite { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MCounty { get; set; }
        public string MZip { get; set; }
        public bool? MIsStandard { get; set; }
        public bool MIsStageData { get; set; }

        public List<PartyPhoneList> PhoneList { get; set; }
        public List<PartyEmailList> EmailList { get; set; }
        public List<PartyWebsiteList> WebsiteList { get; set; }
        public List<PartyPhotoList> PhotoList { get; set; }
        public List<PartyMemberShipList> Licenses { get; set; }
        public List<PartyProfileList> Profiles { get; set; }
        public string Comment { get; set; }
        public bool IsMemoryCare { get; set; }

        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
        public int UserType { get; set; }
        public bool DisplayOnMs { get; set; }
        public bool DisplayOnEpic { get; set; }
        public bool DisplayInEpicDownload { get; set; }
        public bool ShowInPortal { get; set; }
        public bool ShowInDownload { get; set; }
    }

    public class EditedParty
    {
        public string ProviderId { get; set; }
        public string PartyName { get; set; }
        public string EditedBy { get; set; }
        public bool? IsExpired { get; set; }
        public int HasRequest { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class ContinuePartyEditList
    {
        public string PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyEmails { get; set; }
        public int RoleId { get; set; }
        public string MembershipNumber { get; set; }
        public string NpiId { get; set; }
        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
        public int UserType { get; set; }
        public List<ContinuePartyData> PartyEditData { get; set; }
    }

    public class ContinuePartyData
    {
        public string FieldId { get; set; }
        public List<ContinuePartyEdit> PartyEditList { get; set; }
    }

    public class ContinuePartyEdit
    {
        public long Id { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public bool? IsNew { get; set; }
        public bool? IsToDelete { get; set; }
    }

    public class EditedProviderAddressData
    {
        public string ProviderId { get; set; }

        public string PAddressId { get; set; }
        public string PAddress { get; set; }
        public string PSuite { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PCounty { get; set; }
        public string PZip { get; set; }
        public bool? PIsStandard { get; set; }
        public bool PIsStageData { get; set; }

        public string MAddressId { get; set; }
        public string MAddress { get; set; }
        public string MSuite { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MCounty { get; set; }
        public string MZip { get; set; }
        public bool? MIsStandard { get; set; }
        public bool MIsStageData { get; set; }
    }

    public class EditedProviderPhoneEmailData
    {
        public string ProviderId { get; set; }
        public List<PartyPhoneList> PhoneList { get; set; }
        public List<PartyEmailList> EmailList { get; set; }
        public List<PartyWebsiteList> WebsiteList { get; set; }
    }

    public class EditedProvideProfileData
    {
        public string ProviderId { get; set; }
        public bool IsMemoryCare { get; set; }
        public List<ProviderProfileData> ProviderProfileDataList { get; set; }
    }

    public class ProviderProfileData
    {
        public string ProviderProfileId { get; set; }
        public int ProfileDefinitionId { get; set; }
        public string ProfileDefinitionName { get; set; }
    }

    public class PartyReview
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Reason { get; set; }
        public string Description { get; set; }
        public string RequestedBy { get; set; }
        public DateTime? RequestedOn { get; set; }
        public string MembershipNumber { get; set; }
        public string NpiId { get; set; }
    }

    public class TblProviderAddress
    {
        public string AddressId { get; set; }
        public string ProviderId { get; set; }
        public int AddressTypeId { get; set; }
        public string Attention { get; set; }
        public string Address { get; set; }
        public string AptOrSuite { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? UntilDate { get; set; }
        public bool? IsStandard { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public string County { get; set; }
        public bool IsSecondary { get; set; }
        public virtual AddressType AddressType { get; set; }
        public virtual Provider Provider { get; set; }
    }

    public class PartyPartnerCare
    {
        public string ProviderId { get; set; }
        public bool? IsPartnerInCare { get; set; }
        public bool? IsComprehensiveCare { get; set; }
    }

    public class EpicShowHide
    {
        public string ProviderId { get; set; }
        public string PortalApiKey { get; set; }
        public string DownloadApiKey { get; set; }
    }

    public class WhitelistProviders
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public string EditedBy { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public int HasRequest { get; set; }
        public bool IsEscalated { get; set; }
        public string Issuer { get; set; }
        public DateTime? RequestedDate { get; set; }
        public string MembershipNumber { get; set; }
    }
}