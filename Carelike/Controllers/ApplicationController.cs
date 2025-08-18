using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using Carelike.Models;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Carelike.Helper;

namespace Carelike.Controllers
{
    public class ApplicationController : SessionController
    {
        readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();
        readonly ApplicationRepository _appRepo = new ApplicationRepository();
        
        public ActionResult Index()
        { 
            return View();
        }

        #region Get Application List
        /// <summary>
        /// Get Application List
        /// </summary>
        /// <param name="AppId"></param>
        /// <returns></returns>
        public ActionResult Application(int? AppId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (AppId == null || AppId == 0)
                {
                    ApplicationModel model = new ApplicationModel();
                    Session["Logo"] = null;
                    return View(model);
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var appData = _appRepo.GetApplicationById(Convert.ToInt32(AppId));
                    ViewBag.Logo = appData.Logo;
                    Session["Logo"] = appData.Logo;
                    return PartialView("P_Main", appData);
                }
            }
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region Save Application
        /// <summary>
        /// Save Application
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Application(ApplicationModel model)
        {
            try
            {
                bool status = false;
                ViewBag.SelectedRole = "User";
                if (Session["Logo"] != null)
                {
                    model.Logo = Convert.ToString(Session["Logo"]);
                }
                status = _appRepo.SaveApplication(model);
                if (status == true)
                {
                    ViewBag.SuccessMessage = "Application saved successfully. :)";
                    Session["Logo"] = null;
                }
                else
                {
                    ViewBag.ErrorMessage = "Please try again. :(";
                }
                return PartialView("P_List");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Delete
        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="AppId"></param>
        /// <returns></returns>
        public ActionResult Delete(int AppId)
        {
            var data = _appRepo.DeleteApplication(AppId);
            if (data == true)
            {
                ViewBag.SuccessMessage = "Application deleted successfully. :)";
            }
            else
            {
                ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string AppIds)
        {
            var data = _appRepo.DeleteAllApplication(AppIds.TrimEnd(','));
            if (data == true)
            {
                ViewBag.SuccessMessage = "All selected Application are deleted successfully. :)";
            }
            else
            {
                ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }
        #endregion

        #region SetActiveDeactive
        /// <summary>
        /// Set Active Deactive Application
        /// </summary>
        /// <param name="AppId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int AppId)
        {
            var model = _appRepo.SetActiveDeactive(AppId);
            ViewBag.SuccessMessage = "Application " + model + " successfully. :)";
            return PartialView("P_List");
        }
        #endregion

        #region Paging
        /// <summary>
        /// Paging
        /// </summary>
        /// <returns></returns>
        public JsonResult fnPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            var model = _appRepo.GetApplicationsList(searchpara, sortablecol, sortorder).ToList();

            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();

            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[4];

                subaray[0] = _Data[i].AppName;
                if (string.IsNullOrEmpty(_Data[i].Logo))
                    subaray[1] = "<img src='~/images/default.png' style='height: 50px; width: 50px; border: 1px solid #D8D8D8;' />";
                else
                {
                    string logo = _Data[i].Logo.Split('/').Last();
                    subaray[1] = " <img src='" + _Data[i].Logo.Replace(logo, "Thumb_" + logo) + "' alt='Img' style='height: 50px; width: 50px; border: 1px solid #D8D8D8;'/>  ";
                }

                if (_Data[i].IsActive)
                    subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + _Data[i].AppId + "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + _Data[i].AppId + "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[3] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[3] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();removeRequired();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/Application/Application?AppId=" + _Data[i].AppId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[3] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + _Data[i].AppId + "')></a>";

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Username Validation
        /// <summary>
        /// Check username validation
        /// </summary>
        /// <param name="cUserName"></param>
        /// <returns></returns>
        public JsonResult Checkusernamevalidation(string cUserName)
        {
            var flag = false;
            var count = (from m in _db.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Upload File
        /// <summary>
        /// Upload Image
        /// </summary>
        [HttpPost]
        public void Upload()
        {
            for (var i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];
                if (file != null)
                {
                    var txt = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                    var path = Server.MapPath("~/Content/Upload/Application/") + txt;
                    file.SaveAs(path);
                    Session["Logo"] = "/Content/Upload/Application/" + txt;
                    Session["Thumb"] = GetSmallThumb(General.ImagePath() + Session["Logo"], txt);
                }
            }
        }
        #endregion

        #region Small Thumbnail
        /// <summary>
        /// Generate small thumbnail
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private static string GetSmallThumb(string path,string imgName)
        {
            var thumb = "";
            try
            {
                using (var image = Image.FromFile(path))
                using (var newImage = ScaleImage(image))
                {
                    var txt = DateTime.Now.Ticks;
                    thumb = "/Content/Upload/Application/Thumb_" + imgName;
                    var fullPath = General.ImagePath() + thumb;
                    newImage.Save(fullPath, ImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetSmallThumb", ex.Message + " Source: " + ex.Message + " Stack Trace: " + ex.StackTrace);
            }
            return thumb;
        }

        private static Image ScaleImage(Image image, int newHeight = 100, int newWidth = 100)
        {
            var newImage = new Bitmap(newWidth, newHeight);

            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }
        #endregion
    }
}