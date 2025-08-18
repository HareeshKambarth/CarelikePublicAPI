using Microsoft.Office.Core;
using Microsoft.Office.Interop.PowerPoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Carelike.Helper
{
    public static class ExtractPPT
    {
        public static void fnExtractPPT(string FilePath, int Id)
        {
            string directoryPath = General.ImagePath() + "/Upload/ResourceProvider/" + Id;
            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath);
            }

            Directory.CreateDirectory(directoryPath);

            var pptApplication = new ApplicationClass();
            Presentation pptPresentation = pptApplication.Presentations.Open(FilePath, MsoTriState.msoFalse,
            MsoTriState.msoFalse, MsoTriState.msoFalse);
            
            int index = 0;
            foreach (Slide s in pptPresentation.Slides)
            {
                s.Export(directoryPath + "/" + index + ".jpg", "jpg", 1920, 1080);
                index++;
            }

        }
    }
}