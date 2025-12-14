using Core.Extensions;
using Core.Reflectors;
using Core.Utility;
using Core.Utility.IO;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Core.Forms
{
    public partial class FrmCenter : Form
    {
        private ICenter center = null;
        public bool CenterIsNull => center == null;
        private int totalLine = 0;
        protected ICenter Center
        {
            get
            {
                if (center == null)
                {
                    center = CreateCenter();
                    Action<string> actionMsg = (msg) =>
                    {
                        if (!chkShowMessage.Checked) return;
                        totalLine++;
                        if (totalLine >= 200) SmiClearConsole_Click(smiClearConsole, EventArgs.Empty);
                        ConsoleWrite(msg);
                    };

                    (center as Messagable).Message += msg => { if (!IsDisposed) Invoke(actionMsg, msg); };
                }
                return center;
            }
        }
        public void ConsoleWrite(string msg)
        {
            console.WriteText(msg);
            console.NewLine();
        }
        protected virtual ICenter CreateCenter() => null;
        protected bool On<TCenter>(Action<TCenter> action, bool hasAlert = false) where TCenter : class, ICenter
        {
            try
            {
                if (center != null)
                {
                    action(center as TCenter);
                    return true;
                }

                if (hasAlert) this.Alert("Server chưa được bật");
                return false;
            }
            catch
            {
                this.Alert("Có lỗi");
                return false;
            }
        }
        private readonly Contana contana = new Contana();
        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                contana.FrmCenter = this;
                console.Clear();
                try { if (center != null) { center.Stop(); center = null; } } catch { }
                Center.Start();
                btnStart.Enabled = false; btnStop.Enabled = true;
                AfterStart();
                slTimeStart.Text = "Start: " + Stw.DateNow.ToString("dd/MM/yyyy hh:mm:ss tt");
                CopyFormInfoToNotify();
            }
            catch (Exception ex)
            {
                ConsoleWrite(ex.Message);
                if (ex.InnerException != null)
                {
                    ConsoleWrite(ex.InnerException.Message);
                    ConsoleWrite(ex.InnerException.StackTrace);
                }
                try { if (center != null) { center.Stop(); center = null; } } catch { }
            }
        }
        protected virtual void AfterStart() { }
        private void BtnStop_Click(object sender, EventArgs e)
        {
            if (center != null)
            {
                center.Stop();
                center = null;
            }
            btnStart.Enabled = true; btnStop.Enabled = false;
            AfterStop();
        }
        protected virtual void AfterStop() { }
        private void FrmCenter_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CannotCloseForm)
            {
                MessageBox.Show("Bạn không thể tắt được ứng dụng này. Xin cảm ơn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }

            var dr = MessageBox.Show("Bạn chắc chắn muốn tắt?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (dr != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            try { BtnStop_Click(sender, e); } finally { }
        }
        public void Invoke(Action action) => Invoke(action, new object[] { });
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            contanaMessages = CreateContanaMessages();
            OnCreateContana(contana);

            if (StartOnLoad)
                DoStart();

            try
            {
                if (txtColor.Text.IsNotNull())
                    console.ShellTextForeColor = Color.FromArgb(Convert.ToInt32(txtColor.Text));
            }
            catch { txtColor.Text = console.ShellTextForeColor.ToArgb().ToString(); }
            sstbtnColor.Color = console.ShellTextForeColor;

            panelLock.BringToFront();
            panelLogin.BringToFront();
        }
        protected virtual void OnCreateContana(Contana contana) { }
        protected virtual void DoStart() => BtnStart_Click(btnStart, EventArgs.Empty);
        public bool StartOnLoad { set; get; }
        public bool CannotCloseForm { set; get; }
        protected void OnColorSelected(Color color) => txtColor.Text = color.ToArgb().ToString();
        private void NotifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }
        private void FrmCenter_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
                DisplayNotifyIcon();
            }
        }

        protected void DisplayNotifyIcon(bool visible = true)
        {
            if (visible)
                notifyIcon1.ShowBalloonTip(1000);

            notifyIcon1.Visible = visible;
        }
        private void FrmCenter_Shown(object sender, EventArgs e)
        {
            CopyFormInfoToNotify();
        }
        private void CopyFormInfoToNotify()
        {
            notifyIcon1.Icon = Icon;
            notifyIcon1.Text = Text;
            notifyIcon1.BalloonTipTitle = Text;
            notifyIcon1.BalloonTipText = Text + ", tôi đang ở đây";
        }
        private List<string> contanaMessages = null;
        protected virtual List<string> CreateContanaMessages()
        {
            return new List<string>
            {
                "Contana đang suy nghĩ...",
                "Nếu có thắc mắc gì xin vui lòng liên hệ với quản trị",
                "Xin vui lòng không được động chạm vô chương trình khi không được phép của quản trị",
                "Các tab cấu hình rất quan trọng. Vui lòng không cập nhật ngoài quản trị",
                "Nếu vô tình bạn đi qua đây và thấy lỗi thì hãy vui lòng báo với quản trị",
                "Nếu có tắt server hãy liên hệ với quản trị",
                "Bạn có thể dùng chức năng chọn màu để console nhìn dịu mắt hơn theo ý của bạn",
                "Tất cả cấu hình không bị Disable đều có thể cập nhật được trong lúc chương trình đang chạy",
                "Button GC được dùng để clear lại bộ nhớ",
                "Button Stop dùng để dừng chương trình Server đang chạy, tuy nhiên bạn không nên tùy tiện sử dụng khi chưa được phép của quản trị",
                "Nếu có lỗi Log sẽ được ghi vào thư mục Error"
            };
        }
        private void StartContanaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            smiStopContana.Checked = false;
            contana.Start();
        }
        private void StopContanaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            smiStartContana.Checked = false;
            contana.Stop();
        }
        private void SstbtnColor_ColorSelected(object sender, ColorSelectedArg e) => OnColorSelected(console.ShellTextForeColor = e.Color);
        private void SlError_Click(object sender, EventArgs e)
        {
            if (!slError.IsLink) return;
            try { Process.Start(@"Error"); }
            catch (Exception ex) { this.Alert(ex.Message); }
        }
        private void SmiGC_Click(object sender, EventArgs e)
        {
            try { GC.Collect(); } catch { }
        }
        private void SmiClearConsole_Click(object sender, EventArgs e) => ClearConsole();

        public void ClearConsole()
        {
            console.Clear();
            totalLine = 0;
        }
        
        private void SmiLock_Click(object sender, EventArgs e)
        {
            panelLock.Visible = panelLogin.Visible = true;
            txtPass.Text = string.Empty;
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtPass.Text == "sonpcdct")
                panelLogin.Visible = panelLock.Visible = false;
            else
                this.Alert("Mật khẩu không đúng!!!!");
        }
        private void SmiConfigContana_Click(object sender, EventArgs e)
        {            
            if (GetFrmConfigContana().ShowDialog() == DialogResult.OK) contana.ResetSetting();
        }
        protected virtual FrmConfigContana GetFrmConfigContana() => new FrmConfigContana();
    }

    public interface ICenter
    {
        void ShowMessage(string msg);
        void Start();
        void Stop();
        bool IsDebug { set; get; }
        bool IsNeedShowMessage { set; get; }
        bool NeedWriteLogError { set; get; }
    }

    public interface IOneSecondControl { }
    public interface IWorkerOneSecond 
    {
        List<IOneSecondControl> GetControls();
        void ResetWorkersCanRun();
        bool ResetWorkers { set; get; }
    }

    public abstract class CenterThread<TCenter> : ShBackgroundWorker where TCenter : ICenter
    {
        public TCenter Center { set; get; }

        public abstract class WorkerOneSecond : CenterThread<TCenter>, IWorkerOneSecond
        {
            public abstract class Control : IOneSecondControl
            {
                public WorkerOneSecond Worker { set; get; }

                private string TypeControl { set; get; }

                public Control() => TypeControl = GetType().Name;

                private int seconds = 0;
                public void DoWork()
                {
                    seconds++;
                    if (seconds >= Time)
                    {
                        try 
                        {
                            Worker.Center.ShowMessage($"{TypeControl} Doing... Time: {Time}");
                            Work();
                            Worker.Center.ShowMessage($"{TypeControl} Done... Time: {Time}");
                        }
                        finally 
                        { 
                            seconds = 0; 
                        }
                    }
                }

                protected abstract void Work();
                protected abstract int Time { get; }
                public virtual void ChangeDate(DateTime oldDate) { }

                public virtual void Prepare() { }
                public virtual bool Condition => Time > 0;

                internal bool InFirst { set; get; }

                public virtual void RunInFirst() { }
                public virtual void StopRun() { }
            }
            public abstract class Control<TWorkerOneSecond> : Control where TWorkerOneSecond : WorkerOneSecond
            {
                new public TWorkerOneSecond Worker
                {
                    set => base.Worker = value;
                    get => base.Worker as TWorkerOneSecond;
                }
            }

            private readonly List<Control> controls = new List<Control>();       // Tổng tất cả các control có thể chạy
            private readonly BlockingCollection<Control> controlsNotRun = new BlockingCollection<Control>(); // Tất cả các control chưa đủ điều kiện chạy
            public BlockingCollection<Control> ControlsRun { get; } = new BlockingCollection<Control>();
            public void Add<TControl>(Action<TControl> action = null) where TControl : Control, new()
            {
                var control = new TControl { Worker = this };
                action?.Invoke(control);
                controls.Add(control);
            }
            public DateTime CurrentDate = DateTime.Today;
            public bool RunFromWeb { set; get; }
            private int secondToReset = 0;
            public bool ResetWorkers { set; get; }
            protected override void DoWork()
            {
                if(CurrentDate != DateTime.Today)
                {
                    ControlsRun.ForEach(c => 
                    {
                        try { c.ChangeDate(CurrentDate); }
                        catch (Exception ex) { WriteLogByControl(c, ex); }
                    });
                    CurrentDate = DateTime.Today;
                    return;
                }

                ControlsRun.ForEach(c =>
                {
                    try { c.DoWork(); }
                    catch (Exception ex) { WriteLogByControl(c, ex); }
                });

                // Reset lại những worker control đủ điều kiện chạy
                secondToReset++;
                if(secondToReset == 60 || ResetWorkers)
                {
                    secondToReset = 0;
                    ResetWorkers = false;
                    ResetWorkersCanRun();
                }
            }
            public void ResetWorkersCanRun()
            {
                while (controlsNotRun.Count > 0) controlsNotRun.TryTake(out _);
                while (ControlsRun.Count > 0) ControlsRun.TryTake(out _);
                
                controls.ForEach(c => 
                {
                    if (c.Condition) ControlsRun.Add(c);
                    else
                    {
                        if (c.InFirst)
                        {
                            try { c.StopRun(); }
                            catch (Exception ex) { WriteLogByControl(c, ex); }
                            c.InFirst = false;
                        }
                        controlsNotRun.Add(c);
                    }
                });                
                ControlsRun.ForEach(c =>
                {
                    try
                    {
                        if (!c.InFirst)
                        {
                            c.Prepare();
                            c.RunInFirst();                            
                        }
                    }
                    catch (Exception ex) { WriteLogByControl(c, ex); }
                    c.InFirst = true;
                });
            }
            protected override void BeforeRun() => Interval = new TimeSpan(0, 0, 1);
            sealed protected override bool OnPrepare(object sender)
            {
                ResetWorkersCanRun();
                return true;
            }
            protected override void OnFinish(object sender)
            {
                ControlsRun.ForEach(c =>
                {
                    try { c.StopRun(); }
                    catch (Exception ex) { WriteLogByControl(c, ex); }
                });
                base.OnFinish(sender);
            }
            protected void WriteLogByControl(Control c, Exception ex)
            {
                if (ex.Message == "Thread was being aborted") return;
                if (Center.NeedWriteLogError)
                    FileHelper.WriteLog(ex.Message + Environment.NewLine + ex.StackTrace + Environment.NewLine + "----------------------------" + Environment.NewLine, "Worker/" + c.GetType().FullName, string.Empty, RunFromWeb);
            }
            public List<IOneSecondControl> GetControls() => controls.OfType<IOneSecondControl>().ToList();

            #region With
            public abstract class With<TControl> : WorkerOneSecond where TControl: Control, new() { public With() => Add<TControl>(); }
            public abstract class With<TControl1, TControl2> : With<TControl1> where TControl1 : Control, new() where TControl2 : Control, new() { public With() : base() => Add<TControl2>(); }
            public abstract class With<TControl1, TControl2, TControl3> : With<TControl1, TControl2> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() { public With() : base() => Add<TControl3>(); }
            public abstract class With<TControl1, TControl2, TControl3, TControl4> : With<TControl1, TControl2, TControl3> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() where TControl4 : Control, new() { public With() : base() => Add<TControl4>(); }
            public abstract class With<TControl1, TControl2, TControl3, TControl4, TControl5> : With<TControl1, TControl2, TControl3, TControl4> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() where TControl4 : Control, new() where TControl5 : Control, new() { public With() : base() => Add<TControl5>(); }
            public abstract class With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6> : With<TControl1, TControl2, TControl3, TControl4, TControl5> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() where TControl4 : Control, new() where TControl5 : Control, new() where TControl6 : Control, new() { public With() : base() => Add<TControl6>(); }
            public abstract class With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6, TControl7> : With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() where TControl4 : Control, new() where TControl5 : Control, new() where TControl6 : Control, new() where TControl7 : Control, new() { public With() : base() => Add<TControl7>(); }
            public abstract class With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6, TControl7, TControl8> : With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6, TControl7> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() where TControl4 : Control, new() where TControl5 : Control, new() where TControl6 : Control, new() where TControl7 : Control, new() where TControl8 : Control, new() { public With() : base() => Add<TControl8>(); }
            public abstract class With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6, TControl7, TControl8, TControl9> : With<TControl1, TControl2, TControl3, TControl4, TControl5, TControl6, TControl7, TControl8> where TControl1 : Control, new() where TControl2 : Control, new() where TControl3 : Control, new() where TControl4 : Control, new() where TControl5 : Control, new() where TControl6 : Control, new() where TControl7 : Control, new() where TControl8 : Control, new() where TControl9 : Control, new() { public With() : base() => Add<TControl9>(); }
            #endregion
        }
    }

    public abstract class Center<TThread, TCenter> : Messagable, ICenter, ICenterMessage
        where TThread : CenterThread<TCenter>
        where TCenter : class, ICenter
    {
        public List<ShBackgroundWorker> Workers { get; } = new List<ShBackgroundWorker>();

        protected void AddWorker<TWorker>(Action<TWorker> aWroker = null) where TWorker : CenterThread<TCenter>, new()
        {
            var worker = new TWorker { Center = this as TCenter };
            aWroker?.Invoke(worker);
            AddWorker(worker);
        }
        protected void AddWorker<TWorkerConcrete>(TWorkerConcrete worker) where TWorkerConcrete : CenterThread<TCenter>
        {
            worker.Center = this as TCenter;
            worker.Message += msg => ShowMessage(msg);
            Workers.Add(worker);
        }

        public void Start() { StartHelper(); OnStart(); StartSuccess(); }
        protected void OnStart() => StartWorkers();
        protected virtual void StartSuccess() { }

        public void Stop() { OnStop(); StopHelper(); StopSuccess(); }
        protected void OnStop() => StopWorkers();
        protected virtual void StopSuccess() { }

        protected void StartWorkers() => Workers.ForEach(worker => worker.Start());
        protected void StopWorkers() => Workers.ForEach(worker => worker.Stop());

        protected void StartHelper()
        {
            Inst = this as TCenter;
            Plays.ForEach(play => 
            {
                try { play.Start(); }
                catch(Exception ex) { ShowMessage(ex.Message); }
            });
        }
        protected void StopHelper()
        {
            Inst = null;
            Plays.ForEach(play => 
            {
                try { play.Stop(); }
                catch (Exception ex) { ShowMessage(ex.Message); }
            });
        }

        public static TCenter Inst = null;

        public virtual bool IsDebug { set; get; }
        public virtual bool IsNeedShowMessage { set; get; }
        public virtual bool NeedWriteLogError { set; get; }

        public abstract class Play
        {
            public TCenter Center { internal set; get; }

            public abstract void Start();
            public virtual void Stop() { }
        }

        private List<Play> plays = null;
        public List<Play> Plays
        {
            get
            {
                if (plays == null) plays = ReflectListAttribute<Type, PlayInfoAttribute>.Inst[GetType()]
                .OrderBy(pa => pa.Stt)
                .Select(pa =>
                {
                    var play = pa.TypePlay.CreateInstance<Play>();
                    play.Center = this as TCenter;
                    return play;
                }).ToList();
                
                return plays;
            }
        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class PlayInfoAttribute : Attribute
    {
        public Type TypePlay { set; get; }
        public int Stt { set; get; }
    }

    public interface ICenterMessage
    {
        bool IsNeedShowMessage { set; get; }
    }
}