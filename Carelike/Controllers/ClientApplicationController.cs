using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class ClientApplicationController : SessionController
    {
        // GET: ClientApplication
        /// <summary>
        /// Get ClientApplication
        /// </summary>
        /// <returns></returns>
        public ActionResult ClientApplication()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                int uid = Convert.ToInt32(Session["UserId"]);

                using (var db = new CarelikeThemeEntities())
                {
                    var username = db.Tbl_AdminPanelUserMaster.Find(uid).Username;
                    var userdetails = db.Tbl_Client.FirstOrDefault(u => u.Username == username && u.IsDeleted == false);
                    UserModel model = new UserModel();
                    if (uid != 0)
                    {
                        using (var u = new UserRepository())
                        {
                            if (userdetails != null) model.LstDirectLogins = u.DirectLogin(userdetails.ClientId);
                        }
                    }
                    return View(model);
                }
            }
            return RedirectToAction("Login", "Login");
        }
    }
}