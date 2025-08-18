using Carelike.Helper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class ArthritisController : Controller
    {
        //
        // GET: /Arthritis/
        public ActionResult Upload()
        {
            Session["WhitelistImage"] = "..\\Content\\images\\avatar.jpg";
            return View();
        }
        #region Save Uploaded File
        [HttpPost]
        public ActionResult UploadFile()
        {
            bool flag = false;
            string filename = "";
            try
            {
                var count = 0;

                foreach (var file in Request.Files.Cast<string>().Select(fileName => Request.Files[fileName]).Where(file => file != null))
                {
                    if (file.ContentLength > 0)
                    {
                        var fileExtention = Path.GetExtension(file.FileName);

                        if (fileExtention != null)
                        {
                            var pathString = Path.Combine(@"C:\App\Prod\ARF_Datafiles\Events");
                            var path = string.Format("{0}\\{1}", pathString, file.FileName);
                            file.SaveAs(path);
                            count++;
                        }
                    }
                }

                ExecuteBatchFile(@"C:\App\Prod\ARF_Datafiles\Events", "EventAuto.bat");

                DirectoryInfo info = new DirectoryInfo(@"C:\App\\Prod\Lucene Indexer\");
                FileInfo[] files = info.GetFiles().OrderByDescending(p => p.CreationTime).ToArray();

                if (files.Any())
                {
                    filename = files.FirstOrDefault().Name;
                }
                if (!System.IO.Directory.Exists(Server.MapPath("/Arthritis/FileLog")))
                {
                    System.IO.Directory.CreateDirectory(Server.MapPath("/Arthritis/FileLog"));
                }
                System.IO.File.Copy(@"C:\App\Prod\Lucene Indexer\" + filename, Server.MapPath("/Arthritis/FileLog/" + filename), true);
                filename = "/Arthritis/FileLog/" + filename;
                //C:\App\Prod\Lucene Indexer

                flag = true;
            }
            catch (Exception ex)
            {
                flag = false;
                LogFile.AddException("ArthritisController Upload", ex.Message);
            }
            return Json(new { flag, filename }, JsonRequestBehavior.AllowGet);
        }

        private static void ExecuteBatchFile(string FilePath, string filename)
        {
            Process proc = null;
            try
            {
                string batDir = string.Format(FilePath);
                var psi = new ProcessStartInfo();
                psi.CreateNoWindow = true; //This hides the dos-style black window that the command prompt usually shows
                psi.Verb = "runas"; //This is what actually runs the command as administrator                
                proc = new Process();
                proc.StartInfo = psi;
                proc.StartInfo.WorkingDirectory = batDir;
                proc.StartInfo.FileName = filename;
                proc.StartInfo.CreateNoWindow = false;
                proc.Start();
                proc.WaitForExit();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace.ToString());
            }
        }
        #endregion

    }
}