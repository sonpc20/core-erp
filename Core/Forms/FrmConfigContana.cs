using Core.Utility.Xml;
using System;
using System.Windows.Forms;
namespace Core.Forms
{
    public partial class FrmConfigContana : Form
    {
        private void FrmConfigContana_Load(object sender, EventArgs e) => ThatLoad();
        private void BtnSave_Click(object sender, EventArgs e)
        {
            OnSave();
            DialogResult = DialogResult.OK;
        }
        protected virtual void ThatLoad() => this.FillValues(ReadConfig<Setting>.Load(), false);
        protected virtual void OnSave() => ReadConfig<Setting>.Save(this.ParseTo<Setting>());
    }
}