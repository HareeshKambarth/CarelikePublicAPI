using System.Text;
using Spire.Xls;

namespace Carelike.Helper
{
    public static class Csv
    {
        public static void ConvertToCsv(string path, string targetPath)
        {
            var workbook = new Workbook();
            workbook.LoadFromFile(path);
            var sheet = workbook.Worksheets[0];
            sheet.SaveToFile(targetPath, ",", Encoding.UTF8);
        }
    }
}