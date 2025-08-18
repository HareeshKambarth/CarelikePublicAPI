using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;

namespace Carelike.Models.AdminModel
{
    public class UploadFileModel
    {
        public string FacilityType { get; set; }
        public string State { get; set; }
        public string ApiUrl { get; set; }
        public string LicenceType { get; set; }
        public string Year { get; set; }
        public int CustomerId { get; set; }
        public int EpicCustomerId { get; set; }
        public string CustomerApiKey { get; set; }
    }

    public class Files
    {
        public string Category { get; set; }
        public string State { get; set; }
        public string Name { get; set; }
        public string OriginalName { get; set; }
        public string Type { get; set; }
        public int FileId { get; set; }
        public bool AllowAction { get; set; }
        public bool IsRejected { get; set; }
        public bool IsStaged { get; set; }
        public bool IsDuplicate { get; set; }
        public int ExceptionCount { get; set; }
        public DateTime UploadDate { get; set; }
        public int? MappedColumnCount { get; set; }
        public int? FileFormatId { get; set; }
        public int FileDataCount { get; set; }
        public bool IsMsFile { get; set; }
    }

    public class MemberShipTableInfo
    {
        public string DataField { get; set; }
        public string DataType { get; set; }
        public string Length { get; set; }
    }

    public class FileData
    {
        public string FileName { get; set; }
        public string FileOriginalName { get; set; }
        public int HeaderRow { get; set; }
        public int StartingRow { get; set; }
        public int FooterRow { get; set; }
        public string FileNameFormat { get; set; }
        public string HeaderString { get; set; }
        public int FileUploadId { get; set; }
        public string Exceptionstr { get; set; }
        public bool Exceptionflag { get; set; }
        public string CategoryName { get; set; }
        public string State { get; set; }
        public string LicenceType { get; set; }
        public bool IsMultiCategory { get; set; }
        public bool IsRowWiseCategory { get; set; }
        public bool HasHeaderError { get; set; }
        public int FileId { get; set; }
        public string OriginalHeaderString { get; set; }
        public bool IsProcessed { get; set; }
        public bool HasMaskingAbility { get; set; }
        public int? CustomerId { get; set; }
        public int? EpicCustomerId { get; set; }
        public string CustomerApiKey { get; set; }
    }

    public class FileList
    {
        public List<Files> _fileList { get; set; }
        public FileData _info { get; set; }
    }


    public class FileDtList
    {
        public string FileName { get; set; }
        public string FileOriginalName { get; set; }
        public DataTable Filedt { get; set; }
        public string FileONWOExt { get; set; }
        public string extension { get; set; }
    }


    public class FiledNameList
    {
        public string fileds { get; set; }
    }

    public class FiledTypeList
    {
        public string MappedColumn { get; set; }
        public string Coloumn { get; set; }
        public string ColumnType { get; set; }
    }

    public class QuestionTypeList
    {
        public int QuestionId { get; set; }
        public string FieldName { get; set; }
        public string ProfileDefinitionId { get; set; }
    }

    public class MultipleFiles
    {
        public int FileImportId { get; set; }
        public string FileOriginalName { get; set; }
        public string Name { get; set; }
        public string Extension { get; set; }
        public int FileId { get; set; }
        public DateTime UploadDate { get; set; }
        public string Category { get; set; }
        public string State { get; set; }
        public string LicenceType { get; set; }
        public bool IsMultiCategory { get; set; }
        public bool IsRowWiseCategory { get; set; }
        public bool IsDuplicate { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }
        public IEnumerable<SelectListItem> StateList { get; set; }
        public IEnumerable<SelectListItem> LicenceList { get; set; }
        public bool HasMaskingAbility { get; set; }
        public int? CustomerId { get; set; }
        public int? EpicCustomerId { get; set; }
        public string CustomerApiKey { get; set; }
    }

    public class SaveNewHeaderFormat
    {
        public int FileId { get; set; }
        public int FileFormatId { get; set; }
        public int ExceptionId { get; set; }
        public int Header { get; set; }
        public int StartRow { get; set; }
        public int Footer { get; set; }
        public string HeaderString { get; set; }
        public string OriginalHeaderString { get; set; }
    }

    public class Duplicatefiledata
    {
        public string fileName { get; set; }
        public int importId { get; set; }
        public string extention { get; set; }
        public string fileOriginalName { get; set; }
        public string category { get; set; }
        public string state { get; set; }
        public string licenceType { get; set; }
        public bool IsMultiCat { get; set; }
        public bool Cattype { get; set; }
        public bool HasMaskingAbility { get; set; }
        public int? CustomerId { get; set; }
        public int? EpicCustomerId { get; set; }
        public string CustomerApiKey { get; set; }
    }

    public class AwardTempTable
    {
        public int ImporterProviderId { get; set; }
        public int TempId { get; set; }
        public string id { get; set; }
        public string awards { get; set; }
    }

    public class AwardDetailTable
    {
        public string awardId { get; set; }
        public string earnedDate { get; set; }
        public string awardYear { get; set; }
    }

    public class Paginated<T>
    {
        public int TotalRecords { get; set; }
        public List<T> Datas { get; set; }
    }

    public class ProviderProfileApproveDto {
        public int Id { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsApproved { get; set; }
        public string ProviderId { get; set; }
        public string ProviderProfileId { get; set; }
        public string ProfileDefinitionName { get; set; }
        public string DBAName { get; set; }
        public int ProfileDefinitionId { get; set; }
    }
}