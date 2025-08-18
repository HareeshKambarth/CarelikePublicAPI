using Carelike.DBHelper;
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
    public class MoreCareController : ApiController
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
        //HL-1026 changed the string providerId -> _providerId to avoid api call error when  passing providerId
        public List<APIResultMorecare> Get(string id, string name="", int categoryid = 0, int miles = 0, int pagesize = 1000, int pageno = 0, string since = "", string _providerId = "", string zip = "", string state = "", string city = "")
        {
            string providerId = _providerId; // HL-1026  to avoid api call error when  passing providerId
            //int TotalRecord = 0;
            int skipRows = 0;
            if (pageno > 0)
            {
                skipRows = (pageno - 1) * pagesize;
            }

            MoreCareDAL DAL = new MoreCareDAL();
            List<APIResultMorecare> _result = new List<APIResultMorecare>();
            List<APIQuestion> _resulttemp = new List<APIQuestion>();
            List<APIProviderMorecare> _resultnewtemp = new List<APIProviderMorecare>();
            //List<APITempData> TempData = new List<APITempData>();
            List<ProviderModel> provider = new List<ProviderModel>();
            string stepsstr = "";
            LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
            try
            {
                DateTime LastDate;
                //DateTime tmpfromdate = Convert.ToDateTime("2020-03-25");
                //DateTime tmptodate = Convert.ToDateTime("2020-03-27");
                if (DateTime.TryParseExact(since, "yyyy-MM-dd", new CultureInfo("en-US"), DateTimeStyles.None, out LastDate) || string.IsNullOrEmpty(since))
                {
                    stepsstr = "1";
                    LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    CustomerAPI APIData = _db.CustomerAPIs.Where(e => e.APIKey == id && e.IsActive && !e.IsDelete).FirstOrDefault();
                    stepsstr = "2";
                    LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);
                    if (APIData != null && APIData.FromDate <= DateTime.Now && Convert.ToDateTime(APIData.ToDate ?? (DateTime.Now)).AddDays(1) > DateTime.Now)
                    {
                        DataTable dt = DAL.MoreCareGetProvider( id, name,categoryid, miles, providerId, zip, since, pageno, pagesize,state,city);
                        provider = GetProvider(dt);
                        #region MyRegion

                        //if (string.IsNullOrEmpty(since))
                        //{
                        //    if (string.IsNullOrEmpty(providerId))
                        //    {
                        //        if (categoryid > 0)
                        //        {

                        //            //TotalRecord = (from p in _db.Providers
                        //            //               join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //               join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //               join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //               join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //               join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //               join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //               from ppp in ppp_join.DefaultIfEmpty()
                        //            //               join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //               from m in m_Join.DefaultIfEmpty()
                        //            //               where c.APIKey == id
                        //            //               && pd.ProfileDefinitionId == categoryid
                        //            //                   && p.IsRemoved != true && pp.IsRemoved != true
                        //            //               select new APITempData { _provider = p }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        from ppp in ppp_join.DefaultIfEmpty()
                        //                        join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        from m in m_Join.DefaultIfEmpty()
                        //                        where c.APIKey == id
                        //                        && pd.ProfileDefinitionId == categoryid
                        //                            && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();
                        //        }
                        //        else
                        //        {
                        //            //TotalRecord = (from p in _db.Providers
                        //            //            join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //            join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //            join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //            join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //            from ppp in ppp_join.DefaultIfEmpty()
                        //            //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //            from m in m_Join.DefaultIfEmpty()
                        //            //            where c.APIKey == id
                        //            //                && p.IsRemoved != true && pp.IsRemoved != true
                        //            //            select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        from ppp in ppp_join.DefaultIfEmpty()
                        //                        join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        from m in m_Join.DefaultIfEmpty()
                        //                        where c.APIKey == id
                        //                            && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();
                        //        }
                        //    }
                        //    else
                        //    {

                        //        if (categoryid > 0)
                        //        {
                        //            //TotalRecord = (from p in _db.Providers
                        //            //            join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //            join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //            join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //            join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //            from ppp in ppp_join.DefaultIfEmpty()
                        //            //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //            from m in m_Join.DefaultIfEmpty()
                        //            //            where c.APIKey == id && p.ProviderId == providerId
                        //            //            && pd.ProfileDefinitionId == categoryid
                        //            //                && p.IsRemoved != true && pp.IsRemoved != true
                        //            //            select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        from ppp in ppp_join.DefaultIfEmpty()
                        //                        join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        from m in m_Join.DefaultIfEmpty()
                        //                        where c.APIKey == id && p.ProviderId == providerId
                        //                        && pd.ProfileDefinitionId == categoryid
                        //                            && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();
                        //        }
                        //        else
                        //        {
                        //            //TotalRecord = (from p in _db.Providers
                        //            //            join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //            join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //            join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //            join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //            from ppp in ppp_join.DefaultIfEmpty()
                        //            //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //            from m in m_Join.DefaultIfEmpty()
                        //            //            where c.APIKey == id && p.ProviderId == providerId
                        //            //                && p.IsRemoved != true && pp.IsRemoved != true
                        //            //            select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        from ppp in ppp_join.DefaultIfEmpty()
                        //                        join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        from m in m_Join.DefaultIfEmpty()
                        //                        where c.APIKey == id && p.ProviderId == providerId
                        //                            && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();
                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    if (string.IsNullOrEmpty(providerId))
                        //    {
                        //        // This we are changing as per MnS on 28jan2021 if there is no answered record in ProviderProfileProperties
                        //        // then also we have to give records in api. 
                        //        //TempData = (from c in _db.CustomerAPIs
                        //        //            join cq in _db.APIQuestionMappings on c.APIId equals cq.APIId
                        //        //            join d in _db.ProfileDefinitions on cq.ProfileDefinitionId equals d.ProfileDefinitionId
                        //        //            join q in _db.Questions on cq.QuestionId equals q.QuestionId
                        //        //            join ppp in _db.ProviderProfileProperties on q.QuestionId equals ppp.QuestionId
                        //        //            join pp in _db.ProviderProfiles on ppp.ProviderProfileId equals pp.ProviderProfileId
                        //        //            join p in _db.Providers on pp.ProviderId equals p.ProviderId
                        //        //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId
                        //        //            where c.APIKey == id && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //        //           // where c.APIKey == id && (p.ModifiedDate >= tmpfromdate && p.ModifiedDate <= tmptodate)
                        //        //             && p.IsRemoved != true && pp.IsRemoved != true
                        //        //            orderby p.ModifiedDate descending
                        //        //            select new APITempData { _provider = p, PartyId = m.PartyID }).Distinct().ToList();

                        //        if (categoryid > 0)
                        //        {

                        //TotalRecord = (from p in _db.Providers
                        //            join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            from ppp in ppp_join.DefaultIfEmpty()
                        //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            from m in m_Join.DefaultIfEmpty()
                        //                //where c.APIKey == id && pd.ProfileDefinitionId == 120
                        //            where c.APIKey == id
                        //            && pd.ProfileDefinitionId == categoryid
                        //            && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //            && p.IsRemoved != true && pp.IsRemoved != true
                        //            select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        from ppp in ppp_join.DefaultIfEmpty()
                        //                        join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        from m in m_Join.DefaultIfEmpty()
                        //                            //where c.APIKey == id && pd.ProfileDefinitionId == 120
                        //                        where c.APIKey == id
                        //                        && pd.ProfileDefinitionId == categoryid
                        //                        && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //                        && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();

                        //        }
                        //        else
                        //        {

                        //            //TotalRecord = (from p in _db.Providers
                        //            //               join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //               join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //               join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //               join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //               join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //               join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //               from ppp in ppp_join.DefaultIfEmpty()
                        //            //               join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //               from m in m_Join.DefaultIfEmpty()
                        //            //                   //where c.APIKey == id && pd.ProfileDefinitionId == 120
                        //            //               where c.APIKey == id && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //            //               && p.IsRemoved != true && pp.IsRemoved != true
                        //            //               //orderby p.ModifiedDate descending
                        //            //               select new APITempData { _provider = p }).Distinct().Count();



                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        //join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        //from ppp in ppp_join.DefaultIfEmpty()
                        //                        //join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        //from m in m_Join.DefaultIfEmpty()
                        //                            //where c.APIKey == id && pd.ProfileDefinitionId == 120
                        //                        where c.APIKey == id && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //                        && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p   }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();

                        //        }

                        //    }
                        //    else
                        //    {
                        //        if (categoryid > 0)
                        //        {
                        //            //TotalRecord = (from p in _db.Providers
                        //            //            join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //            join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //            join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //            join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //            from ppp in ppp_join.DefaultIfEmpty()
                        //            //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //            from m in m_Join.DefaultIfEmpty()
                        //            //            where c.APIKey == id
                        //            //            && p.ProviderId == providerId
                        //            //             && pd.ProfileDefinitionId == categoryid
                        //            //                && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //            //                && p.IsRemoved != true && pp.IsRemoved != true
                        //            //            //orderby p.ModifiedDate descending
                        //            //            select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        from ppp in ppp_join.DefaultIfEmpty()
                        //                        join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        from m in m_Join.DefaultIfEmpty()
                        //                        where c.APIKey == id
                        //                        && p.ProviderId == providerId
                        //                         && pd.ProfileDefinitionId == categoryid
                        //                            && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //                            && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();
                        //        }
                        //        else
                        //        {
                        //            //TotalRecord = (from p in _db.Providers
                        //            //            join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //            //            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //            //            join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //            //            join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //            //            join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //            //            join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //            //            from ppp in ppp_join.DefaultIfEmpty()
                        //            //            join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //            //            from m in m_Join.DefaultIfEmpty()
                        //            //            where c.APIKey == id && p.ProviderId == providerId
                        //            //                && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //            //                && p.IsRemoved != true && pp.IsRemoved != true
                        //            //            select new APITempData { _provider = p, PartyId = (m.PartyID == null ? 0 : m.PartyID) }).Distinct().Count();

                        //            TempData = (from p in _db.Providers
                        //                        join pp in _db.ProviderProfiles on p.ProviderId equals pp.ProviderId
                        //                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        //                        join q in _db.Questions on pd.ProfileDefinitionId equals q.ProfileDefinitionId
                        //                        join cq in _db.APIQuestionMappings on new { pd.ProfileDefinitionId, q.QuestionId } equals new { cq.ProfileDefinitionId, cq.QuestionId }
                        //                        join c in _db.CustomerAPIs on cq.APIId equals c.APIId
                        //                        //join ppp in _db.ProviderProfileProperties on new { pp.ProviderProfileId, q.QuestionId } equals new { ppp.ProviderProfileId, ppp.QuestionId } into ppp_join
                        //                        //from ppp in ppp_join.DefaultIfEmpty()
                        //                        //join m in _db.Map_SNAP_Party_Provider on p.ProviderId equals m.ProviderId into m_Join
                        //                        //from m in m_Join.DefaultIfEmpty()
                        //                        where c.APIKey == id && p.ProviderId == providerId
                        //                            && (p.ModifiedDate >= LastDate || (p.ModifiedDate == null && p.CreatedDate >= LastDate))
                        //                            && p.IsRemoved != true && pp.IsRemoved != true
                        //                        //orderby p.ModifiedDate descending
                        //                        select new APITempData { _provider = p  }).Distinct().OrderByDescending(m => m._provider.ModifiedDate).Skip(skipRows).Take(pagesize).ToList();
                        //        }
                        //    }

                        //}

                        //if (TempData.Any() && !string.IsNullOrEmpty(providerId))
                        //{
                        //    TempData = TempData.Where(m => m._provider.ProviderId == providerId).ToList();
                        //}

                        #endregion

                        // remove log on 30-07-2021 by henry
                        CareLikeReport _report = new CareLikeReport();
                        _report.APIId = APIData.APIId;
                        _report.RetrivedOn = DateTime.Now;
                        _report.TotalRecords = provider.Count();
                        //_report.TotalRecords = TotalRecord;
                        _db.CareLikeReports.Add(_report);
                        _db.SaveChanges();
                        stepsstr = "3";
                        LogFile.AddException("CareLikeController Get", "Step: " + stepsstr);

                        #region GetProviderDetails
                        string ProviderIds = provider == null ? string.Empty : string.Join(",", provider.Select(m => m.ProviderId).ToList());
                        DataSet ds = DAL.MoreCareProviderDetails(APIData.APIId, id, ProviderIds);
                        #endregion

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
                        foreach (var p in provider)
                        {
                            APIProviderMorecare lst = new APIProviderMorecare();
                            lst.ProviderId = p.ProviderId;
                            lst.PartyId = GetPartyId(ds, p.ProviderId);
                            lst.DBAName = p.DBAName;
                            lst.CreatedDate = p.CreatedDate;
                            lst.ModifiedDate = p.ModifiedDate;
                            lst.UntilDate = p.UntilDate;
                            lst.FKAName = p.FKAName;
                            lst.LAName = p.LAName;
                            lst.Addresses = GetProviderAddresses(ds, p.ProviderId); // Table[0]
                            lst.Memberships = GetProviderMemberShip(ds, p.ProviderId); //Table[1]
                            lst.Phones = GetProviderPhones(ds, p.ProviderId); //Table[2]
                            lst.Questions = GetProviderQuestions(ds, p.ProviderId);
                //lst.Questions = GetProviderQuestions(p.ProviderId,id);
                            lst.Profiles = GetProviderCategory(ds, p.ProviderId);
                            lst.WelcomeTitle = APIData.WelcomeTitle;
                            lst.Instruction = APIData.Instruction;
                            lst.ListingIntro = "";
                            lst.TermsOfServiceValue = APIData.TermsOfServiceValue;
                            lst.PrivacyPolicyValue = APIData.PrivacyPolicyValue;
                            lst.Email = GetProviderEmails(ds, p.ProviderId);
                            lst.Website = GetProviderWebsites(ds, p.ProviderId);
                            lst.Pictures = GetProviderPhotos(ds, p.ProviderId);
                            lst.PanoramicImages = "";
                            _resultnewtemp.Add(lst);
                        }
                        //_resultnewtemp = TempData.AsEnumerable().Select(p => new APIProviderMorecare
                        //{
                        //    ProviderId = p._provider.ProviderId,
                        //    PartyId = p.PartyId,
                        //    DBAName = p._provider.DBAName,
                        //    CreatedDate = p._provider.CreatedDate,
                        //    ModifiedDate = p._provider.ModifiedDate,
                        //    UntilDate = p._provider.UntilDate,
                        //    FKAName = p._provider.FKAName,
                        //    LAName = p._provider.LAName,
                        //    Addresses = GetProviderAddresses(ds, p._provider.ProviderId), // Table[0]
                        //    Memberships = GetProviderMemberShip(ds, p._provider.ProviderId), //Table[1]
                        //    Phones = GetProviderPhones(ds, p._provider.ProviderId), //Table[2]
                        //    Questions = GetProviderQuestions(ds, p._provider.ProviderId),
                        //    Profiles = GetProviderCategory(ds, p._provider.ProviderId),

                        //    //Addresses = GetProviderAddresses(p._provider.ProviderId, APIData.APIId),
                        //    //Memberships = GetProviderMemberShip(p._provider.ProviderId, APIData.APIId),
                        //    //Phones = GetProviderPhones(p._provider.ProviderId, APIData.APIId),
                        //    //Questions = GetProviderQuestions(p._provider.ProviderId, id),
                        //    //Profiles = GetProviderProviderDefinition(p._provider.ProviderId, APIData.APIId, id, since),

                        //    WelcomeTitle = APIData.WelcomeTitle,
                        //    Instruction = APIData.Instruction,
                        //    //ListingIntro = APIData.ListingIntro,
                        //    ListingIntro = "",
                        //    TermsOfServiceValue = APIData.TermsOfServiceValue,
                        //    PrivacyPolicyValue = APIData.PrivacyPolicyValue,
                        //    Email = GetProviderEmails(ds, p._provider.ProviderId),
                        //    Website = GetProviderWebsites(ds, p._provider.ProviderId),
                        //    Pictures = GetProviderPhotos(ds, p._provider.ProviderId),

                        //    //Email = GetProviderEmails(p._provider.ProviderId),
                        //    //Website = GetProviderWebsites(p._provider.ProviderId),
                        //    //Pictures = GetProviderPhotos(p._provider.ProviderId),
                        //    PanoramicImages = ""
                        //    //,PortalURL = APIData.PortalURL,
                        //    //UploadLogo = Request.RequestUri.GetLeftPart(UriPartial.Authority) + APIData.UploadLogo
                        //    //ProfileDefinitionID = p.ProviderDefinitionID,
                        //    //ProfileDefinitionName = _db.ProfileDefinitions.Where(w => w.ProfileDefinitionId == p.ProviderDefinitionID).Select(w => w.ProfileDefinitionName).FirstOrDefault()
                        //}).ToList();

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



        #region ProviderDetails

        private List<ProviderModel> GetProvider(DataTable dt )
        {
            #region Bind address table field
            List<ProviderModel> lstResult = new List<ProviderModel>();
            if (dt != null && dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    ProviderModel obj = new ProviderModel();
                    #region fill Provider Address table property
                    obj.ProviderId = SafeValue<string>(row["ProviderId"]);
                    obj.DBAName = SafeValue<string>(row["DBAName"]);
                    obj.ModifiedDate = SetModifiedDate(SafeValue<DateTime>(row["ModifiedDate"]));
                    obj.CreatedDate = SafeValue<DateTime>(row["CreatedDate"]);
                    obj.UntilDate = SetModifiedDate(SafeValue<DateTime>(row["UntilDate"]));
                    obj.FKAName = SafeValue<string>(row["FKAName"]);
                    obj.LAName = SafeValue<string>(row["LAName"]);
                    lstResult.Add(obj);
                    #endregion
                }

            }
            #endregion
            return lstResult;
        }

        private int GetPartyId(DataSet ds, string ProviderId)
        {
            int partyId = 0;
            #region Bind provider Phone
            List<string> lstResult = new List<string>();

            if (ds != null && ds.Tables[12] != null && ds.Tables[12].Rows.Count > 0)
            {
                APIProviderPhone obj = new APIProviderPhone();
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[12].Select(condition))
                {
                    partyId = SafeValue<int>(row["PartyID"]);
                }
                 
            }
            #endregion
            return partyId;
        }

        private List<APIProviderAddress> GetProviderAddresses(DataSet ds, string ProviderId)
        {
            #region Bind address table field
            List<APIProviderAddress> lstResult = new List<APIProviderAddress>();
            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow tblProviderAddress in ds.Tables[0].Select(condition))
                {
                    APIProviderAddress obj = new APIProviderAddress();
                    #region fill Provider Address table property
                    //obj.ProviderId = SafeValue<string>(tblProviderAddress["ProviderId"]);
                    obj.Address = SafeValue<string>(tblProviderAddress["Address"]);
                    obj.AddressId = SafeValue<string>(tblProviderAddress["AddressId"]);
                    obj.AddressType = SafeValue<string>(tblProviderAddress["AddressTypeName"]);
                    obj.Attention = SafeValue<string>(tblProviderAddress["Attention"]);
                    obj.City = SafeValue<string>(tblProviderAddress["City"]);
                    obj.State = SafeValue<string>(tblProviderAddress["State"]);
                    obj.PostalCode = SafeValue<string>(tblProviderAddress["PostalCode"]);
                    obj.ModifiedDate = SetModifiedDate(SafeValue<DateTime>(tblProviderAddress["ModifiedDate"]));
                    obj.CreatedDate = SafeValue<DateTime>(tblProviderAddress["CreatedDate"]);
                    obj.UntilDate = SetModifiedDate(SafeValue<DateTime>(tblProviderAddress["UntilDate"]));
                    obj.Latitude = SafeValue<float?>(tblProviderAddress["Latitude"]);
                    obj.Longitude = SafeValue<float?>(tblProviderAddress["Longitude"]);
                    lstResult.Add(obj);
                    #endregion
                }

            }
            #endregion
            return lstResult;
        }

        private List<APIProviderMembershipMoreCare> GetProviderMemberShip(DataSet ds, string ProviderId)
        {
            #region Bind Provider Membership table field
            List<APIProviderMembershipMoreCare> lstResult = new List<APIProviderMembershipMoreCare>();

            if (ds != null && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
            {
                
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow tblProviderMembership in ds.Tables[1].Select(condition))
                {
                    APIProviderMembershipMoreCare obj = new APIProviderMembershipMoreCare();
                    #region fill result set
                    obj.MembershipTypeId = SafeValue<int>(tblProviderMembership["MembershipTypeId"]);
                    obj.MembershipType = SafeValue<string>(tblProviderMembership["MembershipType"]);
                    obj.MembershipNumber = SafeValue<string>(tblProviderMembership["MembershipNumber"]);
                    obj.CreatedDate = SafeValue<DateTime>(tblProviderMembership["CreatedDate"]);
                    obj.ModifiedDate = SetModifiedDate(SafeValue<DateTime>(tblProviderMembership["ModifiedDate"]));
                    obj.UntilDate = SetModifiedDate(SafeValue<DateTime>(tblProviderMembership["UntilDate"]));
                    obj.Issuer = SafeValue<string>(tblProviderMembership["Issuer"]);
                    obj.FullName = SafeValue<string>(tblProviderMembership["FullName"]);
                    obj.Abbreviation = SafeValue<string>(tblProviderMembership["Abbreviation"]);
                    lstResult.Add(obj);
                    #endregion
                }

            }

            #endregion
            return lstResult;
        }

        private List<APIProviderPhone> GetProviderPhones(DataSet ds, string ProviderId)
        {


            #region Bind provider Phone
            List<APIProviderPhone> lstResult = new List<APIProviderPhone>();

            if (ds != null && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
            {
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[2].Select(condition))
                {
                    APIProviderPhone obj = new APIProviderPhone();
                    obj.PhoneId = SafeValue<string>(row["PhoneId"]);
                    obj.PhoneType = SafeValue<string>(row["PhoneTypeName"]);
                    obj.CreatedDate = SafeValue<DateTime>(row["CreatedDate"]);
                    obj.ModifiedDate = SetModifiedDate(SafeValue<DateTime>(row["ModifiedDate"]));
                    obj.UntilDate = SetModifiedDate(SafeValue<DateTime>(row["UntilDate"]));
                    obj.PhoneNumber = SafeValue<string>(row["PhoneNumber"]);
                    obj.Extension = SafeValue<string>(row["Extension"]);
                    lstResult.Add(obj);
                }

            }

            #endregion
            return lstResult;
        }

        #region QuestionAnswer
        private List<APIProviderQuestionsMoreCare> GetProviderQuestions(DataSet ds, string ProviderId)
        {
            #region Bind provider question
            List<APIProviderQuestionsMoreCare> lstResult = new List<APIProviderQuestionsMoreCare>();

            if (ds != null && ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
            {
                
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[3].Select(condition, "QuestionId ASC"))
                {
                    APIProviderQuestionsMoreCare obj = new APIProviderQuestionsMoreCare();
                    obj.QuestionId = SafeValue<int>(row["QuestionId"]);
                    obj.CategoryId = SafeValue<int>(row["ProfileDefinitionId"]);
                    obj.CategoryName = SafeValue<string>(row["ProfileDefinitionName"]);
                    obj.QuestionText = SafeValue<string>(row["QuestionText"]);
                    obj.QuestionType = SafeValue<string>(row["QuestionTypeKey"]);
                    obj.CreatedDate = SafeValue<DateTime>(row["CreatedDate"]);
                    obj.ModifiedDate = SetModifiedDate(SafeValue<DateTime>(row["ModifiedDate"]));
                    obj.Answer = GetProviderAnswer(ds, ProviderId, obj.QuestionId);

                    var _Answers = GetProviderAnswers(ds, ProviderId, obj.QuestionId);
                    obj.Answers = _Answers.Count > 0 ? _Answers : null;

                    lstResult.Add(obj);
                }

            }

            #endregion
            return lstResult;
        }

        private string GetProviderAnswer(DataSet ds, string ProviderId, int QuestionId)
        {
            
            string questionTypeKey = string.Empty;

            if (ds != null && ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0)
            {
                String condition = String.Format("QuestionId = '{0}'", QuestionId);
                foreach (DataRow row in ds.Tables[4].Select(condition))
                {
                    questionTypeKey = SafeValue<string>(row["QuestionTypeKey"]);
                }
            }

            List<string> extractQuestionTypes = new List<string>() { "textfield", "textarea", "email", "date", "terms", "website", "yesno", "rating", "opinionscale", "number" };
            if (extractQuestionTypes.Contains(questionTypeKey, StringComparer.OrdinalIgnoreCase))
            {

                if (ds != null && ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0)
                {
                    String condition = String.Format("ProviderId = '{0}' AND QuestionId = '{1}'", ProviderId, QuestionId);
                    foreach (DataRow row in ds.Tables[5].Select(condition))
                    {
                        switch (questionTypeKey)
                        {
                            case "textfield":
                                return SafeValue<string>(row["PropertyShortText"]);
                            case "textarea":
                                return SafeValue<string>(row["PropertyLongText"]);
                            case "email":
                                return SafeValue<string>(row["PropertyShortText"]);
                            case "date":
                                return SafeValue<string>(row["PropertyDateTime"]);
                            case "terms":
                                return SafeValue<string>(row["PropertyLongText"]);
                            case "website":
                                return SafeValue<string>(row["PropertyShortText"]);
                            case "yesno":
                                if (SafeValue<bool?>(row["PropertyBool"]) != null)
                                {
                                    bool dataValue = SafeValue<bool?>(row["PropertyBool"]) ?? false;
                                    return dataValue ? "True" : "False";
                                }
                                return null;
                            case "rating":
                                return SafeValue<string>(row["PropertyDecimal"]);
                            case "opinionscale":
                            case "number":
                                if (SafeValue<int?>(row["PropertyInt"]) != null)
                                {
                                    int dataValue = SafeValue<int?>(row["PropertyInt"]) ?? 0;
                                    return Convert.ToString(dataValue);
                                }
                                return null;
                            default:
                                break;
                        }
                    }
                }
            }
            return null;
        }
        //public static IList<T> Clone<T>(this IList<T> listToClone) where T : ICloneable
        //{
        //    return listToClone.Select(item => (T)item.Clone()).ToList();
        //}
        private List<APIProviderAnswersMorecare> GetProviderAnswers(DataSet ds, string ProviderId, int QuestionId)
        {
            List<APIProviderAnswersMorecare> lstResult1 = new List<APIProviderAnswersMorecare>();
            string questionTypeKey = string.Empty;
            if (ds != null && ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0)
            {
                String condition = String.Format("QuestionId = '{0}'", QuestionId);
                foreach (DataRow row in ds.Tables[4].Select(condition))
                {
                    questionTypeKey = SafeValue<string>(row["QuestionTypeKey"]);
                }
            }

            List<string> extractQuestionTypes = new List<string>() { "dropdown", "list", "radio" };
            if (extractQuestionTypes.Contains(questionTypeKey, StringComparer.OrdinalIgnoreCase))
            {

                if (ds != null && ds.Tables[6] != null && ds.Tables[6].Rows.Count > 0)
                {
                    String condition = String.Format("ProviderId = '{0}' AND QuestionId = '{1}'", ProviderId, QuestionId);
                    foreach (DataRow row in ds.Tables[6].Select(condition))
                    {
                        APIProviderAnswersMorecare mdl = new APIProviderAnswersMorecare();
                        mdl.AnswerOption = SafeValue<string>(row["ResponseOptionText"]);
                        mdl.AnswerKey = SafeValue<string>(row["SNAP_PropertyValue"]);
                        
                        lstResult1.Add(mdl);
                    }
                }


            }


            return lstResult1;
        }
        #endregion

        private List<Carelike.Models.AdminModel.Profiles> GetProviderCategory(DataSet ds, string ProviderId)
        {

            #region Bind provide category
            List<Carelike.Models.AdminModel.Profiles> profileDefinitions = new List<Carelike.Models.AdminModel.Profiles>();
            if (ds != null && ds.Tables[7] != null && ds.Tables[7].Rows.Count > 0)
            {
                Profiles obj = new Profiles();
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[7].Select(condition))
                {
                    var model = new Profiles
                    {
                        CategoryID = SafeValue<int>(row["CategoryID"]),
                        CategoryName = SafeValue<string>(row["CategoryName"]),
                        ProfileKey = SafeValue<string>(row["ProfileKey"]),
                        ParentCategoryId = SafeValue<int>(row["ParentCategoryId"]),
                        CategoryGroupName = SafeValue<string>(row["CategoryGroupName"]),
                        CategoryDescription = SafeValue<string>(row["CategoryDescription"])
                    };

                    #region Rating
                    if (ds != null && ds.Tables[8] != null && ds.Tables[8].Rows.Count > 0)
                    {

                        var lstRating = new List<Ratings>();
                        String subCondition = String.Format("ProviderId = '{0}' AND ProfileDefinitionId = '{1}'", ProviderId, SafeValue<int>(row["CategoryID"]));
                        foreach (var rItem in ds.Tables[8].Select(subCondition))
                        {
                            var ratingModel = new Ratings
                            {
                                ProfileKey = SafeValue<string>(rItem["ProfileKey"]),
                                ProfileValue = SafeValue<string>(rItem["ProfileValue"])
                            };
                            lstRating.Add(ratingModel);
                        }
                        model.Ratings = lstRating;

                    }
                    profileDefinitions.Add(model);
                    #endregion
                }

            }
            #endregion
            return profileDefinitions;
        }

        private string GetProviderEmails(DataSet ds, string ProviderId)
        {
            string rtnEmail = string.Empty;
            #region Bind provider Phone
            List<string> lstResult = new List<string>();

            if (ds != null && ds.Tables[9] != null && ds.Tables[9].Rows.Count > 0)
            {
                APIProviderPhone obj = new APIProviderPhone();
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[9].Select(condition))
                {
                    lstResult.Add(SafeValue<string>(row["EmailAddress"]));
                }
                if (lstResult.Count() > 0)
                {
                    rtnEmail = string.Join(",", lstResult.Distinct().ToList());
                }
            }
            #endregion
            return rtnEmail;
        }
        private string GetProviderWebsites(DataSet ds, string ProviderId)
        {
            string rtnWebSite = string.Empty;
            #region Bind provider Phone
            List<string> lstResult = new List<string>();

            if (ds != null && ds.Tables[10] != null && ds.Tables[10].Rows.Count > 0)
            {
                APIProviderPhone obj = new APIProviderPhone();
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[10].Select(condition))
                {
                    lstResult.Add(SafeValue<string>(row["SocialMediaLink"]));
                }
                if (lstResult.Count() > 0)
                {
                    rtnWebSite = string.Join(",", lstResult.Distinct().ToList());
                }
            }
            #endregion
            return rtnWebSite;
        }

        private string GetProviderPhotos(DataSet ds, string ProviderId)
        {
            string rtnImages = string.Empty;
            #region Bind provider Phone
            List<string> lstResult = new List<string>();

            if (ds != null && ds.Tables[11] != null && ds.Tables[11].Rows.Count > 0)
            {
                APIProviderPhone obj = new APIProviderPhone();
                String condition = String.Format("ProviderId = '{0}'", ProviderId);
                foreach (DataRow row in ds.Tables[11].Select(condition))
                {
                    lstResult.Add(SafeValue<string>(row["ImagePath"]));
                }
                if (lstResult.Count() > 0)
                {
                    rtnImages = string.Join(",", lstResult.Distinct().ToList());
                }
            }
            #endregion
            return rtnImages;
        }
        #endregion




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
                if (DateTime.TryParseExact(since, "yyyy-MM-dd",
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
                                CreatedDate = ppp.CreatedDate,
                                ModifiedDate = ppp.ModifiedDate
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
                            return propertyDataRow.PropertyDecimal != null ? Convert.ToString(propertyDataRow.PropertyDecimal) : null;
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
        //public HttpResponseMessage Get(string type, string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        //{
        //    try
        //    {
        //        DateTime LastDate;
        //        if (DateTime.TryParseExact(since, "yyyy-MM-dd HH:mm:ss",
        //                      new CultureInfo("en-US"),
        //                      DateTimeStyles.None,
        //                      out LastDate) || string.IsNullOrEmpty(since))
        //        {
        //            CustomerAPI APIData = _db.CustomerAPIs.Where(e => e.APIKey == id && e.IsActive && !e.IsDelete).FirstOrDefault();
        //            if (APIData != null && APIData.FromDate <= DateTime.Now && Convert.ToDateTime(APIData.ToDate ?? (DateTime.Now)).AddDays(1) > DateTime.Now)
        //            {
        //                string APIReponsestr = "";
        //                if (Request.RequestUri.Segments.ToList().Where(e => e == "json").Any())
        //                {
        //                    APIReponsestr = APIJSONResponse(APIData, id, pagesize, pageno, since, providerId);

        //                    return new HttpResponseMessage()
        //                    {
        //                        Content = new StringContent(APIReponsestr, Encoding.UTF8, "application/json")
        //                    };
        //                }
        //                else
        //                {
        //                    APIReponsestr = APIXMLResponse(APIData, id, pagesize, pageno, since, providerId);
        //                    return new HttpResponseMessage()
        //                    {
        //                        Content = new StringContent(APIReponsestr, Encoding.UTF8, "application/xml")
        //                    };
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var st = new StackTrace(ex, true);
        //        // Get the top stack frame
        //        var frame = st.GetFrame(0);
        //        // Get the line number from the stack frame
        //        int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
        //        LogFile.AddException("CareLikeController Dynamic Get", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
        //    }
        //    if (Request.RequestUri.Segments.ToList().Where(e => e == "json").Any())
        //    {
        //        string str = "API Expires";

        //        return new HttpResponseMessage()
        //        {
        //            Content = new StringContent(str, Encoding.UTF8, "application/json")
        //        };
        //    }
        //    else
        //    {
        //        string xmlstr = "API Expires";
        //        return new HttpResponseMessage()
        //        {
        //            Content = new StringContent(xmlstr, Encoding.UTF8, "application/xml")
        //        };
        //    }
        //}

        /// <summary>
        /// APIJSONResponse
        /// </summary>
        /// <param name="APIData">API Basic Detail</param>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <param name="since">Modified DateTime</param>
        /// <returns>String in Json format</returns>
        //public string APIJSONResponse(CustomerAPI APIData, string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        //{
        //    string JSONString = "";
        //    try
        //    {
        //        List<APIDynamicColumn> CustomColumns = (from a in _db.APIDynamicColumns
        //                                                where a.APIId == APIData.APIId && a.IsActive
        //                                                select a
        //                                                            ).ToList();

        //        var ParentObj = CustomColumns.Where(e => (e.Seq % 1) == 0).OrderBy(e => e.Seq).ToList();
        //        string ProviderQuery = "";

        //        foreach (var item in ParentObj)
        //        {
        //            if (item.ColumnType == "List" && string.IsNullOrEmpty(ProviderQuery))
        //            {
        //                ProviderQuery = "('{'+";
        //            }
        //            if (!string.IsNullOrEmpty(ProviderQuery) && item.ColumnType == "Field")
        //            {
        //                ProviderQuery += "'\"" + item.CustomName + "\":\"'+COALESCE(" + item.DBName + ",'')+ '\",'+";
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(ProviderQuery))
        //        {
        //            ProviderQuery += "'') as Provider, Provider_ProviderId as ProviderId ";
        //        }

        //        int start = 1, end = 10;
        //        if (pageno > 0)
        //        {
        //            start = ((pageno - 1) * pagesize) + 1;
        //        }
        //        if (pagesize > 0)
        //        {
        //            end = start + pagesize;
        //        }
        //        DataTable Providerdt = GetProviderDetail(ProviderQuery, id, start, end, since);

        //        List<APIProviderDetail> ProviderList = (from DataRow row in Providerdt.Rows
        //                                                select new APIProviderDetail()
        //                                                {
        //                                                    Provider = row["Provider"].ToString(),
        //                                                    ProviderID = row["ProviderId"].ToString()
        //                                                }).OrderByDescending(e => e.ProfileDefinitionId).ToList();

        //        if (ProviderList.Any() && !string.IsNullOrEmpty(providerId))
        //        {
        //            ProviderList = ProviderList.Where(m => m.ProviderID == providerId).ToList();
        //        }

        //        var ListObjs = ParentObj.Where(e => e.Seq.ToString().Length > 2 && e.ColumnType == "List").ToList();

        //        foreach (var item in ProviderList)
        //        {
        //            foreach (var subitem in ListObjs)
        //            {

        //                switch (subitem.DBName)
        //                {
        //                    #region Addresses
        //                    case "Addresses":
        //                        var PropListAddress = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string AddressSubQuery = "";
        //                        foreach (var prop in PropListAddress)
        //                        {

        //                            if (!string.IsNullOrEmpty(AddressSubQuery))
        //                            {
        //                                AddressSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                            else
        //                            {
        //                                AddressSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                        }
        //                        AddressSubQuery += "'}') as TableData ";
        //                        DataTable AddressesTable = GetAddressDetail(AddressSubQuery, item.ProviderID, APIData.APIId);
        //                        string Addresstr = "";
        //                        foreach (DataRow dataitem in AddressesTable.Rows)
        //                        {
        //                            if (string.IsNullOrEmpty(Addresstr))
        //                            {
        //                                Addresstr = dataitem.ItemArray[0].ToString();
        //                            }
        //                            else
        //                            {
        //                                Addresstr += "," + dataitem.ItemArray[0].ToString();
        //                            }
        //                        }
        //                        item.Provider += "\"" + subitem.CustomName + "\":[" + Addresstr + "],";
        //                        break;
        //                    #endregion
        //                    #region Memberships
        //                    case "Memberships":
        //                        var PropListMembership = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string MemberShipSubQuery = "";
        //                        foreach (var prop in PropListMembership)
        //                        {
        //                            if (!string.IsNullOrEmpty(MemberShipSubQuery))
        //                            {
        //                                MemberShipSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                            else
        //                            {
        //                                MemberShipSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                        }
        //                        MemberShipSubQuery += "'}') as TableData ";
        //                        DataTable MembershipsTable = GetMembershipDetail(MemberShipSubQuery, item.ProviderID, APIData.APIId);
        //                        string Membershipstr = "";
        //                        foreach (DataRow dataitem in MembershipsTable.Rows)
        //                        {
        //                            if (string.IsNullOrEmpty(Membershipstr))
        //                            {
        //                                Membershipstr = dataitem.ItemArray[0].ToString();
        //                            }
        //                            else
        //                            {
        //                                Membershipstr += "," + dataitem.ItemArray[0].ToString();
        //                            }
        //                        }
        //                        item.Provider += "\"" + subitem.CustomName + "\":[" + Membershipstr + "],";
        //                        break;
        //                    #endregion
        //                    #region Phones
        //                    case "Phones":
        //                        var PropListPhone = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string PhoneSubQuery = "";
        //                        foreach (var prop in PropListPhone)
        //                        {
        //                            if (!string.IsNullOrEmpty(PhoneSubQuery))
        //                            {
        //                                PhoneSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                            else
        //                            {
        //                                PhoneSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                        }
        //                        PhoneSubQuery += "'}') as TableData ";
        //                        DataTable PhonesTable = GetPhoneDetail(PhoneSubQuery, item.ProviderID, APIData.APIId);
        //                        string Phonestr = "";
        //                        foreach (DataRow dataitem in PhonesTable.Rows)
        //                        {
        //                            if (string.IsNullOrEmpty(Phonestr))
        //                            {
        //                                Phonestr = dataitem.ItemArray[0].ToString();
        //                            }
        //                            else
        //                            {
        //                                Phonestr += "," + dataitem.ItemArray[0].ToString();
        //                            }
        //                        }
        //                        item.Provider += "\"" + subitem.CustomName + "\":[" + Phonestr + "],";
        //                        break;
        //                    #endregion
        //                    #region Questions
        //                    case "Questions":
        //                        var PropListQuestionans = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        var AnsProp = PropListQuestionans.Where(e => e.ColumnType == "List").FirstOrDefault();
        //                        var PropListAnswers = PropListQuestionans.Where(e => e.Seq > AnsProp.Seq).ToList();
        //                        var PropListQue = PropListQuestionans.Where(e => e.Seq < AnsProp.Seq).ToList();
        //                        string QuestionSubQuery = "";
        //                        foreach (var prop in PropListQue)
        //                        {
        //                            if (!string.IsNullOrEmpty(QuestionSubQuery))
        //                            {
        //                                QuestionSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                            else
        //                            {
        //                                QuestionSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                        }
        //                        QuestionSubQuery += "',') as TableData , Questions_QuestionId  as QuestionId";
        //                        DataTable QuestionsTable = GetQuestionDetail(QuestionSubQuery, item.ProviderID, APIData.APIId);
        //                        string Questionstr = "";
        //                        foreach (DataRow dataitem in QuestionsTable.Rows)
        //                        {

        //                            #region Answers
        //                            string AnswerSubQuery = "";
        //                            foreach (var prop in PropListAnswers)
        //                            {
        //                                if (!string.IsNullOrEmpty(AnswerSubQuery))
        //                                {
        //                                    AnswerSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                                }
        //                                else
        //                                {
        //                                    AnswerSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                                }
        //                            }
        //                            AnswerSubQuery += "'}') as TableData ";
        //                            DataTable AnswersTable = GetAnswerDetail(AnswerSubQuery, item.ProviderID, Convert.ToInt32(dataitem.ItemArray[1].ToString()));
        //                            string Answerstr = "";
        //                            foreach (DataRow dataitemans in AnswersTable.Rows)
        //                            {
        //                                if (string.IsNullOrEmpty(Answerstr))
        //                                {
        //                                    Answerstr = dataitemans.ItemArray[0].ToString();
        //                                }
        //                                else
        //                                {
        //                                    Answerstr += "," + dataitemans.ItemArray[0].ToString();
        //                                }
        //                            }
        //                            #endregion

        //                            if (string.IsNullOrEmpty(Questionstr))
        //                            {
        //                                Questionstr = dataitem.ItemArray[0].ToString() + "\"" + AnsProp.CustomName + "\":[" + Answerstr + "]}";
        //                            }
        //                            else
        //                            {
        //                                Questionstr += "," + dataitem.ItemArray[0].ToString() + "\"" + AnsProp.CustomName + "\":[" + Answerstr + "]}";
        //                            }
        //                        }
        //                        item.Provider += "\"" + subitem.CustomName + "\":[" + Questionstr + "],";
        //                        break;
        //                    #endregion
        //                    #region ProfileDefinitions
        //                    case "ProfileDefinitions":
        //                        var PropListProfileDefinitions = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string ProfileDefinitionSubQuery = "";
        //                        foreach (var prop in PropListProfileDefinitions)
        //                        {
        //                            if (!string.IsNullOrEmpty(ProfileDefinitionSubQuery))
        //                            {
        //                                ProfileDefinitionSubQuery += "', \"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                            else
        //                            {
        //                                ProfileDefinitionSubQuery = "('{'+'\"" + prop.CustomName + "\":\"'+COALESCE(" + prop.DBName + ",'')+ '\"'+";
        //                            }
        //                        }
        //                        ProfileDefinitionSubQuery += "'}') as TableData ";
        //                        DataTable ProfileDefinitionTable = GetProfileDefinitionDetail(ProfileDefinitionSubQuery, item.ProviderID, APIData.APIId, id);
        //                        string ProfileDefinitionstr = "";
        //                        foreach (DataRow dataitem in ProfileDefinitionTable.Rows)
        //                        {
        //                            if (string.IsNullOrEmpty(ProfileDefinitionstr))
        //                            {
        //                                ProfileDefinitionstr = dataitem.ItemArray[0].ToString();
        //                            }
        //                            else
        //                            {
        //                                ProfileDefinitionstr += "," + dataitem.ItemArray[0].ToString();
        //                            }
        //                        }
        //                        item.Provider += "\"" + subitem.CustomName + "\":[" + ProfileDefinitionstr + "],";
        //                        break;
        //                        #endregion
        //                }
        //            }
        //            if (item.Provider.EndsWith(","))
        //            {
        //                item.Provider = item.Provider.Substring(0, item.Provider.Length - 1) + "}";
        //            }
        //        }


        //        var Finalobj = ProviderList.GroupBy(e => e.ProfileDefinitionId).ToList();
        //        string APIReponsestr = "";

        //        foreach (var item in Finalobj)
        //        {
        //            string Name = item.Select(e => e.ProfileDefinitionName).FirstOrDefault();
        //            if (string.IsNullOrEmpty(APIReponsestr))
        //            {
        //                APIReponsestr = "[{";
        //            }
        //            else
        //            {
        //                APIReponsestr += "},{";
        //            }
        //            foreach (var child in ParentObj)
        //            {
        //                if (child.ColumnType != "List")
        //                {

        //                    APIReponsestr += "\"" + child.CustomName + "\":\"" + ((child.DBName == "ProfileDefinitionID") ? item.Key.ToString() : (child.DBName == "ProfileDefinitionName" ? Name : "")) + "\",";
        //                }
        //                else if (child.ColumnType == "List")
        //                {
        //                    APIReponsestr += "\"" + child.CustomName + "\":[" + string.Join(",", item.Select(e => e.Provider).ToList()) + "]";
        //                    break;
        //                }
        //            }

        //        }
        //        if (!string.IsNullOrEmpty(APIReponsestr))
        //        {
        //            APIReponsestr += "}]";
        //        }
        //        JSONString = APIReponsestr;
        //    }
        //    catch (Exception ex)
        //    {
        //        var st = new StackTrace(ex, true);
        //        // Get the top stack frame
        //        var frame = st.GetFrame(0);
        //        // Get the line number from the stack frame
        //        int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
        //        LogFile.AddException("CareLikeController APIJSONResponse", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
        //    }
        //    return JSONString;
        //}

        /// <summary>
        /// APIXMLResponse
        /// </summary>
        /// <param name="APIData">API Basic Detail</param>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <param name="since">Modified DateTime</param>
        /// <returns>String in XML format</returns>
        //public string APIXMLResponse(CustomerAPI APIData, string id, int pagesize = 0, int pageno = 0, string since = "", string providerId = "")
        //{
        //    string XMLString = "";
        //    try
        //    {
        //        List<APIDynamicColumn> CustomColumns = (from a in _db.APIDynamicColumns
        //                                                where a.APIId == APIData.APIId && a.IsActive
        //                                                select a
        //                                                            ).ToList();

        //        var ParentObj = CustomColumns.Where(e => (e.Seq % 1) == 0).OrderBy(e => e.Seq).ToList();
        //        string ProviderQuery = "";

        //        foreach (var item in ParentObj)
        //        {
        //            if (item.ColumnType == "List" && string.IsNullOrEmpty(ProviderQuery))
        //            {
        //                ProviderQuery = "('<ProviderData>'+";
        //            }
        //            if (!string.IsNullOrEmpty(ProviderQuery) && item.ColumnType == "Field")
        //            {
        //                ProviderQuery += "'<" + item.CustomName + ">'+COALESCE(" + item.DBName + ",'')+ '</" + item.CustomName + ">'+";
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(ProviderQuery))
        //        {
        //            ProviderQuery += "'') as Provider, Provider_ProviderId as ProviderId ";
        //        }

        //        int start = 1, end = 10;
        //        if (pageno > 0)
        //        {
        //            start = ((pageno - 1) * pagesize) + 1;
        //        }
        //        if (pagesize > 0)
        //        {
        //            end = start + pagesize;
        //        }
        //        DataTable Providerdt = GetProviderDetail(ProviderQuery, id, start, end, since);

        //        List<APIProviderDetail> ProviderList = (from DataRow row in Providerdt.Rows
        //                                                select new APIProviderDetail()
        //                                                {
        //                                                    Provider = row["Provider"].ToString(),
        //                                                    ProviderID = row["ProviderId"].ToString()
        //                                                }).OrderByDescending(e => e.ProfileDefinitionId).ToList();

        //        if (ProviderList.Any() && !string.IsNullOrEmpty(providerId))
        //        {
        //            ProviderList = ProviderList.Where(m => m.ProviderID == providerId).ToList();
        //        }

        //        var ListObjs = ParentObj.Where(e => e.Seq.ToString().Length > 2 && e.ColumnType == "List").ToList();

        //        foreach (var item in ProviderList)
        //        {
        //            foreach (var subitem in ListObjs)
        //            {
        //                switch (subitem.DBName)
        //                {
        //                    #region Addresses
        //                    case "Addresses":
        //                        var PropListAddress = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string AddressSubQuery = "";
        //                        foreach (var prop in PropListAddress)
        //                        {

        //                            if (!string.IsNullOrEmpty(AddressSubQuery))
        //                            {
        //                                AddressSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                            else
        //                            {
        //                                AddressSubQuery = "('<AddressesData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                        }
        //                        AddressSubQuery += "'</AddressesData>') as TableData ";
        //                        DataTable AddressesTable = GetAddressDetail(AddressSubQuery, item.ProviderID, APIData.APIId);
        //                        string Addresstr = "";
        //                        foreach (DataRow dataitem in AddressesTable.Rows)
        //                        {

        //                            Addresstr += dataitem.ItemArray[0].ToString();

        //                        }
        //                        item.Provider += "<" + subitem.CustomName + ">" + Addresstr + "</" + subitem.CustomName + ">";
        //                        break;
        //                    #endregion
        //                    #region Memberships
        //                    case "Memberships":
        //                        var PropListMembership = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string MemberShipSubQuery = "";
        //                        foreach (var prop in PropListMembership)
        //                        {
        //                            if (!string.IsNullOrEmpty(MemberShipSubQuery))
        //                            {
        //                                MemberShipSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                            else
        //                            {
        //                                MemberShipSubQuery = "('<MembershipsData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                        }
        //                        MemberShipSubQuery += "'</MembershipsData>') as TableData ";
        //                        DataTable MembershipsTable = GetMembershipDetail(MemberShipSubQuery, item.ProviderID, APIData.APIId);
        //                        string Membershipstr = "";
        //                        foreach (DataRow dataitem in MembershipsTable.Rows)
        //                        {

        //                            Membershipstr += dataitem.ItemArray[0].ToString();

        //                        }
        //                        // Regex.Replace(input, @"%+", "%");

        //                        item.Provider += "<" + subitem.CustomName + ">" + Membershipstr + "</" + subitem.CustomName + ">";
        //                        break;
        //                    #endregion
        //                    #region Phones
        //                    case "Phones":
        //                        var PropListPhone = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string PhoneSubQuery = "";
        //                        foreach (var prop in PropListPhone)
        //                        {
        //                            if (!string.IsNullOrEmpty(PhoneSubQuery))
        //                            {
        //                                PhoneSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                            else
        //                            {
        //                                PhoneSubQuery = "('<PhonesData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                        }
        //                        PhoneSubQuery += "'</PhonesData>') as TableData ";
        //                        DataTable PhonesTable = GetPhoneDetail(PhoneSubQuery, item.ProviderID, APIData.APIId);
        //                        string Phonestr = "";
        //                        foreach (DataRow dataitem in PhonesTable.Rows)
        //                        {

        //                            Phonestr += dataitem.ItemArray[0].ToString();

        //                        }
        //                        item.Provider += "<" + subitem.CustomName + ">" + Phonestr + "</" + subitem.CustomName + ">";
        //                        break;
        //                    #endregion
        //                    #region Questions
        //                    case "Questions":
        //                        var PropListQuestionans = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        var AnsProp = PropListQuestionans.Where(e => e.ColumnType == "List").FirstOrDefault();
        //                        var PropListAnswers = PropListQuestionans.Where(e => e.Seq > AnsProp.Seq).ToList();
        //                        var PropListQue = PropListQuestionans.Where(e => e.Seq < AnsProp.Seq).ToList();
        //                        string QuestionSubQuery = "";
        //                        foreach (var prop in PropListQue)
        //                        {
        //                            if (!string.IsNullOrEmpty(QuestionSubQuery))
        //                            {
        //                                QuestionSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                            else
        //                            {
        //                                QuestionSubQuery = "('<QuestionsData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                        }
        //                        QuestionSubQuery += "'') as TableData , Questions_QuestionId  as QuestionId";
        //                        DataTable QuestionsTable = GetQuestionDetail(QuestionSubQuery, item.ProviderID, APIData.APIId);
        //                        string Questionstr = "";
        //                        foreach (DataRow dataitem in QuestionsTable.Rows)
        //                        {

        //                            #region Answers
        //                            string AnswerSubQuery = "";
        //                            foreach (var prop in PropListAnswers)
        //                            {
        //                                if (!string.IsNullOrEmpty(AnswerSubQuery))
        //                                {
        //                                    AnswerSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                                }
        //                                else
        //                                {
        //                                    AnswerSubQuery = "('<AnswersData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                                }
        //                            }
        //                            AnswerSubQuery += "'</AnswersData>') as TableData ";
        //                            DataTable AnswersTable = GetAnswerDetail(AnswerSubQuery, item.ProviderID, Convert.ToInt32(dataitem.ItemArray[1].ToString()));
        //                            string Answerstr = "";
        //                            foreach (DataRow dataitemans in AnswersTable.Rows)
        //                            {

        //                                Answerstr += dataitemans.ItemArray[0].ToString();

        //                            }
        //                            #endregion


        //                            Questionstr += dataitem.ItemArray[0].ToString() + "<" + AnsProp.CustomName + ">" + Answerstr + "</" + AnsProp.CustomName + "></QuestionsData>";

        //                        }
        //                        item.Provider += "<" + subitem.CustomName + ">" + Questionstr + "</" + subitem.CustomName + ">";
        //                        break;
        //                    #endregion
        //                    #region ProfileDefinitions
        //                    case "ProfileDefinitions":
        //                        var PropListProfileDefinitions = CustomColumns.Where(e => Math.Floor(e.Seq) == subitem.Seq && e.DBName != subitem.DBName).ToList();
        //                        string ProfileDefinitionSubQuery = "";
        //                        foreach (var prop in PropListProfileDefinitions)
        //                        {

        //                            if (!string.IsNullOrEmpty(ProfileDefinitionSubQuery))
        //                            {
        //                                ProfileDefinitionSubQuery += "' <" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                            else
        //                            {
        //                                ProfileDefinitionSubQuery = "('<ProfileDefinitionsData>'+'<" + prop.CustomName + ">'+COALESCE(" + prop.DBName + ",'')+ '</" + prop.CustomName + ">'+";
        //                            }
        //                        }
        //                        ProfileDefinitionSubQuery += "'</ProfileDefinitionsData>') as TableData ";
        //                        DataTable ProfileDefinitionTable = GetProfileDefinitionDetail(ProfileDefinitionSubQuery, item.ProviderID, APIData.APIId, id);
        //                        string ProfileDefinitionstr = "";
        //                        foreach (DataRow dataitem in ProfileDefinitionTable.Rows)
        //                        {

        //                            ProfileDefinitionstr += dataitem.ItemArray[0].ToString();

        //                        }
        //                        item.Provider += "<" + subitem.CustomName + ">" + ProfileDefinitionstr + "</" + subitem.CustomName + ">";
        //                        break;
        //                        #endregion
        //                }
        //            }
        //            item.Provider = item.Provider + "</ProviderData>";
        //        }

        //        var Finalobj = ProviderList.GroupBy(e => e.ProfileDefinitionId).ToList();
        //        string APIReponsestr = "";

        //        foreach (var item in Finalobj)
        //        {
        //            string Name = item.Select(e => e.ProfileDefinitionName).FirstOrDefault();
        //            if (string.IsNullOrEmpty(APIReponsestr))
        //            {
        //                APIReponsestr = "<ArrayOfAPIResult><APIResult>";
        //            }
        //            else
        //            {
        //                APIReponsestr += "</APIResult><APIResult>";
        //            }
        //            foreach (var child in ParentObj)
        //            {
        //                if (child.ColumnType != "List")
        //                {

        //                    APIReponsestr += "<" + child.CustomName + ">" + ((child.DBName == "ProfileDefinitionID") ? item.Key.ToString() : (child.DBName == "ProfileDefinitionName" ? Name : "")) + "</" + child.CustomName + ">";
        //                }
        //                else if (child.ColumnType == "List")
        //                {
        //                    APIReponsestr += "<" + child.CustomName + ">" + string.Join("", item.Select(e => e.Provider).ToList()) + "</" + child.CustomName + ">";
        //                    break;
        //                }
        //            }

        //        }
        //        if (!string.IsNullOrEmpty(APIReponsestr))
        //        {
        //            APIReponsestr += "</APIResult></ArrayOfAPIResult>";
        //        }
        //        XMLString = System.Text.RegularExpressions.Regex.Replace(APIReponsestr, "&", "&amp;"); ;

        //    }
        //    catch (Exception ex)
        //    {
        //        var st = new StackTrace(ex, true);
        //        // Get the top stack frame
        //        var frame = st.GetFrame(0);
        //        // Get the line number from the stack frame
        //        int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
        //        LogFile.AddException("CareLikeController APIXMLResponse", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString());
        //    }
        //    //LogFile.PrintXmlOrJsonFile(XMLString, "xml");
        //    return XMLString;
        //}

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

        public T SafeValue<T>(object value, bool IsAllowNull = false)
        {
            if (value == DBNull.Value || value == null)
            {
                if (typeof(T) == typeof(string))
                {
                    if (IsAllowNull)
                    {
                        return default(T);
                    }
                    else
                    {
                        return (T)Convert.ChangeType(string.Empty, typeof(T));
                    }
                }
                else
                {
                    return default(T);
                }
            }
            else if (value == null)
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            //if (typeof(T).IsEnum)
            //{
            //    return (T)Enum.Parse(typeof(T), value.ToString());
            //}
            if (value.GetType() == typeof(StringBuilder))
            {
                value = value.ToString();
            }
            if (value.GetType() == typeof(Guid))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            //else if (value.GetType() == typeof(StringBuilder) && typeof(T) == typeof(string))
            //{
            //    return (T)Convert.ChangeType(value.ToString(), typeof(T));
            //}
            if (value.GetType() == typeof(byte[]))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            if (Nullable.GetUnderlyingType(typeof(T)) != null)
            {
                Type t = Nullable.GetUnderlyingType(typeof(T));
                return (T)Convert.ChangeType(value, t);

            }
            else
            {

                return (T)Convert.ChangeType(value, typeof(T));
            }
        }

        private DateTime? SetModifiedDate(DateTime modifiedDate)
        {
            if (modifiedDate != DateTime.MinValue)
                return modifiedDate;
            return null;
        }
    }
}