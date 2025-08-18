using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class CheckMelissaController : Controller
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly ChkMelissaRepository _repo = new ChkMelissaRepository();

        public ActionResult CheckMelissa()
        {
            try
            {
                ViewBag.MelissaData = _repo.GetList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("CheckMelissa CheckMelissa", ex.Message);
            }
            return View();
        }

        public ActionResult MelissaLog()
        {
            try
            {
                ViewBag.MelissaLogData = _repo.GetMelissaLogs();
            }
            catch (Exception ex)
            {
                LogFile.AddException("CheckMelissa MelissaLog", ex.Message);
            }
            return View();
        }
    }
}