using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class NoFaxController : SessionController
    {
        private readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        private readonly EpicRepository _epicRepo = new EpicRepository();
        private readonly APIRepository _apiRepo = new APIRepository();

        //GET: NoFax
        public ActionResult NoFax()
        {
            ViewBag.StateList = null;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var result = new List<SelectListItem>();
                    using (var u = new UserRepository())
                    {
                        var stateList = u.GetStateList();
                        result = stateList.Select(e => new SelectListItem { Text = e.StateCode, Value = e.StateCode }).ToList();
                    }
                    ViewBag.StateList = result;
                    ViewBag.State = "All";
                    ViewBag.Category = _apiRepo.GetProfileDefinationList();


                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("NoFax NoFax", ex.Message);
            }
            return View();
        }

        public ActionResult GetNoFaxData(string state, string categories)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.ProviderList = null;
                try
                {
                    var faxList = new List<NoFaxData>();
                    faxList = _epicRepo.GetNoFaxDataList(state, categories);
                    if (faxList != null)
                    {
                        ViewBag.ProviderList = faxList.ToList();
                        ViewBag.State = state;
                    }
                }
                catch
                { }
            }
            return PartialView("P_List");
        }

        #region ExportToExcel
        public ActionResult ExportToExcel(string state, string categories)
        {
            string clientName = "NoFax_Report";
            var collection = _epicRepo.GetNoFaxDataList(state , categories);
            state = !string.IsNullOrEmpty(state) ? state : "No State";
            ExcelPackage excel = new ExcelPackage();
            var workSheet = excel.Workbook.Worksheets.Add(state);
            //Set this excel header as per
            int row = 1;
            workSheet.Cells[string.Format("A{0}", row)].Value = "CarelikeProviderID";
            workSheet.Cells[string.Format("B{0}", row)].Value = "DBAName";
            workSheet.Cells[string.Format("C{0}", row)].Value = "LicenseName";
            workSheet.Cells[string.Format("D{0}", row)].Value = "FormerName";
            workSheet.Cells[string.Format("E{0}", row)].Value = "NPI";
            workSheet.Cells[string.Format("F{0}", row)].Value = "HomeHealthcareLicense";
            workSheet.Cells[string.Format("G{0}", row)].Value = "HospitalLicense";
            workSheet.Cells[string.Format("H{0}", row)].Value = "DialysisLicense";
            workSheet.Cells[string.Format("I{0}", row)].Value = "HospiceLicense";
            workSheet.Cells[string.Format("J{0}", row)].Value = "InpatientRehabLicense";
            workSheet.Cells[string.Format("K{0}", row)].Value = "SkilledNursingLicense";
            workSheet.Cells[string.Format("L{0}", row)].Value = "LTCH";
            workSheet.Cells[string.Format("M{0}", row)].Value = "PhysicalAddressStreet";
            workSheet.Cells[string.Format("N{0}", row)].Value = "PhysicalAddressSuite";
            workSheet.Cells[string.Format("O{0}", row)].Value = "PhysicalAddressCity";
            workSheet.Cells[string.Format("P{0}", row)].Value = "PhysicalAddressState";
            workSheet.Cells[string.Format("Q{0}", row)].Value = "PhysicalAddressZip";
            workSheet.Cells[string.Format("R{0}", row)].Value = "MailingAddressStreet";
            workSheet.Cells[string.Format("S{0}", row)].Value = "MailingAddressSuite";
            workSheet.Cells[string.Format("T{0}", row)].Value = "MailingAddressCity";
            workSheet.Cells[string.Format("U{0}", row)].Value = "MailingAddressState";
            workSheet.Cells[string.Format("V{0}", row)].Value = "MailingAddressZip";
            workSheet.Cells[string.Format("W{0}", row)].Value = "BillingAddressStreet";
            workSheet.Cells[string.Format("X{0}", row)].Value = "BillingAddressSuite";
            workSheet.Cells[string.Format("Y{0}", row)].Value = "BillingAddressCity";
            workSheet.Cells[string.Format("Z{0}", row)].Value = "BillingAddressState";
            workSheet.Cells[string.Format("AA{0}", row)].Value = "BillingAddressZip";
            workSheet.Cells[string.Format("AB{0}", row)].Value = "Phone";
            workSheet.Cells[string.Format("AC{0}", row)].Value = "Fax";
            workSheet.Cells[string.Format("AD{0}", row)].Value = "SecureFax";
            row++;
            foreach (var item in collection)
            {
                workSheet.Cells[string.Format("A{0}", row)].Value = item.CarelikeProviderID;
                workSheet.Cells[string.Format("B{0}", row)].Value = item.DBAName;
                workSheet.Cells[string.Format("C{0}", row)].Value = item.LicenseName;
                workSheet.Cells[string.Format("D{0}", row)].Value = item.FormerName;
                workSheet.Cells[string.Format("E{0}", row)].Value = item.NPI;
                workSheet.Cells[string.Format("F{0}", row)].Value = item.HomeHealthcareLicense;
                workSheet.Cells[string.Format("G{0}", row)].Value = item.HospitalLicense;
                workSheet.Cells[string.Format("H{0}", row)].Value = item.DialysisLicense;
                workSheet.Cells[string.Format("I{0}", row)].Value = item.HospiceLicense;
                workSheet.Cells[string.Format("J{0}", row)].Value = item.InpatientRehabLicense;
                workSheet.Cells[string.Format("K{0}", row)].Value = item.SkilledNursingLicense;
                workSheet.Cells[string.Format("L{0}", row)].Value = item.LTCH;
                workSheet.Cells[string.Format("M{0}", row)].Value = item.PhysicalAddressStreet;
                workSheet.Cells[string.Format("N{0}", row)].Value = item.PhysicalAddressSuite;
                workSheet.Cells[string.Format("O{0}", row)].Value = item.PhysicalAddressCity;
                workSheet.Cells[string.Format("P{0}", row)].Value = item.PhysicalAddressState;
                workSheet.Cells[string.Format("Q{0}", row)].Value = item.PhysicalAddressZip;
                workSheet.Cells[string.Format("R{0}", row)].Value = item.MailingAddressStreet;
                workSheet.Cells[string.Format("S{0}", row)].Value = item.MailingAddressSuite;
                workSheet.Cells[string.Format("T{0}", row)].Value = item.MailingAddressCity;
                workSheet.Cells[string.Format("U{0}", row)].Value = item.MailingAddressState;
                workSheet.Cells[string.Format("V{0}", row)].Value = item.MailingAddressZip;
                workSheet.Cells[string.Format("W{0}", row)].Value = item.BillingAddressStreet;
                workSheet.Cells[string.Format("X{0}", row)].Value = item.BillingAddressSuite;
                workSheet.Cells[string.Format("Y{0}", row)].Value = item.BillingAddressCity;
                workSheet.Cells[string.Format("Z{0}", row)].Value = item.BillingAddressState;
                workSheet.Cells[string.Format("AA{0}", row)].Value = item.BillingAddressZip;
                workSheet.Cells[string.Format("AB{0}", row)].Value = item.Phone;
                workSheet.Cells[string.Format("AC{0}", row)].Value = item.Fax;
                workSheet.Cells[string.Format("AD{0}", row)].Value = item.SecureFax;
                row++;
            }
            //workSheet.Cells["A:AD"].AutoFitColumns();
            workSheet.Column(1).AutoFit();
            workSheet.Column(2).AutoFit();
            workSheet.Column(3).AutoFit();
            workSheet.Column(4).AutoFit();
            workSheet.Column(5).AutoFit();
            workSheet.Column(6).AutoFit();
            workSheet.Column(7).AutoFit();
            workSheet.Column(8).AutoFit();
            workSheet.Column(9).AutoFit();
            workSheet.Column(10).AutoFit();
            workSheet.Column(11).AutoFit();
            workSheet.Column(12).AutoFit();
            workSheet.Column(13).AutoFit();
            workSheet.Column(14).AutoFit();
            workSheet.Column(15).AutoFit();
            workSheet.Column(16).AutoFit();
            workSheet.Column(17).AutoFit();
            workSheet.Column(18).AutoFit();
            workSheet.Column(19).AutoFit();
            workSheet.Column(20).AutoFit();
            workSheet.Column(21).AutoFit();
            workSheet.Column(27).AutoFit();
            workSheet.Column(28).AutoFit();
            workSheet.Column(29).AutoFit();
            workSheet.Column(30).AutoFit();

            using (var memoryStream = new MemoryStream())
            {
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                string filename = "NoFax_" + DateTime.Now.ToShortDateString() + ".xlsx";
                if (!string.IsNullOrEmpty(clientName))
                {
                    filename = clientName + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "_" + DateTime.Now.ToShortDateString() + ".xlsx";
                }
                Response.AddHeader("content-disposition", "attachment;  filename=" + filename);
                excel.SaveAs(memoryStream);
                memoryStream.WriteTo(Response.OutputStream);
                Response.Flush();
                Response.End();
            }
            return View();
        }
        #endregion
    }
}