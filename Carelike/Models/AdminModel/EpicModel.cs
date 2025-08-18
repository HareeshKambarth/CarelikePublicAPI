using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class EpicModel
    {
    }

    public class CustomCategory
    {
        public int ReferralTypeId { get; set; }
        public string ReferralTypeName { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class EpicDataContract
    {
        public string VendorID { get; set; }
        public string Name { get; set; }
        //public string CMSID { get; set; }
        //public string CMSDataset { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string County { get; set; }
        public string Country { get; set; }
        public string ZIPCode { get; set; }
        public string Phone { get; set; }
        public string IsActive { get; set; }
        public string FaxNumber { get; set; }
        public string SecureFaxNumber { get; set; }
        //public string ServiceArea { get; set; }
        public string Specialties { get; set; }
        public string IsBusiness { get; set; }
        public bool Active { get; set; }
    }

    public class EpicPortalMappingModel
    {
        public int MappingID { get; set; }
        public string APIKey { get; set; }
        public int EpicVersion { get; set; }
        public int EpicCode { get; set; }
        public int CL_Category { get; set; }
        public int? CL_QuestionId { get; set; }
        public int? CL_RO_Id { get; set; }
        public bool IsFilter { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public int SpecialtyId { get; set; }
    }

    public class EpicPortalMappingList
    {
        public int MappingID { get; set; }
        public string EpicCategory { get; set; }
        public string Category { get; set; }
        public string Question { get; set; }
        public string Responses { get; set; }
        public bool IsFilter { get; set; }
    }

    public class ResponseOptionModel
    {
        public int ResponseOptionId { get; set; }
        public string ResponseOptionText { get; set; }
    }

    public class QuestionListModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
    }

    public class MissingFaxUpdateProgress
    {
        public List<TotalAndMissingFax> TotalAndMissings { get; set; }
        public List<MissingFaxProgressModel> MissingFaxProgresses { get; set; }
    }

    public class TotalAndMissingFax
    {
        public int TotalEpicProviders { get; set; }
        public int EpicMissingFaxProviders { get; set; }
        public decimal Progress { get; set; }
    }

    public class MissingFaxProgressModel
    {
        public int ProgressId { get; set; }
        public string DayName { get; set; }
        public string Date { get; set; }
        public int RecordUpdated { get; set; }
        public decimal ProgressRatio { get; set; }
        public string State { get; set; }
    }

    public class CustomerApiState
    {
        public string State { get; set; }
        public string StateName { get; set; }
    }

    public class EpicDownloadModel
    {
        public bool Format2017 { get; set; }
        public bool Format2018 { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SelectedCats { get; set; }
        public string ApiKey { get; set; }
        public bool Format2018Plus { get; set; }
        public string AlphabetFilters { get; set; }
        public bool Without5005 { get; set; }
        public bool Without27 { get; set; }
        public string Country { get; set; }
        public string SelectedStates { get; set; }
        public bool Expired { get; set; }
        public string StartDateStr { get; set; }
        public string EndDateStr { get; set; }

        //HL-699 Related change
        public bool UsEqualsOne { get; set; }
        public bool Hide77031 { get; set; }
        public bool HidePreferred { get; set; }
    }

    public class EpicDefaultMappingModel
    {
        public int MappingID { get; set; }
        public int EpicVersion { get; set; }
        public int EpicCode { get; set; }
        public int CL_Category { get; set; }
        public int? CL_QuestionId { get; set; }
        public int? CL_RO_Id { get; set; }
        public bool IsFilter { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class EpicDefaultMappingList
    {
        public int MappingID { get; set; }
        public string EpicCategory { get; set; }
        public string Category { get; set; }
        public string Question { get; set; }
        public string Responses { get; set; }
        public bool IsFilter { get; set; }
        public int EpicVersion { get; set; }
        public int EpicCode { get; set; }
    }

    public class NoFaxData
    {
        public string CarelikeProviderID { get; set; }
        public string DBAName { get; set; }
        public string LicenseName { get; set; }
        public string FormerName { get; set; }
        public string NPI { get; set; }

        public string PhysicalAddressStreet { get; set; }
        public string PhysicalAddressSuite { get; set; }
        public string PhysicalAddressCity { get; set; }
        public string PhysicalAddressState { get; set; }
        public string PhysicalAddressZip { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string SecureFax { get; set; }

        public string HomeHealthcareLicense { get; set; }
        public string HospitalLicense { get; set; }
        public string DialysisLicense { get; set; }
        public string HospiceLicense { get; set; }
        public string InpatientRehabLicense { get; set; }
        public string SkilledNursingLicense { get; set; }
        public string LTCH { get; set; }

        public string MailingAddressStreet { get; set; }
        public string MailingAddressSuite { get; set; }
        public string MailingAddressCity { get; set; }
        public string MailingAddressState { get; set; }
        public string MailingAddressZip { get; set; }

        public string BillingAddressStreet { get; set; }
        public string BillingAddressSuite { get; set; }
        public string BillingAddressCity { get; set; }
        public string BillingAddressState { get; set; }
        public string BillingAddressZip { get; set; }
    }
}