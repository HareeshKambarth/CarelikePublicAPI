using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class ImportUserCompareRuleModel
    {
        public int CompareRuleId { get; set; }
        public int UserId { get; set; }
        public bool IgnoreCase { get; set; }
        public bool IgnoreLinebreakStyles { get; set; }
        public bool IgnoreComments { get; set; }
        public bool WsAll { get; set; }
        public bool WsLeading { get; set; }
        public bool WsTrailing { get; set; }
        public bool WsChangeAmount { get; set; }
        public bool AllBlankLines { get; set; }
        public bool LinesAtEof { get; set; }
        public string LineMatchExpression { get; set; }
        public string LinesRanges { get; set; }
        public string PartMatchingExpression { get; set; }
        public string ColumnRanges { get; set; }
        public bool BinaryComparison { get; set; }

        public bool SplitHorizontally { get; set; }
        public bool ShowDifferencesOnly { get; set; }
        public bool ShowLineInspector { get; set; }
        public int LineCountLimit { get; set; }
        public bool WordWrap { get; set; }
        public int WrapWidth { get; set; }

        public string MappedColorRules { get; set; }
        public string MasterRules { get; set; }
        
        public int FileId { get; set; }
    }
}