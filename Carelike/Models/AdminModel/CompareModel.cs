using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class CompareModel
    {
        public List<StageDataModel> StageDataList { get; set; }
        public List<LegacyDataModel> LegacyDataList { get; set; }
        public string HashId { get; set; }
        public List<ImporterHashDetails> MatchedHashProviders { get; set; }
    }

    public class StageDataModel
    {
        public int PartyId { get; set; }
        public string Name { get; set; }
        public string SpAddress { get; set; }
        public string SpCity { get; set; }
        public string SpState { get; set; }
        public string SpZip { get; set; }
        public string SpCounty { get; set; }
        public string SmAddress { get; set; }
        public string SmCity { get; set; }
        public string SmState { get; set; }
        public string SmZip { get; set; }
        public string SmCounty { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Category { get; set; }
        public bool? IsEscalate { get; set; }
        public bool IsRejected { get; set; }
        public bool IsNew { get; set; }
        public bool IsMerge { get; set; }
        public bool IsDuplicate { get; set; }

        public string AdminFirstName { get; set; }
        public string AdminLastName { get; set; }
        public string FacilityId { get; set; }
        public string LicenseNumber { get; set; }
        public string County { get; set; }
        public string StateLicensedBeds { get; set; }
        public string MedicareLicensedBeds { get; set; }

        public int FileId { get; set; }
        public string SWebsiteUrl { get; set; }
        public string Comment { get; set; }
        public int Reviews { get; set; }
        public bool InUse { get; set; }

        public bool IsPhysicalMelissaVerified { get; set; }
        public bool IsMailingMelissaVerified { get; set; }
        public List<StageQuestions> StageQuestionsList { get; set; }

        public string LicenseExpireDate { get; set; }
        public DateTime LicenseExpireDt { get; set; }
        public string LicenseId { get; set; }
        
        public int NextPartyId { get; set; }
    }

    public class LegacyDataModel
    {
        public string LPartyId { get; set; }
        public string LName { get; set; }
        public string LpAddress { get; set; }
        public string LpCity { get; set; }
        public string LpState { get; set; }
        public string LpZip { get; set; }
        public string LpCounty { get; set; }
        public string LmAddress { get; set; }
        public string LmCity { get; set; }
        public string LmState { get; set; }
        public string LmZip { get; set; }
        public string LmCounty { get; set; }
        public string LPhone { get; set; }
        public string LFax { get; set; }
        public string LCategory { get; set; }
        public string LEmail { get; set; }

        public string FacilityId { get; set; }
        public string LicenseNumber { get; set; }
        public string Issuer { get; set; }
        public string LicenseId { get; set; }
        public string LWebsiteUrl { get; set; }

        public bool IsClaimed { get; set; }
        public DateTime ClaimDate { get; set; }
        public List<LegacyQuestions> LegacyQuestionsList { get; set; }

        public bool IsExpired { get; set; }
    }

    public class ReviewRportModel
    {
        public string FileName { get; set; }
        public int FileId { get; set; }
        public string Source { get; set; }
        public int? RecordCount { get; set; }
        public int? IdentityReviewCount { get; set; }
        public int? DataFieldCount { get; set; }
        public int? MembershipCount { get; set; }
        public int? InUse { get; set; }
        public int? Escalate { get; set; }
        public string CategoryName { get; set; }
        public string StateName { get; set; }
        public string FileType { get; set; }
        public int? CommitCount { get; set; }
        public int? MembershipCommitCount { get; set; }
        public string IsInMelissaProcess { get; set; }
        public int InProgress { get; set; }
    }

    public class SummarizedReviewRportModel
    {
        public string Source { get; set; }
        public DateTime? UploadedDateTime { get; set; }
        public int? RecordCount { get; set; }
        public int? NoteCount { get; set; }
        public int? NewCount { get; set; }
        public int? RejectCount { get; set; }
        public int? UpdateCount { get; set; }
        public int? WaitingCount { get; set; }
        public int? NochangeCount { get; set; }
        public int? FileId { get; set; }
        public string CategoryName { get; set; }
        public string StateName { get; set; }
    }

    public class UserColorRuleModel
    {
        public string TextColor { get; set; }
        public string BgColor { get; set; }
        public bool IsUnderline { get; set; }
        public bool IsStrikethrough { get; set; }
    }

    public class FeedData
    {
        public int FileId { get; set; }
        public int UserId { get; set; }
        public int ImporterProviderId { get; set; }
        public int FeedId { get; set; }
        public int ActionId { get; set; }
        public string Comment { get; set; }

        public string SName { get; set; }
        public string SPhysicalAddress { get; set; }
        public string SPhysicalCity { get; set; }
        public string SPhysicalState { get; set; }
        public string SPhysicalZip { get; set; }
        public string SPhysicalCounty { get; set; }
        public string SMailingAddress { get; set; }
        public string SMailingCity { get; set; }
        public string SMailingState { get; set; }
        public string SMailingZip { get; set; }
        public string SMailingCounty { get; set; }
        public string SPhone { get; set; }
        public string SFax { get; set; }
        public string SEmail { get; set; }
        public string SCategory { get; set; }
        public string SWebsiteUrl { get; set; }

        public string EName { get; set; }
        public string EPhysicalAddress { get; set; }
        public string EPhysicalCity { get; set; }
        public string EPhysicalState { get; set; }
        public string EPhysicalZip { get; set; }
        public string EPhysicalCounty { get; set; }
        public string EMailingAddress { get; set; }
        public string EMailingCity { get; set; }
        public string EMailingState { get; set; }
        public string EMailingZip { get; set; }
        public string EMailingCounty { get; set; }
        public string EPhone { get; set; }
        public string EFax { get; set; }
        public string EEmail { get; set; }
        public string ECategory { get; set; }
        public string EWebsiteUrl { get; set; }

        public string LName { get; set; }
        public string LPhysicalAddress { get; set; }
        public string LPhysicalCity { get; set; }
        public string LPhysicalState { get; set; }
        public string LPhysicalZip { get; set; }
        public string LPhysicalCounty { get; set; }
        public string LMailingAddress { get; set; }
        public string LMailingCity { get; set; }
        public string LMailingState { get; set; }
        public string LMailingZip { get; set; }
        public string LMailingCounty { get; set; }
        public string LPhone { get; set; }
        public string LFax { get; set; }
        public string LEmail { get; set; }
        public string LWebsiteUrl { get; set; }

        public string LegacyProviderId { get; set; }
        public string QueIdWithAnswers { get; set; }
        public string EQueIdWithAnswers { get; set; }

        public int EProviderLicence { get; set; }
        public string EProviderLicenceNo { get; set; }
        public string lProviderLicence { get; set; }

        
    }

    public class ProviderDataField
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public string ImporterDBAName { get; set; }
        public string ImporterProviderId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public int ProfileCount { get; set; }
        public string Profiles { get; set; }
        public bool IsEscalate { get; set; }
        public int Reviewd { get; set; }
        public bool? EscalateStatus { get; set; }
        public bool RejectStatus { get; set; }
        public bool NewStatus { get; set; }
        public bool UpdateStatus { get; set; }
        public bool IsLegacyData { get; set; }
        public DateTime? UntilDate { get; set; }
        public string MatchedRule { get; set; }
        public string NextProviderId { get; set; }
        public int? TotalRecords { get; set; }
        public bool  IsClaim   { get; set; }
    }

    public class DataFieldCompareModel
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string WebSite { get; set; }
        public string Email { get; set; }
        public List<DataFieldMemberShipList> Licenses { get; set; }
        public DataFieldsCompareFields LagacyData { get; set; }
        public List<DataFieldsCompareFields> ImporterData { get; set; }
        public bool IsClaimed { get; set; }
        public bool HasMaskingAbility { get; set; }
        public string NextPartyId { get; set; }
        public int EmptId { get; set; }
        public string EmptLicenseNumber { get; set; }
    }

    public class DataFieldMemberShipList
    {
        public int MembershipId { get; set; }
        public string MemberShip { get; set; }
        public string Issuer { get; set; }
        public string MembershipNumber { get; set; }
    }

    public class DataFieldsCompareFields
    {
        public string ProviderId { get; set; }
        public string Name { get; set; }
        public string pAddress { get; set; }
        public string pCity { get; set; }
        public string pState { get; set; }
        public string pZip { get; set; }
        public string pCounty { get; set; }
        public string mAddress { get; set; }
        public string mCity { get; set; }
        public string mState { get; set; }
        public string mZip { get; set; }
        public string mCounty { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Website { get; set; }
        public string LicenseNumber { get; set; }
    }

    public class DataFieldStore
    {
        public int FileId { get; set; }
        public string LagacyProviderId { get; set; }
        public string ImporterProviderId { get; set; }
        public string Comment { get; set; }
        public string ActionId { get; set; }
        public string AcceptString { get; set; }
        public string RejectedString { get; set; }
        public string DeferString { get; set; }
        public string SubstitutionString { get; set; }
    }

    public class SearchFeed
    {
        public string SearchProviderName { get; set; }
        public string SearchProviderId { get; set; }
        public string SearchAddress { get; set; }
        public string SearchCity { get; set; }
        public string SearchState { get; set; }
        public string SearchZip { get; set; }
        public string SearchCounty { get; set; }
        public string SearchPhone { get; set; }
        public string SearchFax { get; set; }
        public string SearchEmail { get; set; }
        public string SearchWebsite { get; set; }
        public string SearchLicenceId { get; set; }
        public string SearchLicenceNumber { get; set; }
    }

    public class SearchedLegacyDataModel
    {
        public string PartyId { get; set; }
        public string Name { get; set; }
        public string PAddress { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PZip { get; set; }
        public string PCounty { get; set; }
        public string MAddress { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MZip { get; set; }
        public string MCounty { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Category { get; set; }
        public string Email { get; set; }

        public string FacilityId { get; set; }
        public string LicenceId { get; set; }
        public string LicenceNumber { get; set; }
        public string Issuer { get; set; }
        public string WebsiteUrl { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public bool IsExpired { get; set; }
    }

    public class MelisaModel
    {
        public List<MelissaStageDataModel> MelissaStageDataList { get; set; }
        public List<MelissaDataModel> MelissaDataList { get; set; }
    }

    public class MelissaStageDataModel
    {
        public int PartyId { get; set; }
        public int FeedId { get; set; }
        public string CompanyName { get; set; }
        public string PAddress { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PZip { get; set; }
        public string PCounty { get; set; }

        public string MAddress { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MZip { get; set; }
        public string MCounty { get; set; }
    }

    public class MelissaDataModel
    {
        public string PAddress { get; set; }
        public string PCity { get; set; }
        public string PPostalCode { get; set; }
        public string PState { get; set; }
        public string PCounty { get; set; }

        public string MAddress { get; set; }
        public string MCity { get; set; }
        public string MPostalCode { get; set; }
        public string MState { get; set; }
        public string MCounty { get; set; }
    }

    public class MelissaFeedData
    {
        public int FileId { get; set; }
        public int UserId { get; set; }
        public int ImporterProviderId { get; set; }
        public int FeedId { get; set; }

        public string SPhysicalAddress { get; set; }
        public string SPhysicalCity { get; set; }
        public string SPhysicalState { get; set; }
        public string SPhysicalZip { get; set; }

        public string SMailingAddress { get; set; }
        public string SMailingCity { get; set; }
        public string SMailingState { get; set; }
        public string SMailingZip { get; set; }

        public string EPhysicalAddress { get; set; }
        public string EPhysicalCity { get; set; }
        public string EPhysicalState { get; set; }
        public string EPhysicalZip { get; set; }

        public string EMailingAddress { get; set; }
        public string EMailingCity { get; set; }
        public string EMailingState { get; set; }
        public string EMailingZip { get; set; }
    }

    public class StageQuestions
    {
        public int QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class LegacyQuestions
    {
        public int QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class EditedQuestions
    {
        public int QuestionId { get; set; }
        public string Answer { get; set; }
    }

    public class SelectedProviders
    {
        public List<Providers> ProvidersList { get; set; }
    }

    public class Providers
    {
        public int FileId { get; set; }
        public string ProviderId { get; set; }
        public string CategoryIds { get; set; }
        public string EpmtIds { get; set; }
    }

    public class MembershipReviewData
    {
        public string ProviderId { get; set; }
        public int? MembershipId { get; set; }
        public string DBAName { get; set; }
        public string MAddress { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MZip { get; set; }
        public string MembershipNumber { get; set; }
        public string MembershipIds { get; set; }
        public string MembershipNumbers { get; set; }
    }

    public class MemebershipCommiData
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string ProfileDefinitionName { get; set; }
        public string Action { get; set; }
        public string Comment { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CategoryIds { get; set; }
        public string EpmtIds { get; set; }
    }

    public class ImporterHashDetails
    {
        public int ImporterProviderId { get; set; }
        public string DBAName { get; set; }
        public string ImporterHashId { get; set; }
        public List<ImporterStageDetails> ImporterStageDetails { get; set; }
    }

    public class ImporterStageDetails
    {
        public int StageId { get; set; }
        public string StageName { get; set; }
        public string Action { get; set; }
        public string Comment { get; set; }
        public DateTime? ActionDate { get; set; }
        public List<ImporterStageLogDetails> LogDetails { get; set; }
    }

    public class ImporterStageLogDetails
    {
        public int StageId { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public bool? Accepted { get; set; }
        public bool? Rejected { get; set; }
        public bool? Differed { get; set; }
        public bool? Committed { get; set; }
        public DateTime? ActionDate { get; set; }
    }

    public class MsOneToOneList
    {
        public int PartyId { get; set; }
        public string ProviderId { get; set; }
    }

    public class MsUnmatchedList
    {
        public int PartyId { get; set; }
    }

    public class StageDataListModel
    {
        public int PartyId { get; set; }        
        public string DBAName { get; set; }
        public string SpAddress { get; set; }
        public string SpCity { get; set; }
        public string SpState { get; set; }
        public string SpZip { get; set; }            
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }        
        public int FileId { get; set; }
        public int TotalRecords { get; set; }
        public int NextPartyId { get; set; }
    }

    public class GetStagingDataById
    {
        public int PartyId { get; set; }
        public string Name { get; set; }
        public string AdminFirstName { get; set; }
        public string AdminLastName { get; set; }
        public string FacilityId { get; set; }
        public string LicenseNumber { get; set; }
        public string County { get; set; }
        public string StateLicensedBeds { get; set; }
        public string MedicareLicensedBeds { get; set; }
        public string SpAddress { get; set; }
        public string SpCity { get; set; }
        public string SpState { get; set; }
        public string SpCounty { get; set; }
        public string SpZip { get; set; }
        public string SmAddress { get; set; }
        public string SmCity { get; set; }
        public string SmState { get; set; }
        public string SmCounty { get; set; }
        public string SmZip { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Category { get; set; }
        public string Email { get; set; }
        public bool IsEscasalte { get; set; }
        public string SWebsiteUrl { get; set; }
        public bool ApprovedFlag { get; set; }
        public string LicenceExpiryDate { get; set; }
        public Nullable<bool> IsPhysicalMelissaVerified { get; set; }
        public Nullable<bool> IsMailingMelissaVerified { get; set; }
        public string LicenceId { get; set; }
        public string ProviderUniqueReferenceId { get; set; }
    }

    public partial class GetLegacyDataByRules
    {
        public string LPartyId { get; set; }
        public string LName { get; set; }
        public string FKAName { get; set; }
        public string LAName { get; set; }
        public string LpAddress { get; set; }
        public string LpCity { get; set; }
        public string LpState { get; set; }
        public string LpZip { get; set; }
        public string LpCounty { get; set; }
        public string LmAddress { get; set; }
        public string LmCity { get; set; }
        public string LmState { get; set; }
        public string LmZip { get; set; }
        public string LmCounty { get; set; }
        public string LPhone { get; set; }
        public string Fax { get; set; }
        public string LCategory { get; set; }
        public string LWebsiteUrl { get; set; }
        public string LEmail { get; set; }
        public string LicenseId { get; set; }
        public string LicenseNumber { get; set; }
        public string Issuer { get; set; }
        public string ClaimedStatus { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string ProviderUniqueReferenceId { get; set; }
    }
}