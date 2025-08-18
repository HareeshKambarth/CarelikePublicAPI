using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class CategoryFillrateController : Controller
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        // GET: CategoryFillrate
        public ActionResult Index(int apiId = 0)
        {
            ViewBag.APIID = apiId;
            var result = (from s in _db.APICategories
                          join ca in _db.CustomerAPIs on s.APIId equals ca.APIId
                          join ccm in _db.CustomerCategoryMappings on new { ca.CustomerId, s.ProfileDefinitionId } equals new { ccm.CustomerId, ccm.ProfileDefinitionId }
                          join pd in _db.ProfileDefinitions on s.ProfileDefinitionId equals pd.ProfileDefinitionId
                          where s.APIId == apiId && s.IsActive
                          orderby s.SrNo
                          select new { s.ProfileDefinitionId, pd.ProfileDefinitionName }).ToList();
            ViewBag.CateogryList = result.Select(e => new SelectListItem { Value = e.ProfileDefinitionId.ToString(CultureInfo.InvariantCulture), Text = e.ProfileDefinitionName }).ToList();
            return View();
        }

        public JsonResult GetCategoryData(int apiId, string ProfileDefinitoinIdstr)
        {
            OverAllFillRate _rateResult = new OverAllFillRate();


            try
            {
                List<int> ProfileDefinitoinId = ProfileDefinitoinIdstr.Split(',').Select(Int32.Parse).ToList();
                string _query = "	select [Category],QuestionId,QuestionText,  [ResponseCount],[TotalActiveProvidersByCategory],APIId, ProfileDefinitionId from  " +
                                    " (Select a.ProfileDefinitionName as [Category], b.QuestionId, b.QuestionText,  " +
                                    " (Select count(*) from ProviderProfile pp " +
                                    " Inner Join ProviderProfileProperty ppp ON pp.ProviderProfileId = ppp.ProviderProfileId " +
                                    " Inner Join Provider p ON pp.ProviderId = p.ProviderId " +
                                    " Where p.UntilDate is null and pp.UntilDate is null AND ppp.QuestionId = b.QuestionId) as [ResponseCount], " +
                                     " " +
                                    " (Select  Count(*) AS [TotalActiveProvidersByCategory] From Provider a1 " +
                                    " Inner Join ProviderProfile b1 ON a1.ProviderId = b1.ProviderId " +
                                    " Inner Join ProfileDefinition c1 ON b1.ProfileDefinitionId = c1.ProfileDefinitionId " +
                                    " Where a1.UntilDate is null AND b1.UntilDate is null and c1.ProfileDefinitionId = a.ProfileDefinitionId) as [TotalActiveProvidersByCategory] " +
                                     " " +
                                    " , q.APIId, a.ProfileDefinitionId " +
                                    " From ProfileDefinition a " +
                                    " Inner Join Question b ON a.ProfileDefinitionId = b.ProfileDefinitionId " +
                                    " join APIQuestionMapping q on b.QuestionId = q.QuestionId " +
                                    " WHERE a.IsCategory = 1 and b.Active = 1 " +
                                     " ) as tbl where APIId = " + apiId + "   order by Category, QuestionId";
               
                _rateResult.Categories = (from DataRow row in (ExportFile.RetriveDataTable(_query)).Rows

                                          select new CategoryFillRateModel
                                          {
                                              Category = row["Category"].ToString(),
                                              QuestionText = row["QuestionText"].ToString(),
                                              ResponseCount = Convert.ToInt32(row["ResponseCount"].ToString()),
                                              TotalCount = Convert.ToInt32(row["TotalActiveProvidersByCategory"].ToString()),
                                              FillRate = Convert.ToDouble(100 * Convert.ToDouble(row["ResponseCount"].ToString()) / Convert.ToDouble((row["TotalActiveProvidersByCategory"].ToString()))),
                                              CategoryId = Convert.ToInt32(row["ProfileDefinitionId"].ToString())
                                          }).ToList();

                _rateResult.AvgFillRates = _rateResult.Categories.GroupBy(e => e.CategoryId)
                    .Select(a => new CatFillRate
                    {
                        CategoryId = a.First().CategoryId,
                        FillRate = a.Sum(c => c.FillRate) / a.Count()
                    }).ToList();

                var TotalFillRate = _rateResult.Categories.Sum(e => e.FillRate);
                _rateResult.TotalFilRate = _rateResult.Categories.Count > 0 ? TotalFillRate / _rateResult.Categories.Count : 0;
                _rateResult.Categories = _rateResult.Categories.Where(e => ProfileDefinitoinId.Any(y => y == e.CategoryId)).ToList();

            }
            catch (Exception ex) {
                LogFile.AddException("CategoryFillrate GetCategoryData", ex.Message);
                _rateResult = new OverAllFillRate(); 
            }
            return Json(_rateResult, JsonRequestBehavior.AllowGet);
        }
    }
}