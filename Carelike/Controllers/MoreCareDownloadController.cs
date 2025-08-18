using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Http;
namespace Carelike.Controllers
{
    public class MoreCareDownloadController : ApiController
    {
        CareLikeDbEntities _db = new CareLikeDbEntities();

        /// <summary>
        /// Get
        /// </summary>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <param name="since">Modified DateTime</param>
        /// <returns>Selected API Data in Json aor Xml format</returns>
        public List<APIResultMorecare> Get(string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        {
            List<APIResultMorecare> _result = new List<APIResultMorecare>();
            List<APIQuestion> _resulttemp = new List<APIQuestion>();
            List<APIProviderMorecare> _resultnewtemp = new List<APIProviderMorecare>();
            List<APIDownloadTempData> TempData = new List<APIDownloadTempData>();
            string stepsstr = "";
            LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
            try
            {
                DateTime LastDate;
                if (DateTime.TryParseExact(since, "yyyy-MM-dd HH:mm:ss",
                              new CultureInfo("en-US"),
                              DateTimeStyles.None,
                              out LastDate) || string.IsNullOrEmpty(since))
                {
                    stepsstr = "1";
                    LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    CustomerAPI APIData = _db.CustomerAPIs.Where(e => e.APIKey == id && e.IsActive && !e.IsDelete).FirstOrDefault();
                    stepsstr = "2";
                    LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    if (APIData != null && APIData.FromDate <= DateTime.Now && Convert.ToDateTime(APIData.ToDate ?? (DateTime.Now)).AddDays(1) > DateTime.Now)
                    {
                        pageno = pageno+1;
                        var param = new DynamicParameters();
                        param.Add("@ApiKey", id);
                        param.Add("@LastDate", null);
                        param.Add("@PageSize", pagesize);
                        param.Add("@PageNumber", pageno);
                        param.Add("@ProviderId", providerId);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            TempData = conn.Query<APIDownloadTempData>("GetApiGeneratorJsonDataDownload", param, commandType: CommandType.StoredProcedure).ToList();
                        }

                        if (TempData.Any() && !string.IsNullOrEmpty(providerId))
                        {
                            TempData = TempData.Where(m => m.ProviderId == providerId).ToList();
                        }

                        CareLikeReport _report = new CareLikeReport();
                        _report.APIId = APIData.APIId;
                        _report.RetrivedOn = DateTime.Now;
                        _report.TotalRecords = TempData.Count();
                        _db.CareLikeReports.Add(_report);
                        _db.SaveChanges();
                        stepsstr = "3";
                        LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                        //if (pageno > 0)
                        //{
                        //    int skipRows = (pageno - 1) * pagesize;
                        //    TempData = TempData.OrderByDescending(e => e._provider.ModifiedDate).Skip(skipRows).ToList();
                        //}

                        //if (pagesize > 0)
                        //{
                        //    TempData = TempData.OrderByDescending(e => e._provider.ModifiedDate).Take(pagesize).ToList();
                        //}
                        stepsstr = "4";
                        LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                        _resultnewtemp = TempData.AsEnumerable().Select(p => new APIProviderMorecare
                        {
                            ProviderId = p.ProviderId,
                            PartyId = p.PartyId,
                            DBAName = p.DBAName,
                            CreatedDate = p.CreatedDate,
                            ModifiedDate = p.ModifiedDate,
                            UntilDate = p.UntilDate,
                            FKAName = p.FKAName,
                            LAName = p.LAName,
                            Addresses = GetProviderAddresses(p.ProviderId, APIData.APIId),
                            Memberships = GetProviderMemberShip(p.ProviderId, APIData.APIId),
                            Phones = GetProviderPhones(p.ProviderId, APIData.APIId),
                            Questions = GetProviderQuestions(p.ProviderId, id),
                            Profiles = GetProviderProviderDefinition(p.ProviderId, APIData.APIId, id, since),
                            WelcomeTitle = APIData.WelcomeTitle,
                            Instruction = APIData.Instruction,
                            //ListingIntro = APIData.ListingIntro,
                            ListingIntro = "",
                            TermsOfServiceValue = APIData.TermsOfServiceValue,
                            PrivacyPolicyValue = APIData.PrivacyPolicyValue,
                            Email = GetProviderEmails(p.ProviderId),
                            Website = GetProviderWebsites(p.ProviderId),
                            Pictures = GetProviderPhotos(p.ProviderId),
                            PanoramicImages = ""
                            //,PortalURL = APIData.PortalURL,
                            //UploadLogo = Request.RequestUri.GetLeftPart(UriPartial.Authority) + APIData.UploadLogo
                            //ProfileDefinitionID = p.ProviderDefinitionID,
                            //ProfileDefinitionName = _db.ProfileDefinitions.Where(w => w.ProfileDefinitionId == p.ProviderDefinitionID).Select(w => w.ProfileDefinitionName).FirstOrDefault()
                        }).ToList();

                        //_result = _resultnewtemp.OrderByDescending(e => e.ProviderId)
                        //                          .Select(e => new APIResult()
                        //                          {
                        //                              Provider = e
                        //                          }).ToList();
                        stepsstr = "5";
                        LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                        _result = _resultnewtemp.GroupBy(e => e.ProviderId).OrderByDescending(e => e.Key)
                                                  .Select(e => new APIResultMorecare()
                                                  {
                                                      Provider = e.OrderByDescending(p => p.ModifiedDate).ToList()
                                                  }).ToList();
                        stepsstr = "6";
                        LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController Standard", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString() + ", Step:" + stepsstr);
            }
            return _result;
        }

        /// <summary>
        /// GetProviderProviderDefinition Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider ProviderDefinition</returns>
        public List<Carelike.Models.AdminModel.Profiles> GetProviderProviderDefinition(string ProviderID, int APIId, string id, string since)
        {
            List<Carelike.Models.AdminModel.Profiles> profileDefinitions = new List<Carelike.Models.AdminModel.Profiles>();
            try
            {
                LogFile.AddException("CareLikeController Get", "Step: 4.50");
                DateTime LastDate;
                if (DateTime.TryParseExact(since, "yyyy-MM-dd HH:mm:ss",
                              new CultureInfo("en-US"),
                              DateTimeStyles.None,
                              out LastDate) || string.IsNullOrEmpty(since))
                    if (string.IsNullOrEmpty(since))
                    {
                        //profileDefinitions = (from c in _db.CustomerAPIs
                        //                      join cq in _db.APIQuestionMappings on c.APIId equals cq.APIId
                        //                      join d in _db.ProfileDefinitions on cq.ProfileDefinitionId equals d.ProfileDefinitionId
                        //                      join g in _db.CategoryGroups on d.CategoryGroupId equals g.CategoryGroupId
                        //                      join q in _db.Questions on cq.QuestionId equals q.QuestionId
                        //                      join ppp in _db.ProviderProfileProperties on q.QuestionId equals ppp.QuestionId
                        //                      join pp in _db.ProviderProfiles on ppp.ProviderProfileId equals pp.ProviderProfileId
                        //                      join p in _db.Providers on pp.ProviderId equals p.ProviderId
                        //                      where c.APIKey == id && c.APIId == APIId && p.ProviderId == ProviderID
                        //                        && p.IsRemoved != true && pp.IsRemoved != true
                        //                      orderby p.ModifiedDate descending
                        //                      select new Profiles
                        //                      {
                        //                          CategoryID = d.ProfileDefinitionId,
                        //                          CategoryName = d.ProfileDefinitionName,
                        //                          ProfileKey = d.ProfileKey,
                        //                          ParentCategoryId = d.CategoryGroupId,
                        //                          CategoryGroupName = g.CategoryGroupName,
                        //                          CategoryDescription = d.ProfileDefinitionDescription
                        //                      }).Distinct().ToList();
                        var listprofileList = new List<ProfileList>();
                        var listRatingInfo = new List<RatingList>();
                        var param = new DynamicParameters();
                        param.Add("@ProviderId", ProviderID);
                        param.Add("@ApiKey", id);
                        param.Add("@ApiId", APIId);
                        param.Add("@Since", null);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            var result = conn.QueryMultiple("GetProfileListForApi", param, commandType: CommandType.StoredProcedure);
                            listprofileList = result.Read<ProfileList>().ToList();
                            listRatingInfo = result.Read<RatingList>().ToList();
                        }

                        if (listprofileList.Any())
                        {
                            foreach (var item in listprofileList)
                            {
                                var model = new Profiles
                                {
                                    CategoryID = item.CategoryID,
                                    CategoryName = item.CategoryName,
                                    ProfileKey = item.ProfileKey,
                                    ParentCategoryId = item.ParentCategoryId,
                                    CategoryGroupName = item.CategoryGroupName,
                                    CategoryDescription = item.CategoryDescription
                                };

                                if (listRatingInfo.Any())
                                {
                                    var ratingInfo = listRatingInfo.Where(p => p.ProviderId == ProviderID && p.ProfileDefinitionId == item.CategoryID).ToList();
                                    if (ratingInfo.Any())
                                    {
                                        var lstRating = new List<Ratings>();
                                        foreach (var rItem in ratingInfo)
                                        {
                                            var ratingModel = new Ratings
                                            {
                                                ProfileKey = rItem.ProfileKey,
                                                ProfileValue = rItem.ProfileValue
                                            };
                                            lstRating.Add(ratingModel);
                                        }
                                        model.Ratings = lstRating;
                                    }
                                }

                                profileDefinitions.Add(model);
                            }
                        }
                    }
                    else
                    {
                        //profileDefinitions = (from c in _db.CustomerAPIs
                        //                      join cq in _db.APIQuestionMappings on c.APIId equals cq.APIId
                        //                      join d in _db.ProfileDefinitions on cq.ProfileDefinitionId equals d.ProfileDefinitionId
                        //                      join g in _db.CategoryGroups on d.CategoryGroupId equals g.CategoryGroupId
                        //                      join q in _db.Questions on cq.QuestionId equals q.QuestionId
                        //                      join ppp in _db.ProviderProfileProperties on q.QuestionId equals ppp.QuestionId
                        //                      join pp in _db.ProviderProfiles on ppp.ProviderProfileId equals pp.ProviderProfileId
                        //                      join p in _db.Providers on pp.ProviderId equals p.ProviderId
                        //                      where c.APIKey == id && c.APIId == APIId && p.ProviderId == ProviderID
                        //                        && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //                        && p.IsRemoved != true && pp.IsRemoved != true
                        //                      orderby p.ModifiedDate descending
                        //                      select new Profiles
                        //                      {
                        //                          CategoryID = d.ProfileDefinitionId,
                        //                          CategoryName = d.ProfileDefinitionName,
                        //                          ProfileKey = d.ProfileKey,
                        //                          ParentCategoryId = d.CategoryGroupId,
                        //                          CategoryGroupName = g.CategoryGroupName,
                        //                          CategoryDescription = d.ProfileDefinitionDescription
                        //                      }).Distinct().ToList();
                        var listprofileList = new List<ProfileList>();
                        var listRatingInfo = new List<RatingList>();
                        var param = new DynamicParameters();
                        param.Add("@ProviderId", ProviderID);
                        param.Add("@ApiKey", id);
                        param.Add("@ApiId", APIId);
                        param.Add("@Since", LastDate);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            var result = conn.QueryMultiple("GetProfileListForApi", param, commandType: CommandType.StoredProcedure);
                            listprofileList = result.Read<ProfileList>().ToList();
                            listRatingInfo = result.Read<RatingList>().ToList();
                        }

                        if (listprofileList.Any())
                        {
                            foreach (var item in listprofileList)
                            {
                                var model = new Profiles
                                {
                                    CategoryID = item.CategoryID,
                                    CategoryName = item.CategoryName,
                                    ProfileKey = item.ProfileKey,
                                    ParentCategoryId = item.ParentCategoryId,
                                    CategoryGroupName = item.CategoryGroupName,
                                    CategoryDescription = item.CategoryDescription
                                };

                                if (listRatingInfo.Any())
                                {
                                    var ratingInfo = listRatingInfo.Where(p => p.ProviderId == ProviderID && p.ProfileDefinitionId == item.CategoryID).ToList();
                                    if (ratingInfo.Any())
                                    {
                                        var lstRating = new List<Ratings>();
                                        foreach (var rItem in ratingInfo)
                                        {
                                            var ratingModel = new Ratings
                                            {
                                                ProfileKey = rItem.ProfileKey,
                                                ProfileValue = rItem.ProfileValue
                                            };
                                            lstRating.Add(ratingModel);
                                        }
                                        model.Ratings = lstRating;
                                    }
                                }

                                profileDefinitions.Add(model);
                            }
                        }
                    }

                //profileDefinitions = (from c in _db.CustomerAPIs
                //                      join cq in _db.APIQuestionMappings on c.APIId equals cq.APIId
                //                      join d in _db.ProfileDefinitions on cq.ProfileDefinitionId equals d.ProfileDefinitionId
                //                      join q in _db.Questions on cq.QuestionId equals q.QuestionId
                //                      join ppp in _db.ProviderProfileProperties on q.QuestionId equals ppp.QuestionId
                //                      join pp in _db.ProviderProfiles on ppp.ProviderProfileId equals pp.ProviderProfileId
                //                      join p in _db.Providers on pp.ProviderId equals p.ProviderId
                //                      where c.APIKey == id && c.APIId == APIId && p.ProviderId == ProviderID
                //                      orderby p.ModifiedDate descending
                //                      select new ProviderProfileDefinition { ProfileDefinitionID = d.ProfileDefinitionId, ProfileDefinitionName = d.ProfileDefinitionName }
                //                           ).Distinct().ToList();
                LogFile.AddException("CareLikeController Get", "Step: 4.51");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderProviderDefinition", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return profileDefinitions;
        }


        /// <summary>
        /// GetProviderAddress Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Addresses</returns>
        public List<APIProviderAddress> GetProviderAddresses(string ProviderID, int APIId)
        {
            List<APIProviderAddress> Addresses = new List<APIProviderAddress>();
            try
            {
                LogFile.AddException("CareLikeController Get", "Step: 4.10");

                var param = new DynamicParameters();
                param.Add("@ProviderId", ProviderID);
                param.Add("@ApiId", APIId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    Addresses = conn.Query<APIProviderAddress>("GetProviderAddressForFile", param, commandType: CommandType.StoredProcedure).ToList();
                }

                //Addresses = (from a in _db.ProviderAddresses
                //             join at in _db.AddressTypes on a.AddressTypeId equals at.AddressTypeId
                //             join am in _db.APIAddressMappings on a.AddressTypeId equals am.AddressTypeID
                //             where a.ProviderId == ProviderID && am.APIId == APIId
                //             select new { a, at.AddressTypeName }
                //                 ).ToList().Select(e => new APIProviderAddress
                //                 {

                //                     Address = e.a.Address,
                //                     AddressId = e.a.AddressId,
                //                     AddressType = e.AddressTypeName,
                //                     //AddressTypeId = e.a.AddressTypeId,
                //                     AptOrSuite = e.a.AptOrSuite,
                //                     Attention = e.a.Attention,
                //                     City = e.a.City,
                //                     PostalCode = e.a.PostalCode,
                //                     State = e.a.State,
                //                     ModifiedDate = e.a.ModifiedDate,
                //                     CreatedDate = e.a.CreatedDate,
                //                     UntilDate = e.a.UntilDate
                //                 }).ToList();
                LogFile.AddException("CareLikeController Get", "Step: 4.11");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderAddresses", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return Addresses;
        }

        /// <summary>
        /// GetProviderMembership Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider MemberShip</returns>
        public List<APIProviderMembershipMoreCare> GetProviderMemberShip(string ProviderID, int APIId)
        {
            List<APIProviderMembershipMoreCare> MemberShips = new List<APIProviderMembershipMoreCare>();
            try
            {
                LogFile.AddException("CareLikeController Get", "Step: 4.20");
                MemberShips = (from pm in _db.ProviderMemberships
                               join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                               join mt in _db.MembershipTypes on m.MembershipTypeId equals mt.MembershipTypeId
                               join mm in _db.APIMembershipMappings on m.MembershipTypeId equals mm.MembershipTypeID
                               where pm.ProviderId == ProviderID && mm.APIId == APIId
                                    && pm.IsRemoved != true
                               select new APIProviderMembershipMoreCare
                               {
                                   //ProviderMembershipId = pm.ProviderMembershipId,
                                   //MembershipId = pm.MembershipId,
                                   MembershipTypeId = m.MembershipTypeId,
                                   MembershipType = mt.MembershipType1,
                                   MembershipNumber = pm.MembershipNumber,
                                   CreatedDate = pm.CreatedDate,
                                   ModifiedDate = pm.ModifiedDate,
                                   UntilDate = pm.UntilDate,
                                   Issuer = m.Issuer,
                                   FullName = m.FullName,
                                   Abbreviation = m.Abbreviation,
                               }
                                     ).ToList();
                LogFile.AddException("CareLikeController Get", "Step: 4.21");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderMemberShip", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return MemberShips;
        }

        /// <summary>
        /// GetProviderPhones Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Phones</returns>
        public List<APIProviderPhone> GetProviderPhones(string ProviderID, int APIId)
        {
            List<APIProviderPhone> Phones = new List<APIProviderPhone>();
            try
            {
                LogFile.AddException("CareLikeController Get", "Step: 4.30");
                Phones = (from p in _db.ProviderPhones
                          join pt in _db.PhoneTypes on p.PhoneTypeId equals pt.PhoneTypeId
                          join pm in _db.APIPhoneMappings on p.PhoneTypeId equals pm.PhoneTypeID
                          where p.ProviderId == ProviderID && pm.APIId == APIId
                          select new APIProviderPhone
                          {
                              PhoneId = p.PhoneId,
                              //PhoneTypeId = p.PhoneTypeId,
                              PhoneType = pt.PhoneTypeName,
                              PhoneNumber = p.PhoneNumber,
                              Extension = p.Extension,
                              UntilDate = p.UntilDate,
                              CreatedDate = p.CreatedDate,
                              ModifiedDate = p.ModifiedDate
                          }
                                 ).ToList();
                LogFile.AddException("CareLikeController Get", "Step: 4.31");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderPhones", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return Phones;
        }

        /// <summary>
        /// GetProviderQuestions Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Questions</returns>
        public List<APIProviderQuestionsMoreCare> GetProviderQuestions(string ProviderID, string APIKey)
        {
            List<APIProviderQuestionsMoreCare> Questions = new List<APIProviderQuestionsMoreCare>();
            try
            {
                LogFile.AddException("CareLikeController Get", "Step: 4.40");
                var data = (from q in _db.Questions
                            join pp in _db.ProviderProfiles on q.ProfileDefinitionId equals pp.ProfileDefinitionId
                            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId }
                            join p in _db.Providers on pp.ProviderId equals p.ProviderId
                            join qm in _db.APIQuestionMappings on q.QuestionId equals qm.QuestionId
                            join c in _db.CustomerAPIs on qm.APIId equals c.APIId
                            join qt in _db.QuestionTypes on q.QuestionTypeId equals qt.QuestionTypeId
                            join cat in _db.ProfileDefinitions on q.ProfileDefinitionId equals cat.ProfileDefinitionId
                            where p.ProviderId == ProviderID && c.APIKey == APIKey
                                && pp.IsRemoved != true && p.IsRemoved != true
                            select new APIProviderQuestionsMoreCare
                            {
                                QuestionId = q.QuestionId,
                                CategoryId = q.ProfileDefinitionId,
                                QuestionText = q.QuestionText,
                                CategoryName = q.ProfileDefinition.ProfileDefinitionName,
                                QuestionType = qt.QuestionTypeKey,
                                CreatedDate = q.CreatedDate,
                                ModifiedDate = q.ModifiedDate
                            }
                                 )
                                     .ToList();
                LogFile.AddException("CareLikeController Get", "Step: 4.41");
                Questions = data.AsEnumerable().Select(q => new APIProviderQuestionsMoreCare
                {
                    QuestionId = q.QuestionId,
                    CategoryId = q.CategoryId,
                    CategoryName = q.CategoryName,
                    QuestionText = q.QuestionText,
                    QuestionType = q.QuestionType,
                    CreatedDate = q.CreatedDate,
                    ModifiedDate = q.ModifiedDate,
                    Answer = GetProviderAnswer(ProviderID, q.QuestionId),
                    Answers = GetProviderAnswers(ProviderID, q.QuestionId)
                }).ToList();
                LogFile.AddException("CareLikeController Get", "Step: 4.42");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderQuestions", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return Questions;
        }

        /// <summary>
        /// GetProviderAnswers Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <param name="QuestionId">QuestionId</param>
        /// <returns>List of Question's Answers</returns>
        public string GetProviderAnswer(string ProviderID, int QuestionId)
        {
            try
            {
                // Check the QuestionType to determine if and how to extract the answer
                LogFile.AddException("CareLikeController Get", "Step: 4.41.0");
                string questionTypeKey = (from q in _db.Questions
                                          join qt in _db.QuestionTypes on q.QuestionTypeId equals qt.QuestionTypeId
                                          where q.QuestionId == QuestionId
                                          select qt.QuestionTypeKey).SingleOrDefault();
                LogFile.AddException("CareLikeController Get", "Step: 4.41.1");
                // For the given QuestionTypeKey below retrieve the answer from the ProviderProfileProperty table
                List<string> extractQuestionTypes = new List<string>() { "textfield", "textarea", "email", "date", "terms", "website", "yesno", "rating", "opinionscale", "number" };
                if (extractQuestionTypes.Contains(questionTypeKey, StringComparer.OrdinalIgnoreCase))
                {
                    ProviderProfileProperty propertyDataRow = new ProviderProfileProperty();
                    propertyDataRow = (from pp in _db.ProviderProfiles
                                       join ppp in _db.ProviderProfileProperties on pp.ProviderProfileId equals ppp.ProviderProfileId
                                       where pp.ProviderId == ProviderID && ppp.QuestionId == QuestionId
                                            && pp.IsRemoved != true
                                       select ppp).SingleOrDefault();
                    LogFile.AddException("CareLikeController Get", "Step: 4.41.2");
                    switch (questionTypeKey)
                    {
                        case "textfield":
                            return propertyDataRow.PropertyShortText;
                        case "textarea":
                            return propertyDataRow.PropertyLongText;
                        case "email":
                            return propertyDataRow.PropertyShortText;
                        case "date":
                            return propertyDataRow.PropertyDateTime.ToString();
                        case "terms":
                            return propertyDataRow.PropertyLongText;
                        case "website":
                            return propertyDataRow.PropertyShortText;
                        case "yesno":
                            if (propertyDataRow.PropertyBool != null)
                            {
                                bool dataValue = propertyDataRow.PropertyBool ?? false;
                                return dataValue ? "True" : "False";
                            }
                            return null;
                        case "rating":
                        case "opinionscale":
                        case "number":
                            if (propertyDataRow.PropertyInt != null)
                            {
                                int dataValue = propertyDataRow.PropertyInt ?? 0;
                                return dataValue.ToString();
                            }
                            return null;
                        default:
                            break;
                    }
                    LogFile.AddException("CareLikeController Get", "Step: 4.42.3");
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderAnswer", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return null;

        }

        public List<APIProviderAnswersMorecare> GetProviderAnswers(string ProviderID, int QuestionId)
        {
            List<APIProviderAnswersMorecare> Answers = new List<APIProviderAnswersMorecare>();
            try
            {
                // Check the QuestionType to determine if and how to extract the answer
                string questionTypeKey = (from q in _db.Questions
                                          join qt in _db.QuestionTypes on q.QuestionTypeId equals qt.QuestionTypeId
                                          where q.QuestionId == QuestionId
                                          select qt.QuestionTypeKey).SingleOrDefault();
                // For the given QuestionTypeKey below retrieve the answer from the ProviderProfileProperty table
                List<string> extractQuestionTypes = new List<string>() { "dropdown", "list", "radio" };
                if (extractQuestionTypes.Contains(questionTypeKey, StringComparer.OrdinalIgnoreCase))
                {
                    List<ProviderProfilePropertyRespOption> provResps = new List<ProviderProfilePropertyRespOption>();

                    Answers = (from pp in _db.ProviderProfiles
                               join ppp in _db.ProviderProfileProperties on pp.ProviderProfileId equals ppp.ProviderProfileId
                               join pppr in _db.ProviderProfilePropertyRespOptions on ppp.ProviderProfilePropertyId equals pppr.ProviderProfilePropertyId
                               join r in _db.ResponseOptions on pppr.ResponseOptionId equals r.ResponseOptionId
                               where pp.ProviderId == ProviderID && ppp.QuestionId == QuestionId
                                    && pp.IsRemoved != true
                               select new APIProviderAnswersMorecare
                               {
                                   AnswerOption = r.ResponseOptionText,
                                   AnswerKey = r.SNAP_PropertyValue
                               }).ToList();
                    return Answers;
                }

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderAnswers", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return null;
        }

        /// <summary>
        /// GetProviderEmails
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Emails</returns>
        public string GetProviderEmails(string ProviderID)
        {
            string emails = "";
            try
            {
                //LogFile.AddException("CareLikeController Get", "Step: 4.10");
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var results = conn.Query<ApiProviderEmails>("select [dbo].[FnGetProviderEmail] ('" + ProviderID + "') as Emails").ToList();
                    if (results.Any())
                    {
                        emails = results.FirstOrDefault().Emails;
                    }
                }
                //LogFile.AddException("CareLikeController Get", "Step: 4.11");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderEmails", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return emails;
        }

        /// <summary>
        /// GetProviderWebsites
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Emails</returns>
        public string GetProviderWebsites(string ProviderID)
        {
            string websites = "";
            try
            {
                //LogFile.AddException("CareLikeController Get", "Step: 4.10");
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var results = conn.Query<ApiProviderWebsites>("select [dbo].[FnGetProviderWebsiteUrl] ('" + ProviderID + "') as Websites").ToList();
                    if (results.Any())
                    {
                        websites = results.FirstOrDefault().Websites;
                    }
                }
                //LogFile.AddException("CareLikeController Get", "Step: 4.11");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderWebsites", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return websites;
        }

        /// <summary>
        /// GetProviderPhotos
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Emails</returns>
        public string GetProviderPhotos(string ProviderID)
        {
            string photos = "";
            try
            {
                //LogFile.AddException("CareLikeController Get", "Step: 4.10");
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var results = conn.Query<ApiProviderPictures>("select [dbo].[FnGetProviderPhotos] ('" + ProviderID + "') as Pictures").ToList();
                    if (results.Any())
                    {
                        photos = results.FirstOrDefault().Pictures;
                        if (string.IsNullOrEmpty(photos))
                        {
                            photos = "";
                        }
                    }
                }
                //LogFile.AddException("CareLikeController Get", "Step: 4.11");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController GetProviderPhotos", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return photos;
        }

        /// <summary>
        /// Get for Dynamic API
        /// </summary>
        /// <param name="type">Dynamic</param>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <param name="since">Modified DateTime</param>
        /// <returns>Selected API Data in Json or Xml format</returns>
        public HttpResponseMessage Get(string type, string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        {
            try
            {
                DateTime LastDate;
                if (DateTime.TryParseExact(since, "yyyy-MM-dd HH:mm:ss",
                              new CultureInfo("en-US"),
                              DateTimeStyles.None,
                              out LastDate) || string.IsNullOrEmpty(since))
                {
                    CustomerAPI APIData = _db.CustomerAPIs.Where(e => e.APIKey == id && e.IsActive && !e.IsDelete).FirstOrDefault();
                    if (APIData != null && APIData.FromDate <= DateTime.Now && Convert.ToDateTime(APIData.ToDate ?? (DateTime.Now)).AddDays(1) > DateTime.Now)
                    {
                        string APIReponsestr = "";
                        if (Request.RequestUri.Segments.ToList().Where(e => e == "json").Any())
                        {
                            APIReponsestr = APIJSONResponse(APIData, id, pagesize, pageno, since, providerId);

                            return new HttpResponseMessage()
                            {
                                Content = new StringContent(APIReponsestr, Encoding.UTF8, "application/json")
                            };
                        }
                        else
                        {
                            APIReponsestr = APIXMLResponse(APIData, id, pagesize, pageno, since, providerId);
                            return new HttpResponseMessage()
                            {
                                Content = new StringContent(APIReponsestr, Encoding.UTF8, "application/xml")
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController Dynamic Get", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            if (Request.RequestUri.Segments.ToList().Where(e => e == "json").Any())
            {
                string str = "API Expires";

                return new HttpResponseMessage()
                {
                    Content = new StringContent(str, Encoding.UTF8, "application/json")
                };
            }
            else
            {
                string xmlstr = "API Expires";
                return new HttpResponseMessage()
                {
                    Content = new StringContent(xmlstr, Encoding.UTF8, "application/xml")
                };
            }
        }

        /// <summary>
        /// APIJSONResponse
        /// </summary>
        /// <param name="APIData">API Basic Detail</param>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <param name="since">Modified DateTime</param>
        /// <returns>String in Json format</returns>
        public string APIJSONResponse(CustomerAPI APIData, string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        {
            string JSONString = "";
            try
            {
                List<APIDynamicColumn> CustomColumns = (from a in _db.APIDynamicColumns
                                                        where a.APIId == APIData.APIId && a.IsActive
                                                        select a
                                                                    ).ToList();

                var ParentObj = CustomColumns.Where(e => (e.Seq % 1) == 0).OrderBy(e => e.Seq).ToList();
                string ProviderQuery = "";

                foreach (var item in ParentObj)
                {
                    if (item.ColumnType == "List" && string.IsNullOrEmpty(ProviderQuery))
                    {
                        ProviderQuery = "('{'+";
                    }
                    if (!string.IsNullOrEmpty(ProviderQuery) && item.ColumnType == "Field")
                    {
                        ProviderQuery += "'\"" + item.CustomName + "\":\"'+COALESCE(" + item.DBName + ",'')+ '\",'+";
                    }
                }
                if (!string.IsNullOrEmpty(ProviderQuery))
                {
                    ProviderQuery += "'') as Provider, Provider_ProviderId as ProviderId ";
                }

                int start = 1, end = 10;
                if (pageno > 0)
                {
                    start = ((pageno - 1) * pagesize) + 1;
                }
                if (pagesize > 0)
                {
                    end = start + pagesize;
                }
                DataTable Providerdt = GetProviderDetail(ProviderQuery, id, start, end, since);

                List<APIProviderDetail> ProviderList = (from DataRow row in Providerdt.Rows
                                                        select new APIProviderDetail()
                                                        {
                                                            Provider = row["Provider"].ToString(),
                                                            ProviderID = row["ProviderId"].ToString()
                                                        }).OrderByDescending(e => e.ProfileDefinitionId).ToList();

                if (ProviderList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    ProviderList = ProviderList.Where(m => m.ProviderID == providerId).ToList();
                }

                var ListObjs = ParentObj.Where(e => e.Seq.ToString().Length > 2 && e.ColumnType == "List").ToList();

                foreach (var item in ProviderList)
                {
                    foreach (var subitem in ListObjs)
                    {

                        switch (subitem.DBName)
                        {
                            #region Addresses
                            case "Addresses":
                                var PropListAddress = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string AddressSubQuery = "";
                                foreach (var prop in PropListAddress)
                                {

                                    if (!string.IsNullOrEmpty(AddressSubQuery))
                                    {
                                        AddressSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                    else
                                    {
                                        AddressSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                }
                                AddressSubQuery += "'}') as TableData ";
                                DataTable AddressesTable = GetAddressDetail(AddressSubQuery, item.ProviderID, APIData.APIId);
                                string Addresstr = "";
                                foreach (DataRow dataitem in AddressesTable.Rows)
                                {
                                    if (string.IsNullOrEmpty(Addresstr))
                                    {
                                        Addresstr = dataitem.ItemArray[0].ToString();
                                    }
                                    else
                                    {
                                        Addresstr += "," + dataitem.ItemArray[0].ToString();
                                    }
                                }
                                item.Provider += "\"" + subitem.CustomName + "\":[" + Addresstr + "],";
                                break;
                            #endregion
                            #region Memberships
                            case "Memberships":
                                var PropListMembership = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string MemberShipSubQuery = "";
                                foreach (var prop in PropListMembership)
                                {
                                    if (!string.IsNullOrEmpty(MemberShipSubQuery))
                                    {
                                        MemberShipSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                    else
                                    {
                                        MemberShipSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                }
                                MemberShipSubQuery += "'}') as TableData ";
                                DataTable MembershipsTable = GetMembershipDetail(MemberShipSubQuery, item.ProviderID, APIData.APIId);
                                string Membershipstr = "";
                                foreach (DataRow dataitem in MembershipsTable.Rows)
                                {
                                    if (string.IsNullOrEmpty(Membershipstr))
                                    {
                                        Membershipstr = dataitem.ItemArray[0].ToString();
                                    }
                                    else
                                    {
                                        Membershipstr += "," + dataitem.ItemArray[0].ToString();
                                    }
                                }
                                item.Provider += "\"" + subitem.CustomName + "\":[" + Membershipstr + "],";
                                break;
                            #endregion
                            #region Phones
                            case "Phones":
                                var PropListPhone = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string PhoneSubQuery = "";
                                foreach (var prop in PropListPhone)
                                {
                                    if (!string.IsNullOrEmpty(PhoneSubQuery))
                                    {
                                        PhoneSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                    else
                                    {
                                        PhoneSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                }
                                PhoneSubQuery += "'}') as TableData ";
                                DataTable PhonesTable = GetPhoneDetail(PhoneSubQuery, item.ProviderID, APIData.APIId);
                                string Phonestr = "";
                                foreach (DataRow dataitem in PhonesTable.Rows)
                                {
                                    if (string.IsNullOrEmpty(Phonestr))
                                    {
                                        Phonestr = dataitem.ItemArray[0].ToString();
                                    }
                                    else
                                    {
                                        Phonestr += "," + dataitem.ItemArray[0].ToString();
                                    }
                                }
                                item.Provider += "\"" + subitem.CustomName + "\":[" + Phonestr + "],";
                                break;
                            #endregion
                            #region Questions
                            case "Questions":
                                var PropListQuestionans = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                var AnsProp = PropListQuestionans.Where(e => e.ColumnType == "List").FirstOrDefault();
                                var PropListAnswers = PropListQuestionans.Where(e => e.Seq > AnsProp.Seq).ToList();
                                var PropListQue = PropListQuestionans.Where(e => e.Seq < AnsProp.Seq).ToList();
                                string QuestionSubQuery = "";
                                foreach (var prop in PropListQue)
                                {
                                    if (!string.IsNullOrEmpty(QuestionSubQuery))
                                    {
                                        QuestionSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                    else
                                    {
                                        QuestionSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                }
                                QuestionSubQuery += "',') as TableData , Questions_QuestionId  as QuestionId";
                                DataTable QuestionsTable = GetQuestionDetail(QuestionSubQuery, item.ProviderID, APIData.APIId);
                                string Questionstr = "";
                                foreach (DataRow dataitem in QuestionsTable.Rows)
                                {

                                    #region Answers
                                    string AnswerSubQuery = "";
                                    foreach (var prop in PropListAnswers)
                                    {
                                        if (!string.IsNullOrEmpty(AnswerSubQuery))
                                        {
                                            AnswerSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                        }
                                        else
                                        {
                                            AnswerSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                        }
                                    }
                                    AnswerSubQuery += "'}') as TableData ";
                                    DataTable AnswersTable = GetAnswerDetail(AnswerSubQuery, item.ProviderID, Convert.ToInt32(dataitem.ItemArray[1].ToString()));
                                    string Answerstr = "";
                                    foreach (DataRow dataitemans in AnswersTable.Rows)
                                    {
                                        if (string.IsNullOrEmpty(Answerstr))
                                        {
                                            Answerstr = dataitemans.ItemArray[0].ToString();
                                        }
                                        else
                                        {
                                            Answerstr += "," + dataitemans.ItemArray[0].ToString();
                                        }
                                    }
                                    #endregion

                                    if (string.IsNullOrEmpty(Questionstr))
                                    {
                                        Questionstr = dataitem.ItemArray[0].ToString() + "\"" + AnsProp.CustomName + "\":[" + Answerstr + "]}";
                                    }
                                    else
                                    {
                                        Questionstr += "," + dataitem.ItemArray[0].ToString() + "\"" + AnsProp.CustomName + "\":[" + Answerstr + "]}";
                                    }
                                }
                                item.Provider += "\"" + subitem.CustomName + "\":[" + Questionstr + "],";
                                break;
                            #endregion
                            #region ProfileDefinitions
                            case "ProfileDefinitions":
                                var PropListProfileDefinitions = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string ProfileDefinitionSubQuery = "";
                                foreach (var prop in PropListProfileDefinitions)
                                {
                                    if (!string.IsNullOrEmpty(ProfileDefinitionSubQuery))
                                    {
                                        ProfileDefinitionSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                    else
                                    {
                                        ProfileDefinitionSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
                                    }
                                }
                                ProfileDefinitionSubQuery += "'}') as TableData ";
                                DataTable ProfileDefinitionTable = GetProfileDefinitionDetail(ProfileDefinitionSubQuery, item.ProviderID, APIData.APIId, id);
                                string ProfileDefinitionstr = "";
                                foreach (DataRow dataitem in ProfileDefinitionTable.Rows)
                                {
                                    if (string.IsNullOrEmpty(ProfileDefinitionstr))
                                    {
                                        ProfileDefinitionstr = dataitem.ItemArray[0].ToString();
                                    }
                                    else
                                    {
                                        ProfileDefinitionstr += "," + dataitem.ItemArray[0].ToString();
                                    }
                                }
                                item.Provider += "\"" + subitem.CustomName + "\":[" + ProfileDefinitionstr + "],";
                                break;
                                #endregion
                        }
                    }
                    if (item.Provider.EndsWith(","))
                    {
                        item.Provider = item.Provider.Substring(0, item.Provider.Length - 1) + "}";
                    }
                }


                var Finalobj = ProviderList.GroupBy(e => e.ProfileDefinitionId).ToList();
                string APIReponsestr = "";

                foreach (var item in Finalobj)
                {
                    string Name = item.Select(e => e.ProfileDefinitionName).FirstOrDefault();
                    if (string.IsNullOrEmpty(APIReponsestr))
                    {
                        APIReponsestr = "[{";
                    }
                    else
                    {
                        APIReponsestr += "},{";
                    }
                    foreach (var child in ParentObj)
                    {
                        if (child.ColumnType != "List")
                        {

                            APIReponsestr += "\"" + child.CustomName + "\":\"" + ((child.DBName == "ProfileDefinitionID") ? item.Key.ToString() : (child.DBName == "ProfileDefinitionName" ? Name : "")) + "\",";
                        }
                        else if (child.ColumnType == "List")
                        {
                            APIReponsestr += "\"" + child.CustomName + "\":[" + string.Join(",", item.Select(e => e.Provider).ToList()) + "]";
                            break;
                        }
                    }

                }
                if (!string.IsNullOrEmpty(APIReponsestr))
                {
                    APIReponsestr += "}]";
                }
                JSONString = APIReponsestr;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController APIJSONResponse", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return JSONString;
        }

        /// <summary>
        /// APIXMLResponse
        /// </summary>
        /// <param name="APIData">API Basic Detail</param>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <param name="since">Modified DateTime</param>
        /// <returns>String in XML format</returns>
        public string APIXMLResponse(CustomerAPI APIData, string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        {
            string XMLString = "";
            try
            {
                List<APIDynamicColumn> CustomColumns = (from a in _db.APIDynamicColumns
                                                        where a.APIId == APIData.APIId && a.IsActive
                                                        select a
                                                                    ).ToList();

                var ParentObj = CustomColumns.Where(e => (e.Seq % 1) == 0).OrderBy(e => e.Seq).ToList();
                string ProviderQuery = "";

                foreach (var item in ParentObj)
                {
                    if (item.ColumnType == "List" && string.IsNullOrEmpty(ProviderQuery))
                    {
                        ProviderQuery = "('<ProviderData>'+";
                    }
                    if (!string.IsNullOrEmpty(ProviderQuery) && item.ColumnType == "Field")
                    {
                        ProviderQuery += "'<" + item.CustomName + ">'+COALESCE(" + item.DBName + ",'')+ '</" + item.CustomName + ">'+";
                    }
                }
                if (!string.IsNullOrEmpty(ProviderQuery))
                {
                    ProviderQuery += "'') as Provider, Provider_ProviderId as ProviderId ";
                }

                int start = 1, end = 10;
                if (pageno > 0)
                {
                    start = ((pageno - 1) * pagesize) + 1;
                }
                if (pagesize > 0)
                {
                    end = start + pagesize;
                }
                DataTable Providerdt = GetProviderDetail(ProviderQuery, id, start, end, since);

                List<APIProviderDetail> ProviderList = (from DataRow row in Providerdt.Rows
                                                        select new APIProviderDetail()
                                                        {
                                                            Provider = row["Provider"].ToString(),
                                                            ProviderID = row["ProviderId"].ToString()
                                                        }).OrderByDescending(e => e.ProfileDefinitionId).ToList();

                if (ProviderList.Any() && !string.IsNullOrEmpty(providerId))
                {
                    ProviderList = ProviderList.Where(m => m.ProviderID == providerId).ToList();
                }

                var ListObjs = ParentObj.Where(e => e.Seq.ToString().Length > 2 && e.ColumnType == "List").ToList();

                foreach (var item in ProviderList)
                {
                    foreach (var subitem in ListObjs)
                    {
                        switch (subitem.DBName)
                        {
                            #region Addresses
                            case "Addresses":
                                var PropListAddress = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string AddressSubQuery = "";
                                foreach (var prop in PropListAddress)
                                {

                                    if (!string.IsNullOrEmpty(AddressSubQuery))
                                    {
                                        AddressSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                    else
                                    {
                                        AddressSubQuery = "('<AddressesData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                }
                                AddressSubQuery += "'</AddressesData>') as TableData ";
                                DataTable AddressesTable = GetAddressDetail(AddressSubQuery, item.ProviderID, APIData.APIId);
                                string Addresstr = "";
                                foreach (DataRow dataitem in AddressesTable.Rows)
                                {

                                    Addresstr += dataitem.ItemArray[0].ToString();

                                }
                                item.Provider += "<" + subitem.CustomName + ">" + Addresstr + "</" + subitem.CustomName + ">";
                                break;
                            #endregion
                            #region Memberships
                            case "Memberships":
                                var PropListMembership = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string MemberShipSubQuery = "";
                                foreach (var prop in PropListMembership)
                                {
                                    if (!string.IsNullOrEmpty(MemberShipSubQuery))
                                    {
                                        MemberShipSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                    else
                                    {
                                        MemberShipSubQuery = "('<MembershipsData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                }
                                MemberShipSubQuery += "'</MembershipsData>') as TableData ";
                                DataTable MembershipsTable = GetMembershipDetail(MemberShipSubQuery, item.ProviderID, APIData.APIId);
                                string Membershipstr = "";
                                foreach (DataRow dataitem in MembershipsTable.Rows)
                                {

                                    Membershipstr += dataitem.ItemArray[0].ToString();

                                }
                                // Regex.Replace(input, @"%+", "%");

                                item.Provider += "<" + subitem.CustomName + ">" + Membershipstr + "</" + subitem.CustomName + ">";
                                break;
                            #endregion
                            #region Phones
                            case "Phones":
                                var PropListPhone = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string PhoneSubQuery = "";
                                foreach (var prop in PropListPhone)
                                {
                                    if (!string.IsNullOrEmpty(PhoneSubQuery))
                                    {
                                        PhoneSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                    else
                                    {
                                        PhoneSubQuery = "('<PhonesData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                }
                                PhoneSubQuery += "'</PhonesData>') as TableData ";
                                DataTable PhonesTable = GetPhoneDetail(PhoneSubQuery, item.ProviderID, APIData.APIId);
                                string Phonestr = "";
                                foreach (DataRow dataitem in PhonesTable.Rows)
                                {

                                    Phonestr += dataitem.ItemArray[0].ToString();

                                }
                                item.Provider += "<" + subitem.CustomName + ">" + Phonestr + "</" + subitem.CustomName + ">";
                                break;
                            #endregion
                            #region Questions
                            case "Questions":
                                var PropListQuestionans = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                var AnsProp = PropListQuestionans.Where(e => e.ColumnType == "List").FirstOrDefault();
                                var PropListAnswers = PropListQuestionans.Where(e => e.Seq > AnsProp.Seq).ToList();
                                var PropListQue = PropListQuestionans.Where(e => e.Seq < AnsProp.Seq).ToList();
                                string QuestionSubQuery = "";
                                foreach (var prop in PropListQue)
                                {
                                    if (!string.IsNullOrEmpty(QuestionSubQuery))
                                    {
                                        QuestionSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                    else
                                    {
                                        QuestionSubQuery = "('<QuestionsData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                }
                                QuestionSubQuery += "'') as TableData , Questions_QuestionId  as QuestionId";
                                DataTable QuestionsTable = GetQuestionDetail(QuestionSubQuery, item.ProviderID, APIData.APIId);
                                string Questionstr = "";
                                foreach (DataRow dataitem in QuestionsTable.Rows)
                                {

                                    #region Answers
                                    string AnswerSubQuery = "";
                                    foreach (var prop in PropListAnswers)
                                    {
                                        if (!string.IsNullOrEmpty(AnswerSubQuery))
                                        {
                                            AnswerSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                        }
                                        else
                                        {
                                            AnswerSubQuery = "('<AnswersData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                        }
                                    }
                                    AnswerSubQuery += "'</AnswersData>') as TableData ";
                                    DataTable AnswersTable = GetAnswerDetail(AnswerSubQuery, item.ProviderID, Convert.ToInt32(dataitem.ItemArray[1].ToString()));
                                    string Answerstr = "";
                                    foreach (DataRow dataitemans in AnswersTable.Rows)
                                    {

                                        Answerstr += dataitemans.ItemArray[0].ToString();

                                    }
                                    #endregion


                                    Questionstr += dataitem.ItemArray[0].ToString() + "<" + AnsProp.CustomName + ">" + Answerstr + "</" + AnsProp.CustomName + "></QuestionsData>";

                                }
                                item.Provider += "<" + subitem.CustomName + ">" + Questionstr + "</" + subitem.CustomName + ">";
                                break;
                            #endregion
                            #region ProfileDefinitions
                            case "ProfileDefinitions":
                                var PropListProfileDefinitions = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
                                string ProfileDefinitionSubQuery = "";
                                foreach (var prop in PropListProfileDefinitions)
                                {

                                    if (!string.IsNullOrEmpty(ProfileDefinitionSubQuery))
                                    {
                                        ProfileDefinitionSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                    else
                                    {
                                        ProfileDefinitionSubQuery = "('<ProfileDefinitionsData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
                                    }
                                }
                                ProfileDefinitionSubQuery += "'</ProfileDefinitionsData>') as TableData ";
                                DataTable ProfileDefinitionTable = GetProfileDefinitionDetail(ProfileDefinitionSubQuery, item.ProviderID, APIData.APIId, id);
                                string ProfileDefinitionstr = "";
                                foreach (DataRow dataitem in ProfileDefinitionTable.Rows)
                                {

                                    ProfileDefinitionstr += dataitem.ItemArray[0].ToString();

                                }
                                item.Provider += "<" + subitem.CustomName + ">" + ProfileDefinitionstr + "</" + subitem.CustomName + ">";
                                break;
                                #endregion
                        }
                    }
                    item.Provider = item.Provider + "</ProviderData>";
                }

                var Finalobj = ProviderList.GroupBy(e => e.ProfileDefinitionId).ToList();
                string APIReponsestr = "";

                foreach (var item in Finalobj)
                {
                    string Name = item.Select(e => e.ProfileDefinitionName).FirstOrDefault();
                    if (string.IsNullOrEmpty(APIReponsestr))
                    {
                        APIReponsestr = "<ArrayOfAPIResult><APIResult>";
                    }
                    else
                    {
                        APIReponsestr += "</APIResult><APIResult>";
                    }
                    foreach (var child in ParentObj)
                    {
                        if (child.ColumnType != "List")
                        {

                            APIReponsestr += "<" + child.CustomName + ">" + ((child.DBName == "ProfileDefinitionID") ? item.Key.ToString() : (child.DBName == "ProfileDefinitionName" ? Name : "")) + "</" + child.CustomName + ">";
                        }
                        else if (child.ColumnType == "List")
                        {
                            APIReponsestr += "<" + child.CustomName + ">" + string.Join("", item.Select(e => e.Provider).ToList()) + "</" + child.CustomName + ">";
                            break;
                        }
                    }

                }
                if (!string.IsNullOrEmpty(APIReponsestr))
                {
                    APIReponsestr += "</APIResult></ArrayOfAPIResult>";
                }
                XMLString = System.Text.RegularExpressions.Regex.Replace(APIReponsestr, "&", "&amp;"); ;

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController APIXMLResponse", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            //LogFile.PrintXmlOrJsonFile(XMLString, "xml");
            return XMLString;
        }

        /// <summary>
        /// GetProviderDetail
        /// </summary>
        /// <param name="subQuery">fileds to select </param>
        /// <param name="APIKey">APIKey</param>
        /// <param name="start">record start from</param>
        /// <param name="End">record fetch up to </param>
        /// <param name="LastDate">Last Date to fetch record</param>
        /// <returns>Provider DataTable</returns>
        public DataTable GetProviderDetail(string subQuery, string APIKey, int start, int End, string LastDate, string providerId = "")
        {
            string Query = "select " + subQuery +
                            " FROM" +
                            " (select ROW_NUMBER() OVER ( ORDER BY  p.ModifiedDate desc  ) AS rownum," +
                            " p.ProviderId as Provider_ProviderId, p.DBAName as Provider_DBAName, p.CreatedDate as Provider_CreatedDate, p.ModifiedDate as Provider_ModifiedDate, " +
                            " p.UntilDate as Provider_UntilDate, p.CreatedBy as Provider_CreatedBy, p.ModifiedBy as Provider_ModifiedBy, p.ExpiredBy as Provider_ExpiredBy, p.FKAName as Provider_FKAName, p.LAName as Provider_LAName," +
                            " p.IsLegacyPlan as Provider_IsLegacyPlan, p.LegacyClaimDate as Provider_LegacyClaimDate from " +
                            " (select distinct  p.ProviderId, p.DBAName, convert(nvarchar(100),p.CreatedDate, 21) as CreatedDate," +
                            " convert(nvarchar(100),p.ModifiedDate, 21) as ModifiedDate,  convert(nvarchar(100),p.UntilDate, 21) as UntilDate" +
                            " , p.CreatedBy, p.ModifiedBy, p.ExpiredBy, p.FKAName, p.LAName, convert(nvarchar(10),p.IsLegacyPlan) as IsLegacyPlan," +
                            " convert(nvarchar(100),p.LegacyClaimDate) as LegacyClaimDate from " +
                            " CustomerAPI c " +
                            " , APIQuestionMapping cq " +
                            " , ProfileDefinition d " +
                            " , Question q " +
                            " , ProviderProfileProperty ppp " +
                            " , ProviderProfile pp " +
                            " , Provider p " +
                            " where  c.APIId = cq.APIId and cq.ProfileDefinitionId = d.ProfileDefinitionId" +
                            " and cq.QuestionId = q.QuestionId and q.QuestionId = ppp.QuestionId and ppp.ProviderProfileId = pp.ProviderProfileId" +
                            //" and pp.ProviderId = p.ProviderId and " +
                            " and pp.ProviderId = p.ProviderId and p.IsRemoved <> 1 and pp.IsRemoved <> 1 and " +
                            " c.APIKey = '" + APIKey + "' " + " and ( p.ModifiedDate >= '" + LastDate + "' or (p.ModifiedDate is null and p.CreatedDate >= '" + LastDate
                            + "'))";
            if (!string.IsNullOrEmpty(providerId))
            {
                Query += ") as p) AS r WHERE Provider_ProviderId = '" + providerId + "' rownum >= " + start + " and rownum < " + End + " ORDER BY rownum";
            }
            else
            {
                Query += ") as p) AS r WHERE  rownum >= " + start + " and rownum < " + End + " ORDER BY rownum";
            }

            return RetriveDataTable(Query);
        }

        /// <summary>
        /// GetAddressDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Address DataTable</returns>
        public DataTable GetAddressDetail(string subQuery, string ProviderId, int APIId)
        {
            string Query = "select " + subQuery +
                            " from" +
                            " (" +
                            " select a.AddressId as Addresses_AddressId,a.ProviderId  as Addresses_ProviderId,convert(nvarchar(20),a.AddressTypeId) as Addresses_AddressTypeId, a.Address as Addresses_Address," +
                            " a.AptOrSuite as Addresses_AptOrSuite, a.Attention as Addresses_Attention, " +
                            " a.City as Addresses_City, convert(nvarchar(100),a.CreatedDate,21) as Addresses_CreatedDate, a.GeoLocation.STAsText() as Addresses_GeoLocation, " +
                            " convert(nvarchar(5),a.IsStandard) as Addresses_IsStandard, convert(nvarchar(20),a.Latitude) as Addresses_Latitude, convert(nvarchar(20),a.Longitude) as Addresses_Longitude," +
                            " convert(nvarchar(100), a.ModifiedDate,21) as Addresses_ModifiedDate, a.PostalCode as Addresses_PostalCode, a.State as Addresses_State" +
                            ", convert(nvarchar(20),a.UntilDate,21) as Addresses_UntilDate, at.AddressTypeName as Addresses_AddressType" +
                            " from ProviderAddress a" +
                            " join AddressType at on a.AddressTypeId = at.AddressTypeId" +
                            " join APIAddressMapping am on a.AddressTypeId = am.AddressTypeID" +
                            " where a.ProviderId = '" + ProviderId + "' and am.APIId = '" + APIId + "') as t";


            return RetriveDataTable(Query);
        }

        /// <summary>
        /// GetEmailDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Email DataTable</returns>
        //public DataTable GetEmailDetail(string subQuery, string ProviderId, int APIId)
        //{
        //    string Query = "select " + subQuery +
        //                    " from " +
        //                    " ( " +
        //                    " select a.EmailId as Emails_EmailId,convert(nvarchar(20),a.EmailTypeId) as Emails_EmailTypeId, at.EmailTypeName as Emails_EmailType, a.EmailAddress as Emails_EmailAddress, convert(nvarchar(100),a.CreatedDate,21) as Emails_CreatedDate,  " +
        //                    " convert(nvarchar(100), a.ModifiedDate,21) as Emails_ModifiedDate,  convert(nvarchar(20),a.UntilDate,21) as Emails_UntilDate " +
        //                    " from ProviderEmail a " +
        //                    " join EmailType at on a.EmailTypeId = at.EmailTypeId " +
        //                    " join APIEmailMapping am on a.EmailTypeId = am.EmailTypeID " +
        //                    "  where a.ProviderId = '" + ProviderId + "' and am.APIId = '" + APIId + "') as t";


        //    return RetriveDataTable(Query);
        //}

        /// <summary>
        /// GetPhoneDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Phone DataTable</returns>
        public DataTable GetPhoneDetail(string subQuery, string ProviderId, int APIId)
        {
            string Query = "select " + subQuery +
                            " from " +
                            " (select a.PhoneId as Phones_PhoneId,convert(nvarchar(20),a.PhoneTypeId) as Phones_PhoneTypeId, at.PhoneTypeName as Phones_PhoneType, a.PhoneNumber as Phones_PhoneNumber, a.Extension as Phones_Extension,  " +
                            " convert(nvarchar(100),a.CreatedDate,21) as Phones_CreatedDate,  " +
                            " convert(nvarchar(100), a.ModifiedDate,21) as Phones_ModifiedDate,  convert(nvarchar(20),a.UntilDate,21) as Phones_UntilDate " +
                            " from ProviderPhone a " +
                            " join PhoneType at on a.PhoneTypeId = at.PhoneTypeId " +
                            " join APIPhoneMapping am on a.PhoneTypeId = am.PhoneTypeID" +
                            " where a.ProviderId = '" + ProviderId + "' and am.APIId = '" + APIId + "') as t";


            return RetriveDataTable(Query);
        }

        /// <summary>
        /// GetMembershipDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Membership DataTable</returns>
        public DataTable GetMembershipDetail(string subQuery, string ProviderId, int APIId)
        {
            string Query = "select " + subQuery +
                            " from" +
                            " (select m.Issuer as Memberships_Issuer,convert(nvarchar(20),a.ProviderMembershipId) as Memberships_ProviderMembershipId " +
                            " ,convert(nvarchar(20),a.MembershipId) as Memberships_MembershipId, at.MembershipType as Memberships_MembershipType, a.MembershipNumber as Memberships_MembershipNumber, m.FullName as Memberships_FullName,  " +
                            " convert(nvarchar(100),a.CreatedDate,21) as Memberships_CreatedDate, convert(nvarchar(20),a.UntilDate,21) as Memberships_UntilDate, " +
                            " convert(nvarchar(100), a.ModifiedDate,21) as Memberships_ModifiedDate, " +
                            " m.Abbreviation as Memberships_Abbreviation, m.LogoPath as Memberships_LogoPath, m.MoreInfoURL as Memberships_MoreInfoURL, m.Description as Memberships_Description " +
                            " from ProviderMembership a " +
                            " join Membership m on a.MembershipId = m.MembershipId " +
                            " join MembershipType at on m.MembershipTypeId = at.MembershipTypeId " +
                            " join APIMembershipMapping am on m.MembershipTypeId = am.MembershipTypeID " +
                            //" where a.ProviderId = '" + ProviderId + "' and am.APIId = '" + APIId + "') as t";
                            " where a.ProviderId = '" + ProviderId + "' and a.IsRemoved <> 1 and am.APIId = '" + APIId + "') as t";

            return RetriveDataTable(Query);
        }

        /// <summary>
        /// GetSubscriptionDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Subscription DataTable</returns>
        //public DataTable GetSubscriptionDetail(string subQuery, string ProviderId, int APIId)
        //{
        //    string Query = "select " + subQuery +
        //                    " from" +
        //                    " (select a.ProviderSubscriptionId as Subscriptions_ProviderSubscriptionId,convert(nvarchar(20),a.PlanTypeId) as Subscriptions_PlanTypeId, at.PlanTypeName as Subscriptions_PlanType" +
        //                    ", a.StripeCouponId as Subscriptions_StripeCouponId, a.StripeCustomerId as Subscriptions_StripeCustomerId,  " +
        //                    " convert(nvarchar(100),a.CreatedDate,21) as Subscriptions_CreatedDate, convert(nvarchar(20),a.UntilDate,21) as Subscriptions_UntilDate, " +
        //                    " convert(nvarchar(100), a.ModifiedDate,21) as Subscriptions_ModifiedDate,  convert(nvarchar(20),a.LastSyncDate,21) as Subscriptions_LastSyncDate, " +
        //                    " a.StripeSubscriptionId as Subscriptions_StripeSubscriptionId, a.StripeSubscriptionStatus as Subscriptions_StripeSubscriptionStatus, a.UserId as Subscriptions_UserId " +
        //                    " from ProviderSubscription a " +
        //                    " join PlanType at on a.PlanTypeId = at.PlanTypeId " +
        //                    " join APIPlanMapping am on a.PlanTypeId = am.PlanTypeID " +
        //                    " where a.ProviderId = '" + ProviderId + "' and am.APIId = '" + APIId + "') as t";


        //    return RetriveDataTable(Query);
        //}

        /// <summary>
        /// GetQuestionDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Question DataTable</returns>
        public DataTable GetQuestionDetail(string subQuery, string ProviderId, int APIId)
        {
            string Query = "select " + subQuery +
                            " from" +
                            " (select convert(nvarchar(100),q.QuestionId) as Questions_QuestionId " +
                            " ,convert(nvarchar(100),q.ProfileDefinitionId) as Questions_ProfileDefinitionId " +
                            " ,convert(nvarchar(100),q.SubSectionId) as Questions_SubSectionId " +
                            " ,convert(nvarchar(100),q.QuestionTypeId) as Questions_QuestionTypeId " +
                            " ,convert(nvarchar(5),q.AllowsMultiSelect) as Questions_AllowsMultiSelect " +
                            " ,q.TypeformQuestionId as Questions_TypeformQuestionId, q.QuestionText as Questions_QuestionText, q.QuestionDescription as Questions_QuestionDescription  " +
                            " ,convert(nvarchar(20),q.TextMaxLength) as Questions_TextMaxLength " +
                            " ,convert(nvarchar(5),q.Required) as Questions_Required " +
                            " ,convert(nvarchar(5),q.Active) as Questions_Active " +
                            " ,convert(nvarchar(100),q.CreatedDate,21) as Questions_CreatedDate " +
                            " ,convert(nvarchar(100), q.ModifiedDate,21) as Questions_ModifiedDate " +
                            " , convert(nvarchar(20),q.MinValue) as Questions_MinValue " +
                            " , convert(nvarchar(20),q.MaxValue) as Questions_MaxValue " +
                            " ,q.QuestionDisplayText as Questions_QuestionDisplayText, q.QuestionKey as Questions_QuestionKey  " +
                            " , convert(nvarchar(20),q.DisplayOrder) as Questions_DisplayOrder " +
                            " ,convert(nvarchar(5),q.IsReadOnly) as Questions_IsReadOnly " +
                            " ,q.SNAP_PropertyName as Questions_SNAP_PropertyName,q.CareseekerDisplayText as Questions_CareseekerDisplayText " +
                             " from Question q " +
                            " join ProviderProfile pp on q.ProfileDefinitionId = pp.ProfileDefinitionId " +
                            " join Provider p on pp.ProviderId = p.ProviderId " +
                            " join APIQuestionMapping qm on q.QuestionId = qm.QuestionId " +
                            " join CustomerAPI c  on qm.APIId = c.APIId " +

                            //" where p.ProviderId = '" + ProviderId + "' and c.APIId = '" + APIId + "') as t";
                            " where p.ProviderId = '" + ProviderId + "' and c.APIId = '" + APIId + "' and pp.IsRemoved <> 1 and p.IsRemoved <> 1) as t";


            return RetriveDataTable(Query);
        }

        /// <summary>
        /// GetAnswerDetail
        /// </summary>
        /// <param name="subQuery">fileds to select</param>
        /// <param name="ProviderId">ProviderId</param>
        /// <param name="APIId">APIId</param>
        /// <returns>Answer DataTable</returns>
        public DataTable GetAnswerDetail(string subQuery, string ProviderId, int QuestionID)
        {
            string Query = "select " + subQuery +
                            " from" +
                            " ( select ppp.ProviderProfilePropertyId as Answers_ProviderProfilePropertyId, ppp.ProviderProfileId as Answers_ProviderProfileId " +
                            " ,convert(nvarchar(100),ppp.QuestionId) as Answers_QuestionId " +
                            " ,convert(nvarchar(100),ppp.PropertyBool) as Answers_PropertyBool " +
                            " ,convert(nvarchar(100),ppp.PropertyInt) as Answers_PropertyInt " +
                            " ,convert(nvarchar(100),ppp.PropertyDateTime,21) as Answers_PropertyDateTime " +
                            " ,convert(nvarchar(100),ppp.PropertyDecimal) as Answers_PropertyDecimal " +
                            " ,ppp.PropertyShortText as Answers_PropertyShortText, ppp.PropertyLongText as Answers_PropertyLongText, convert(nvarchar(1000),ppp.PropertyMultiOption ) as Answers_PropertyMultiOption " +
                            " ,convert(nvarchar(100),ppp.CreatedDate,21) as Answers_CreatedDate " +
                            " ,convert(nvarchar(100), ppp.ModifiedDate,21) as Answers_ModifiedDate " +
                            " , convert(nvarchar(100),ppp.UntilDate,21) as Answers_UntilDate " +
                             " from ProviderProfileProperty ppp " +
                            " join ProviderProfile pp on ppp.ProviderProfileId = pp.ProviderProfileId " +
                            " join Provider p on pp.ProviderId = p.ProviderId " +

                            //" where p.ProviderId = '" + ProviderId + "' and ppp.QuestionId = '" + QuestionID + "') as t";
                            " where p.ProviderId = '" + ProviderId + "' and ppp.QuestionId = '" + QuestionID + "' and pp.IsRemoved <> 1 and p.IsRemoved <> 1) as t";


            return RetriveDataTable(Query);
        }

        public DataTable GetProfileDefinitionDetail(string subQuery, string ProviderId, int APIId, string id)
        {
            string Query = "select " + subQuery +
                            " from" +
                            " (" +
                            " select distinct convert(nvarchar(50), d.ProfileDefinitionId) as ProfileDefinitions_ProfileDefinitionID, d.ProfileDefinitionName as ProfileDefinitions_ProfileDefinitionName, p.ModifiedDate" +
                            " from CustomerAPI c" +
                            " join APIQuestionMapping cq on c.APIId = cq.APIId" +
                            " join ProfileDefinition d on cq.ProfileDefinitionId = d.ProfileDefinitionId" +
                            " join Question q on cq.QuestionId = q.QuestionId" +
                            " join ProviderProfileProperty ppp on q.QuestionId = ppp.QuestionId" +
                            " join ProviderProfile pp on ppp.ProviderProfileId = pp.ProviderProfileId" +
                            " join Provider p on pp.ProviderId = p.ProviderId" +
                            //" where c.APIKey = '" + id + "' and p.ProviderId = '" + ProviderId + "' and c.APIId = '" + APIId + "') as t" +
                            " where c.APIKey = '" + id + "' and p.ProviderId = '" + ProviderId + "' and c.APIId = '" + APIId + "' and pp.IsRemoved <> 1 and p.IsRemoved <> 1) as t" +
                            " order by t.ModifiedDate desc";

            return RetriveDataTable(Query);
        }

        /// <summary>
        /// RetriveDataTable
        /// </summary>
        /// <param name="Query">Sql Query to retrive data from DataBase</param>
        /// <returns>DataTable</returns>
        public DataTable RetriveDataTable(string Query)
        {
            SqlConnection SqlConnection_Message_Board = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
            SqlCommand SqlCommand_Message_Board = new SqlCommand();
            SqlDataAdapter SqlDataAdapter_Message_Board = new SqlDataAdapter();
            DataSet Ds = new DataSet();

            SqlDataAdapter_Message_Board = new SqlDataAdapter(SqlCommand_Message_Board);
            SqlCommand_Message_Board.CommandType = CommandType.Text;
            SqlCommand_Message_Board.CommandText = Query;
            SqlCommand_Message_Board.Connection = SqlConnection_Message_Board;

            try
            {
                if (SqlConnection_Message_Board.State == ConnectionState.Open)
                {
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
                else
                {
                    SqlConnection_Message_Board.Open();
                    SqlDataAdapter_Message_Board.Fill(Ds);
                    SqlConnection_Message_Board.Close();
                }
            }
            catch (Exception ex)
            {
                SqlConnection_Message_Board.Close();
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController RetriveDataTable", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
            }
            return Ds.Tables.Count > 0 ? Ds.Tables[0] : new DataTable();
        }

        /// <summary>
        /// DataTableToJSONWithStringBuilder
        /// </summary>
        /// <param name="table">API DataTable</param>
        /// <returns>formatted Json string</returns>
        public string DataTableToJSONWithStringBuilder(DataTable table, bool CategoryProp, bool ID, bool Name, string ListName, string IDstr, string Namestr)
        {
            var JSONString = new StringBuilder();
            if (!CategoryProp)
            {
                JSONString.Append("{ \"data\":");
                if (table.Rows.Count > 0)
                {
                    JSONString.Append("[");
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        JSONString.Append("{");
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            if (j < table.Columns.Count - 1)
                            {
                                JSONString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\",");
                            }
                            else if (j == table.Columns.Count - 1)
                            {
                                JSONString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\"");
                            }
                        }
                        if (i == table.Rows.Count - 1)
                        {
                            JSONString.Append("}");
                        }
                        else
                        {
                            JSONString.Append("},");
                        }
                    }
                    JSONString.Append("]");
                }
                JSONString.Append("}");
            }
            else
            {
                JSONString.Append("[");
                string IdFormat = "";
                string NameFormat = "";
                string objectdata = "";
                string category = "";
                string newcategory = "";
                if (table.Rows.Count > 0)
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            if (table.Columns[j].ColumnName.ToString().ToLower() != "profiledefinitionid@response" && table.Columns[j].ColumnName.ToString().ToLower() != "profiledefinitionname@response")
                            {
                                if (!string.IsNullOrEmpty(objectdata))
                                {
                                    objectdata += "," + "\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\"";
                                }
                                else
                                {
                                    objectdata = "\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\"";
                                }
                            }
                            else if (table.Columns[j].ColumnName.ToString().ToLower() == "profiledefinitionid@response")
                            {
                                newcategory = table.Rows[i][j].ToString();
                                IdFormat = "\"" + IDstr + "\":" + "\"" + table.Rows[i][j].ToString() + "\"";
                            }
                            else if (table.Columns[j].ColumnName.ToString().ToLower() == "profiledefinitionname@response")
                            {
                                NameFormat = "\"" + Namestr + "\":" + "\"" + table.Rows[i][j].ToString() + "\"";
                            }
                        }
                        if (category != newcategory && !string.IsNullOrEmpty(category))
                        {
                            category = newcategory;
                            JSONString.Append("]},{" + IdFormat + "," + NameFormat + "," + "\"" + ListName + "\":[{" + objectdata + "}");
                        }
                        else if (category != newcategory && string.IsNullOrEmpty(category))
                        {
                            category = newcategory;
                            JSONString.Append("{" + IdFormat + "," + NameFormat + "," + "\"" + ListName + "\":[{" + objectdata + "}");
                        }
                        else
                        {
                            JSONString.Append(",{" + objectdata + "}");
                        }
                    }
                    JSONString.Append("]}");
                }



                JSONString.Append("]");
            }
            return JSONString.ToString();
        }

        /// <summary>
        /// DataTableToXMLWithStringBuilder
        /// </summary>
        /// <param name="table">API DataTable</param>
        /// <returns>formatted xml string</returns>
        public string DataTableToXMLWithStringBuilder(DataTable table, bool CategoryProp, bool ID, bool Name, string ListName, string IDstr, string Namestr)
        {
            var JSONString = new StringBuilder();
            if (!CategoryProp)
            {
                JSONString.Append("<root>");
                if (table.Rows.Count > 0)
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        JSONString.Append("<data>");
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            JSONString.Append("<" + table.Columns[j].ColumnName.ToString() + ">" + table.Rows[i][j].ToString() + "</" + table.Columns[j].ColumnName.ToString() + ">");
                        }
                        JSONString.Append("</data>");
                    }
                }
                JSONString.Append("</root>");
            }
            else
            {
                JSONString.Append("<ArrayOfAPIResult>");
                //string Prepandstring = "";
                string IdFormat = "";
                string NameFormat = "";
                string objectdata = "";
                string category = "";
                string newcategory = "";
                if (table.Rows.Count > 0)
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        objectdata = "";
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            if (table.Columns[j].ColumnName.ToString().ToLower() != "profiledefinitionid@response" && table.Columns[j].ColumnName.ToString().ToLower() != "profiledefinitionname@response")
                            {
                                objectdata += "<" + table.Columns[j].ColumnName.ToString() + ">" + table.Rows[i][j].ToString() + "</" + table.Columns[j].ColumnName.ToString() + ">";
                            }
                            else if (table.Columns[j].ColumnName.ToString().ToLower() == "profiledefinitionid@response")
                            {
                                newcategory = table.Rows[i][j].ToString();
                                IdFormat = "<" + IDstr + ">" + table.Rows[i][j].ToString() + "</" + IDstr + ">";
                            }
                            else if (table.Columns[j].ColumnName.ToString().ToLower() == "profiledefinitionname@response")
                            {
                                NameFormat = "<" + Namestr + ">" + table.Rows[i][j].ToString() + "</" + Namestr + ">";//"\"" + Namestr + "\":" + "\"" + table.Rows[i][j].ToString() + "\"";
                            }
                        }
                        if (category != newcategory && !string.IsNullOrEmpty(category))
                        {
                            category = newcategory;
                            JSONString.Append("</" + ListName + "></APIResult><APIResult>" + IdFormat + NameFormat + "<" + ListName + "><APIQuestion>" + objectdata + "</APIQuestion>");
                        }
                        else if (category != newcategory && string.IsNullOrEmpty(category))
                        {
                            category = newcategory;
                            JSONString.Append("<APIResult>" + IdFormat + NameFormat + "<" + ListName + "><APIQuestion>" + objectdata + "</APIQuestion>");
                        }
                        else
                        {
                            JSONString.Append("<APIQuestion>" + objectdata + "</APIQuestion>");
                        }
                    }
                    JSONString.Append("</" + ListName + "></APIResult>");
                }
                JSONString.Append("</ArrayOfAPIResult>");
            }
            //LogFile.PrintXmlOrJsonFile(JSONString.ToString(), "xml");
            return JSONString.ToString();
        }
    }
}
