using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class AdvertiseController : SessionController
    {
        private readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        private readonly APIRepository _apiRepo = new APIRepository();
        private readonly EpicRepository _epicRepo = new EpicRepository();
        private readonly BannerReportRepository _bannerRepo = new BannerReportRepository();

        public ActionResult Advertise(string apiKey = "")
        {
            BannerAd banner = new BannerAd();
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    int? apiId = 0;
                    if (!string.IsNullOrEmpty(apiKey))
                    {
                        var customerAPI = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apiKey);
                        if (customerAPI != null)
                        {
                            apiId = customerAPI.APIId;
                            ViewBag.APIId = apiId;
                            ViewBag.APIKey = apiKey;
                        }
                    }
                    BindTimeZone();
                    BindCategoryType(); // HL-2098 Bind category type
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("AdvertiseController Epic", ex.Message);
            }
            return View(banner);
        }

        #region Upload Banner Images
        /// <summary>
        /// Upload Banner
        /// </summary>
        [HttpPost]
        public JsonResult UploadBannerImages()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    var imageFor = Request.Params["imageFor"].ToString();
                    if (file != null)
                    {
                        if (!Directory.Exists(Server.MapPath("~/Content/Banner/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Content/Banner/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Content/Banner/"), "Banner_" + imageFor + "_" + FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Content/Banner/" + "Banner_" + imageFor + "_" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveBanner()
        {
            //Request.Form["FirstPageBannerName"].ToString()
            //Request.Files["FirstPageBanner"]
            var file = Request.Files["FirstPageBanner"];
            string ImagePath = "";
            var fileSecond = Request.Files["SecondPageBanner"];
            string ImagePathSecond = "";
            if (file != null)
            {
                if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/Banner/")))
                {
                    Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/Banner/"));
                }
                string FileSubPart = DateTime.Now.Ticks.ToString();
                var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/Banner/"), "PortalBanner_" + FileSubPart + Path.GetExtension(file.FileName));
                file.SaveAs(path);
                ImagePath = "/Upload/PatientPortal/Banner/" + "PortalBanner_" + FileSubPart + Path.GetExtension(file.FileName);

            }
            if (fileSecond != null)
            {
                if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/Banner/")))
                {
                    Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/Banner/"));
                }
                string FileSubPart = DateTime.Now.Ticks.ToString();
                var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/Banner/"), "PortalBanner_" + FileSubPart + Path.GetExtension(fileSecond.FileName));
                fileSecond.SaveAs(path);
                ImagePathSecond = "/Upload/PatientPortal/Banner/" + "PortalBanner_" + FileSubPart + Path.GetExtension(fileSecond.FileName);

            }
            var dt = DateTime.ParseExact(Request.Form["ExpiryDate"].ToString(), "MM/dd/yyyy HH:mm", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);
            var sdt = DateTime.ParseExact(Request.Form["StartDate"].ToString(), "MM/dd/yyyy HH:mm", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);

            BannerAd bannerAd = new BannerAd()
            {
                APIId = Convert.ToInt32(Request.Form["APIId"].ToString()),
                ExpiryDate = dt,
                StartDate = sdt,
                FirstPageBanner = !string.IsNullOrEmpty(ImagePath) ? Request.Url.AbsoluteUri.Replace(Request.Url.AbsolutePath, "") + ImagePath : Request.Form["FirstPageBannerUrlstr"].ToString(),
                FirstPageBannerName = Request.Form["FirstPageBannerName"].ToString(),
                FirstPageBannerURL = Request.Form["FirstPageBannerURL"].ToString(),
                IsActive = true,
                SecondPageBanner = !string.IsNullOrEmpty(ImagePathSecond) ? Request.Url.AbsoluteUri.Replace(Request.Url.AbsolutePath, "") + ImagePathSecond : Request.Form["SecondPageBannerUrlstr"].ToString(),
                SecondPageBannerName = Request.Form["SecondPageBannerName"].ToString(),
                SecondPageBannerURL = Request.Form["SecondPageBannerURL"].ToString(),
                Type = Request.Form["Type"].ToString(),
                Name = Request.Form["BannerName"].ToString(),
                TimeZone = Request.Form["TimeZone"].ToString(),
                Id = Convert.ToInt32(Request.Form["BannerId"].ToString())
            };
            bannerAd.FirstPageBanner = bannerAd.FirstPageBanner.Contains("notavailable") ? "" : bannerAd.FirstPageBanner;
            bannerAd.SecondPageBanner = bannerAd.SecondPageBanner.Contains("notavailable") ? "" : bannerAd.SecondPageBanner;
            int Id = _bannerRepo.SaveBanner(bannerAd);
            _bannerRepo.SaveBannerState(Convert.ToString(Request.Form["StateList"]), Id);
            _bannerRepo.SaveBannerCategory(Convert.ToString(Request.Form["CategoryList"]), Id); // HL-2098 save banner category 
            return Json(new { });
        }

        public JsonResult FnPagingBanr()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            int APIId = Convert.ToInt32(Request.Params["APIId"]);
            var count = "0";
            var model = _cdb.BannerAds.Where(e => e.APIId == APIId).ToList();
            model = model.OrderBy(e=> e.Name).ThenByDescending (e=> e.StartDate).ToList(); // HL-2098 add default order for Name and StartDate 
            count = model.Count().ToString();
            model = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();

            //if (!string.IsNullOrEmpty(searchpara))
            //{
            //    model = model.Where(e => e.Name.ToLower().Contains(searchpara.ToLower()) || e.Description.ToLower().Contains(searchpara.ToLower())).ToList();
            //}

            switch (sortorder)
            {
                case "asc":
                    switch (sortablecol)
                    {
                        case "0":
                            model = model.OrderBy(e => e.Name).ToList();
                            break;
                        case "1":
                            model = model.OrderBy(e => e.StartDate).ToList();
                            break;
                        case "2":
                            model = model.OrderBy(e => e.ExpiryDate).ToList(); // HL-2098 Ordering by ExpiryDate, which was previously timezone
                            break;
                       
                    }
                    break;

                case "desc":
                    switch (sortablecol)
                    {
                        case "0":
                            model = model.OrderByDescending(e => e.Name).ToList();
                            break;
                        case "1":
                            model = model.OrderByDescending(e => e.StartDate).ToList();
                            break;
                        case "2":
                            model = model.OrderByDescending(e => e.ExpiryDate).ToList(); // HL-2098 Ordering by ExpiryDate, which was previously timezone
                            break;
                    }
                    break;
            }


            var data = model.ToList();
            var BannerClick = _cdb.BannerClickCounts.ToList();

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                // HL-2098 Array size increased from 6 to 7 to accommodate additional data
                var subaray = new string[7];
                //subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].APIId + "' name='chk_" + data[i].APIId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[0] = data[i].Name;
                subaray[1] = data[i].StartDate != null ? Convert.ToDateTime(data[i].StartDate).ToString("MM/dd/yyyy") : "";
                subaray[2] = data[i].ExpiryDate != null ? Convert.ToDateTime(data[i].ExpiryDate).ToString("MM/dd/yyyy") : "";
                subaray[3] = data[i].TimeZone;
                subaray[4] = "<a href='javascript:void(0);' onclick=BannerClick('" + data[i].Id +
                             "') class='btn ink-reaction btn-raised btn-sm btn-info'>" + BannerClick.Where(e => e.BannerAdsId == data[i].Id).Count() + "</a>";
                if (data[i].IsActive)
                {
                    subaray[5] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].Id +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                }
                else
                {
                    subaray[5] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].Id +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                }

                subaray[6] = "<a href='javascript:void(0);' onclick=EditBanner('" + data[i].Id +
                             "') class='btn ink-reaction btn-raised btn-sm btn-success'><i class=\"fa fa-edit\"></i></a>";
                subaray[6] += "&nbsp; | &nbsp; <a href='javascript:void(0);' onclick=DeleteBanner('" + data[i].Id +
                             "') class='btn ink-reaction btn-raised btn-sm btn-success'><i class=\"fa fa-trash\"></i></a>";
                // HL-2098 Ends 

                //if (data[i].IsActive)
                //{
                //    subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].APIId +
                //                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                //}
                //else
                //{
                //    subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].APIId +
                //                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                //}

                //subaray[4] = "";
                //if (ViewBag.RightEdit == "True")
                //{
                //    subaray[4] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/APIGenerator/Index?apiId=" + data[i].APIId + "' title='Edit'></a>";
                //}

                //if (ViewBag.RightDelete == "True")
                //{
                //    subaray[4] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteAPI('" + data[i].APIId + "')></a>";
                //}

                strarr[i] = subaray;
            }

            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);

        }

        public JsonResult FnPagingBanrcount()
        {
            int Id = Convert.ToInt32(Request.Params["Id"]); //APIKey
            string SearchFilter = Convert.ToString(Request.Params["sSearch"]);
            string SortColumn = Request.Params["iSortCol_0"] != null ? Convert.ToString(Request.Params["iSortCol_0"]) : null;
            string SortOrder = Request.Params["sSortDir_0"] != null ? Convert.ToString(Request.Params["sSortDir_0"]) : null;
            int SkipRows = Convert.ToInt16(Convert.ToString(Request.Params["iDisplayStart"]));
            int PerPage = Convert.ToInt16(Convert.ToString(Request.Params["iDisplayLength"]));
            string TotalRecord = "0";

            var model = _bannerRepo.GetBannerListByBannerId(SearchFilter, SortColumn ?? "0", SortOrder ?? "desc", SkipRows, PerPage, Id).ToList();

            string[][] strarr = new string[model.Count()][];
            for (var i = 0; i < model.Count(); i++)
            {
                TotalRecord = Convert.ToString(model[i].TotalRecord);
                string[] subaray = new string[5];
                subaray[0] = Convert.ToString(Convert.ToDateTime(model[i].ClickDate).ToShortDateString());
                subaray[1] = model[i].BannerName;
                subaray[2] = Convert.ToString(model[i].BannerId);

                if (!string.IsNullOrEmpty(model[i].BannerName))
                {
                    if (model[i].BannerName == "FirstVirtualEducationBanner")
                    {
                        subaray[3] = "<a  rel='prettyPhoto'><img src='" + model[i].FirstPageBanner + "' width='40' height='30' onclick=\"fnOpenImg('" + model[i].FirstPageBanner + "')\" alt=''/></a>";
                    }
                    else //SecondBanner
                    {
                        subaray[3] = "<a  rel='prettyPhoto'><img src='" + model[i].SecondPageBanner + "' width='40' height='30' onclick=\"fnOpenImg('" + model[i].FirstPageBanner + "')\" alt=''/></a>";
                    }
                }

                subaray[4] = "<a href='javascript:void(0);' onclick=GetBannerClickDetails('" + model[i].APIId + "','" + Convert.ToDateTime(model[i].ClickDate).ToShortDateString() + "','" + model[i].BannerName + "')>" + Convert.ToString(model[i].ClickCount) + "</a>";

                strarr[i] = subaray;
            }

            return Json(new { recordsTotal = TotalRecord, recordsFiltered = TotalRecord, iTotalRecords = TotalRecord, iTotalDisplayRecords = TotalRecord, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBannerById(int Id)
        {
            var data = _cdb.BannerAds.Find(Id);
            string ExpiryDatestr = data.ExpiryDate != null ? data.ExpiryDate.ToString("MM/dd/yyyy HH:mm") : "";
            string StartDateStr = data.StartDate != null ? data.StartDate.Value.ToString("MM/dd/yyyy HH:mm") : "";
            return Json(new { data, ExpiryDatestr, StartDateStr }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStateList(int? Id = 0)
        {
            var selected = _cdb.BannerStateMappings.Where(e => e.BannerId == Id).Select(e => e.State).Distinct().ToList();
            return Json(new
            {
                StateList = _cdb.StateCityInfoes.Select(e => e.State).Distinct(),
                SelectedState = selected
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetActiveDeactive(int Id)
        {
            string isActiveMsg = "";
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _cdb.BannerAds.Find(Id);
                if (data != null)
                {
                    isActiveMsg = (data.IsActive ? "deactivated" : "activated");
                    if (data.IsActive)
                    {
                        data.IsActive = false;
                        _cdb.Entry(data).CurrentValues.SetValues(data);
                    }
                    else
                    {
                        data.IsActive = true;
                        _cdb.Entry(data).CurrentValues.SetValues(data);
                    }
                    _cdb.SaveChanges();
                }
            }

            return Json(new { isActiveMsg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteBanner(int Id)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _cdb.BannerAds.Find(Id);
                if (data != null)
                {
                    _cdb.BannerAds.Remove(data);
                    _cdb.SaveChanges();
                }
            }
            return Json(new { msg = "true" }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        public void BindTimeZone()
        {
            List<SelectListItem> timeZone = new List<SelectListItem>();
            timeZone.Add(new SelectListItem() { Text = "Hawaii Standard Time", Value = "Hawaii Standard Time" });
            timeZone.Add(new SelectListItem() { Text = "Hawaii-Aleutian Daylight Time", Value = "Hawaii-Aleutian Daylight Time" });
            timeZone.Add(new SelectListItem() { Text = "Alaska Daylight Time", Value = "Alaska Daylight Time" });
            timeZone.Add(new SelectListItem() { Text = "Pacific Daylight Time", Value = "Pacific Daylight Time" });
            timeZone.Add(new SelectListItem() { Text = "Mountain Standard Time", Value = "Mountain Standard Time" });
            timeZone.Add(new SelectListItem() { Text = "Mountain Daylight Time", Value = "Mountain Daylight Time" });
            timeZone.Add(new SelectListItem() { Text = "Central Daylight Time", Value = "Central Daylight Time" });
            timeZone.Add(new SelectListItem() { Text = "Eastern Daylight Time", Value = "Eastern Daylight Time" });
            //var fontData = TimeZoneInfo.GetSystemTimeZones().Select(e => new SelectListItem { Text = e.Id, Value = e.Id }).ToList();

            ViewBag.TimeZoneList = timeZone;

        }

        // HL-2098 Bind category type binding and 
        public class Category
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
        public void BindCategoryType()
        {

            List<SelectListItem> categoryType = new List<SelectListItem>();
            categoryType.Add(new SelectListItem() { Text = "ALZ", Value = "ALZ" });
            categoryType.Add(new SelectListItem() { Text = "AARP", Value = "AARP" });
            ViewBag.categoryTypeList = categoryType;
        }
        public JsonResult GetAARPCategoriesForBanner(int? Id = 0, string Type = "")
        {
            List<Category> categoryList = new List<Category>();
            List<string> selectedCategories = new List<string>();           
            string connectionString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();                    
                    using (SqlCommand cmd = new SqlCommand("GetAARPCategoriesForBanner", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;                      
                        cmd.Parameters.AddWithValue("@Id", Id ?? 0);
                        cmd.Parameters.AddWithValue("@Type", Type ?? "");
                       
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Category category = new Category
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Name = reader["CategoryName"].ToString()
                                };
                                categoryList.Add(category);
                            }
                        }
                    }

                    // fetch selected categories 
                    using (SqlCommand selectedCmd = new SqlCommand("GetSelectedCategoriesByType", conn))
                    {
                        selectedCmd.CommandType = CommandType.StoredProcedure;
                        selectedCmd.Parameters.AddWithValue("@BannerId", Id ?? 0);
                        selectedCmd.Parameters.AddWithValue("@Type", Type ?? "");

                        using (SqlDataReader reader = selectedCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                selectedCategories.Add(reader["CategoryId"].ToString());
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    
                }
            }

            // Return the list of categories and selected categories as JSON
            return Json(new
            {
                CategoryList = categoryList.Distinct(),
                SelectedCategories = selectedCategories.Distinct()
            }, JsonRequestBehavior.AllowGet);
        }

        // HL-2098 Ends 
    }
}
