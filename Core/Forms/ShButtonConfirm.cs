using System;
using System.ComponentModel;
using System.Windows.Forms;
namespace Core.Forms
{
    [DefaultEvent("ShClick")]
    public class ShButtonConfirm : Button
    {
        public event EventHandler ShClick;
        public string MessageConfirm { get; set; } = "Bạn chắc chắn muốn thực hiện?";
        sealed protected override void OnClick(EventArgs e)
        {
            if (this.Confirm(MessageConfirm) && ShClick != null)
                ShClick(this, e);
        }
    }
}
