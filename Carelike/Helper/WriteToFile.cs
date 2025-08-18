using Carelike.Helper;
using Carelike.Models.AdminModel;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Carelike.Models.Helper
{
    public class WriteToFile
    {


        //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [Start] [Modification]
        //public void WriteToFileTextFileEpic2018(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename, bool isExpired = false)
        public void WriteToFileTextFileEpic2018(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename, bool UsEqualsOne, bool Hide77031, bool HidePreferred,  bool isExpired = false)
        //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [End] [Modification]
        {
            int i = 0;
            try
            {
                var path = General.ImagePath() + "/Download/" + filename;
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine("##INI=EAF");
                    sw.WriteLine("##vendorIIT=" + epicId);
                }

                foreach (var item in epicDataContracts)
                {
                    i++;
                    if (i == 4051)
                    {
                        Console.Write(i);
                    }
                    List<string> providers = new List<string>();
                    providers.Add("1," + item.VendorID);
                    if (suppressQuotes)
                    {
                        providers.Add("2," + "" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "");
                        //providers.Add("27,3");
                        if (!without27)
                        {
                            providers.Add("27,3");
                        }
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        providers.Add("400," + "" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "");
                    }
                    else
                    {
                        providers.Add("2," + "\"" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "\"");
                        //providers.Add("27,3");
                        if (!without27)
                        {
                            providers.Add("27,3");
                        }
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        providers.Add("400," + "\"" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "\"");
                    }

                    providers.Add("410," + item.City);
                    providers.Add("420," + item.State);
                    //providers.Add("426," + item.Country);

                    //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [Start] [Modification]
                    if (!UsEqualsOne)
                    {
                        providers.Add("426," + (!string.IsNullOrEmpty(item.Country) ? item.Country : "1"));
                    }
                    else
                    {
                        if (item.Country == "US")
                        {
                            providers.Add("426,1");
                        }
                        else
                        {
                            providers.Add("426," + (!string.IsNullOrEmpty(country) ? country : item.Country));
                        }

                    }
                    //providers.Add("426," + (!string.IsNullOrEmpty(country) ? country : item.Country));


                    //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [End] [Modification]

                    //providers.Add("426,1");
                    providers.Add("430," + item.ZIPCode);
                    if (item.Phone != null && item.Phone.Trim() != "")
                    {

                        providers.Add($"450,{GetNumber(item.Phone):###-###-####}");
                    }
                    if (item.SecureFaxNumber != null && item.SecureFaxNumber.Trim() != "")
                    {
                        providers.Add($"490,{Convert.ToInt64(item.SecureFaxNumber):###-###-####}");
                    }
                    else if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    {
                        providers.Add($"490,{Convert.ToInt64(item.FaxNumber):###-###-####}");
                    }

                    //if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    //{
                    //    providers.Add($"490,{GetNumber(item.FaxNumber):###-###-####}");
                    //}
                    providers.Add($"8925,Carelike");
                    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                    if (!without5005)
                    {
                        providers.Add("5005," + item.VendorID);
                    }
                    //if (isExpired)
                    // {

                    string sta = item.Active == true ? "Y" : "N";

                    //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [Start] [Modification]
                    if (!Hide77031)
                    {
                        providers.Add("77031," + sta);
                    }
                   
                    //providers.Add("77031," + sta);
                    //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [End] [Modification]


                    //}

                    if (item.Specialties.Split(',').Count() > 1)
                    {
                        foreach (var special in item.Specialties.Split(','))
                        {
                            providers.Add("77035," + special.ToString().Trim());
                        }
                    }
                    else
                    {
                        providers.Add("77035," + item.Specialties);
                    }
                    //providers.Add("77031," + item.IsBusiness);
                    File.AppendAllLines(path, providers);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2018", ex.Message);
            }
        }

        public void WriteToFileExcelFileEpic2018(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename, bool isExpired = false)
        {

            try
            {
                var path = General.ImagePath() + "/Download/" + filename;

                ExcelPackage excel = new ExcelPackage();

                // name of the sheet
                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

                workSheet.Cells[1, 1].Value = "##INI=EAF";
                workSheet.Cells[2, 1].Value = "##vendorIIT=" + epicId;

                workSheet.Cells[4, 1].Value = "1";
                workSheet.Cells[4, 2].Value = "2";
                workSheet.Cells[4, 3].Value = "27";
                workSheet.Cells[4, 4].Value = "400";
                workSheet.Cells[4, 5].Value = "410";
                workSheet.Cells[4, 6].Value = "420";
                workSheet.Cells[4, 7].Value = "426";
                workSheet.Cells[4, 8].Value = "430";
                workSheet.Cells[4, 9].Value = "450";
                workSheet.Cells[4, 10].Value = "490";
                workSheet.Cells[4, 11].Value = "8925";
                workSheet.Cells[4, 12].Value = "5005";
                workSheet.Cells[4, 13].Value = "77031";
                workSheet.Cells[4, 14].Value = "77035";

                int i = 5;
                suppressQuotes = isExpired ? true : suppressQuotes;
                foreach (var item in epicDataContracts)
                {
                    if (isExpired)
                    {
                        workSheet.Cells[i, 1].Value = item.VendorID;
                        if (suppressQuotes)
                        {
                            workSheet.Cells[i, 2].Value = item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                            //providers.Add("27,3");
                            if (!without27)
                            {
                                workSheet.Cells[i, 3].Value = 3;
                            }
                            //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                            workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                        }
                        else
                        {
                            workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                            //providers.Add("27,3");
                            if (!without27)
                            {
                                workSheet.Cells[i, 3].Value = 3;
                            }
                            //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                            workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                        }

                        workSheet.Cells[i, 5].Value = item.City;
                        workSheet.Cells[i, 6].Value = item.State;
                        //providers.Add("426," + item.Country);
                        workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                        //providers.Add("426,1");
                        workSheet.Cells[i, 8].Value = item.ZIPCode.Length > 5 ? $"{item.ZIPCode.Substring(0, 5)}-{item.ZIPCode.Substring(5)}" : item.ZIPCode;
                        if (item.Phone != null && item.Phone.Trim() != "")
                        {

                            workSheet.Cells[i, 9].Value = $"{GetNumber(item.Phone):###-###-####}";
                        }
                        if (item.SecureFaxNumber != null && item.SecureFaxNumber.Trim() != "")
                        {
                            workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.SecureFaxNumber):###-###-####}";
                        }
                        else if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                        {
                            workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                        }

                        //if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                        //{
                        //    providers.Add($"490,{GetNumber(item.FaxNumber):###-###-####}");
                        //}
                        workSheet.Cells[i, 11].Value = "Carelike";
                        //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                        if (!without5005)
                        {
                            workSheet.Cells[i, 12].Value = item.VendorID;
                        }

                        string sta = item.Active == true ? "Y" : "N";
                        workSheet.Cells[i, 13].Value = sta;
                        //if (isExpired)
                        //{
                        //    workSheet.Cells[i, 13].Value = "N";
                        //}

                        workSheet.Cells[i, 14].Value = item.Specialties.Replace(",", "\n");



                        i = i + 1;

                    }
                    #region MyRegion
                    else
                    {
                        if (item.Specialties.Split(',').Count() > 1)
                        {
                            foreach (var special in item.Specialties.Split(','))
                            {

                                workSheet.Cells[i, 1].Value = item.VendorID;
                                if (suppressQuotes)
                                {
                                    workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                                    //providers.Add("27,3");
                                    if (!without27)
                                    {
                                        workSheet.Cells[i, 3].Value = 3;
                                    }
                                    //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                                    workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                                }
                                else
                                {
                                    workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                                    //providers.Add("27,3");
                                    if (!without27)
                                    {
                                        workSheet.Cells[i, 3].Value = 3;
                                    }
                                    //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                                    workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                                }

                                workSheet.Cells[i, 5].Value = item.City;
                                workSheet.Cells[i, 6].Value = item.State;
                                //providers.Add("426," + item.Country);
                                workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                                //providers.Add("426,1");
                                workSheet.Cells[i, 8].Value = item.ZIPCode;
                                if (item.Phone != null && item.Phone.Trim() != "")
                                {

                                    workSheet.Cells[i, 9].Value = $"{GetNumber(item.Phone):###-###-####}";
                                }
                                if (item.SecureFaxNumber != null && item.SecureFaxNumber.Trim() != "")
                                {
                                    workSheet.Cells[i, 10].Value = $"{ Convert.ToInt64(item.SecureFaxNumber):###-###-####}";
                                }
                                else if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                                {
                                    workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                                }

                                //if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                                //{
                                //    providers.Add($"490,{GetNumber(item.FaxNumber):###-###-####}");
                                //}
                                workSheet.Cells[i, 11].Value = "Carelike";
                                //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                                if (!without5005)
                                {
                                    workSheet.Cells[i, 12].Value = item.VendorID;
                                }
                                string sta = item.Active == true ? "Y" : "N";
                                workSheet.Cells[i, 13].Value = sta;
                                //if (isExpired)
                                //{
                                //    workSheet.Cells[i, 13].Value = "N";
                                //}

                                workSheet.Cells[i, 14].Value = special.ToString().Trim();




                                i = i + 1;
                            }
                        }
                        else
                        {

                            workSheet.Cells[i, 1].Value = item.VendorID;
                            if (suppressQuotes)
                            {
                                workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length));
                                //providers.Add("27,3");
                                if (!without27)
                                {
                                    workSheet.Cells[i, 3].Value = 3;
                                }
                                //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                                workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                            }
                            else
                            {
                                workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                                //providers.Add("27,3");
                                if (!without27)
                                {
                                    workSheet.Cells[i, 3].Value = 3;
                                }
                                //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                                workSheet.Cells[i, 4].Value = item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                            }

                            workSheet.Cells[i, 5].Value = item.City;
                            workSheet.Cells[i, 6].Value = item.State;
                            //providers.Add("426," + item.Country);
                            workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                            //providers.Add("426,1");
                            workSheet.Cells[i, 8].Value = item.ZIPCode.Length > 5 ? $"{item.ZIPCode.Substring(0, 5)}-{item.ZIPCode.Substring(5)}" : item.ZIPCode;
                            if (item.Phone != null && item.Phone.Trim() != "")
                            {

                                workSheet.Cells[i, 9].Value = $"{GetNumber(item.Phone):###-###-####}";
                            }
                            if (item.SecureFaxNumber != null && item.SecureFaxNumber.Trim() != "")
                            {
                                workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.SecureFaxNumber):###-###-####}";
                            }
                            else if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                            {
                                workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                            }

                            //if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                            //{
                            //    providers.Add($"490,{GetNumber(item.FaxNumber):###-###-####}");
                            //}
                            workSheet.Cells[i, 11].Value = "Carelike";
                            //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                            if (!without5005)
                            {
                                workSheet.Cells[i, 12].Value = item.VendorID;
                            }
                            string sta = item.Active == true ? "Y" : "N";
                            workSheet.Cells[i, 13].Value = sta;
                            //if (isExpired)
                            //{
                            //    workSheet.Cells[i, 13].Value = "N";
                            //}

                            workSheet.Cells[i, 14].Value = item.Specialties;


                            i = i + 1;
                        }
                    }
                    #endregion

                    // Create excel file on physical disk 

                }
                if (isExpired)
                {
                    workSheet.Column(7).Hidden = true;
                    workSheet.Column(14).Style.WrapText = true;
                }

                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                FileStream objFileStrm = File.Create(path);
                objFileStrm.Close();
                //providers.Add("77031," + item.IsBusiness);
                File.WriteAllBytes(path, excel.GetAsByteArray());
                //File.AppendAllLines(path, providers);
                //Close Excel package
                excel.Dispose();
                //File.AppendAllLines(path, providers);
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2018", ex.Message);
            }
        }

        public void WriteToFileTextFileEpic2017(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename, bool isExpired = false)
        {
            try
            {
                var path = General.ImagePath() + "/Download/" + filename;
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                using (var sw = File.CreateText(path))
                {
                    sw.WriteLine("##INI=EAF");
                    sw.WriteLine("##vendorIIT=" + epicId);
                }
                foreach (var item in epicDataContracts)
                {
                    List<string> providers = new List<string>();
                    providers.Add("1," + item.VendorID);
                    if (suppressQuotes)
                    {
                        providers.Add("2," + "" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "");
                        if (!without27)
                        {
                            providers.Add("27,3");
                        }
                        //providers.Add("27,3");
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        providers.Add("400," + "" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "");
                    }
                    else
                    {
                        providers.Add("2," + "\"" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "\"");
                        if (!without27)
                        {
                            providers.Add("27,3");
                        }
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        providers.Add("400," + "\"" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "\"");
                    }

                    providers.Add("410," + item.City);
                    providers.Add("420," + item.State);
                    providers.Add("426," + (!string.IsNullOrEmpty(country) ? country : item.Country));
                    //providers.Add("426,1");
                    providers.Add("430," + item.ZIPCode);
                    if (item.Phone != null && item.Phone.Trim() != "")
                    {
                        providers.Add($"450,{Convert.ToInt64(item.Phone):###-###-####}");
                    }
                    if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    {
                        providers.Add($"490,{Convert.ToInt64(item.FaxNumber):###-###-####}");
                    }
                    //providers.Add(item.Phone != null && item.Phone.Trim() != "" ? $"450,{Convert.ToInt64(item.Phone):###-###-####}" : "450,");
                    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");

                    if (!without5005)
                    {
                        providers.Add("5005," + item.VendorID);
                    }
                    if (item.Specialties.Split(',').Count() > 1)
                    {
                        foreach (var special in item.Specialties.Split(','))
                        {
                            providers.Add("77030," + special.ToString().Trim());
                        }
                    }
                    else
                    {
                        providers.Add("77030," + item.Specialties);
                    }

                    if (isExpired)
                    {
                        providers.Add("77031," + "N");
                    }

                    File.AppendAllLines(path, providers);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2017", ex.Message);
            }
        }

        public void WriteToFileExcelFileEpic2017(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename, bool isExpired = false)
        {
            try
            {
                var path = General.ImagePath() + "/Download/" + filename;

                ExcelPackage excel = new ExcelPackage();

                // name of the sheet
                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

                workSheet.Cells[1, 1].Value = "##INI=EAF";
                workSheet.Cells[2, 1].Value = "##vendorIIT=";


                workSheet.Cells[4, 1].Value = "1";
                workSheet.Cells[4, 2].Value = "2";
                workSheet.Cells[4, 3].Value = "27";
                workSheet.Cells[4, 4].Value = "400";
                workSheet.Cells[4, 5].Value = "410";
                workSheet.Cells[4, 6].Value = "420";
                workSheet.Cells[4, 7].Value = "426";
                workSheet.Cells[4, 8].Value = "430";
                workSheet.Cells[4, 9].Value = "450";
                workSheet.Cells[4, 10].Value = "490";
                workSheet.Cells[4, 11].Value = "5005";
                workSheet.Cells[4, 12].Value = "77030";
                workSheet.Cells[4, 13].Value = "77031";

                int i = 5;
                foreach (var item in epicDataContracts)
                {
                    if (item.Specialties.Split(',').Count() > 1)
                    {
                        foreach (var special in item.Specialties.Split(','))
                        {
                            workSheet.Cells[i, 1].Value = item.VendorID;
                            if (suppressQuotes)
                            {
                                workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                                if (!without27)
                                {
                                    workSheet.Cells[i, 3].Value = 3;
                                }
                                //providers.Add("27,3");
                                //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                                workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                            }
                            else
                            {
                                workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                                if (!without27)
                                {
                                    workSheet.Cells[i, 3].Value = 3;
                                }
                                //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                                workSheet.Cells[i, 4].Value = item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                            }

                            workSheet.Cells[i, 5].Value = item.City;
                            workSheet.Cells[i, 6].Value = item.State;
                            workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                            //providers.Add("426,1");
                            workSheet.Cells[i, 8].Value = item.ZIPCode.Length > 5 ? $"{item.ZIPCode.Substring(0, 5)}-{item.ZIPCode.Substring(5)}" : item.ZIPCode;
                            if (item.Phone != null && item.Phone.Trim() != "")
                            {
                                workSheet.Cells[i, 9].Value = $"{ Convert.ToInt64(item.Phone):###-###-####}";
                            }
                            if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                            {
                                workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                            }
                            //providers.Add(item.Phone != null && item.Phone.Trim() != "" ? $"450,{Convert.ToInt64(item.Phone):###-###-####}" : "450,");
                            //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");

                            if (!without5005)
                            {
                                workSheet.Cells[i, 11].Value = item.VendorID;
                            }
                            workSheet.Cells[i, 12].Value = special.ToString().Trim();
                            string sta = item.Active == true ? "Y" : "N";
                            workSheet.Cells[i, 13].Value = sta;
                            //workSheet.Cells[i, 13].Value = "N";
                            i = i + 1;
                        }
                    }
                    else
                    {
                        workSheet.Cells[i, 1].Value = item.VendorID;
                        if (suppressQuotes)
                        {
                            workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                            if (!without27)
                            {
                                workSheet.Cells[i, 3].Value = 3;
                            }
                            //providers.Add("27,3");
                            //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                            workSheet.Cells[i, 4].Value = item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length));
                        }
                        else
                        {
                            workSheet.Cells[i, 2].Value = item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                            if (!without27)
                            {
                                workSheet.Cells[i, 3].Value = 3;
                            }
                            //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                            workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                        }

                        workSheet.Cells[i, 5].Value = item.City;
                        workSheet.Cells[i, 6].Value = item.State;
                        workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                        //providers.Add("426,1");
                        workSheet.Cells[i, 8].Value = item.ZIPCode.Length > 5 ? $"{item.ZIPCode.Substring(0, 5)}-{item.ZIPCode.Substring(5)}" : item.ZIPCode;
                        if (item.Phone != null && item.Phone.Trim() != "")
                        {
                            workSheet.Cells[i, 9].Value = $"{ Convert.ToInt64(item.Phone):###-###-####}";
                        }
                        if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                        {
                            workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                        }
                        //providers.Add(item.Phone != null && item.Phone.Trim() != "" ? $"450,{Convert.ToInt64(item.Phone):###-###-####}" : "450,");
                        //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");

                        if (!without5005)
                        {
                            workSheet.Cells[i, 11].Value = item.VendorID;
                        }
                        workSheet.Cells[i, 12].Value = item.Specialties;
                        string sta = item.Active == true ? "Y" : "N";
                        workSheet.Cells[i, 13].Value = sta;
                        //workSheet.Cells[i, 13].Value = "N";
                        i = i + 1;
                    }


                }

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                // Create excel file on physical disk 
                FileStream objFileStrm = File.Create(path);
                objFileStrm.Close();
                //providers.Add("77031," + item.IsBusiness);
                File.WriteAllBytes(path, excel.GetAsByteArray());
                //File.AppendAllLines(path, providers);
                //Close Excel package
                excel.Dispose();
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2017", ex.Message);
            }
        }

        public string WriteJsonPostDataEpic2018(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool without27, string country, out int totalData)
        {
            string postData = "";
            totalData = 0;
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.Append("{\"Data\": [");
                sb.AppendLine("\"##INI=EAF\",");
                sb.AppendLine("\"##vendorIIT=" + epicId + "\",");
                foreach (var item in epicDataContracts)
                {
                    sb.AppendLine("\"1," + item.VendorID + "\",");
                    sb.AppendLine("\"2," + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "\",");
                    //sb.AppendLine("\"27,3\",");
                    if (!without27)
                    {
                        sb.AppendLine("\"27,3\",");
                    }
                    //sb.AppendLine(item.CMSID != null ? "7," + item.CMSID : "7,");
                    sb.AppendLine("\"400," + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "\",");
                    sb.AppendLine("\"410," + item.City + "\",");
                    sb.AppendLine("\"420," + item.State + "\",");
                    //sb.AppendLine("426," + item.Country);
                    //sb.AppendLine("\"426,1\",");
                    sb.AppendLine("\"426," + (!string.IsNullOrEmpty(country) ? country : item.Country) + "\",");
                    sb.AppendLine("\"430," + item.ZIPCode + "\",");

                    if (item.Phone != null && item.Phone.Trim() != "" && Regex.IsMatch(item.Phone, @"\d"))
                    {
                        sb.AppendLine($"\"450,{GetNumber(item.Phone):###-###-####}" + "\",");
                    }
                    if (item.FaxNumber != null && item.FaxNumber.Trim() != "" && Regex.IsMatch(item.FaxNumber, @"\d"))
                    {
                        sb.AppendLine($"\"490,{GetNumber(item.FaxNumber):###-###-####}" + "\",");
                    }
                    //sb.AppendLine(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                    if (!without5005)
                    {
                        sb.AppendLine("\"5005," + item.VendorID + "\",");
                    }
                    if (item.Specialties.Split(',').Count() > 1)
                    {
                        foreach (var special in item.Specialties.Split(','))
                        {
                            sb.AppendLine("\"77035," + special.ToString().Trim() + "\",");
                        }
                    }
                    else
                    {
                        sb.AppendLine("\"77035," + item.Specialties + "\",");
                    }
                    //sb.AppendLine("77031," + item.IsBusiness);
                    totalData++;
                    //File.AppendAllLines("", providers);
                }
                //sb.Append("]}");
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2018", ex.Message);
            }
            postData = sb.ToString().Trim();
            postData = postData.Trim().TrimEnd('\n');
            postData = postData.Trim().TrimEnd('\r');
            postData = postData.Trim().TrimEnd(',');
            postData = postData.Trim() + "]}";
            return postData;
        }

        public string WriteJsonPostDataEpic2017(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool without27, string country, out int totalData)
        {
            string postData = "";
            totalData = 0;
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.Append("{\"Data\": [");
                sb.AppendLine("\"##INI=EAF\",");
                sb.AppendLine("\"##vendorIIT=" + epicId + "\",");
                foreach (var item in epicDataContracts)
                {
                    List<string> providers = new List<string>();
                    sb.AppendLine("\"1," + item.VendorID + "\",");
                    sb.AppendLine("\"2," + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "\",");
                    //sb.AppendLine("\"27,3\",");
                    if (!without27)
                    {
                        sb.AppendLine("\"27,3\",");
                    }
                    //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                    sb.AppendLine("\"400," + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "\",");
                    sb.AppendLine("\"410," + item.City + "\",");
                    sb.AppendLine("\"420," + item.State + "\",");
                    //providers.Add("426," + item.Country);
                    //sb.AppendLine("\"426,1\",");
                    sb.AppendLine("\"426," + (!string.IsNullOrEmpty(country) ? country : item.Country) + "\",");
                    sb.AppendLine("\"430," + item.ZIPCode + "\",");
                    if (item.Phone != null && item.Phone.Trim() != "")
                    {
                        sb.AppendLine($"\"450,{Convert.ToInt64(item.Phone):###-###-####}" + "\",");
                    }
                    if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    {
                        sb.AppendLine($"\"490,{Convert.ToInt64(item.FaxNumber):###-###-####}" + "\",");
                    }
                    //providers.Add(item.Phone != null && item.Phone.Trim() != "" ? $"450,{Convert.ToInt64(item.Phone):###-###-####}" : "450,");
                    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                    if (!without5005)
                    {
                        sb.AppendLine("\"5005," + item.VendorID + "\",");
                    }
                    if (item.Specialties.Split(',').Count() > 1)
                    {
                        foreach (var special in item.Specialties.Split(','))
                        {
                            sb.AppendLine("\"77030," + special.ToString().Trim() + "\",");
                        }
                    }
                    else
                    {
                        sb.AppendLine("\"77030," + item.Specialties + "\",");
                    }
                    //providers.Add("77031," + item.IsBusiness);
                    totalData++;
                }
                //sb.Append("]}");
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteJsonPostDataEpic2017", ex.Message);
            }
            postData = sb.ToString().Trim();
            postData = postData.Trim().TrimEnd('\n');
            postData = postData.Trim().TrimEnd('\r');
            postData = postData.Trim().TrimEnd(',');
            postData = postData.Trim() + "]}";
            return postData;
        }


        public void WriteToFileExcelColumnFileEpic2017(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename)
        {
            try
            {
                var path = General.ImagePath() + "/Download/" + filename;

                ExcelPackage excel = new ExcelPackage();

                // name of the sheet
                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

                workSheet.Cells[1, 1].Value = "##INI=EAF";
                workSheet.Cells[2, 1].Value = "##vendorIIT=";


                workSheet.Cells[4, 1].Value = "1";
                workSheet.Cells[4, 2].Value = "2";
                workSheet.Cells[4, 3].Value = "27";
                workSheet.Cells[4, 4].Value = "400";
                workSheet.Cells[4, 5].Value = "410";
                workSheet.Cells[4, 6].Value = "420";
                workSheet.Cells[4, 7].Value = "426";
                workSheet.Cells[4, 8].Value = "430";
                workSheet.Cells[4, 9].Value = "450";
                workSheet.Cells[4, 10].Value = "490";
                workSheet.Cells[4, 11].Value = "5005";
                int specialtyCount = epicDataContracts.Select(e => e.Specialties.Split(',').Count()).Max();
                for (int j = 0; j < specialtyCount; j++)
                {
                    workSheet.Cells[4, (j + 12)].Value = "77030";
                }


                int i = 5;
                foreach (var item in epicDataContracts)
                {
                    //if (item.Specialties.Split(',').Count() > 1)
                    //{
                    //    foreach (var special in item.Specialties.Split(','))
                    //    {
                    workSheet.Cells[i, 1].Value = item.VendorID;
                    if (suppressQuotes)
                    {
                        workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                        if (!without27)
                        {
                            workSheet.Cells[i, 3].Value = 3;
                        }
                        //providers.Add("27,3");
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                    }
                    else
                    {
                        workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                        if (!without27)
                        {
                            workSheet.Cells[i, 3].Value = 3;
                        }
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                    }

                    workSheet.Cells[i, 5].Value = item.City;
                    workSheet.Cells[i, 6].Value = item.State;
                    workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                    //providers.Add("426,1");
                    workSheet.Cells[i, 8].Value = item.ZIPCode.Length > 5 ? $"{item.ZIPCode.Substring(0, 5)}-{item.ZIPCode.Substring(5)}" : item.ZIPCode;
                    if (item.Phone != null && item.Phone.Trim() != "")
                    {
                        workSheet.Cells[i, 9].Value = $"{ Convert.ToInt64(item.Phone):###-###-####}";
                    }
                    if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    {
                        workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                    }
                    //providers.Add(item.Phone != null && item.Phone.Trim() != "" ? $"450,{Convert.ToInt64(item.Phone):###-###-####}" : "450,");
                    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");

                    if (!without5005)
                    {
                        workSheet.Cells[i, 11].Value = item.VendorID;
                    }

                    for (int k = 0; k < item.Specialties.Split(',').Count(); k++)
                    {
                        workSheet.Cells[i, (k + 12)].Value = item.Specialties.Split(',')[k];
                    }

                    i = i + 1;
                    //    }
                    //}
                    //else
                    //{
                    //    workSheet.Cells[i, 1].Value = item.VendorID;
                    //    if (suppressQuotes)
                    //    {
                    //        workSheet.Cells[i, 2].Value = "" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "";
                    //        if (!without27)
                    //        {
                    //            workSheet.Cells[i, 3].Value = 3;
                    //        }
                    //        //providers.Add("27,3");
                    //        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                    //        workSheet.Cells[i, 4].Value = "" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "";
                    //    }
                    //    else
                    //    {
                    //        workSheet.Cells[i, 2].Value = "\"" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "\"";
                    //        if (!without27)
                    //        {
                    //            workSheet.Cells[i, 3].Value = 3;
                    //        }
                    //        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                    //        workSheet.Cells[i, 4].Value = "\"" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "\"";
                    //    }

                    //    workSheet.Cells[i, 5].Value = item.City;
                    //    workSheet.Cells[i, 6].Value = item.State;
                    //    workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                    //    //providers.Add("426,1");
                    //    workSheet.Cells[i, 8].Value = item.ZIPCode;
                    //    if (item.Phone != null && item.Phone.Trim() != "")
                    //    {
                    //        workSheet.Cells[i, 9].Value = $"{ Convert.ToInt64(item.Phone):###-###-####}";
                    //    }
                    //    if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    //    {
                    //        workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                    //    }
                    //    //providers.Add(item.Phone != null && item.Phone.Trim() != "" ? $"450,{Convert.ToInt64(item.Phone):###-###-####}" : "450,");
                    //    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");

                    //    if (!without5005)
                    //    {
                    //        workSheet.Cells[i, 11].Value = item.VendorID;
                    //    }
                    //    workSheet.Cells[i, 12].Value = item.Specialties;
                    //    i = i + 1;
                    //}


                }

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                // Create excel file on physical disk 
                FileStream objFileStrm = File.Create(path);
                objFileStrm.Close();
                //providers.Add("77031," + item.IsBusiness);
                File.WriteAllBytes(path, excel.GetAsByteArray());
                //File.AppendAllLines(path, providers);
                //Close Excel package
                excel.Dispose();
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2017", ex.Message);
            }
        }

        public void WriteToFileExcelColumnFileEpic2018(List<EpicDataContract> epicDataContracts, string epicId, bool without5005, bool suppressQuotes, bool without27, string country, string filename)
        {

            try
            {
                var path = General.ImagePath() + "/Download/" + filename;

                ExcelPackage excel = new ExcelPackage();

                // name of the sheet
                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

                workSheet.Cells[1, 1].Value = "##INI=EAF";
                workSheet.Cells[2, 1].Value = "##vendorIIT=" + epicId;

                workSheet.Cells[4, 1].Value = "1";
                workSheet.Cells[4, 2].Value = "2";
                workSheet.Cells[4, 3].Value = "27";
                workSheet.Cells[4, 4].Value = "400";
                workSheet.Cells[4, 5].Value = "410";
                workSheet.Cells[4, 6].Value = "420";
                workSheet.Cells[4, 7].Value = "426";
                workSheet.Cells[4, 8].Value = "430";
                workSheet.Cells[4, 9].Value = "450";
                workSheet.Cells[4, 10].Value = "490";
                workSheet.Cells[4, 11].Value = "8925";
                workSheet.Cells[4, 12].Value = "5005";
                int specialtyCount = epicDataContracts.Select(e => e.Specialties.Split(',').Count()).Max();
                for (int j = 0; j < specialtyCount; j++)
                {
                    workSheet.Cells[4, (j + 13)].Value = "77035";
                }


                int i = 5;

                foreach (var item in epicDataContracts)
                {

                    //if (item.Specialties.Split(',').Count() > 1)
                    //{
                    //    foreach (var special in item.Specialties.Split(','))
                    //    {

                    #region MyRegion
                    workSheet.Cells[i, 1].Value = item.VendorID;
                    if (suppressQuotes)
                    {
                        workSheet.Cells[i, 2].Value =  item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                        //providers.Add("27,3");
                        if (!without27)
                        {
                            workSheet.Cells[i, 3].Value = 3;
                        }
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        workSheet.Cells[i, 4].Value =  item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                    }
                    else
                    {
                        workSheet.Cells[i, 2].Value = item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) ;
                        //providers.Add("27,3");
                        if (!without27)
                        {
                            workSheet.Cells[i, 3].Value = 3;
                        }
                        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                        workSheet.Cells[i, 4].Value = item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) ;
                    }

                    workSheet.Cells[i, 5].Value = item.City;
                    workSheet.Cells[i, 6].Value = item.State;
                    //providers.Add("426," + item.Country);
                    workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                    //providers.Add("426,1");
                    workSheet.Cells[i, 8].Value = item.ZIPCode.Length > 5 ? $"{item.ZIPCode.Substring(0, 5)}-{item.ZIPCode.Substring(5)}" : item.ZIPCode;
                    if (item.Phone != null && item.Phone.Trim() != "")
                    {

                        workSheet.Cells[i, 9].Value = $"{GetNumber(item.Phone):###-###-####}";
                    }
                    if (item.SecureFaxNumber != null && item.SecureFaxNumber.Trim() != "")
                    {
                        workSheet.Cells[i, 10].Value = $"{ Convert.ToInt64(item.SecureFaxNumber):###-###-####}";
                    }
                    else if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    {
                        workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                    }

                    //if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    //{
                    //    providers.Add($"490,{GetNumber(item.FaxNumber):###-###-####}");
                    //}
                    workSheet.Cells[i, 11].Value = "Carelike";
                    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                    if (!without5005)
                    {
                        workSheet.Cells[i, 12].Value = item.VendorID;
                    }
                    #endregion


                    for (int k = 0; k < item.Specialties.Split(',').Count(); k++)
                    {
                        workSheet.Cells[i, (k + 13)].Value = item.Specialties.Split(',')[k];
                    }





                    i = i + 1;
                    //    }
                    //}
                    //else
                    //{

                    //    workSheet.Cells[i, 1].Value = item.VendorID;
                    //    if (suppressQuotes)
                    //    {
                    //        workSheet.Cells[i, 2].Value = "" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "";
                    //        //providers.Add("27,3");
                    //        if (!without27)
                    //        {
                    //            workSheet.Cells[i, 3].Value = 3;
                    //        }
                    //        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                    //        workSheet.Cells[i, 4].Value = "" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "";
                    //    }
                    //    else
                    //    {
                    //        workSheet.Cells[i, 2].Value = "\"" + item.Name.Substring(0, (item.Name.Length > 80 ? 80 : item.Name.Length)) + "\"";
                    //        //providers.Add("27,3");
                    //        if (!without27)
                    //        {
                    //            workSheet.Cells[i, 3].Value = 3;
                    //        }
                    //        //providers.Add(item.CMSID != null ? "7," + item.CMSID : "7,");
                    //        workSheet.Cells[i, 4].Value = "\"" + item.StreetAddress.Substring(0, (item.StreetAddress.Length > 80 ? 80 : item.StreetAddress.Length)) + "\"";
                    //    }

                    //    workSheet.Cells[i, 5].Value = item.City;
                    //    workSheet.Cells[i, 6].Value = item.State;
                    //    //providers.Add("426," + item.Country);
                    //    workSheet.Cells[i, 7].Value = (!string.IsNullOrEmpty(country) ? country : item.Country);
                    //    //providers.Add("426,1");
                    //    workSheet.Cells[i, 8].Value = item.ZIPCode;
                    //    if (item.Phone != null && item.Phone.Trim() != "")
                    //    {

                    //        workSheet.Cells[i, 9].Value = $"{GetNumber(item.Phone):###-###-####}";
                    //    }
                    //    if (item.SecureFaxNumber != null && item.SecureFaxNumber.Trim() != "")
                    //    {
                    //        workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.SecureFaxNumber):###-###-####}";
                    //    }
                    //    else if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    //    {
                    //        workSheet.Cells[i, 10].Value = $"{Convert.ToInt64(item.FaxNumber):###-###-####}";
                    //    }

                    //    //if (item.FaxNumber != null && item.FaxNumber.Trim() != "")
                    //    //{
                    //    //    providers.Add($"490,{GetNumber(item.FaxNumber):###-###-####}");
                    //    //}
                    //    workSheet.Cells[i, 11].Value = "Carelike";
                    //    //providers.Add(item.FaxNumber != null && item.FaxNumber.Trim() != "" ? $"490,{Convert.ToInt64(item.Phone):###-###-####}" : "490,");
                    //    if (!without5005)
                    //    {
                    //        workSheet.Cells[i, 12].Value = item.VendorID;
                    //    }



                    //    workSheet.Cells[i, 13].Value = item.Specialties;


                    //    i = i + 1;
                    //}


                    // Create excel file on physical disk 

                }
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                FileStream objFileStrm = File.Create(path);
                objFileStrm.Close();
                //providers.Add("77031," + item.IsBusiness);
                File.WriteAllBytes(path, excel.GetAsByteArray());
                //File.AppendAllLines(path, providers);
                //Close Excel package
                excel.Dispose();
                //File.AppendAllLines(path, providers);
            }
            catch (Exception ex)
            {
                LogFile.AddException("WriteToFile WriteToFileTextFileEpic2018", ex.Message);
            }
        }


        private long GetNumber(string a)
        {

            string b = string.Empty;

            for (int i = 0; i < a.Length; i++)
            {
                if (Char.IsDigit(a[i]))
                {
                    b += a[i];
                }
            }

            if (b.Length > 0)
            {
                return long.Parse(b);
            }
            return 0;
        }
    }
}
