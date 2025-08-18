using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class ReadApiController : Controller
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly ReadApiRepository _repo = new ReadApiRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        // GET: ReadApi
        public ActionResult ReadApi()
        {
            Session["WhitelistImage"] = "";
            ViewBag.Name = null;
            ViewBag.StateList = _uploadRepo.GetRegionDefinition();
            return View();
        }

        public ActionResult Search(string searchType, string searchText, string searchState)
        {
            var searchData = new SearchPartyModel
            {
                SearchType = !string.IsNullOrEmpty(searchType) ? searchType : "",
                SearchText = !string.IsNullOrEmpty(searchText) ? searchText : "",
                SearchState = !string.IsNullOrEmpty(searchState) ? searchState : ""
            };
            var searchedList = _repo.GetSearchedList(searchData);
            return PartialView("P_PartyList", searchedList);
        }
    }
}