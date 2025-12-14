namespace Core.Sites.Libraries.JControls
{
    public class JSearch<T> : JForm<T, JSearch<T>>
    {
        private int  _col  = 12;    public JSearch<T> Col  (int col         ) => Chain(t => t._col  = col);
        private bool _more = false; public JSearch<T> More (bool more = true) => Chain(t => t._more = more);
        private int? _width = null; public JSearch<T> Width(int? width      ) => Chain(t => t._width = width);

        public override string ToString()
        {
            return $"<div {(_show ? "" : "hidden")} {(_width == null || _more ? string.Empty : $"style='width:{_width}px'")} class='col-{_col} col-md-auto {(_more ? "mb-2" : "")}' data-search-more='{(_more ? "true" : "false")}'>" +
                $"{Input}" +
                $"</div>";
        }
    }
}