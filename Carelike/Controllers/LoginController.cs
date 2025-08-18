using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models;
using Microsoft.AspNet.Identity;

namespace Carelike.Controllers
{
    public class LoginController : Controller
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Login
        /// <summary>
        /// Login
        /// </summary>
        /// <returns> Login View</returns>
        public ActionResult Login()
        {
            var userId = CheckForCookieUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                var status = CheckValidUserId(Convert.ToInt32(userId));
                if (status)
                    return RedirectToAction("Dashboard", "Dashboard");
            }
            return View();
        }

        /// <summary>
        /// Login Post Method
        /// </summary>
        /// <param name="username">username</param>
        /// <param name="password">password</param>
        /// <param name="hdnRememberMe">Remember Me</param>
        /// <returns>Redirect to Appropriate Page</returns>
        [HttpPost]
        public ActionResult Login(string username, string password, string hdnRememberMe)
        {
            var userId = CheckValidUser(username, password);
            if (userId != 0)
            {
                RemoveRememberMeCookie();
                if (hdnRememberMe == "true")
                    if (string.IsNullOrEmpty(CheckForCookieUserId()))
                        CreateRememberMeCookie(userId);
                LogIp();
                return RedirectToAction("Dashboard", "Dashboard");
            }
            ViewBag.ErrorMessage = "Please enter valid Username and Password. :(";
            return View("Login");
        }

        /// <summary>
        /// CheckValidUser
        /// </summary>
        /// <param name="username">username</param>
        /// <param name="password">password</param>
        /// <returns>userId</returns>
        public int CheckValidUser(string username, string password)
        {
            var userId = 0;
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    var userList = (from u in db.Tbl_AdminPanelUserMaster
                                    join r in db.Tbl_RoleMaster on u.RoleId equals r.RoleId 
                                    where u.Username == username && u.IsActive && u.IsDeleted == false
                                    select new { u.CreatedBy, u.Name, u.UserId, u.Username, u.RoleId, r.RoleName, u.ImagePath, u.CustomerId, u.PasswordHash }).FirstOrDefault();

                    //var PasswordHash = db.Database.SqlQuery<string>("SELECT PasswordHash FROM Tbl_AdminPanelUserMaster WHERE UserId = @p0", userList.UserId).FirstOrDefault();
                    var hasher = new PasswordHasher();
                    var result = hasher.VerifyHashedPassword(userList.PasswordHash, password);
                    if (result == PasswordVerificationResult.Success)
                    //if (userList !=null)
                    {
                        Session["RoleId"] = userList.RoleId;
                        Session["UserId"] = userList.UserId;
                        userId = userList.UserId;
                        Session["UserName"] = userList.Username;
                        Session["Name"] = userList.Name;
                        Session["Role"] = userList.RoleName;
                        Session["Image"] = !string.IsNullOrEmpty(userList.ImagePath) ? userList.ImagePath : "..\\Content\\images\\avatar.jpg";
                        Session["CustomerID"] = userList.CustomerId;
                        if (userList.RoleId == (int)UserRole.Healthlink)
                        {
                            Session["AppLogo"] = "..\\Content\\carelike\\images\\healthlink-logo.png";
                        }
                        else if (userList.RoleId == (int)UserRole.MsSociety)
                        {
                            Session["AppLogo"] = "..\\Content\\carelike\\images\\ms-logo.png";
                        }
                        else if (userList.RoleId == (int)UserRole.Epic || userList.RoleId == (int)UserRole.UIHealth || userList.RoleId == (int)UserRole.TrinityHealth)
                        {
                            if (userList.Username.ToLower().Contains("trinity") || userList.Username.ToLower().Contains("trhealth"))
                            {
                                Session["AppLogo"] = "..\\Content\\carelike\\images\\trinity-logo.png";
                            }
                            else if (userList.Username.ToLower().Contains("bsw"))
                            {
                                Session["AppLogo"] = "..\\Content\\carelike\\images\\bswhalth-logo.png";
                            }
                            else if (userList.Username.ToLower().Contains("ui"))
                            {
                                Session["AppLogo"] = "..\\Content\\carelike\\images\\uiehalth-logo.png";
                            }
                            else
                            {
                                Session["AppLogo"] = "..\\Content\\carelike\\images\\logo.png";
                            }
                        }
                        else
                        {
                            Session["AppLogo"] = "..\\Content\\carelike\\images\\logo.png";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CheckValidUser", ex.Message + "    " + ex.StackTrace);
            }
            return userId;
        }
        #endregion

        #region Lock
        /// <summary>
        /// Lock
        /// </summary>
        /// <param name="encuserId">userId</param>
        /// <returns>View</returns>
        public ActionResult Lock(string encuserId)
        {
            if (!string.IsNullOrEmpty(encuserId))
            {
                var userId = Convert.ToInt32(encuserId);
                var userList = (from u in _db.Tbl_AdminPanelUserMaster
                                where u.UserId == userId && u.IsActive && u.IsDeleted == false
                                select new { u.CreatedBy, u.Name, u.UserId, u.Username, u.RoleId, u.ImagePath }).FirstOrDefault();
                if (userList != null)
                {
                    ViewBag.Name = userList.Name;
                    ViewBag.UserName = userList.Username;
                    ViewBag.ImagePath = !string.IsNullOrEmpty(userList.ImagePath) ? userList.ImagePath : "..\\Content\\images\\avatar.jpg";
                }
                else
                {
                    ViewBag.Name = "";
                    ViewBag.UserName = "";
                    ViewBag.ImagePath = "";
                }
                ViewBag.EncUserId = encuserId;
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        /// <summary>
        /// Lock Post
        /// </summary>
        /// <param name="username">username</param>
        /// <param name="password">password</param>
        /// <param name="encuId">userid</param>
        /// <returns>View</returns>
        [HttpPost]
        public ActionResult Lock(string username, string password, string encuId)
        {
            var userId = CheckValidUser(username, password);
            if (userId != 0)
                return RedirectToAction("Dashboard", "Dashboard");

            ViewBag.ErrorMessage = "Please enter valid password. :(";

            if (!string.IsNullOrEmpty(encuId))
            {
                var uId = Convert.ToInt32(encuId);
                var userList = (from u in _db.Tbl_AdminPanelUserMaster
                                where u.UserId == uId && u.IsActive && u.IsDeleted == false
                                select new { u.CreatedBy, u.Name, u.UserId, u.Username, u.RoleId, u.ImagePath }).FirstOrDefault();
                if (userList != null)
                {
                    ViewBag.Name = !string.IsNullOrEmpty(userList.Name) ? userList.Name : "User";
                    ViewBag.UserName = !string.IsNullOrEmpty(userList.Username) ? userList.Username : "";
                    ViewBag.ImagePath = !string.IsNullOrEmpty(userList.ImagePath) ? userList.ImagePath : "..\\Content\\images\\avatar.jpg";
                }
                else
                {
                    ViewBag.Name = "";
                    ViewBag.UserName = "";
                    ViewBag.ImagePath = "";
                }
                ViewBag.EncUserId = encuId;
            }
            return View("Lock");
        }
        #endregion

        #region Logout
        /// <summary>
        /// Logout
        /// </summary>
        /// <returns>Login View</returns>
        public ActionResult Logout()
        {
            RemoveRememberMeCookie();
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region Direct Login
        /// <summary>
        /// DirectLogin
        /// </summary>
        /// <param name="username">username</param>
        /// <param name="password">password</param>
        /// <returns>Redirect to Appropriate Page</returns>
        public ActionResult DirectLogin(string username, string password, int parentUserId = 0)
        {
            var userId = CheckValidUser(username, password);
            if (userId != 0)
            {
                LogIp();
                Session["ParentUserId"] = parentUserId;
                return RedirectToAction("Dashboard", "Dashboard");
            }

            ViewBag.ErrorMessage = "Please enter valid Username and Password. :(";
            return View("Login");
        }
        #endregion

        #region Remember Me
        /// <summary>
        /// CheckValidUserId
        /// </summary>
        /// <param name="userId">userId</param>
        /// <returns>true/false</returns>
        public bool CheckValidUserId(int userId)
        {
            var status = false;
            var userList = (from u in _db.Tbl_AdminPanelUserMaster
                            join r in _db.Tbl_RoleMaster on u.RoleId equals r.RoleId
                            where u.UserId == userId && u.IsActive && u.IsDeleted == false
                            select new { u.CreatedBy, u.Name, u.UserId, u.Username, u.RoleId, r.RoleName, u.ImagePath }).FirstOrDefault();

            if (userList != null)
            {
                Session["RoleId"] = userList.RoleId;
                Session["UserId"] = userList.UserId;
                Session["UserName"] = !string.IsNullOrEmpty(userList.Username) ? userList.Username : "";
                Session["Name"] = !string.IsNullOrEmpty(userList.Name) ? userList.Name : "";
                Session["Role"] = !string.IsNullOrEmpty(userList.RoleName) ? userList.RoleName : "";
                Session["Image"] = !string.IsNullOrEmpty(userList.ImagePath) ? userList.ImagePath : "..\\Content\\images\\avatar.jpg";
                status = true;
            }
            return status;
        }

        /// <summary>
        /// CheckForCookieUserId
        /// </summary>
        /// <returns>Cookie</returns>
        private string CheckForCookieUserId()
        {
            var returnValue = string.Empty;
            var rememberMeUserNameCookie = Request.Cookies.Get(RememberMeCookie);
            if (null != rememberMeUserNameCookie)
                returnValue = rememberMeUserNameCookie.Value;
            return returnValue;
        }

        /// <summary>
        /// CreateRememberMeCookie
        /// </summary>
        /// <param name="userId">userId</param>
        private void CreateRememberMeCookie(int userId)
        {
            var myCookie = new HttpCookie(RememberMeCookie, userId.ToString(CultureInfo.InvariantCulture)) { Expires = DateTime.MaxValue };
            Response.SetCookie(myCookie);
        }

        /// <summary>
        /// RemoveRememberMeCookie
        /// </summary>
        private void RemoveRememberMeCookie()
        {
            var rememberMeUserNameCookie = Request.Cookies[RememberMeCookie];
            if (null != rememberMeUserNameCookie)
            {
                Response.Cookies.Remove(RememberMeCookie);
                rememberMeUserNameCookie.Expires = DateTime.Now.AddYears(-1);
                rememberMeUserNameCookie.Value = null;
                Response.SetCookie(rememberMeUserNameCookie);
            }
        }


        private const string RememberMeCookie = "rUserId";
        #endregion

        #region Forgot Password
        /// <summary>
        /// ForgotPassword
        /// </summary>
        /// <param name="emailId">emailId</param>
        /// <returns>Status Message</returns>
        public JsonResult ForgotPassword(string emailId)
        {
            string status;
            try
            {
                var userData = (from u in _db.Tbl_AdminPanelUserMaster
                                where u.Email == emailId && u.IsActive && u.IsDeleted == false
                                select u).FirstOrDefault();

                if (userData != null)
                {
                    var resetId = Guid.NewGuid() + Guid.NewGuid().ToString();
                    var resetLink = General.Sitename() + "/Reset/Reset?key=" + resetId;

                    var emailTemplateData = _db.Tbl_TemplateMaster.FirstOrDefault(m => m.EmailType == 1 && m.IsDeleted == false);
                    var msgBody = emailTemplateData != null && !string.IsNullOrEmpty(emailTemplateData.Description) ? emailTemplateData.Description
                        : System.IO.File.ReadAllText(HttpContext.Request.PhysicalApplicationPath + "\\EmailTemplate\\ForgotPassword.html");
                    msgBody = msgBody.Replace("{emailid}", !string.IsNullOrEmpty(userData.Email) ? userData.Email : "EmailId");
                    msgBody = msgBody.Replace("{username}", !string.IsNullOrEmpty(userData.Username) ? userData.Username : "Username");
                    msgBody = msgBody.Replace("{name}", !string.IsNullOrEmpty(userData.Name) ? userData.Name : "Name");
                    msgBody = msgBody.Replace("{resetlink}", resetLink);

                    var subject = emailTemplateData != null && !string.IsNullOrEmpty(emailTemplateData.Subject) ? emailTemplateData.Subject : "Reset Password";

                    Task.Factory.StartNew(() => SendEmail.Email(emailId, subject, msgBody, ""));
                    status = "Your reset password link has been sent successfully.";

                    userData.ResetId = resetId;
                    _db.Entry(userData).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                else
                    status = "Please enter valid email-Id. :(";
            }
            catch (Exception e)
            {
                LogFile.AddException("forgotPassword", e.Message);
                status = "Some error occured. Please try again !! :(";
            }
            return Json(new { status }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public void LogIp()
        {
            try
            {
                string ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                LogFile.PrintLog("Carelike PublicApi access from Ip: " + ip);
            }
            catch (Exception ex)
            {
                LogFile.AddException("Login GetIp", ex.Message);
            }
        }
    }
}