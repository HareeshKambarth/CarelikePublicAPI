using System.Collections.Generic;
using System.Web.Mvc;

namespace Carelike.Models.AdminModel
{
    public class QuestionMappingModel
    {
        public int? FileId { get; set; }
        public int? FileFormatId { get; set; }
        public int? FileUploadId { get; set; }
        public string FileType { get; set; }
        public int FileTypeId { get; set; }
        public string FileName { get; set; }
        public int? FromRow { get; set; }
        public int? ToRow { get; set; }
        public List<ProfileDefinitionList> ProfileDefinitionLists { get; set; } 
    }

    public class ProfileDefinitionList
    {
        public int ProfileDefinitionId { get; set; }
        public string ProfileDefinitionName { get; set; }

        public int QuestionId { get; set; }
        public string QuestionName { get; set; }

        public string FieldName { get; set; }
        public string AnswerType { get; set; }
        public IEnumerable<SelectListItem> FileColumnList { get; set; }
    }

    public class QuestionHeaderForMapping
    {
        public string HeaderName { get; set; }
        public string HeaderValue { get; set; }
        public bool IsSelected { get; set; }
    }

    public class Questions
    {
        public int QuestionId { get; set; }
        public string Question { get; set; }
        public string AnswerType { get; set; }
        public bool IsSelected { get; set; }
    }

    public class MappedQuestionList
    {
        public int FileId { get; set; }
        public int FileTypeId { get; set; }
        public List<MappedData> MappedDataList { get; set; } 
    }

    public class MappedData
    {
        public int ProfileDefinitionId { get; set; }
        public int QuestionId { get; set; }
        public string AnswerType { get; set; }
        public string FieldName { get; set; }
    }
}