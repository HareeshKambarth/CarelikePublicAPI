using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class BannerModel
    {
        public int BannerId { get; set; }
        public string BannerName { get; set; }
        public string FirstPageBannerName { get; set; }
        public string FirstPageBanner { get; set; }
        public string FirstPageBannerURL { get; set; }
        public string SecondPageBannerName { get; set; }
        public string SecondPageBanner { get; set; }
        public string SecondPageBannerURL { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Type { get; set; }
        public bool IsActive { get; set; }
        public int APIId { get; set; }
        public DateTime? ClickDate { get; set; }
        public int ClickCount { get; set; }
        public int TotalRecord { get; set; }
        public DateTime? StartDate { get; set; }
        public string TimeZone { get; set; }
    }

    public class BannerClickModel
    {
        public int Id { get; set; }
        public int BannerAdsId { get; set; }
        public string BannerName { get; set; }
        public DateTime? ClickDate { get; set; }
        public string IP { get; set; }
        public string Browser { get; set; }
        public int APIId { get; set; }
        public int TotalRecord { get; set; }
    }

    public class BannerList: BannerAd {
        public long  TotalRecord { get; set; }
    }
}