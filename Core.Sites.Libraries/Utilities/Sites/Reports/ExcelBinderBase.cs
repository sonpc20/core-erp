using Aspose.Cells;
using System.Drawing;
namespace Core.Sites.Libraries.Utilities.Sites.Reports
{
    /// <summary>
    /// Cung cấp phương thức Binder
    /// </summary>
    public abstract class ExcelBinderBase
    {
        public IFormTarget Target { set; get; }

        /// <summary>
        /// Thiết lập Row bắt đầu thực hiện bind dữ liệu
        /// Mặc định là bắt đầu từ Row thứ 7
        /// </summary>
        public int RowBegin { get; set; } = 10;

        /// <summary>
        /// Vị trí cell bắt đầu fill
        /// </summary>
        public int CellStart { get; set; } = -1;

        public abstract int Bind(Worksheet sheet, object data, object summary);
        public static void EditStyleSummary(Style style)
        {
            EditStyleBase(style);
            style.Pattern = BackgroundType.Solid;
            style.ForegroundColor = Color.FromArgb(191, 191, 191);
            style.HorizontalAlignment = TextAlignmentType.Right;
            style.Font.IsBold = true;
        }
        public static void EditStyleCellRight(Style style)
        {
            EditStyleBase(style);
            style.HorizontalAlignment = TextAlignmentType.Right;
        }
        public static void EditStyleCellLeft(Style style)
        {
            EditStyleBase(style);
            style.HorizontalAlignment = TextAlignmentType.Left;
        }
        public static void EditStyleHeader(Style style)
        {
            EditStyleBase(style);

            style.Pattern = BackgroundType.Solid;
            style.ForegroundColor = Color.FromArgb(191, 191, 191);
            style.Font.IsBold = true;
        }
        public static void EditStyleBase(Style style)
        {
            style.SetBorder(BorderType.BottomBorder, CellBorderType.Thin, Color.Black);
            style.SetBorder(BorderType.RightBorder, CellBorderType.Thin, Color.Black);
            style.SetBorder(BorderType.LeftBorder, CellBorderType.Thin, Color.Black);
            style.SetBorder(BorderType.TopBorder, CellBorderType.Thin, Color.Black);
            style.IsTextWrapped = false;
            //style.ShrinkToFit = true;
            style.HorizontalAlignment = TextAlignmentType.Center;
        }
    }
}