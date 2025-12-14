using Core.Sites.Libraries.Utilities;
using OfficeOpenXml;
using System.Collections.Generic;
using System.IO;

namespace Core.Sites.Libraries.Helpers
{
    public class ExportExcelHelper
    {
        public static FileResult Export<T>(List<T> datas, string name)
        {
            var result = new FileResult { FileName = name };
            using (var package = new ExcelPackage())
            {
                var epp = new EPPCell { };
                var ws = package.Workbook.Worksheets.Add(name);
                epp.OnWorksheet(ws);

                ws.Cells[1, 1].LoadFromCollection(datas, true);

                epp.OnCell(ws.Dimension.Start.Row, ws.Dimension.Start.Column, ws.Dimension.Start.Row, ws.Dimension.End.Column).StyleHeader();
                epp.OnCell(ws.Dimension.Start.Row, ws.Dimension.Start.Column, ws.Dimension.End.Row, ws.Dimension.End.Column).AllBorder();
                epp.AutoFitColumns();

                package.Save();
                result.Stream = new MemoryStream(package.GetAsByteArray());
            }
            return result;
        }
    }
}
