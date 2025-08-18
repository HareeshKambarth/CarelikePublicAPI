using Carelike.Models.AdminModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Carelike.Helper
{
    public static class Api
    {
        public static List<MelissadataModel.Response> PersonatorApi(MelissadataModel.PostData postData, out bool isVerified)
        {
            LogFile.PrintLog("Call Melissa Api");
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            isVerified = false;
            var responseData = new List<MelissadataModel.Response>();
            try
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://personator.melissadata.net/v3/WEB/ContactVerify/doContactVerify");
                httpWebRequest.ContentType = "application/json;";
                httpWebRequest.Method = "POST";
                var records = "";
                var jsonData = "";
                if (postData != null && postData.RecordsList.Any())
                {
                    foreach (var item in postData.RecordsList)
                    {

                        records += "{" +
                                       "\"RecordID\": " + item.RecordId + "," +
                                       "\"CompanyName\": \"" + item.CompanyName + "\"," +
                                       "\"FullName\": \"" + item.FullName + "\"," +
                                       "\"AddressLine1\": \"" + item.AddressLine1 + "\"," +
                                       "\"AddressLine2\": \"" + item.AddressLine2 + "\"," +
                                       "\"Suite\": \"" + item.Suite + "\"," +
                                       "\"City\": \"" + item.City + "\"," +
                                       "\"State\": \"" + item.State + "\"," +
                                       "\"PostalCode\": \"" + item.PostalCode + "\"," +
                                       "\"FreeForm\": null" +
                                       "},";
                    }
                    if (!string.IsNullOrEmpty(records))
                    {
                        records = records.TrimEnd(',');
                    }

                    jsonData = "{" +
                                    "\"TransmissionReference\": \"" + postData.TransmissionReference + "\"," +
                                    "\"CustomerID\": \"" + postData.CustomerId + "\"," +
                                    "\"Actions\": \"" + postData.Actions + "\"," +
                                    "\"Options\": \"\"," +
                                    "\"Columns\": \"" + postData.Columns + "\"," +
                                    "\"Records\": [" + records + "]" +
                                    "}";
                }

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(jsonData);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                try
                {
                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        var result = streamReader.ReadToEnd();
                        var obj = JObject.Parse(result);
                        LogFile.PrintLog("Melissa Api get response");
                        if (obj.Property("Records") != null)
                        {
                            try
                            {
                                var recObj = obj["Records"].Count();
                                for (var i = 0; i < recObj; i++)
                                {
                                    if (postData.Columns == "CountyName")
                                    {
                                        var res = new MelissadataModel.Response
                                        {
                                            AddressLine1 = obj["Records"][i]["AddressLine1"].ToString(),
                                            City = obj["Records"][i]["City"].ToString(),
                                            County = obj["Records"][i]["CountyName"].ToString(),
                                            MelissaAddressKey = obj["Records"][i]["MelissaAddressKey"].ToString(),
                                            PhoneNumber = obj["Records"][i]["PhoneNumber"].ToString(),
                                            PostalCode = obj["Records"][i]["PostalCode"].ToString(),
                                            RecordId = obj["Records"][i]["RecordID"].ToString(),
                                            State = obj["Records"][i]["State"].ToString()
                                        };
                                        responseData.Add(res);
                                        isVerified = true;
                                    }
                                    else
                                    {
                                        var res = new MelissadataModel.Response
                                        {
                                            AddressKey = obj["Records"][i]["AddressKey"].ToString(),
                                            AddressLine1 = obj["Records"][i]["AddressLine1"].ToString(),
                                            AddressLine2 = obj["Records"][i]["AddressLine2"].ToString(),
                                            City = obj["Records"][i]["City"].ToString(),
                                            County = obj["Records"][i]["CountyName"].ToString(),
                                            CompanyName = obj["Records"][i]["CompanyName"].ToString(),
                                            EmailAddress = obj["Records"][i]["EmailAddress"].ToString(),
                                            MelissaAddressKey = obj["Records"][i]["MelissaAddressKey"].ToString(),
                                            MelissaAddressKeyBase = obj["Records"][i]["MelissaAddressKeyBase"].ToString(),
                                            NameFull = obj["Records"][i]["NameFull"].ToString(),
                                            PhoneNumber = obj["Records"][i]["PhoneNumber"].ToString(),
                                            Plus4 = obj["Records"][i]["Plus4"].ToString(),
                                            PostalCode = obj["Records"][i]["PostalCode"].ToString(),
                                            RecordId = obj["Records"][i]["RecordID"].ToString(),
                                            State = obj["Records"][i]["State"].ToString(),
                                            Latitude = obj["Records"][i]["Latitude"].ToString(),
                                            Longitude = obj["Records"][i]["Longitude"].ToString()
                                        };
                                        responseData.Add(res);
                                        isVerified = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("Api PersonatorApi", ex.Message);
                            }
                        }
                    }
                }
                catch (WebException e)
                {
                    LogFile.PrintLog("Melissa Api WebException");
                    using (var response = e.Response)
                    {
                        var httpResponse = (HttpWebResponse)response;
                        //Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                        using (var sdata = response.GetResponseStream())
                        {
                            if (sdata != null)
                                using (var reader = new StreamReader(sdata))
                                {
                                    var text = reader.ReadToEnd();
                                    LogFile.AddException("Api PersonatorApi", text);
                                }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Api PersonatorApi", ex.Message + ", detail- " + ex.InnerException + " " + ex.StackTrace.ToString());
            }
            return responseData;
        }

        public static string PostDataToAppOrchard(string postdata, DateTime? startdate, DateTime? enddate)
        {
            string log = "";
            try
            {
                Task.Factory.StartNew(taskId =>
                {
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    using (var stringContent = new StringContent(postdata, System.Text.Encoding.UTF8, "application/json"))
                    using (var client = new HttpClient())
                    {
                        try
                        {
                            string username = ConfigurationManager.AppSettings["appOrchardUsername"];
                            string password = ConfigurationManager.AppSettings["appOrchardPassword"];
                            string clientId = ConfigurationManager.AppSettings["appOrchardClientId"];
                            string appOrchardUrl = ConfigurationManager.AppSettings["appOrchardUrl"];
                            string importSpecificationID = ConfigurationManager.AppSettings["importSpecificationID"];

                            string sdate = startdate.ToString().Split(' ')[0];
                            string edate = enddate.ToString().Split(' ')[0];
                            client.DefaultRequestHeaders.Authorization =
                                new AuthenticationHeaderValue(
                                    "Basic",
                                    Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", username, password))));

                            client.DefaultRequestHeaders.Add("Epic-Client-ID", clientId);
                            client.DefaultRequestHeaders.Add("Content-Type", "application/json");
                            //client.DefaultRequestHeaders.Add();
                            string postUrl = appOrchardUrl + "api/epic/2019/Core/DataUtility/ImportData/ImportData" + "?ImportSpecificationID=" + importSpecificationID + "&ImportSpecificationIDType=External&InitialDate=" + startdate + "&UpdateDate=" + enddate + "";
                            
                            var response = client.PostAsync(postUrl, stringContent);
                            if (response.Result != null)
                            {
                                //string respo = response.ConfigureAwait(true).ToString();
                                ImportDataResonse importDataResonse = new ImportDataResonse();
                                var result = response.Result.ToString();
                                importDataResonse = JsonConvert.DeserializeObject<ImportDataResonse>(result);
                                LogFile.PrintLog("Result from POST command: " + result);

                                if (importDataResonse.FirstLogIndex > 0)
                                {
                                    log = GetImportDataLog("EAF", importDataResonse.FirstLogIndex, importDataResonse.SecondLogIndex);
                                }
                            }
                            //api/epic/2016/Core/DataUtility/GetImportDataLog/GetImportLog?MasterFile={MasterFile}&FirstLogIndex={FirstLogIndex}&SecondLogIndex={SecondLogIndex}
                        }
                        catch (Exception ex)
                        {
                            LogFile.AddException("Api AppOrchard", ex.Message);
                        }
                    }
                }, RandomNumber());
            }
            catch (Exception ex)
            {
                LogFile.AddException("Api PostDataToAppOrchard", ex.Message);
            }
            return log;
        }

        public static string PostEpicData(string postdata, DateTime? startdate, DateTime? enddate)
        {
            string log = "";
            try
            {
                string sdate = startdate.ToString().Split(' ')[0];
                string edate = enddate.ToString().Split(' ')[0];
                string importSpecificationID = ConfigurationManager.AppSettings["importSpecificationID"];
                string appOrchardUrl = ConfigurationManager.AppSettings["appOrchardUrl"];

                string postUrl = appOrchardUrl + "api/epic/2019/Core/DataUtility/ImportData/ImportData" + "?ImportSpecificationID=" + importSpecificationID + "&ImportSpecificationIDType=External&InitialDate=" + startdate + "&UpdateDate=" + enddate + "";
                postUrl = postUrl.Replace("12:00:00 AM", "").Trim();
                var response = SendRequestAsync(postUrl, postdata);
                if (response.Result != null)
                {
                    ImportDataResonse importDataResonse = new ImportDataResonse();
                    var result = response.Result.ToString();
                    LogFile.PrintLog("Result from POST command: " + result);
                    importDataResonse = JsonConvert.DeserializeObject<ImportDataResonse>(result);
                    if (importDataResonse.FirstLogIndex > 0)
                    {
                        log = GetImportDataLog("EAF", importDataResonse.FirstLogIndex, importDataResonse.SecondLogIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Api PostEpicData", ex.Message);
            }
            return log;
        }

        public static string GetImportDataLog(string masterfile, int firstlogindex, int secondlogindex)
        {
            string log = "";
            try
            {
                string appOrchardUrl = ConfigurationManager.AppSettings["appOrchardUrl"];
                string importSpecificationID = ConfigurationManager.AppSettings["importSpecificationID"];

                string postUrl = appOrchardUrl + "api/epic/2016/Core/DataUtility/GetImportDataLog/GetImportLog" + "?MasterFile=" + masterfile + "&FirstLogIndex=" + firstlogindex + "&SecondLogIndex=" + secondlogindex + "";
                var response = SendRequestAsync(postUrl, null);
                if (response.Result != null)
                {
                    var result = response.Result.ToString();
                    LogFile.PrintLog("Result from POST command: " + result);
                    var logResonse = JsonConvert.DeserializeObject<ImportDataLogResonse>(result);
                    log = logResonse.Log.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("Api GetImportDataLog", ex.Message);
            }
            return log;
        }

        public static async Task<HttpResponseMessage> SendRequestAsync(string adaptiveUri, string xmlRequest)
        {
            using (HttpClient httpClient = new HttpClient())
            {   
                StringContent httpConent = new StringContent(xmlRequest, Encoding.UTF8, "application/json");

                HttpResponseMessage responseMessage = null;
                try
                {
                    string username = ConfigurationManager.AppSettings["appOrchardUsername"];
                    string password = ConfigurationManager.AppSettings["appOrchardPassword"];
                    string clientId = ConfigurationManager.AppSettings["appOrchardClientId"];

                    httpClient.DefaultRequestHeaders.Authorization =
                                new AuthenticationHeaderValue(
                                    "Basic",
                                    Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(string.Format("{0}:{1}", username, password))));

                    httpClient.DefaultRequestHeaders.Add("Epic-Client-ID", clientId);

                    responseMessage = await httpClient.PostAsync(adaptiveUri, httpConent);

                    responseMessage.EnsureSuccessStatusCode();

                    string content = await responseMessage.Content.ReadAsStringAsync();
                    //return await Task.Run(() => JsonObject.Parse(content));

                    //string respo = await responseMessage.Content.ReadAsStringAsync();
                }
                catch (Exception ex)
                {
                    if (responseMessage == null)
                    {
                        responseMessage = new HttpResponseMessage();
                    }
                    responseMessage.StatusCode = HttpStatusCode.InternalServerError;
                    responseMessage.ReasonPhrase = string.Format("RestHttpClient.SendRequest failed: {0}", ex);
                }
                return responseMessage;
            }
        }
        public static int RandomNumber()
        {
            Random random = new Random();
            return random.Next(1, 1000);
        }
    }

    public class ImportDataResonse
    {
        public int FirstLogIndex { get; set; }
        public int SecondLogIndex { get; set; }
        public int LogLength { get; set; }
    }

    public class ImportDataLogResonse
    {
        public List<string> Log { get; set; }
        public int LinesRemaining { get; set; }
    }
}