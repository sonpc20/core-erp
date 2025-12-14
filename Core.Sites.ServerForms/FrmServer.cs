using Core.Extensions;
using Core.Forms;
using Core.Sites.ServerForms.Forms;
using Core.Sites.ServerForms.Utilities;
using Core.Utility;
using Core.Utility.Xml;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Core.Sites.ServerForms
{
    public partial class FrmServer : FrmCenter
    {
        private void FrmServer_Load(object sender, EventArgs e)
        {
            panelLock.Location = new Point(0, 3);

            var config = ReadConfig<FormServer.Setting>.Load();

            var dic = config.ToDictionary();
            var dic2 = config.WebCenterSetting.ToDictionary();
            dic2?.ForEach(di => dic[di.Key] = di.Value);

            this.FillValues(dic, false);

            TxtSignalRSelfHostIP_TextChanged(sender, e);
            WriteNote();
        }

        protected override ICenter CreateCenter()
        {
            var center = new FormServer();
            this.ParseTo(center.Config.WebCenterSetting);
            this.ParseTo(center.Config);
            return center;
        }
        protected override void AfterStart()
        {
            On<FormServer>(center =>
            {
                Text = Text + " - " + txtServerName.Text;
                ConsoleWrite("Khởi động Server thành công");
            });
            FormState(true);
        }
        protected override void AfterStop()
        {
            FormState(false);
            var timeout = new Timeout();
            timeout.Finish += th => Invoke(() => { console.Clear(); WriteNote(); });
            timeout.Start();
        }
        #region FormState
        private void FormState(bool start) => txtSignalRSelfHostIP.Enabled = txtHttpServer_Host.Enabled = txtServerName.Enabled = !start;
        #endregion
        private void WriteNote() => ConsoleWrite("CHÀO MỪNG TỚI SERVER - Bản quyền Stway.vn");
        private void MiSaveConfig_Click(object sender, EventArgs e)
        {
            var config = this.ParseTo<FormServer.Setting>();
            this.ParseTo(config.WebCenterSetting);
            ReadConfig<FormServer.Setting>.Save(config);
            this.AlertInformation("Cập nhật setting thành công");
        }
        private void MiOpenFolder(object sender, EventArgs e)
        {
            try
            {
                var folder = Convert.ToString((sender as ToolStripMenuItem).Tag);
                if (folder.IsNull()) folder = Directory.GetCurrentDirectory();
                Process.Start(folder);
            }
            catch (Exception ex) { this.Alert(ex.Message); }
        }

        private void BtnResetConfig_Click(object sender, EventArgs e) => On<FormServer>(center =>
        {
            this.ParseTo(center.Config);
            this.ParseTo(center.Config.WebCenterSetting);
            center.ResetConfig();
        });

        private void TxtSignalRSelfHostIP_TextChanged(object sender, EventArgs e) => lbLinkSignalR.Text = $"{txtSignalRSelfHostIP.Text}/signalr/hubs";

        private void Open<TForm>() where TForm : FormBase, new() => On<FormServer>(center => new TForm { FormServer = center }.ShowDialog());
        private void MiCreateJson_Click(object sender, EventArgs e) { }

    }
}