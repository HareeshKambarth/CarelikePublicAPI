using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class AwardApiModel
    {
        public int Id { get; set; }
        public string Alias { get; set; }
        public string PreTitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string DescriptionAdjective { get; set; }
        public string Summary { get; set; }
        public string AwardBasis { get; set; }
        public string QualificationText { get; set; }
        public string LogoImage { get; set; }
        public string LogoWhiteImage { get; set; }
        public string Color { get; set; }
        public int? Order { get; set; }
        public int? OverviewOrder { get; set; }
        public bool? Is_Award { get; set; }
        public string SeoUrl { get; set; }
    }

    public class AwardResult
    {
        public List<AwardApiModel> Awards { get; set; }
    }

    public class ClientAwardResult
    {
        public List<ClientAwardModel> results { get; set; }
    }

    public class ClientAwardModel
    {
        public string id { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string addressCity { get; set; }
        public string addressState { get; set; }
        public string addressZIP { get; set; }
        public string isTrustedProvider { get; set; }
        public List<ClientAwardsByYear> awards { get; set; }
    }

    public class ClientAwardsByYear
    {
        public string awardId { get; set; }
        public string earnedDate { get; set; }
        public string awardYear { get; set; }
    }
}