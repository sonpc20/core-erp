namespace Core.Sites.ServerForms
{
    partial class FrmServer
    {
        public FrmServer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServer));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.miProgram = new System.Windows.Forms.ToolStripMenuItem();
            this.miSaveConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.miOpenFolderRoot = new System.Windows.Forms.ToolStripMenuItem();
            this.miOpenFolderError = new System.Windows.Forms.ToolStripMenuItem();
            this.miAboutUs = new System.Windows.Forms.ToolStripMenuItem();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.textBox33 = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.textBox31 = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.textBox30 = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.textBox29 = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.textBox27 = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.textBox28 = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.textBox49 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtServerName = new System.Windows.Forms.TextBox();
            this.txtSignalRSelfHostIP = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtHttpServer_Host = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.textBox32 = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.lbLinkSignalR = new System.Windows.Forms.Label();
            this.btnResetConfig = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(412, 512);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(331, 512);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4);
            // 
            // console
            // 
            this.console.Location = new System.Drawing.Point(12, 30);
            this.console.Margin = new System.Windows.Forms.Padding(4);
            this.console.Size = new System.Drawing.Size(475, 476);
            // 
            // chkShowMessage
            // 
            this.chkShowMessage.Location = new System.Drawing.Point(706, 553);
            this.chkShowMessage.Margin = new System.Windows.Forms.Padding(4);
            this.chkShowMessage.Tag = "";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.BalloonTipText = "Server, tôi đang ở đây";
            this.notifyIcon1.BalloonTipTitle = "Server";
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Server";
            // 
            // panelLock
            // 
            this.panelLock.Margin = new System.Windows.Forms.Padding(4);
            this.panelLock.Size = new System.Drawing.Size(973, 619);
            // 
            // panelLogin
            // 
            this.panelLogin.Location = new System.Drawing.Point(199, 40);
            this.panelLogin.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelLogin.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miProgram});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(963, 24);
            this.menuStrip1.TabIndex = 34;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // miProgram
            // 
            this.miProgram.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miSaveConfig,
            this.miOpenFolderRoot,
            this.miOpenFolderError,
            this.miAboutUs,
            this.miExit});
            this.miProgram.Name = "miProgram";
            this.miProgram.Size = new System.Drawing.Size(90, 20);
            this.miProgram.Text = "Chương trình";
            // 
            // miSaveConfig
            // 
            this.miSaveConfig.Name = "miSaveConfig";
            this.miSaveConfig.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.miSaveConfig.Size = new System.Drawing.Size(255, 22);
            this.miSaveConfig.Text = "Lưu cấu hình";
            this.miSaveConfig.Click += new System.EventHandler(this.MiSaveConfig_Click);
            // 
            // miOpenFolderRoot
            // 
            this.miOpenFolderRoot.Name = "miOpenFolderRoot";
            this.miOpenFolderRoot.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.miOpenFolderRoot.Size = new System.Drawing.Size(255, 22);
            this.miOpenFolderRoot.Tag = "";
            this.miOpenFolderRoot.Text = "Mở thư mục chương trình";
            this.miOpenFolderRoot.Click += new System.EventHandler(this.MiOpenFolder);
            // 
            // miOpenFolderError
            // 
            this.miOpenFolderError.Name = "miOpenFolderError";
            this.miOpenFolderError.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.miOpenFolderError.Size = new System.Drawing.Size(255, 22);
            this.miOpenFolderError.Tag = "Error";
            this.miOpenFolderError.Text = "Mở thư mục Error";
            this.miOpenFolderError.Click += new System.EventHandler(this.MiOpenFolder);
            // 
            // miAboutUs
            // 
            this.miAboutUs.Name = "miAboutUs";
            this.miAboutUs.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.miAboutUs.Size = new System.Drawing.Size(255, 22);
            this.miAboutUs.Text = "Giới thiệu";
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(255, 22);
            this.miExit.Text = "Thoát";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(493, 31);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(469, 514);
            this.tabControl1.TabIndex = 35;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.textBox33);
            this.tabPage1.Controls.Add(this.label32);
            this.tabPage1.Controls.Add(this.textBox31);
            this.tabPage1.Controls.Add(this.label31);
            this.tabPage1.Controls.Add(this.textBox30);
            this.tabPage1.Controls.Add(this.label30);
            this.tabPage1.Controls.Add(this.textBox29);
            this.tabPage1.Controls.Add(this.label29);
            this.tabPage1.Controls.Add(this.textBox27);
            this.tabPage1.Controls.Add(this.label27);
            this.tabPage1.Controls.Add(this.textBox28);
            this.tabPage1.Controls.Add(this.label28);
            this.tabPage1.Controls.Add(this.textBox9);
            this.tabPage1.Controls.Add(this.label15);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(461, 488);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cấu hình";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // textBox33
            // 
            this.textBox33.Location = new System.Drawing.Point(118, 239);
            this.textBox33.Name = "textBox33";
            this.textBox33.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox33.Size = new System.Drawing.Size(52, 20);
            this.textBox33.TabIndex = 95;
            this.textBox33.Tag = "Run_CreateMonthDate_Time";
            this.textBox33.Text = "0";
            this.textBox33.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(9, 242);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(93, 13);
            this.label32.TabIndex = 94;
            this.label32.Text = "Worker LogMonth";
            // 
            // textBox31
            // 
            this.textBox31.Location = new System.Drawing.Point(118, 213);
            this.textBox31.Name = "textBox31";
            this.textBox31.Size = new System.Drawing.Size(52, 20);
            this.textBox31.TabIndex = 93;
            this.textBox31.Tag = "Run_ProcessInvoiceEntryTrigger_Time";
            this.textBox31.Text = "0";
            this.textBox31.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(9, 216);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(102, 13);
            this.label31.TabIndex = 92;
            this.label31.Text = "InvoiceEntry Trigger";
            // 
            // textBox30
            // 
            this.textBox30.Location = new System.Drawing.Point(118, 187);
            this.textBox30.Name = "textBox30";
            this.textBox30.Size = new System.Drawing.Size(52, 20);
            this.textBox30.TabIndex = 91;
            this.textBox30.Tag = "Run_ProcessPaymentTrigger_Time";
            this.textBox30.Text = "0";
            this.textBox30.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(9, 190);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(84, 13);
            this.label30.TabIndex = 90;
            this.label30.Text = "Payment Trigger";
            // 
            // textBox29
            // 
            this.textBox29.Location = new System.Drawing.Point(118, 161);
            this.textBox29.Name = "textBox29";
            this.textBox29.Size = new System.Drawing.Size(52, 20);
            this.textBox29.TabIndex = 89;
            this.textBox29.Tag = "Run_ProcessReceiptTrigger_Time";
            this.textBox29.Text = "0";
            this.textBox29.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(9, 164);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(80, 13);
            this.label29.TabIndex = 88;
            this.label29.Text = "Receipt Trigger";
            // 
            // textBox27
            // 
            this.textBox27.Location = new System.Drawing.Point(307, 109);
            this.textBox27.Name = "textBox27";
            this.textBox27.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox27.Size = new System.Drawing.Size(52, 20);
            this.textBox27.TabIndex = 75;
            this.textBox27.Tag = "Run_JobBirthdayMailCreate_Time";
            this.textBox27.Text = "0";
            this.textBox27.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(194, 112);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(107, 13);
            this.label27.TabIndex = 74;
            this.label27.Text = "Birthday Create Email";
            // 
            // textBox28
            // 
            this.textBox28.Location = new System.Drawing.Point(118, 135);
            this.textBox28.Name = "textBox28";
            this.textBox28.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox28.Size = new System.Drawing.Size(52, 20);
            this.textBox28.TabIndex = 73;
            this.textBox28.Tag = "Run_CreateLogDate_Time";
            this.textBox28.Text = "0";
            this.textBox28.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(9, 138);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(86, 13);
            this.label28.TabIndex = 72;
            this.label28.Text = "Worker LogDate";
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(118, 109);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(52, 20);
            this.textBox9.TabIndex = 37;
            this.textBox9.Tag = "Run_CreateNewLabel_Time";
            this.textBox9.Text = "0";
            this.textBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(9, 112);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(89, 13);
            this.label15.TabIndex = 36;
            this.label15.Text = "Worker tạo Label";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBox49);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.textBox16);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Location = new System.Drawing.Point(230, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(221, 96);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kết nối";
            // 
            // textBox49
            // 
            this.textBox49.Location = new System.Drawing.Point(82, 14);
            this.textBox49.Name = "textBox49";
            this.textBox49.Size = new System.Drawing.Size(133, 20);
            this.textBox49.TabIndex = 24;
            this.textBox49.Tag = "WebHubApi";
            this.textBox49.Text = "http://localhost:9101";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(0, 18);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 13);
            this.label14.TabIndex = 23;
            this.label14.Text = "Web Hub Api";
            // 
            // textBox16
            // 
            this.textBox16.Location = new System.Drawing.Point(82, 39);
            this.textBox16.Name = "textBox16";
            this.textBox16.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox16.Size = new System.Drawing.Size(133, 20);
            this.textBox16.TabIndex = 31;
            this.textBox16.Tag = "Run_ST_ERP_Domain_Web_Internal";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(2, 44);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(69, 13);
            this.label16.TabIndex = 30;
            this.label16.Text = "Domain Web";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtServerName);
            this.groupBox1.Controls.Add(this.txtSignalRSelfHostIP);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtHttpServer_Host);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox1.Location = new System.Drawing.Point(3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(221, 98);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cấu hinh Server";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 19);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 17;
            this.label8.Text = "Tên Server";
            // 
            // txtServerName
            // 
            this.txtServerName.Location = new System.Drawing.Point(80, 16);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(133, 20);
            this.txtServerName.TabIndex = 15;
            this.txtServerName.Tag = "ServerName";
            this.txtServerName.Text = "Server";
            // 
            // txtSignalRSelfHostIP
            // 
            this.txtSignalRSelfHostIP.Location = new System.Drawing.Point(80, 68);
            this.txtSignalRSelfHostIP.Name = "txtSignalRSelfHostIP";
            this.txtSignalRSelfHostIP.Size = new System.Drawing.Size(133, 20);
            this.txtSignalRSelfHostIP.TabIndex = 13;
            this.txtSignalRSelfHostIP.Tag = "SignalRSelfHostIP";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 71);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Host signalr";
            // 
            // txtHttpServer_Host
            // 
            this.txtHttpServer_Host.Location = new System.Drawing.Point(80, 44);
            this.txtHttpServer_Host.Name = "txtHttpServer_Host";
            this.txtHttpServer_Host.Size = new System.Drawing.Size(133, 20);
            this.txtHttpServer_Host.TabIndex = 12;
            this.txtHttpServer_Host.Tag = "HttpServer_Host";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Host api";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.textBox13);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(461, 488);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "FireBase";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBox13
            // 
            this.textBox13.Location = new System.Drawing.Point(6, 6);
            this.textBox13.Multiline = true;
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(448, 476);
            this.textBox13.TabIndex = 19;
            this.textBox13.Tag = "FireBaseCredentiaJson";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.textBox32);
            this.tabPage3.Controls.Add(this.label36);
            this.tabPage3.Controls.Add(this.textBox4);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.textBox2);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.textBox1);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(461, 488);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Send";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // textBox32
            // 
            this.textBox32.Location = new System.Drawing.Point(116, 84);
            this.textBox32.Name = "textBox32";
            this.textBox32.Size = new System.Drawing.Size(52, 20);
            this.textBox32.TabIndex = 36;
            this.textBox32.Tag = "RunSendNotification_Time";
            this.textBox32.Text = "0";
            this.textBox32.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(10, 87);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(87, 13);
            this.label36.TabIndex = 35;
            this.label36.Text = "Worker gửi notify";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(116, 58);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(52, 20);
            this.textBox4.TabIndex = 34;
            this.textBox4.Tag = "RunWorkerFireBase_Time";
            this.textBox4.Text = "0";
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 33;
            this.label5.Text = "Worker gửi firebase";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(116, 32);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(52, 20);
            this.textBox2.TabIndex = 32;
            this.textBox2.Tag = "RunWorkerSms_Time";
            this.textBox2.Text = "0";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 13);
            this.label2.TabIndex = 31;
            this.label2.Text = "Worker gửi tin nhắn";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(116, 6);
            this.textBox1.Name = "textBox1";
            this.textBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox1.Size = new System.Drawing.Size(52, 20);
            this.textBox1.TabIndex = 30;
            this.textBox1.Tag = "RunWorkerEmail_Time";
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 13);
            this.label1.TabIndex = 29;
            this.label1.Text = "Worker gửi email";
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(886, 553);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(72, 17);
            this.checkBox2.TabIndex = 6;
            this.checkBox2.Tag = "NeedWriteLogError";
            this.checkBox2.Text = "Ghi log lỗi";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(823, 553);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(58, 17);
            this.checkBox1.TabIndex = 5;
            this.checkBox1.Tag = "IsDebug";
            this.checkBox1.Text = "Debug";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // lbLinkSignalR
            // 
            this.lbLinkSignalR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbLinkSignalR.Location = new System.Drawing.Point(784, 3);
            this.lbLinkSignalR.Name = "lbLinkSignalR";
            this.lbLinkSignalR.Size = new System.Drawing.Size(176, 19);
            this.lbLinkSignalR.TabIndex = 8;
            this.lbLinkSignalR.Text = "http://{SignalR IP}/signalr/hubs";
            this.lbLinkSignalR.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnResetConfig
            // 
            this.btnResetConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetConfig.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetConfig.Location = new System.Drawing.Point(188, 512);
            this.btnResetConfig.Name = "btnResetConfig";
            this.btnResetConfig.Size = new System.Drawing.Size(137, 29);
            this.btnResetConfig.TabIndex = 36;
            this.btnResetConfig.Text = "Thiết lập lại cấu hình";
            this.btnResetConfig.UseVisualStyleBackColor = true;
            this.btnResetConfig.Click += new System.EventHandler(this.BtnResetConfig_Click);
            // 
            // FrmServer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(963, 575);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.lbLinkSignalR);
            this.Controls.Add(this.btnResetConfig);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmServer";
            this.Text = "Server";
            this.Load += new System.EventHandler(this.FrmServer_Load);
            this.Controls.SetChildIndex(this.menuStrip1, 0);
            this.Controls.SetChildIndex(this.tabControl1, 0);
            this.Controls.SetChildIndex(this.btnResetConfig, 0);
            this.Controls.SetChildIndex(this.lbLinkSignalR, 0);
            this.Controls.SetChildIndex(this.checkBox1, 0);
            this.Controls.SetChildIndex(this.checkBox2, 0);
            this.Controls.SetChildIndex(this.btnStart, 0);
            this.Controls.SetChildIndex(this.btnStop, 0);
            this.Controls.SetChildIndex(this.console, 0);
            this.Controls.SetChildIndex(this.chkShowMessage, 0);
            this.Controls.SetChildIndex(this.panelLock, 0);
            this.Controls.SetChildIndex(this.panelLogin, 0);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miProgram;
        private System.Windows.Forms.ToolStripMenuItem miSaveConfig;
        private System.Windows.Forms.ToolStripMenuItem miOpenFolderRoot;
        private System.Windows.Forms.ToolStripMenuItem miOpenFolderError;
        private System.Windows.Forms.ToolStripMenuItem miAboutUs;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label lbLinkSignalR;
        protected System.Windows.Forms.Button btnResetConfig;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtServerName;
        private System.Windows.Forms.TextBox txtSignalRSelfHostIP;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtHttpServer_Host;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox49;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox9;
        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.TextBox textBox11;
        private System.Windows.Forms.TextBox textBox12;
        private System.Windows.Forms.TextBox textBox16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox textBox13;
        private System.Windows.Forms.TextBox textBox27;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox textBox28;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox textBox31;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.TextBox textBox30;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox textBox29;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox textBox33;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox textBox32;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
    }
}

