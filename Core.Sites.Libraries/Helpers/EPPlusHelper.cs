using Core.Business;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System;
using System.Drawing;
using System.IO;

namespace Core.Sites.Libraries.Helpers
{
    public static class EPPlusHelper
    {
        public static void SetAllBorder(this ExcelRange cell, ExcelBorderStyle borderStyle = ExcelBorderStyle.Thin)
        {
            cell.Style.Border.Top.Style = borderStyle;
            cell.Style.Border.Left.Style = borderStyle;
            cell.Style.Border.Right.Style = borderStyle;
            cell.Style.Border.Bottom.Style = borderStyle;
        }

        public static void SetBgColor(this ExcelRange cell, Color color)
        {
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(color);
        }
    }
    public class EPPCell
    {
        public ExcelRange Cell { private set; get; }
        public ExcelWorksheet Worksheet { private set; get; }

        public EPPCell OnWorksheet(ExcelWorksheet worksheet) { Worksheet = worksheet; return this; }
        public EPPCell OnCell(ExcelRange cell) { Cell = cell; return this; }
        public EPPCell OnCell(int row, int col) { Cell = Worksheet.Cells[row, col]; return this; }
        public EPPCell OnCell(int fromRow, int fromCol, int toRow, int toCol) { Cell = Worksheet.Cells[fromRow, fromCol, toRow, toCol]; return this; }

        public string GetAddress(int row, int col) => Worksheet.Cells[row, col].Address;

        public EPPCell BgColor(Color color) { PatternType(ExcelFillStyle.Solid); Cell.Style.Fill.BackgroundColor.SetColor(color); return this; }
        public EPPCell BgColor(string hex) => BgColor(ColorTranslator.FromHtml(hex));

        public EPPCell Color(Color color) { Cell.Style.Font.Color.SetColor(color); return this; }
        public EPPCell Color(string hex) => Color(ColorTranslator.FromHtml(hex));

        public EPPCell PatternType(ExcelFillStyle fillStyle) { Cell.Style.Fill.PatternType = fillStyle; return this; }
        public EPPCell BorderAround(ExcelBorderStyle borderStyle = ExcelBorderStyle.Thin) { Cell.Style.Border.BorderAround(borderStyle); return this; }
        public EPPCell Bold() { Cell.Style.Font.Bold = true; return this; }
        public EPPCell Merge() { Cell.Merge = true; return this; }

        public EPPCell HorizontalAlignment(ExcelHorizontalAlignment ha) { Cell.Style.HorizontalAlignment = ha; return this; }
        public EPPCell Right() { return HorizontalAlignment(ExcelHorizontalAlignment.Right); }
        public EPPCell Left() { return HorizontalAlignment(ExcelHorizontalAlignment.Left); }
        public EPPCell Center() { return HorizontalAlignment(ExcelHorizontalAlignment.Center); }

        public EPPCell Value(object value) { Cell.Value = value; return this; }
        public EPPCell Formula(string formula) { Cell.Formula = formula; Cell.Calculate(); return this; }
        public EPPCell AllBorder(ExcelBorderStyle borderStyle = ExcelBorderStyle.Thin)
        {
            Cell.Style.Border.Top.Style = borderStyle;
            Cell.Style.Border.Left.Style = borderStyle;
            Cell.Style.Border.Right.Style = borderStyle;
            Cell.Style.Border.Bottom.Style = borderStyle;
            return this;
        }

        public EPPCell Image(string file, int desiredWidth, Action<ExcelPicture, int> withPicture, int rowOffsetPixels = 2, int colOffsetPixels = 2)
        {
            file = Uri.UnescapeDataString(file);
            var fileInfo = new FileInfo(file);

            if (!fileInfo.Exists) return this;

            //int desiredWidth = 0; // Replace with the desired width in pixels
            int desiredHeight;
            using (var image = System.Drawing.Image.FromFile(file))
            {
                int originalWidth = image.Width;
                int originalHeight = image.Height;

                // Calculate the desired height based on the desired width and original aspect ratio
                double aspectRatio = (double)originalHeight / originalWidth;
                desiredHeight = (int)(desiredWidth * aspectRatio);
            }

            //if (maxWidth == 0) maxWidth = desiredWidth;
            //else if (desiredWidth > maxWidth) maxWidth = desiredWidth;

            var picture = Worksheet.Drawings.AddPicture($"pictureName{Cell.Address}", fileInfo);
            picture.SetSize(desiredWidth, desiredHeight);

            // if (maxWidth == 0 || picture.Image.Bounds.Width > maxWidth) maxWidth = (int)picture.Image.Bounds.Width;

            var row = Worksheet.Cells[Cell.Address].Start.Row;
            var col = Worksheet.Cells[Cell.Address].Start.Column;
            picture.SetPosition(row - 1, rowOffsetPixels, col - 1, colOffsetPixels);

            withPicture?.Invoke(picture, desiredHeight);

            return this;
        }

        public EPPCell Desired(int row, int height)
        {
            var rRow = Worksheet.Row(row);
            rRow.Height = height / 1.333;
            rRow.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            return this;
        }
        public EPPCell Width(int column, int widthPixel)
        {
            double result = (widthPixel - 12) / 7.0 + 1;
            Worksheet.Column(column).Width = result > 0 ? result : 0; return this;
        }
        public EPPCell WrapText() { Cell.Style.WrapText = true; return this; }
        public EPPCell AutoFitColumns() { Worksheet.Cells.AutoFitColumns(); return this; }
        public EPPCell FormatNumber(bool isDecimal = false)
        {
            Cell.Style.Numberformat.Format = isDecimal ? "#,##0.###" : "#,##0";
            return this;
        }
        public EPPCell Sum(int row, int col, int fromRow, int toRow) => OnCell(row, col).Sum(col, fromRow, toRow);
        public EPPCell Sum(int col, int fromRow, int toRow)
        {
            var startSize = GetAddress(fromRow, col);
            var endSize = GetAddress(toRow, col);
            return Formula($"SUM({startSize}:{endSize})").FormatNumber();
        }

        //
        public EPPCell StyleHeaderTrimList() => AllBorder().Color(Const.BLACK).BgColor("#dce6f1").Center().Bold();
        public EPPCell StyleHeaderCostingReport() => AllBorder().Color(Const.BLACK).BgColor("#f1af87").Center().Bold();
        public EPPCell StyleHeader() => AllBorder().Color(Const.BLACK).BgColor("#f3f3f3").Center().Bold();
    }
}