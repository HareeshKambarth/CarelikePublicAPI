using System;
using System.IO;
using System.Net;
using System.Text;
using Carelike.Models.AdminModel;
using Newtonsoft.Json;

namespace Carelike.Helper
{
    public class Melissa
    {
        public VerifiedResponse MelissaVerifiedApi(string address, string city, string state, string zipCode)
        {
            String RESTRequest = "";
            //String Actions = "";
            String Columns = "";
            //String Options = "";

            // *************************************************************************************
            // Set the License String in the Request
            // *************************************************************************************
            RESTRequest += @"&id=" + Uri.EscapeDataString("114725804");

            //Columns += "GrpGeoCode" + ",";
            Columns += "GrpGeoCode,Plus4,Suite,CountyName";

            RESTRequest += @"&cols=" + Columns;

            // *************************************************************************************
            // Set the Input Parameters
            // *************************************************************************************

            RESTRequest += @"&a1=" + Uri.EscapeDataString(address);
            RESTRequest += @"&city=" + Uri.EscapeDataString(city);
            RESTRequest += @"&state=" + Uri.EscapeDataString(state);
            if (zipCode != "")
            {
                RESTRequest += @"&postal=" + Uri.EscapeDataString(zipCode);
            }
            // Set JSON Response Protocol
            RESTRequest += @"&format=json";

            // Build the final REST String Query
            RESTRequest = @"https://personator.melissadata.net/v3/WEB/ContactVerify" + @"/doContactVerify?t=" + RESTRequest;

            // *************************************************************************************
            // Submit to the Web Service. 
            // Make sure to set a retry block in case of any timeouts
            // *************************************************************************************
            Boolean Success = false;
            Int16 RetryCounter = 0;
            Stream ResponseReaderFile = null;
            do
            {
                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    HttpWebRequest WebRequestObject = (HttpWebRequest)HttpWebRequest.Create(RESTRequest);
                    WebResponse Response = WebRequestObject.GetResponse();
                    ResponseReaderFile = Response.GetResponseStream();
                    Success = true;
                }
                catch (Exception ex)
                {
                    RetryCounter++;
                    //MessageBox.Show("Exception: " + ex.Message);
                    LogFile.AddException("Melissa melissaApi", ex.Message);
                    return null;
                }
            } while ((Success != true) && (RetryCounter < 3));


            // *************************************************************************************
            // Output Formatted JSON String
            // *************************************************************************************

            try
            {
                StreamReader Reader = new StreamReader(ResponseReaderFile, Encoding.UTF8);
                String ResponseString = Reader.ReadToEnd();
                MelissaResponse routes_list = JsonConvert.DeserializeObject<MelissaResponse>(ResponseString);
                VerifiedResponse providerAddress = new VerifiedResponse();
                if (routes_list != null && routes_list.Records[0] != null)
                {
                    providerAddress.AddressLine1 = routes_list.Records[0].AddressLine1;
                    providerAddress.City = routes_list.Records[0].City;
                    providerAddress.State = routes_list.Records[0].State;                    
                    providerAddress.PostalCode = routes_list.Records[0].PostalCode;
                    providerAddress.County = routes_list.Records[0].CountyName;
                    providerAddress.Suite = routes_list.Records[0].Suite;
                    providerAddress.Latitude = ToSingle(routes_list.Records[0].Latitude);
                    providerAddress.Longitude = ToSingle(routes_list.Records[0].Longitude);
                }
                return providerAddress;
            }
            catch (Exception ex)
            {                
                LogFile.AddException("Melissa melissaApi", ex.Message);
                return null;
            }
        }

        public static float ToSingle(double? value)
        {
            return (float)value;
        }
    }
}