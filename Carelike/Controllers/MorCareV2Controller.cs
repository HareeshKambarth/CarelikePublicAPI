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
    public class MorCareV2Controller : ApiController
    {
        CareLikeDbEntities _db = new CareLikeDbEntities();

        public List<APIResultMorecare> Get(string id, int pagesize = 1, int pageno = 1, string since = "", string providerId = "")
        {
            List<APIResultMorecare> _result = new List<APIResultMorecare>();
            List<APIQuestion> _resulttemp = new List<APIQuestion>();
            List<APIProviderMorecare> _resultnewtemp = new List<APIProviderMorecare>();
            List<APITempData> TempData = new List<APITempData>();

            List<APIProviderMorecare> _tempProvider = new List<APIProviderMorecare>();
            List<TempAPIProviderAddress> _tempAddress = new List<TempAPIProviderAddress>();
            List<TempAPIProviderMembership> _tempMembership = new List<TempAPIProviderMembership>();
            List<TempAPIProviderPhone> _tempPhone = new List<TempAPIProviderPhone>();
            List<TempAPIProviderQuestionsMoreCare> _tempQuestion = new List<TempAPIProviderQuestionsMoreCare>();
            List<TempProfiles> _tempProfile = new List<TempProfiles>();
            List<TempRatings> _tempRatings = new List<TempRatings>();
            List<TempResponseAnswers> _tempAnswers = new List<TempResponseAnswers>();
            string stepsstr = "";
            LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
            
            try
            {
                //if (!string.IsNullOrEmpty(since))
                //{
                //    try
                //    {
                //        DateTime sinceDate;
                //        var checkdate = DateTime.TryParse(since, out sinceDate);
                //        if (checkdate)
                //        {
                //            since = sinceDate.ToString();
                //        }
                //    }
                //    catch { }
                //}

                DateTime LastDate;
                DateTime? sinceDate;
                if (DateTime.TryParseExact(since, "yyyy-MM-dd", new CultureInfo("en-US"), DateTimeStyles.None, out LastDate) || string.IsNullOrEmpty(since))
                {
                    sinceDate = LastDate;
                    stepsstr = "1";
                    LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    CustomerAPI APIData = _db.CustomerAPIs.Where(e => e.APIKey == id && e.IsActive && !e.IsDelete).FirstOrDefault();
                    stepsstr = "2";
                    LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    if (APIData != null && APIData.FromDate <= DateTime.Now && Convert.ToDateTime(APIData.ToDate ?? (DateTime.Now)).AddDays(1) > DateTime.Now)
                    {
                        //pageno = pageno + 1;
                        if (string.IsNullOrEmpty(since))
                        {
                            sinceDate = null;
                        }

                        var param = new DynamicParameters();
                        param.Add("@ApiKey", id);
                        param.Add("@LastDate", since);
                        param.Add("@PageSize", pagesize);
                        param.Add("@PageNumber", pageno);
                        param.Add("@ProviderId", providerId);
                        using (var conn = CommonDataOperations.GetConnection())
                        {
                            var result = conn.QueryMultiple("GetApiGeneratorJsonData", param,null,0,commandType: CommandType.StoredProcedure);
                            _tempProvider = result.Read<APIProviderMorecare>().ToList();
                            _tempAddress = result.Read<TempAPIProviderAddress>().ToList();
                            _tempMembership = result.Read<TempAPIProviderMembership>().ToList();
                            _tempPhone = result.Read<TempAPIProviderPhone>().ToList();
                            _tempQuestion = result.Read<TempAPIProviderQuestionsMoreCare>().ToList();
                            _tempProfile = result.Read<TempProfiles>().ToList();
                            _tempRatings = result.Read<TempRatings>().ToList();
                            _tempAnswers = result.Read<TempResponseAnswers>().ToList();
                        }
                        CareLikeReport _report = new CareLikeReport();
                        _report.APIId = APIData.APIId;
                        _report.RetrivedOn = DateTime.Now;
                        _report.TotalRecords = _tempProvider.Count();
                        _db.CareLikeReports.Add(_report);
                        _db.SaveChanges();
                        stepsstr = "3";

                        if (_tempProvider.Any())
                        {
                            foreach (var item in _tempProvider)
                            {
                                var provider = new APIProviderMorecare
                                {
                                    ProviderId = item.ProviderId,
                                    PartyId = item.PartyId,
                                    DBAName = item.DBAName,
                                    CreatedDate = item.CreatedDate,
                                    ModifiedDate = item.ModifiedDate,
                                    UntilDate = item.UntilDate,
                                    FKAName = item.FKAName,
                                    LAName = item.LAName,
                                    WelcomeTitle = APIData.WelcomeTitle,
                                    Instruction = APIData.Instruction,
                                    ListingIntro = "",
                                    TermsOfServiceValue = APIData.TermsOfServiceValue,
                                    PrivacyPolicyValue = APIData.PrivacyPolicyValue,
                                    Email = GetProviderEmails(item.ProviderId),
                                    Website = GetProviderWebsites(item.ProviderId),
                                    Pictures = GetProviderPhotos(item.ProviderId),
                                    PanoramicImages = ""
                                };

                                var addressList = new List<APIProviderAddress>();
                                var addressData = _tempAddress.Where(t => t.ProviderId == item.ProviderId).ToList();
                                foreach (var adr in addressData)
                                {
                                    var address = new APIProviderAddress
                                    {
                                        AddressId = adr.AddressId,
                                        AddressType = adr.AddressType,
                                        //Attention = adr.Attention,
                                        Address = adr.Address,
                                        AptOrSuite = adr.AptOrSuite,
                                        PostalCode = adr.PostalCode,
                                        City = adr.City,
                                        State = adr.State,
                                        CreatedDate = adr.CreatedDate,
                                        ModifiedDate = adr.ModifiedDate
                                    };
                                    addressList.Add(address);
                                }
                                provider.Addresses = addressList;

                                var membershipList = new List<APIProviderMembershipMoreCare>();
                                var membershipData = _tempMembership.Where(t => t.ProviderId == item.ProviderId).ToList();
                                foreach (var adr in membershipData)
                                {
                                    var membership = new APIProviderMembershipMoreCare
                                    {
                                        MembershipNumber = adr.MembershipNumber,
                                        MembershipType = adr.MembershipType,
                                        Issuer = adr.Issuer,
                                        FullName = adr.FullName,
                                        Abbreviation = adr.Abbreviation,
                                        CreatedDate = adr.CreatedDate,
                                        ModifiedDate = adr.ModifiedDate,
                                        UntilDate = adr.UntilDate
                                    };
                                    membershipList.Add(membership);
                                }
                                provider.Memberships = membershipList;

                                var phoneList = new List<APIProviderPhone>();
                                var phoneData = _tempPhone.Where(t => t.ProviderId == item.ProviderId).ToList();
                                foreach (var adr in phoneData)
                                {
                                    var phone = new APIProviderPhone
                                    {
                                        PhoneId = adr.PhoneId,
                                        PhoneType = adr.PhoneType,
                                        PhoneNumber = adr.PhoneNumber,
                                        Extension = adr.Extension,
                                        CreatedDate = adr.CreatedDate,
                                        ModifiedDate = adr.ModifiedDate,
                                        UntilDate = adr.UntilDate
                                    };
                                    phoneList.Add(phone);
                                }
                                provider.Phones = phoneList;

                                var questionList = new List<APIProviderQuestionsMoreCare>();
                                var questionData = _tempQuestion.Where(t => t.ProviderId == item.ProviderId).ToList();
                                foreach (var adr in questionData)
                                {
                                    var question = new APIProviderQuestionsMoreCare
                                    {
                                        QuestionId = adr.QuestionId,
                                        CategoryId = adr.CategoryId,
                                        CategoryName = adr.CategoryName,
                                        QuestionText = adr.QuestionText,
                                        QuestionType = adr.QuestionType,
                                        CreatedDate = adr.CreatedDate,
                                        ModifiedDate = adr.ModifiedDate,
                                        Answer = adr.Answer,
                                        Answers = GetProviderAnswers(adr.ProviderId, adr.QuestionId, _tempAnswers)
                                        //Answers = GetProviderAnswers(adr.ProviderId, adr.QuestionId)
                                    };
                                    questionList.Add(question);
                                }
                                provider.Questions = questionList;

                                var profileList = new List<Profiles>();
                                var profileData = _tempProfile.Where(t => t.ProviderId == item.ProviderId).ToList();
                                foreach (var adr in profileData)
                                {
                                    var profile = new Profiles
                                    {
                                        CategoryID = adr.CategoryID,
                                        CategoryName = adr.CategoryName,
                                        ProfileKey = adr.ProfileKey,
                                        CategoryDescription = adr.CategoryDescription,
                                        ParentCategoryId = adr.ParentCategoryId,
                                        CategoryGroupName = adr.CategoryGroupName
                                    };
                                    var ratingData = _tempRatings.Where(t => t.ProviderId == item.ProviderId).ToList();
                                    var ratingList = new List<Ratings>();
                                    foreach (var rtg in ratingData)
                                    {
                                        var ratings = new Ratings
                                        {
                                            ProfileKey = rtg.ProfileKey,
                                            ProfileValue = rtg.ProfileValue
                                        };
                                        ratingList.Add(ratings);
                                    }
                                    profile.Ratings = ratingList;

                                    profileList.Add(profile);
                                }
                                provider.Profiles = profileList;

                                _resultnewtemp.Add(provider);
                            }
                        }

                        stepsstr = "4";
                        LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);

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
                var innerEx = ex.InnerException != null ? ex.InnerException.ToString() : "";
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeController Standard", ex.Message + ", InnerException: " + innerEx + " at Line: " + line.ToString() + ", Step:" + stepsstr);
            }
            return _result;
        }

        /// <summary>
        /// GetProviderEmails
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <returns>List of Provider Emails</returns>
        private string GetProviderEmails(string ProviderID)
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
        private string GetProviderWebsites(string ProviderID)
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
        private string GetProviderPhotos(string ProviderID)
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
        /// GetProviderAnswers Detail
        /// </summary>
        /// <param name="ProviderID">ProviderID</param>
        /// <param name="QuestionId">QuestionId</param>
        /// <returns>List of Question's Answers</returns>
        private string GetProviderAnswer(string ProviderID, int QuestionId)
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

        private List<APIProviderAnswersMorecare> GetProviderAnswers(string ProviderID, int QuestionId, List<TempResponseAnswers> tempResponses)
        {
            List<APIProviderAnswersMorecare> Answers = new List<APIProviderAnswersMorecare>();
            try
            {
                //// Check the QuestionType to determine if and how to extract the answer
                //string questionTypeKey = (from q in _db.Questions
                //                          join qt in _db.QuestionTypes on q.QuestionTypeId equals qt.QuestionTypeId
                //                          where q.QuestionId == QuestionId
                //                          select qt.QuestionTypeKey).SingleOrDefault();
                //// For the given QuestionTypeKey below retrieve the answer from the ProviderProfileProperty table
                //List<string> extractQuestionTypes = new List<string>() { "dropdown", "list", "radio" };
                //if (extractQuestionTypes.Contains(questionTypeKey, StringComparer.OrdinalIgnoreCase))
                //{
                //    List<ProviderProfilePropertyRespOption> provResps = new List<ProviderProfilePropertyRespOption>();

                //    Answers = (from pp in _db.ProviderProfiles
                //               join ppp in _db.ProviderProfileProperties on pp.ProviderProfileId equals ppp.ProviderProfileId
                //               join pppr in _db.ProviderProfilePropertyRespOptions on ppp.ProviderProfilePropertyId equals pppr.ProviderProfilePropertyId
                //               join r in _db.ResponseOptions on pppr.ResponseOptionId equals r.ResponseOptionId
                //               where pp.ProviderId == ProviderID && ppp.QuestionId == QuestionId
                //                    && pp.IsRemoved != true
                //               select new APIProviderAnswersMorecare
                //               {
                //                   AnswerOption = r.ResponseOptionText,
                //                   AnswerKey = r.SNAP_PropertyValue
                //               }).ToList();
                //    return Answers;
                //}

                Answers = (from rs in tempResponses
                           where rs.ProviderId == ProviderID && rs.QuestionId == QuestionId
                           select new APIProviderAnswersMorecare
                           {
                               AnswerOption = rs.AnswerOption,
                               AnswerKey = rs.AnswerKey
                           }).ToList();

                if (Answers.Any())
                    return Answers;
                else
                    return null;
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
    }
}
