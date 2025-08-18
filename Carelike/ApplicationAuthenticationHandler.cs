using Carelike.Helper;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Carelike
{
    public class ApplicationAuthenticationHandler : DelegatingHandler
    {
        private const string InvalidToken = "Invalid Authorization-Token";
        private const string MissingToken = "Missing Authorization-Token";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            IEnumerable<string> apiKeyHeaderValues = null;          
            // HL-1692 add new path for MSProviderWithQA api
            if ((request.RequestUri.LocalPath == "/api/ProvidersDetail" || request.RequestUri.LocalPath == "/api/AllCategories" || request.RequestUri.LocalPath == "/api/MsAllCategories" || request.RequestUri.LocalPath == "/api/Provider" || request.RequestUri.LocalPath == "/api/MsProvider" || request.RequestUri.LocalPath == "/api/NationwideServiceProvider" || request.RequestUri.LocalPath == "/api/CheckApi" || request.RequestUri.LocalPath == "/api/MsProvidersDetail" || request.RequestUri.LocalPath == "/api/NspDetail" || request.RequestUri.LocalPath == "/api/MsProviderMulti" || request.RequestUri.LocalPath == "/api/MsProvidersDetailMulti" || request.RequestUri.LocalPath == "/api/MsProvidersList" || request.RequestUri.LocalPath == "/api/MsProviderInfo" || request.RequestUri.LocalPath == "/api/MsProvidersDetailV2" || request.RequestUri.LocalPath == "/api/MorCareProviderDetail" || request.RequestUri.LocalPath == "/api/NspList" || request.RequestUri.LocalPath == "/api/MsProviderWithQA")  && (request.Method.Method == "GET" || request.Method.Method == "POST"))
            {
                if (request.Headers.TryGetValues("CarelikeApiKey", out apiKeyHeaderValues))
                {
                    string[] apiKeyHeaderValue = apiKeyHeaderValues.First().Split(':');

                    if (apiKeyHeaderValue.Length == 2)
                    {
                        var appID = apiKeyHeaderValue[0];
                        var AppKey = apiKeyHeaderValue[1];

                        if (appID.Equals("Bearer") && AppKey.Equals("68BCAABA-7E7C-4EE8-AFD2-4F507AC0F664"))
                        {
                            var userNameClaim = new Claim(ClaimTypes.Name, appID);
                            var identity = new ClaimsIdentity(new[] { userNameClaim }, "CarelikeApiKey");
                            var principal = new ClaimsPrincipal(identity);
                            Thread.CurrentPrincipal = principal;

                            if (System.Web.HttpContext.Current != null)
                            {
                                System.Web.HttpContext.Current.User = principal;
                            }

                            #region Logging
                            try
                            {
                                //string url = request.RequestUri.ToString();
                                //if (url.Contains("MsProvidersDetailV2") || url.Contains("MsProvidersList") || url.Contains("NspDetail") || url.Contains("MsProvidersDetail"))
                                //{
                                //    var ip = request.GetClientIpAddress();
                                //    var logMetadata = BuildRequestMetadata(request);
                                //    logMetadata.RequestUserIp = ip;
                                //    //////var response = await base.SendAsync(request, cancellationToken);
                                //    //////logMetadata = BuildResponseMetadata(logMetadata, response);
                                //    SendToLog(logMetadata);
                                //}
                            }
                            catch { }
                            #endregion
                        }
                        else
                        {
                            return await RequestCancel(request, cancellationToken, InvalidToken);
                        }
                    }
                    else
                    {
                        return await RequestCancel(request, cancellationToken, MissingToken);
                    }
                }
                else
                {
                    return await RequestCancel(request, cancellationToken, MissingToken);
                }
            }
            return await base.SendAsync(request, cancellationToken);
        }

        private async Task<HttpResponseMessage> RequestCancel(HttpRequestMessage request, CancellationToken cancellationToken, string message)
        {
            CancellationTokenSource _tokenSource = new CancellationTokenSource();
            cancellationToken = _tokenSource.Token;
            _tokenSource.Cancel();

            return await base.SendAsync(request, cancellationToken).ContinueWith(task =>
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, message);
            });
        }

        #region Manage Request Resonse Log
        private LogMetadata BuildRequestMetadata(HttpRequestMessage request)
        {
            LogMetadata log = new LogMetadata
            {
                RequestMethod = request.Method.Method,
                RequestTimestamp = DateTime.Now,
                RequestUri = request.RequestUri.ToString(),
                RequestParameters = request.RequestUri.Query
            };
            return log;
        }
        private LogMetadata BuildResponseMetadata(LogMetadata logMetadata, HttpResponseMessage response)
        {
            logMetadata.ResponseStatusCode = response.StatusCode;
            logMetadata.ResponseTimestamp = DateTime.Now;
            logMetadata.ResponseContentType = response.Content.Headers.ContentType.MediaType;
            return logMetadata;
        }
        private void SendToLog(LogMetadata logMetadata)
        {
            // TODO: Write code here to store the logMetadata instance to a pre-configured log store...
            LogRepository logRepository = new LogRepository();
            logRepository.InsertApiLog(logMetadata);            
            //await LogFile.PrintLog("RequestUri: " + logMetadata.RequestUri + ", DateTime: " + logMetadata.RequestTimestamp + ", Ip: " + logMetadata.RequestUserIp);
        }
        #endregion
    }

    public static class HttpRequestMessageExtensions
    {
        private const string HttpContext = "MS_HttpContext";
        private const string RemoteEndpointMessage = "System.ServiceModel.Channels.RemoteEndpointMessageProperty";
        public static string GetClientIpAddress(this HttpRequestMessage request)
        {
            if (request.Properties.ContainsKey(HttpContext))
            {
                dynamic ctx = request.Properties[HttpContext];
                if (ctx != null)
                {
                    return ctx.Request.UserHostAddress;
                }
            }

            if (request.Properties.ContainsKey(RemoteEndpointMessage))
            {
                dynamic remoteEndpoint = request.Properties[RemoteEndpointMessage];
                if (remoteEndpoint != null)
                {
                    return remoteEndpoint.Address;
                }
            }

            return null;
        }
    }
}