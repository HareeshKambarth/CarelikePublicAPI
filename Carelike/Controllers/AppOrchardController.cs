using Carelike.Helper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class AppOrchardController : Controller
    {
        // GET: AppOrchard
        public ActionResult Index()
        {
            try
            {
                string jso = "{\"Log\":[\"Begin processing of database import\",\"Entry Person:  CARELIKE-CARELIKE LLC, USER\",\"Data Source: Global\",\"Import Specification: EAF,1001\",\"Log for record 1\",\"Item: 426 Value: 1 Error: Undefined category abbreviation\",\"Missing \\\"vendorIIT\\\" metadata. Import aborted.\"],\"LinesRemaining\":0}";
                var logResonse = JsonConvert.DeserializeObject<ImportDataLogResonse>(jso);
                string log = "";
                string postdata = "{\r\n\t\"Data\": [\r\n\t\t\"##INI=EAF\",\r\n\t\t\"##vendorIIT=760\",\r\n\t\t\"1,10000000098699\",\r\n\t\t\"2,HOWARD UNIVERSITY DIALYSIS CENTER, LLC\",\r\n\t\t\"27,3\",\r\n\t\t\"400,2041 GEORGIA AVE NW TOWER BUILDING SUITE 1119B\",\r\n\t\t\"410,Washington\",\r\n\t\t\"420,DC\",\r\n\t\t\"426,1\",\r\n\t\t\"450,202-865-7365\",\r\n\t\t\"77035,63\",\r\n\t\t\"1,10000000102612\",\r\n\t\t\"2,Home Instead Senior Care\",\r\n\t\t\"27,3\",\r\n\t\t\"400,149 West Broadway St\",\r\n\t\t\"410,Council Bluffs\",\r\n\t\t\"420,IA\",\r\n\t\t\"426,1\",\r\n\t\t\"450,844-209-9449\",\r\n\t\t\"490,402-292-6010\",\r\n\t\t\"77035,140\",\r\n\t\t\"77035,147\",\r\n\t\t\"77035,148\",\r\n\t\t\"77035,155\",\r\n\t\t\"77035,217\",\r\n\t\t\"77035,218\",\r\n\t\t\"77035,243\",\r\n\t\t\"77035,307\",\r\n\t\t\"1,10000000105382\",\r\n\t\t\"2,Aperion Care-Litchfield\",\r\n\t\t\"27,3\",\r\n\t\t\"400,1024 E Tyler Ave\",\r\n\t\t\"410,Litchfield\",\r\n\t\t\"420,IL\",\r\n\t\t\"426,1\",\r\n\t\t\"450,217-324-3842\",\r\n\t\t\"490,217-310-0348\",\r\n\t\t\"77035,202\",\r\n\t\t\"77035,263\",\r\n\t\t\"1,10000000112253\",\r\n\t\t\"2,DD&C IN-HOME, LLC\",\r\n\t\t\"27,3\",\r\n\t\t\"400,652 Bultman Dr\",\r\n\t\t\"410,Sumter\",\r\n\t\t\"420,SC\",\r\n\t\t\"426,1\",\r\n\t\t\"450,803-305-1183\",\r\n\t\t\"490,803-305-1422\",\r\n\t\t\"77035,140\",\r\n\t\t\"77035,147\",\r\n\t\t\"77035,148\",\r\n\t\t\"77035,155\",\r\n\t\t\"77035,217\",\r\n\t\t\"77035,218\",\r\n\t\t\"77035,243\",\r\n\t\t\"77035,307\",\r\n\t\t\"1,10000000115505\",\r\n\t\t\"2,Home Instead Senior Care\",\r\n\t\t\"27,3\",\r\n\t\t\"400,555 Executive Pl\",\r\n\t\t\"410,Fayetteville\",\r\n\t\t\"420,NC\",\r\n\t\t\"426,1\",\r\n\t\t\"450,844-209-9449\",\r\n\t\t\"490,910-484-7257\",\r\n\t\t\"77035,140\",\r\n\t\t\"77035,147\",\r\n\t\t\"77035,148\",\r\n\t\t\"77035,155\",\r\n\t\t\"77035,217\",\r\n\t\t\"77035,218\",\r\n\t\t\"77035,243\",\r\n\t\t\"77035,307\"\r\n\t\t]\r\n}";
                string startdate = "07/01/2019", enddate = "07/02/2019";
                string username = ConfigurationManager.AppSettings["appOrchardUsername"];
                string password = ConfigurationManager.AppSettings["appOrchardPassword"];
                string clientId = ConfigurationManager.AppSettings["appOrchardClientId"];
                string appOrchardUrl = ConfigurationManager.AppSettings["appOrchardUrl"];
                string importSpecificationID = ConfigurationManager.AppSettings["importSpecificationID"];

                string sdate = startdate.ToString().Split(' ')[0];
                string edate = enddate.ToString().Split(' ')[0];
                string postUrl = appOrchardUrl + "api/epic/2019/Core/DataUtility/ImportData/ImportData" + "?ImportSpecificationID=" + importSpecificationID + "&ImportSpecificationIDType=External&InitialDate=" + startdate + "&UpdateDate=" + enddate + "";

                //using (var stringContent = new StringContent(postdata, Encoding.UTF8, "application/json"))
                string inputJson = (new JavaScriptSerializer()).Serialize(postdata);
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                client.Headers["Epic-Client-ID"] = clientId;
                string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                client.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;
                string json = client.UploadString(postUrl, postdata);
                if (!string.IsNullOrEmpty(json))
                {
                    LogFile.PrintLog("Result from POST command: " + json);
                    //string respo = response.ConfigureAwait(true).ToString();
                    ImportDataResonse importDataResonse = new ImportDataResonse();
                    importDataResonse = JsonConvert.DeserializeObject<ImportDataResonse>(json);
                    if (importDataResonse.FirstLogIndex > 0)
                    {
                        log = GetImportDataLog("EAF", importDataResonse.FirstLogIndex, importDataResonse.SecondLogIndex, clientId, username, password);
                    }
                }
                //using (var client = new HttpClient())
                //{
                //    try
                //    {
                //        client.DefaultRequestHeaders.Authorization =
                //            new AuthenticationHeaderValue(
                //                "Basic",
                //                Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", username, password))));
                //        client.DefaultRequestHeaders.Add("Epic-Client-ID", clientId);
                //        //client.DefaultRequestHeaders.Add("Content-Type", "application/json");



                //        var response = client.PostAsync(postUrl, stringContent);
                //        if (response.Result != null)
                //        {
                //            ImportDataResonse importDataResonse = new ImportDataResonse();
                //            var result = response.Result.ToString();
                //            importDataResonse = JsonConvert.DeserializeObject<ImportDataResonse>(result);
                //            LogFile.PrintLog("Result from POST command: " + result);

                //            if (importDataResonse.FirstLogIndex > 0)
                //            {
                //                //log = GetImportDataLog("EAF", importDataResonse.FirstLogIndex, importDataResonse.SecondLogIndex);
                //            }
                //        }
                //        //api/epic/2016/Core/DataUtility/GetImportDataLog/GetImportLog?MasterFile={MasterFile}&FirstLogIndex={FirstLogIndex}&SecondLogIndex={SecondLogIndex}
                //    }
                //    catch (Exception ex)
                //    {
                //        LogFile.AddException("Api AppOrchard", ex.Message);
                //    }
                //}
            }
            catch (Exception ex) 
            { 
            }
            return View();
        }

        public static string GetImportDataLog(string masterfile, int firstlogindex, int secondlogindex, string clientId, string username, string password)
        {
            string log = "";
            try
            {
                string appOrchardUrl = ConfigurationManager.AppSettings["appOrchardUrl"];
                string importSpecificationID = ConfigurationManager.AppSettings["importSpecificationID"];

                string postUrl = appOrchardUrl + "api/epic/2016/Core/DataUtility/GetImportDataLog/GetImportLog" + "?MasterFile=" + masterfile + "&FirstLogIndex=" + firstlogindex + "&SecondLogIndex=" + secondlogindex + "";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                client.Headers["Epic-Client-ID"] = clientId;
                string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                client.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;
                string json = client.UploadString(postUrl,"POST","");
                if (!string.IsNullOrEmpty(json))
                {
                    LogFile.PrintLog("Result from POST command: " + json);
                    var logResonse = JsonConvert.DeserializeObject<ImportDataLogResonse>(json);
                    log = logResonse.Log.FirstOrDefault();
                    //log = logResonse.Log;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Api GetImportDataLog", ex.Message);
            }
            return log;
        }
    }
}