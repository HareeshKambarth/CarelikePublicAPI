using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Carelike.Models.AdminModel
{
    public class MapDataModel
    {
        public MapDataModel()
        {
            StageDataModel = new StageDataModel();
        }

        public int? FileId { get; set; }
        public int? FileFormatId { get; set; }
        public int? FileUploadId { get; set; }
        public string CategoryName { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public int? FromRow { get; set; }
        public int? ToRow { get; set; }
        public bool HasMultiCatColumn { get; set; }
        public string MultiCatColumns { get; set; }
        public IEnumerable<TableDetails> TableList { get; set; }
        public string MapData { get; set; }
        public bool HasMultiCatXML { get; set; }
        public bool IsMsFile { get; set; }

        public IEnumerable<ColorRules> ColorRules { get; set; }
        public IEnumerable<MappedColorRules> ColorRuleList { get; set; }
        public IEnumerable<RuleGroup> RuleMasterList { get; set; }
        //public IEnumerable<RuleUserMapping> RuleUserMappingList { get; set; }
        public IEnumerable<RuleFileMapping> RuleFileMappingList { get; set; }
        public ImportUserCompareRule CompareUserMapping { get; set; }
        public ImportUserResultRule ResultUserMapping { get; set; }
        public StageDataModel StageDataModel { get; set; }
        public bool HasNewOnlyRule { get; set; }
        public string MultiResponseColumns240 { get; set; }
        public string MultiResponseColumns241 { get; set; }
        public string MultiResponseColumns242 { get; set; }
        public string MultiResponseColumns244 { get; set; }

        public string MultiResponseColumns245 { get; set; }
        public string MultiResponseColumns246 { get; set; }
        public string MultiResponseColumns247 { get; set; }
        public string MultiResponseColumns248 { get; set; }
        public string MultiResponseColumns249 { get; set; }
        public string MultiResponseColumns250 { get; set; }
        public string MultiResponseColumns251 { get; set; }
    }

    public class TableDetails
    {
        public int Id { get; set; }
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string ColumnForMapping { get; set; }
        public int TypeId { get; set; }
        public int? Sequence { get; set; }
        public string ColumnType { get; set; }
        public int? Maxlength { get; set; }
        public IEnumerable<SelectListItem> HeaderForMappingList { get; set; }
    }

    public class HeaderForMapping
    {
        public string HeaderName { get; set; }
        public string HeaderValue { get; set; }
        public bool IsSelected { get; set; }
    }

    public class ColorRules
    {
        public int ColorRuleId { get; set; }
        public string ColorRuleName { get; set; }
        public string ColorRuleType { get; set; }
    }

    public class MappedColorRules
    {
        public int ColorRuleId { get; set; }
        public long RuleId { get; set; }
        public int UserId { get; set; }
        public string TextColor { get; set; }
        public string BgColor { get; set; }
        public bool IsUnderline { get; set; }
        public bool IsStrikethrough { get; set; }
    }

    public class RuleMaster
    {
        public int RuleId { get; set; }
        public string RuleName { get; set; }
        public string RuleDescription { get; set; }
        public bool IsBasic { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime ModifiedDate { get; set; }
    }

    public class RuleGroup
    {
        public int GroupId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string RuleIds { get; set; }
        public int CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }

    public class RuleUserMapping
    {
        public long RuleMapId { get; set; }
        public int RuleId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class RuleFileMapping
    {
        public long RuleMapId { get; set; }
        public int RuleId { get; set; }
        public int UserId { get; set; }
        public int FileId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class FileCategoryMappingModel
    {
        public List<SelectListItem> CategoryList { get; set; }
        public List<SelectListItem> MemberShipList { get; set; }
        public List<FileCategoryMapping> MappingData { get; set; }
    }

    public class FileCategoryMapping
    {
        public string ProfileDefinition { get; set; }
        public string Category { get; set; }
        public string MemberShip { get; set; }
    }

    public class FileColumnFormatList
    {
        public long Id { get; set; }
        public string NewColumnName { get; set; }
        public string TagFormat { get; set; }
    }

    public class FileColumnFormat
    {
        public string Columnstring { get; set; }
        public List<FileColumnFormatList> FormatList { get; set; }
    }

    public class NewColumnFormatList
    {
        public string NewColumnName { get; set; }
        public string NewFormat { get; set; }
    }

    public class NewColumnFormat
    {
        public int FileFormatId { get; set; }
        public int FileId { get; set; }
        public List<NewColumnFormatList> _newFormat { get; set; }
    }

    public class MapPostData
    {
        public string MappedData { get; set; }
        public int FileFormatId { get; set; }
        public bool AllowInsertNewRows { get; set; }
        public bool FirstRowColumnHeader { get; set; }
        public bool AllowDeleteRows { get; set; }
        public bool ExportAllRows { get; set; }
        public int FileId { get; set; }
        public string MultiCat { get; set; }
        public string Que240 { get; set; }
        public string Que241 { get; set; }
        public string Que242 { get; set; }

        public string Que244 { get; set; }

        public string Que245 { get; set; }

        public string Que246 { get; set; }

        public string Que247 { get; set; }

        public string Que248 { get; set; }

        public string Que249 { get; set; }

        public string Que250 { get; set; }

        public string Que251 { get; set; }
    }
}