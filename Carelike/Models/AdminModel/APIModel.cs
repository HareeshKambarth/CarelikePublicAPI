using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class APIModel
    {
        public int APIId { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ProfileDefinitionId { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public System.DateTime ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public string APIKey { get; set; }

        public List<ddllist> CustomerCategoryList { get; set; }
        public List<ddllist> CustomerStateList { get; set; }
        public List<CategoryQiseQues> QuestionList { get; set; }

        public List<int> APIStateList { get; set; }
        public List<int> APICategoryList { get; set; }
        public List<int> APIPhoneTypeList { get; set; }
        public List<int> APIMembershipTypeList { get; set; }
        public List<int> APIAddressTypeList { get; set; }
        public List<string> APIQuestionList { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Email { get; set; }
        public bool AllowProviderID { get; set; }
        public string PortalURL { get; set; }
        public string UploadLogo { get; set; }
        public string TargetUrl { get; set; }
        public string WelcomeTitle { get; set; }
        public string Instruction { get; set; }
        public bool ShowAdvancedfilters { get; set; }
        public bool DisplayCarematch { get; set; }
        public string ListingIntro { get; set; }
        public string TermsOfServiceType { get; set; }
        public string PrivacyPolicyType { get; set; }
        public string TermsOfServiceValue { get; set; }
        public string PrivacyPolicyValue { get; set; }
        public List<int?> APIExcludedEpmtIdList { get; set; }
        public bool ShowAwards { get; set; }
        public bool IsMultiProfileMapping { get; set; }
        public string WebBannerImage { get; set; }
        public string EpicId { get; set; }
        public bool EpicFormat2017 { get; set; }
        public bool EpicFormat2018 { get; set; }
        public bool EpicFormat2018Plus { get; set; }
        public string CategoryInstruction { get; set; }
        public string BottomTopTitle { get; set; }
        public string Disclaimer { get; set; }
        public int NumberOfColumns { get; set; }
        public string FontFamily { get; set; }
        public string FooterLeft { get; set; }
        public string FooterRight { get; set; }
        public long? EpicSeries { get; set; }
        public bool Without5005 { get; set; }
        public string DefaultSortType { get; set; }
        public bool Resources { get; set; }
        public bool Help { get; set; }
        public List<int> APIExcludedEpicMembershipIdList { get; set; }
        public APIPDFMapping APIPDFMapping { get; set; }
        //public List<APIReferralCategory> APICustomCategoryGroupList { get; set; }
        //public List<APIReferralType> APICustomCategoryList { get; set; }
        public bool IsDistanceShownPDF { get; set; }
        public bool IsReqContactProvider { get; set; }
        public bool IsReqShareReport { get; set; }
        public bool IsDisplayCustomCategoryOnPortal { get; set; }
        public bool SuppressQuotes { get; set; }
        public string ProviderIdType { get; set; }
        public bool ShowAdvancedfiltersRating { get; set; }
        public bool ShowProviderRegistrationPage { get; set; }
        public string ProviderRegistrationPageLogo { get; set; }
        public string ProviderRegistrationPageText { get; set; }
        public bool SavePastHistory { get; set; }
        public string DefaultSortDirection { get; set; }
        public bool ShowNSP { get; set; }
        public bool IsPublicAPIProviderEdit { get; set; }
        public int DefaultSearchDistance { get; set; }
        public bool ShowBusinessDescription { get; set; }
        public bool IsDemoSite { get; set; }
        public bool IsProviderNameHyperlinked { get; set; }
        public BannerModel APIBanner { get; set; }
        public string EpicCountryDisplay { get; set; }
    }

    public class ddllist
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public partial class LicenceTypeByApiIdResult
    {
        public int MembershipId { get; set; }
        public string Abbreviation { get; set; }
    }
    public class CategoryQiseQues
    {
        public int CategoryId { get; set; }

        public List<_QuestoinList> Ques { get; set; }
    }

    public class _QuestoinList
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class APIQuestion
    {
        public int QuestionId { get; set; }
        public int ProfileDefinitionId { get; set; }
        public int SubSectionId { get; set; }
        public string TypeformQuestionId { get; set; }
        public string QuestionText { get; set; }
        public string QuestionDescription { get; set; }
        public int QuestionTypeId { get; set; }
        public Nullable<bool> AllowsMultiSelect { get; set; }
        public Nullable<int> TextMaxLength { get; set; }
        public bool Required { get; set; }
        public bool Active { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> MinValue { get; set; }
        public Nullable<int> MaxValue { get; set; }
        public string QuestionDisplayText { get; set; }
        public Nullable<int> DisplayOrder { get; set; }
        public string QuestionKey { get; set; }
        public Nullable<bool> IsReadOnly { get; set; }
        public string SNAP_PropertyName { get; set; }
        public string CareseekerDisplayText { get; set; }
    }

    public class APIResult
    {
        public List<APIProvider> Provider { get; set; }
    }

    public class APIResultMorecare
    {
        public List<APIProviderMorecare> Provider { get; set; }
    }

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }

    public class Profiles
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ProfileKey { get; set; }
        public string CategoryDescription { get; set; }
        public int ParentCategoryId { get; set; }
        public string CategoryGroupName { get; set; }
        public List<Ratings> Ratings { get; set; }
    }

    public class TempProfiles
    {
        public string ProviderId { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ProfileKey { get; set; }
        public string CategoryDescription { get; set; }
        public int ParentCategoryId { get; set; }
        public string CategoryGroupName { get; set; }
        public List<TempRatings> Ratings { get; set; }
    }
    public class Ratings
    {
        public string ProfileKey { get; set; }
        public string ProfileValue { get; set; }
    }

    public class TempRatings
    {
        public string ProviderId { get; set; }
        public string ProfileKey { get; set; }
        public string ProfileValue { get; set; }
    }

    public class TempQuestion
    {
        public int QuestionId { get; set; }
        public string QuestionTypeKey { get; set; }
    }

    public class TempProviderProfileProperty
    {
        public string ProviderId { get; set; }
        public string ProviderProfilePropertyId { get; set; }
        public string ProviderProfileId { get; set; }
        public int QuestionId { get; set; }
        public bool PropertyBool { get; set; }
        public int? PropertyInt { get; set; }
        public string PropertyDateTime { get; set; }
        public string PropertyDecimal { get; set; }
        public string PropertyShortText { get; set; }
        public string PropertyLongText { get; set; }
        public string PropertyMultiOption { get; set; }
        public string PropertyResponseOptions { get; set; }
    }

    public class TempQuestionResponseOption
    {
        public string ProviderId { get; set; }
        public int QuestionId { get; set; }
        public string ResponseOptionText { get; set; }
        public string SNAP_PropertyValue { get; set; }
    }


    public class ProfileList
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ProfileKey { get; set; }
        public string CategoryDescription { get; set; }
        public int ParentCategoryId { get; set; }
        public string CategoryGroupName { get; set; }

    }
    public class RatingList
    {
        public string ProviderId { get; set; }
        public int ProfileDefinitionId { get; set; }
        public string ProfileKey { get; set; }
        public string ProfileValue { get; set; }
    }

    public class ProviderProfileDefinition
    {
        public int ProfileDefinitionID { get; set; }
        public string ProfileDefinitionName { get; set; }
    }

    public class APITempData
    {
        public Provider _provider { get; set; }
        public int ProviderDefinitionID { get; set; }
        public int PartyId { get; set; }
    }

    public class ProviderModel
    {
        public string ProviderId { get; set; }

        public string DBAName { get; set; }

        public System.DateTime CreatedDate { get; set; }

        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public Nullable<System.DateTime> UntilDate { get; set; }
         

        public string FKAName { get; set; }

        public string LAName { get; set; }

    }

    public class APICustomColumns
    {
        public string DBColumn { get; set; }
        public string CustomColumn { get; set; }
        public bool IsActive { get; set; }
    }


    public class APIProvider
    {
        public string ProviderId { get; set; }
        public int PartyId { get; set; }
        public string DBAName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string FKAName { get; set; }
        public string LAName { get; set; }
        public List<APIProviderAddress> Addresses { get; set; }
        public List<APIProviderMembership> Memberships { get; set; }
        public List<APIProviderPhone> Phones { get; set; }
        public List<APIProviderQuestions> Questions { get; set; }
        public List<Category> Category { get; set; }
        //public string PortalURL { get; set; }
        //public string UploadLogo { get; set; }
        public string WelcomeTitle { get; set; }
        public string Instruction { get; set; }
        //public bool ShowAdvancedfilters { get; set; }
        //public bool DisplayCarematch { get; set; }
        public string ListingIntro { get; set; }
        //public string TermsOfServiceType { get; set; }
        //public string PrivacyPolicyType { get; set; }
        public string TermsOfServiceValue { get; set; }
        public string PrivacyPolicyValue { get; set; }
    }

    public class APIProviderMorecare
    {
        public string ProviderId { get; set; }
        public int PartyId { get; set; }
        public string DBAName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string FKAName { get; set; }
        public string LAName { get; set; }
        public List<APIProviderAddress> Addresses { get; set; }
        public List<APIProviderMembershipMoreCare> Memberships { get; set; }
        public List<APIProviderPhone> Phones { get; set; }
        public List<APIProviderQuestionsMoreCare> Questions { get; set; }
        public List<Profiles> Profiles { get; set; }
        //public string PortalURL { get; set; }
        //public string UploadLogo { get; set; }
        public string WelcomeTitle { get; set; }
        public string Instruction { get; set; }
        //public bool ShowAdvancedfilters { get; set; }
        //public bool DisplayCarematch { get; set; }
        public string ListingIntro { get; set; }
        //public string TermsOfServiceType { get; set; }
        //public string PrivacyPolicyType { get; set; }
        public string TermsOfServiceValue { get; set; }
        public string PrivacyPolicyValue { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Pictures { get; set; }
        public string PanoramicImages { get; set; }
    }

    public class APIProviderAddress
    {
        public string AddressId { get; set; }
        //public int AddressTypeId { get; set; }
        public string AddressType { get; set; }
        public string Attention { get; set; }
        public string Address { get; set; }
        public string AptOrSuite { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
    }

    public class TempAPIProviderAddress
    {
        public string ProviderId { get; set; }
        public string AddressId { get; set; }
        //public int AddressTypeId { get; set; }
        public string AddressType { get; set; }
        public string Attention { get; set; }
        public string Address { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public string AptOrSuite { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
    }

    public class APIProviderMembership
    {
        //public int ProviderMembershipId { get; set; }
        //public int MembershipId { get; set; }
        public string MembershipType { get; set; }
        public string MembershipNumber { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string Issuer { get; set; }
        public string FullName { get; set; }
        public string Abbreviation { get; set; }
    }

    public class TempAPIProviderMembership
    {
        //public int ProviderMembershipId { get; set; }
        //public int MembershipId { get; set; }
        public string ProviderId { get; set; }
        public string MembershipType { get; set; }
        public string MembershipNumber { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string Issuer { get; set; }
        public string FullName { get; set; }
        public string Abbreviation { get; set; }
    }

    public class APIProviderMembershipMoreCare
    {
        public int MembershipTypeId { get; set; }
        public string MembershipType { get; set; }
        public string MembershipNumber { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string Issuer { get; set; }
        public string FullName { get; set; }
        public string Abbreviation { get; set; }
    }
    public class APIProviderPhone
    {
        public string PhoneId { get; set; }
        //public int PhoneTypeId { get; set; }
        public string PhoneType { get; set; }
        public string PhoneNumber { get; set; }
        public string Extension { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class TempAPIProviderPhone
    {
        public string ProviderId { get; set; }
        public string PhoneId { get; set; }
        public string PhoneType { get; set; }
        public string PhoneNumber { get; set; }
        public string Extension { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class APIProviderQuestions
    {
        public int QuestionId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string Answer { get; set; }
        public List<APIProviderAnswers> Answers { get; set; }
    }

    public class APIProviderQuestionsMoreCare
    {
        public int QuestionId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string Answer { get; set; }
        public List<APIProviderAnswersMorecare> Answers { get; set; }
    }

    public class TempAPIProviderQuestionsMoreCare
    {
        public string ProviderId { get; set; }
        public int QuestionId { get; set; }
        public int CategoryId { get; set; }
        
        public string CategoryName { get; set; }
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string Answer { get; set; }
        public List<APIProviderAnswersMorecare> Answers { get; set; }
    }

    public class APIProviderAnswers
    {
        public string AnswerOption { get; set; }
    }

    public class APIProviderAnswersMorecare : ICloneable
    {
        public string AnswerOption { get; set; }
        public string AnswerKey { get; set; }
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
    public class APIProviderAnswersMorecareSub
    {
        public string AnswerOption { get; set; }
        public string AnswerKey { get; set; }
    }

    public class TempResponseAnswers
    {
        public string ProviderId { get; set; }
        public int QuestionId { get; set; }
        public string AnswerOption { get; set; }
        public string AnswerKey { get; set; }
    }

    public class CategoryFillRateModel
    {
        public string Category { get; set; }
        public string QuestionText { get; set; }
        public int ResponseCount { get; set; }
        public int TotalCount { get; set; }
        public double FillRate { get; set; }
        public int CategoryId { get; set; }
        public int QuestionId { get; set; }
    }

    public class CatFillRate
    {
        public int CategoryId { get; set; }
        public double FillRate { get; set; }
        public int TotalFillRate { get; set; }
    }

    public class OverAllFillRate
    {
        public List<CategoryFillRateModel> Categories { get; set; }
        public List<CatFillRate> AvgFillRates { get; set; }
        public double TotalFilRate { get; set; }
    }

    public class ExcludedEpmtModel
    {
        public int ExcludeId { get; set; }
        public string ApiKey { get; set; }
        public int EmptId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class EpmtApiColumns
    {
        public int MembershipId { get; set; }
        public string Abbreviation { get; set; }
        public Nullable<int> EmptId { get; set; }
    }

    public class APIReferralCategory
    {
        public int ReferralCategoryId { get; set; }
        public string ReferralCategoryName { get; set; }
        public string ReferralCategoryDescription { get; set; }
        public int ApiId { get; set; }
        public int? DisplayOrder { get; set; }
        public int? ColumnNumber { get; set; }
    }

    public class APIReferralType
    {
        public int ReferralTypeId { get; set; }
        public int ReferralCategoryId { get; set; }
        public string ReferralCategoryName { get; set; }
        public string ReferralTypeName { get; set; }
        public string ReferralDescription { get; set; }
        public int ApiId { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsNSP { get; set; }
        public bool IsDisplay { get; set; }
    }

    public class ApiProviderEmails
    {
        public string Emails { get; set; }
    }

    public class ApiProviderWebsites
    {
        public string Websites { get; set; }
    }

    public class ApiProviderPictures
    {
        public string Pictures { get; set; }
    }

    public class ApiProviderPanoramicImages
    {
        public string PanoramicImages { get; set; }
    }

    public class APIProviderLabelModel
    {
        public int ProviderLableID { get; set; }
        public int APIId { get; set; }
        public int QuestionId { get; set; }
        public int ResponseOptionId { get; set; }
        public string DisplayText { get; set; }
        public string FontColorCode { get; set; }
        public string BackgroundColorName { get; set; }
        public string BackgroundColorCode { get; set; }
        public string Icon { get; set; }
        public bool IsOnTop { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }

        public string Category { get; set; }
        public string QuestionText { get; set; }
        public string ResponseOptionText { get; set; }
    }

    public class EpicFilterList
    {
        public string Category { get; set; }
        public string QuestionText { get; set; }
        public string DisplayText { get; set; }
        public int ProviderLableID { get; set; }
    }

    public class APIDownloadTempData
    {
        public string ProviderId { get; set; }
        public string DBAName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> UntilDate { get; set; }
        public string FKAName { get; set; }
        public string LAName { get; set; }
        public int ProviderDefinitionID { get; set; }
        public int PartyId { get; set; }
    }

    public class PdfQuestionList
    {
        public string Category { get; set; }
        public string QuestionText { get; set; }
        public int DisplayOrder { get; set; }
        public int APIPDFQuestionMapId { get; set; }
    }

    public class APIProviderAlz
    {
        public string BusinessName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public string MemoryCare { get; set; }
    }

    public class AlzAddress
    {
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
    }

    public class APISubMenuModel
    {
        public int SubMenuID { get; set; }
        public Nullable<int> MenuID { get; set; }
        public string SubMenuName { get; set; }
        public Nullable<int> DisplayOrder { get; set; }
        public string SubMenuUrl { get; set; }
        public Nullable<bool> VisibleInMenu { get; set; }
        public string MenuName { get; set; }
    }

    public class APIRestrictedProviderModel
    {
        public int APIRestrictedProviderId { get; set; }
        public int APIId { get; set; }
        public string DBAName { get; set; }
        public int ProfileDefinitionId { get; set; }
        public bool IsActive { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string ProfileDefinitionName { get; set; }
    }

    public class APIFilterQuestionModel
    {
        public int FilterMappingID { get; set; }
        public int APIId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
    }


    #region Category Question List
    public class APIAnswerModel
    {
        public string AnswerOption { get; set; }
        public string AnswerKey { get; set; }
    }

    public class APIQuestionModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public List<APIAnswerModel> Answers { get; set; }
    }

    public class CategoryQuestionModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<APIQuestionModel> Questions { get; set; }
    }



    #region Procedures Model
    public class ProCategoryModel
    {
        public int ProfileDefinitionId { get; set; }
        public string ProfileDefinitionName { get; set; }
    }

    public class ProQuestionModel
    {
        
        public int ProfileDefinitionId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string QuestionTypeKey { get; set; }
        public string ControlType { get; set; }
    }

    public class ProAnswerOptionModel
    {
        public int QuestionId { get; set; }
        public string ResponseOptionText { get; set; }
        public string SNAP_PropertyValue { get; set; }
    }
    #endregion

    #endregion
}