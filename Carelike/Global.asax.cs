using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Carelike.Controllers;
using Carelike.Helper;
using System.Web.Http;
using Carelike.Models.Repository;
using System.IO;
using System.Net;

namespace Carelike
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Enable TLS 1.2, TLS 1.1, TLS 1.0, and SSL 3.0
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls; //HL-1306
            GlobalConfiguration.Configure(WebApiConfig.Register);
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            GlobalConfiguration.Configuration.MessageHandlers.Add(new ApplicationAuthenticationHandler());

            //try
            //{
            //    SqlServerTypes.Utilities.LoadNativeAssemblies(Server.MapPath("~/bin"));
            //} 
            //catch (Exception ex)
            //{
            //    LogFile.AddException("Global.asax.cs Application_Start", ex.Message);
            //}
        }

        //protected void Application_EndRequest()
        //{
        //    if (Context.Items["AjaxPermissionDenied"] is bool)
        //    {
        //        Context.Response.StatusCode = 401;
        //        Context.Response.End();
        //    }
        //}  

        protected void Session_Start()
        {
            //var sdetail = new SessionDetail();
            //SessionController.UserContext = sdetail;
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError();
            Response.Clear();
            if (HttpContext.Current.Request.Url.Host != "localhost")
            {
                SendException.Send("Exception", exception);
            }
        }

        private void Application_BeginRequest(object sender, EventArgs e)
        {
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }
    }
}
