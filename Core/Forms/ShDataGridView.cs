using Core.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Core.Forms
{
    public class ShDataGridView : DataGridView
    {
        public ShDataGridView() => CellFormatting += dgData_CellFormatting;
        private void dgData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var propertyName = Columns[e.ColumnIndex].DataPropertyName;
            if (propertyName.Contains("."))
                e.Value = Rows[e.RowIndex].DataBoundItem.Eval(propertyName);
        }
        public List<T> GetSelectedRows<T>() => SelectedRows.Cast<DataGridViewRow>().Select(r => r.DataBoundItem.As<T>()).ToList();
    }
}
