using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Carelike.Models.Repository
{
    public class AwardRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region Registered Provider List
        public IEnumerable<Award> AwardList(string searchfilter, string sortCol, string sortOrder, int pagenumber, int pagesize)
        {
            var partyList = new List<Award>();
            try
            {
                using (var conn = CommonDataOperations.GetConnection())
                {   
                    var query = conn.Query<Award>("Sp_GetAwards", commandType: CommandType.StoredProcedure).ToList();
                    if (query.Any())
                    {
                        partyList = query;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("AwardRepository AwardList ", ex.Message);
            }
            return partyList;
        }
        #endregion

        #region Sync Award Master Api
        public bool SyncAwardMasterApi()
        {
            bool isSynced = false;
            try
            {
                Stream ResponseReaderFile = null;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var awardUrl = "https://www.bestofhomecare.com/BestOfHomeCare/rest/Api_Awards/Read";
                var basicUsername = "carelikeapiuser";
                var basicPassword = "Ak5Qx23JEd5BJ^WfAKtR";
                try
                {
                    basicUsername = _dbTheme.Tbl_Param.FirstOrDefault(p => p.RefType == "BasicUsername").Description;
                    basicPassword = _dbTheme.Tbl_Param.FirstOrDefault(p => p.RefType == "BasicPassword").Description;
                    awardUrl = _dbTheme.Tbl_Param.FirstOrDefault(p => p.RefType == "AwardApiUrl").Description;
                }
                catch { }

                HttpWebRequest WebRequestObject = (HttpWebRequest)HttpWebRequest.Create(awardUrl);
                WebRequestObject.Method = "GET";
                WebRequestObject.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("" + basicUsername + ":" + basicPassword +""));                
                WebRequestObject.ContentType = "application/json;";
                WebResponse Response = WebRequestObject.GetResponse();
                ResponseReaderFile = Response.GetResponseStream();

                StreamReader Reader = new StreamReader(ResponseReaderFile, Encoding.UTF8);
                String ResponseString = Reader.ReadToEnd();
                AwardResult routes_list = JsonConvert.DeserializeObject<AwardResult>(ResponseString);
                int savecount = 0;
                foreach (var item in routes_list.Awards)
                {
                    var hasItem = _db.Awards.Find(item.Id);
                    if (hasItem == null)
                    {
                        var searchData = new Award
                        {
                            AwardId = item.Id,
                            Alias = !string.IsNullOrEmpty(item.Alias) ? item.Alias : "",
                            PreTitle = !string.IsNullOrEmpty(item.PreTitle) ? item.PreTitle : "",
                            Title = !string.IsNullOrEmpty(item.Title) ? item.Title : "",
                            Description = !string.IsNullOrEmpty(item.Description) ? item.Description : "",
                            DescriptionAdjective = !string.IsNullOrEmpty(item.DescriptionAdjective) ? item.DescriptionAdjective : "",
                            Summary = !string.IsNullOrEmpty(item.Summary) ? item.Summary : "",
                            AwardBasis = !string.IsNullOrEmpty(item.AwardBasis) ? item.AwardBasis : "",
                            QualificationText = !string.IsNullOrEmpty(item.QualificationText) ? item.QualificationText : "",
                            LogoImage = !string.IsNullOrEmpty(item.LogoImage) ? item.LogoImage : "",
                            LogoWhiteImage = !string.IsNullOrEmpty(item.LogoWhiteImage) ? item.LogoWhiteImage : "",
                            Color = !string.IsNullOrEmpty(item.Color) ? item.Color : "",
                            DisplayOrder = item.Order,
                            OverviewOrder = item.OverviewOrder,
                            IsAward = item.Is_Award,
                            SeoUrl = item.SeoUrl,
                            CreatedDate = DateTime.Now
                        };
                        _db.Awards.Add(searchData);
                        savecount++;
                    }
                    else
                    {   
                        hasItem.Alias = !string.IsNullOrEmpty(item.Alias) ? item.Alias : "";
                        hasItem.PreTitle = !string.IsNullOrEmpty(item.PreTitle) ? item.PreTitle : "";
                        hasItem.Title = !string.IsNullOrEmpty(item.Title) ? item.Title : "";
                        hasItem.Description = !string.IsNullOrEmpty(item.Description) ? item.Description : "";
                        hasItem.DescriptionAdjective = !string.IsNullOrEmpty(item.DescriptionAdjective) ? item.DescriptionAdjective : "";
                        hasItem.Summary = !string.IsNullOrEmpty(item.Summary) ? item.Summary : "";
                        hasItem.AwardBasis = !string.IsNullOrEmpty(item.AwardBasis) ? item.AwardBasis : "";
                        hasItem.QualificationText = !string.IsNullOrEmpty(item.QualificationText) ? item.QualificationText : "";
                        hasItem.LogoImage = !string.IsNullOrEmpty(item.LogoImage) ? item.LogoImage : "";
                        hasItem.LogoWhiteImage = !string.IsNullOrEmpty(item.LogoWhiteImage) ? item.LogoWhiteImage : "";
                        hasItem.Color = !string.IsNullOrEmpty(item.Color) ? item.Color : "";
                        hasItem.DisplayOrder = item.Order;
                        hasItem.OverviewOrder = item.OverviewOrder;
                        hasItem.IsAward = item.Is_Award;
                        hasItem.SeoUrl = item.SeoUrl;
                        hasItem.ModifiedDate = DateTime.Now;
                        _db.Entry(hasItem).State = EntityState.Modified;
                        savecount++;
                    }
                }
                if(savecount > 0)
                {
                    _db.SaveChanges();
                    isSynced = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("AwardRepository SyncAwardMasterApi ", ex.Message);
            }
            return isSynced;
        }
        #endregion

        #region Dispose
        private bool _disposed;
        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}