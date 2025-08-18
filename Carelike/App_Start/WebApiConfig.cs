using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;

namespace Carelike
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{ext}/{id}",
                defaults: new { id = RouteParameter.Optional, ext = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(
                name: "ProviderSearchApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(
        name: "CareLikeApi",
        routeTemplate: "api/{controller}/{ext}/{id}/{pagesize}/{pageno}/{since}",
                defaults: new { id = RouteParameter.Optional, ext = RouteParameter.Optional, pagesize = RouteParameter.Optional, pageno = RouteParameter.Optional, since = RouteParameter.Optional }
        );

            config.Routes.MapHttpRoute(
       name: "CareLikeDynamicApi",
       routeTemplate: "api/{controller}/{ext}/{type}/{id}/{pagesize}/{pageno}/{since}",
               defaults: new { id = RouteParameter.Optional, type = RouteParameter.Optional, ext = RouteParameter.Optional, pagesize = RouteParameter.Optional, pageno = RouteParameter.Optional, since = RouteParameter.Optional }
       );

            //// Adding formatter for Json   
            //config.Formatters.JsonFormatter.MediaTypeMappings.Add(
            //    new QueryStringMapping("type", "json", new MediaTypeHeaderValue("application/json")));

            //// Adding formatter for XML   
            //config.Formatters.XmlFormatter.MediaTypeMappings.Add(
            //    new QueryStringMapping("type", "xml", new MediaTypeHeaderValue("application/xml")));

            config.Formatters.JsonFormatter.AddUriPathExtensionMapping("json", "application/json");
            config.Formatters.XmlFormatter.AddUriPathExtensionMapping("xml", "application/xml");
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
        }
    }
}
