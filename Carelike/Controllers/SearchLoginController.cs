using Carelike.Helper;
using Carelike.Models;
using System;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class SearchLoginController : Controller
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email)
        {
            var userId = CheckValidUser(email);
            if (userId != 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["partyId"])))
                {
                    return RedirectToAction("Party", "SearchParty", new { partyId = Convert.ToString(Session["partyId"]) });
                }
                return RedirectToAction("SearchParty", "SearchParty");
            }
            ViewBag.ErrorMessage = "Please enter valid EmailId. :(";
            return View("Login");
        }

        public int CheckValidUser(string email)
        {
            var userId = 0;
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    var domain = "@" + email.Split('@')[1];
                    var userList = (from u in db.Tbl_SearchUsers
                                    where u.Name == domain && u.IsActive == true && u.IsDeleted == false
                                    select new { u.Id }).FirstOrDefault();

                    if (userList != null)
                    {
                        Session["WhitelistRoleId"] = 99;
                        Session["WhitelistUserId"] = userList.Id;
                        userId = userList.Id;
                        Session["WhitelistUserName"] = email;
                        Session["WhitelistName"] = email;
                        Session["WhitelistRole"] = "SearchPartyUser";
                        Session["WhitelistImage"] = "..\\Content\\images\\avatar.jpg";

                        try
                        {
                            var userTypeData = _db.Tbl_SearchUsers.FirstOrDefault(s => s.Name.ToLower() == domain.ToLower() && s.IsActive == true);
                            if (userTypeData != null)
                            {
                                Session["WhitelistUserType"] = userTypeData.Id;
                            }
                            //if (domain.ToLower() == "@nmss.org")
                            //{
                            //    Session["WhitelistUserType"] = (int)WhitelistUserType.MsSociety;
                            //}
                            //else if (domain.ToLower() == "@epic.com")
                            //{
                            //    Session["WhitelistUserType"] = (int)WhitelistUserType.Epic;
                            //}
                            //else if (domain.ToLower() == "@uic.edu")
                            //{
                            //    Session["WhitelistUserType"] = (int)WhitelistUserType.UiHealth;
                            //}
                            //else if (domain.ToLower() == "@trinity-health.org")
                            //{
                            //    Session["WhitelistUserType"] = (int)WhitelistUserType.Trinity;
                            //}
                            //else if (domain.ToLower() == "@bsw.com")
                            //{
                            //    Session["WhitelistUserType"] = (int)WhitelistUserType.Bsw;
                            //}
                            //else
                            //{
                            //    Session["WhitelistUserType"] = (int)WhitelistUserType.Carelike;
                            //}
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CheckValidUser", ex.Message + "    " + ex.StackTrace);
            }
            return userId;
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            return RedirectToAction("Login", "SearchLogin");
        }

        public ActionResult DirectLogin(string email)
        {
            var userId = CheckValidUser(email);
            if (userId != 0)
            {
                return RedirectToAction("SearchParty", "SearchParty");
            }
            ViewBag.ErrorMessage = "Please enter valid EmailId. :(";
            return View("Login");
        }
    }
}