using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Carelike.Helper;

namespace Carelike.Controllers
{
    public class UserMasterController : SessionController
    {
        readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();
        readonly CareLikeDbEntities _dbCare = new CareLikeDbEntities();
        readonly UserRepository _userRepo = new UserRepository();

        /// <summary>
        /// Get Users
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public ActionResult UserMaster(int? UserId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (UserId == null || UserId == 0)
                {
                    ViewBag.Edit = "";
                    UserModel model = new UserModel();
                    using (var u = new UserRepository())
                    {
                        model.ApplicationList = u.ApplicationList();
                        model.StateList = u.StateList();
                        return View(model);
                    }
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var userData = _userRepo.GetUserById(Convert.ToInt32(UserId));
                    ViewBag.Logo = userData.Logo;
                    Session["Logo"] = userData.Logo;
                    return PartialView("P_Main", userData);
                }
            }
            return RedirectToAction("Login", "Login");
        }

        /// <summary>
        /// Save Users
        /// </summary>
        /// <param name="users"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult UserMaster(UserModel users)
        {
            bool status = false;
            ViewBag.SelectedRole = "User";
            if (Session["Logo"] != null)
            {
                users.Logo = Convert.ToString(Session["Logo"]);
            }
            status = _userRepo.SaveUser(users);
            if (status == true)
            {
                ViewBag.SuccessMessage = "User saved successfully. :)";
            }
            else
            {
                ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }

        /// <summary>
        /// Delete User
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public ActionResult Delete(int UserId)
        {
            var data = _userRepo.DeleteUser(UserId);
            if (data == true)
            {
                ViewBag.SuccessMessage = "User deleted successfully. :)";
            }
            else
            {
                ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }

        /// <summary>
        /// Delete All User
        /// </summary>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public ActionResult DeleteAll(string userIds)
        {
            var data = _userRepo.DeleteAllUser(userIds.TrimEnd(','));
            if (data == true)
            {
                ViewBag.SuccessMessage = "All selected users deleted successfully. :)";
            }
            else
            {
                ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }

        #region SetActiveDeactive
        /// <summary>
        /// Set Active Deactive User
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int UserId)
        {
            var model = _userRepo.SetActiveDeactive(UserId);
            ViewBag.SuccessMessage = "User " + model + " successfully. :)";
            return PartialView("P_List");
        }
        #endregion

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

            var model = _userRepo.GetUsersList(searchpara, sortablecol, sortorder).ToList();

            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();

            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[6];

                subaray[0] = _Data[i].Firstname + " " + _Data[i].Lastname;
                subaray[1] = _Data[i].Email;
                subaray[2] = "<a href='javascript:void(0);' data-toggle='modal' data-target='#ApplicationModal' onclick=SetUserId('" + _Data[i].ClientId + "') class='btn ink-reaction btn-raised btn-sm btn-success'>Application</a>";
                subaray[3] = "<a href='javascript:void(0);' data-toggle='modal' data-target='#StateModal' onclick=MapStates('" + _Data[i].ClientId + "') class='btn ink-reaction btn-raised btn-sm btn-success'>States</a>";
                if (_Data[i].IsActive)
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + _Data[i].ClientId + "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + _Data[i].ClientId + "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[5] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[5] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/UserMaster/UserMaster?userId=" + _Data[i].ClientId + "' title='Edit'></a>";

                subaray[5] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + _Data[i].ClientId + "')></a>";

                if (_Data[i].IsActive)
                {
                    //subaray[4] += "   <a href='javascript:void(0);' data-toggle='modal' data-target='#DirectLoginModal' class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-sign-in'   title='DirectLogin' onclick=DirectLogin('" + _Data[i].ClientId + "')></a>";
                    //subaray[4] += "   <a href='javascript:void(0);' data-toggle='modal' data-target='#DirectLoginModal' class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-sign-in'   title='DirectLogin' onclick=DirectLogin('" + _Data[i].ClientId + "')></a>";
                    subaray[5] += "  <a href='/Login/DirectLogin?username=" + _Data[i].Username + "&password=" + _Data[i].Password + "' title='Login' class='btn ink-reaction btn-floating-action btn-sm btn-info fa fa-sign-in'></a>";
                }

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Check username validation
        /// </summary>
        /// <param name="cUserName"></param>
        /// <returns></returns>
        public JsonResult Checkusernamevalidation(string cUserName)
        {
            var flag = false;
            //var count = (from m in _db.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            int count = 0;
            count += (from m in _dbCare.Customers where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _db.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _db.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Check Email Exist
        /// </summary>
        /// <param name="email"></param>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public JsonResult CheckEmailExist(string email, string clientId)
        {
            var flag = false;
            if (!String.IsNullOrEmpty(clientId))
            {
                int clnId = Convert.ToInt32(clientId);
                var count = (from m in _db.Tbl_Client where m.Email == email && m.ClientId != clnId && m.IsDeleted == false select new { m.Email }).ToList().Count;
                if (count > 0)
                    flag = true;
            }
            else
            {
                var count = (from m in _db.Tbl_Client where m.Email == email && m.IsDeleted == false select new { m.Email }).ToList().Count;
                if (count > 0)
                    flag = true;
            }
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// User App Mapping
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="appidlist"></param>
        /// <returns></returns>
        public JsonResult User_AppMapping(string userId, string appidlist)
        {
            bool flag = false;
            try
            {
                using (_userRepo)
                {
                    flag = _userRepo.User_AppMapping(userId, appidlist);
                    //if (!string.IsNullOrEmpty(appidlist))
                    //{
                    //flag = _userRepo.User_AppMapping(UserId: userId, appidlist: appidlist.Trim(','));
                    //}
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UserMaster User_AppMapping", ex.Message);
                flag = false;
            }
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fill User Appdata
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public ActionResult FillUserAppdata(int UserId)
        {
            UserModel model = new UserModel();
            if (UserId != 0)
            {
                using (var u = new UserRepository())
                {
                    model.ApplicationList = u.GetApplicationListByUserId(UserId);
                }
            }
            return PartialView("_UserApp", model);
        }

        /// <summary>
        /// Create url for Direct Login
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public ActionResult DirectLogin(int UserId)
        {
            UserModel model = new UserModel();
            if (UserId != 0)
            {
                using (var u = new UserRepository())
                {
                    model.LstDirectLogins = u.DirectLogin(UserId);
                }
            }
            return PartialView("_DirectLogin", model);
        }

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
                    var txt = DateTime.Now.Ticks;
                    var path = Server.MapPath("~/Content/Upload/Logo/") + txt + Path.GetExtension(file.FileName);
                    file.SaveAs(path);
                    Session["Logo"] = "/Content/Upload/Logo/" + txt + Path.GetExtension(file.FileName);
                    Session["Thumb"] = GetSmallThumb(General.ImagePath() + Session["Logo"]);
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
        private static string GetSmallThumb(string path)
        {
            var thumb = "";
            try
            {
                using (var image = Image.FromFile(path))
                using (var newImage = ScaleImage(image))
                {
                    thumb = "/Content/Upload/CharityLogo/Thumb/Thumb_" + Guid.NewGuid() + ".jpg";
                    var fullPath = General.ImagePath() + thumb;
                    newImage.Save(fullPath, ImageFormat.Jpeg);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetSmallThumb", ex.Message + " Source: " + ex.Message + " Stack Trace: " + ex.StackTrace);
            }
            return thumb;
        }

        /// <summary>
        /// ScaleImage
        /// </summary>
        /// <param name="image"></param>
        /// <param name="newHeight"></param>
        /// <param name="newWidth"></param>
        /// <returns></returns>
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

        public ActionResult FillUserStateData(int UserId)
        {
            UserModel model = new UserModel();
            if (UserId != 0)
            {
                using (var u = new UserRepository())
                {
                    model.StateList = u.GetStateListByUserId(UserId);
                }
            }
            return PartialView("_UserState", model);
        }

        public JsonResult User_StateMapping(string userId, string statelist)
        {
            bool flag = false;
            try
            {
                using (_userRepo)
                {
                    flag = _userRepo.User_StateMapping(userId, statelist);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UserMaster User_AppMapping", ex.Message);
                flag = false;
            }
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
    }
}