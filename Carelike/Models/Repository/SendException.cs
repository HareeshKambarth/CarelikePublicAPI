using Carelike.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace Carelike.Models.Repository
{
    public static class SendException
    {
        public static void Send(string errortype, Exception ex)
        {
            try
            {
                const string authId = "carelikebacklog@gmail.com";
                const string authPass = "Carelike123$@!";

                #region Exception mail
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var userIp = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(userIp))
                {
                    userIp = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                }
                var url = "http://freegeoip.net/json/" + userIp;
                var client = new WebClient();
                var jsonstring = client.DownloadString(url);
                dynamic dynObj = JsonConvert.DeserializeObject(jsonstring);
                string useraccessFrom = "City :" + dynObj.city + "<br>Country :" + dynObj.country_name + " - " + dynObj.zip_code;
                string latlong = dynObj.latitude + "," + dynObj.longitude;
                var userlocation = "http://www.google.com/maps/place/" + latlong;
                var request = HttpContext.Current.Request;

                var msg = new MailMessage { From = new MailAddress(authId) };
                msg.To.Add(authId);
                msg.Subject = "Carelike - Error";
                var body = File.ReadAllText(HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\Exception.html");
                body = body.Replace("@errortype", errortype);
                body = body.Replace("@fullerrorpath", request.Url.ToString());
                body = body.Replace("@errorpath", request.Path + " (" + request.RequestType + ") ");
                body = body.Replace("@helplink", ex.HelpLink);
                body = body.Replace("@message", ex.Message);
                body = body.Replace("@innerException", (ex.InnerException == null ? "" : ex.InnerException.Message));
                body = body.Replace("@useraccessFrom", useraccessFrom);
                body = body.Replace("@map", userlocation);
                body = body.Replace("@clientip", userIp);
                body = body.Replace("@clientbrowser", request.UserAgent);
                body = body.Replace("@stacktrace", ex.StackTrace);
                body = body.Replace("@date", DateTime.Now.ToString(CultureInfo.InvariantCulture));
                msg.Body = body;
                msg.IsBodyHtml = true;
                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(authId, authPass)
                };
                smtp.Send(msg);
                #endregion
            }
            catch (Exception e)
            {
                LogFile.AddException("SendException Send", e.Message);
            }
        }
    }
}