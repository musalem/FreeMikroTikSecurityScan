namespace FreeMikroTikSecurityScan
{
    partial class Main
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.tt1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnConnect = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.PictureBox2 = new System.Windows.Forms.PictureBox();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.lblConnStatus = new System.Windows.Forms.Label();
            this.lblPassHint = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblSslHint = new System.Windows.Forms.Label();
            this.chkUseSSL = new System.Windows.Forms.CheckBox();
            this.lblUserHint = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblIPHint = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.grpScan = new System.Windows.Forms.GroupBox();
            this.lblScanHint = new System.Windows.Forms.Label();
            this.lblScanStatus = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnStartScan = new System.Windows.Forms.Button();
            this.rtbResults = new System.Windows.Forms.RichTextBox();
            this.btnSaveReport = new System.Windows.Forms.Button();
            this.btnClearResults = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.llMoreApps = new System.Windows.Forms.LinkLabel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.grpConnection.SuspendLayout();
            this.grpScan.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnConnect.Location = new System.Drawing.Point(86, 98);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(170, 32);
            this.btnConnect.TabIndex = 11;
            this.btnConnect.Text = "اختبار الاتصال والدخول";
            this.tt1.SetToolTip(this.btnConnect, "يجرّب فقط الاتصال وتسجيل الدخول بدون تنفيذ أي فحص.");
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(181)))), ((int)(((byte)(108)))));
            this.pnlHeader.Controls.Add(this.PictureBox2);
            this.pnlHeader.Controls.Add(this.PictureBox1);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.Label2);
            this.pnlHeader.Controls.Add(this.Label1);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Label2.Location = new System.Drawing.Point(50, 29);
            this.Label2.MaximumSize = new System.Drawing.Size(240, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(123, 23);
            this.Label2.TabIndex = 14;
            this.Label2.Text = "Mustafa Shaheen";
            this.Label2.UseCompatibleTextRendering = true;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.Label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Label1.Location = new System.Drawing.Point(53, 11);
            this.Label1.MaximumSize = new System.Drawing.Size(240, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(173, 18);
            this.Label1.TabIndex = 13;
            this.Label1.Text = "MusaleM for Software";
            // 
            // PictureBox2
            // 
            this.PictureBox2.Image = global::FreeMikroTikSecurityScan.Properties.Resources.mslogo;
            this.PictureBox2.Location = new System.Drawing.Point(3, 5);
            this.PictureBox2.Name = "PictureBox2";
            this.PictureBox2.Size = new System.Drawing.Size(50, 50);
            this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBox2.TabIndex = 3;
            this.PictureBox2.TabStop = false;
            // 
            // PictureBox1
            // 
            this.PictureBox1.Image = global::FreeMikroTikSecurityScan.Properties.Resources.msslogo;
            this.PictureBox1.Location = new System.Drawing.Point(746, 5);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(50, 50);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBox1.TabIndex = 2;
            this.PictureBox1.TabStop = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblSubtitle.Location = new System.Drawing.Point(265, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(476, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "فحص دفاعي لأجهزة MikroTik RouterOS ضد ثغرة \"MikroTrick\" - لا يعدّل أي إعداد في الراوتر";
            this.lblSubtitle.UseCompatibleTextRendering = true;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblTitle.Location = new System.Drawing.Point(309, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(442, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "أداة الفحص الأمني الدفاعي - MikroTrick Scanner";
            // 
            // grpConnection
            // 
            this.grpConnection.Controls.Add(this.lblConnStatus);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Controls.Add(this.lblPassHint);
            this.grpConnection.Controls.Add(this.txtPassword);
            this.grpConnection.Controls.Add(this.lblPass);
            this.grpConnection.Controls.Add(this.lblSslHint);
            this.grpConnection.Controls.Add(this.chkUseSSL);
            this.grpConnection.Controls.Add(this.lblUserHint);
            this.grpConnection.Controls.Add(this.txtUsername);
            this.grpConnection.Controls.Add(this.lblUser);
            this.grpConnection.Controls.Add(this.lblIPHint);
            this.grpConnection.Controls.Add(this.txtIP);
            this.grpConnection.Controls.Add(this.lblIP);
            this.grpConnection.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConnection.Location = new System.Drawing.Point(12, 72);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(776, 200);
            this.grpConnection.TabIndex = 1;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "(١) بيانات الاتصال بالراوتر";
            // 
            // lblConnStatus
            // 
            this.lblConnStatus.AutoSize = true;
            this.lblConnStatus.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblConnStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblConnStatus.Location = new System.Drawing.Point(651, 172);
            this.lblConnStatus.Name = "lblConnStatus";
            this.lblConnStatus.Size = new System.Drawing.Size(116, 17);
            this.lblConnStatus.TabIndex = 12;
            this.lblConnStatus.Text = "لم يتم الاتصال بعد.";
            // 
            // lblPassHint
            // 
            this.lblPassHint.AutoSize = true;
            this.lblPassHint.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Italic);
            this.lblPassHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPassHint.Location = new System.Drawing.Point(47, 135);
            this.lblPassHint.MaximumSize = new System.Drawing.Size(240, 0);
            this.lblPassHint.Name = "lblPassHint";
            this.lblPassHint.Size = new System.Drawing.Size(208, 26);
            this.lblPassHint.TabIndex = 10;
            this.lblPassHint.Text = "تُستخدم فقط لهذه الجلسة للاتصال المباشر بالراوتر، ولا تُحفظ ولا تُرسل لأي جهة خارجية.";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(510, 123);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(150, 23);
            this.txtPassword.TabIndex = 9;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(662, 126);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(84, 16);
            this.lblPass.TabIndex = 8;
            this.lblPass.Text = "كلمة المرور:";
            // 
            // lblSslHint
            // 
            this.lblSslHint.AutoSize = true;
            this.lblSslHint.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Italic);
            this.lblSslHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSslHint.Location = new System.Drawing.Point(1, 51);
            this.lblSslHint.MaximumSize = new System.Drawing.Size(300, 0);
            this.lblSslHint.Name = "lblSslHint";
            this.lblSslHint.Size = new System.Drawing.Size(293, 26);
            this.lblSslHint.TabIndex = 7;
            this.lblSslHint.Text = "فعّلها فقط إن كانت خدمة API-SSL مُفعّلة فعليًا على الراوتر (المنفذ 8729)، وإلا اتركها فارغة لاستخدام المنفذ العادي 8728.";
            // 
            // chkUseSSL
            // 
            this.chkUseSSL.AutoSize = true;
            this.chkUseSSL.Location = new System.Drawing.Point(50, 26);
            this.chkUseSSL.Name = "chkUseSSL";
            this.chkUseSSL.Size = new System.Drawing.Size(265, 20);
            this.chkUseSSL.TabIndex = 6;
            this.chkUseSSL.Text = "استخدام منفذ API-SSL المشفّر (8729)";
            this.chkUseSSL.UseVisualStyleBackColor = true;
            // 
            // lblUserHint
            // 
            this.lblUserHint.AutoSize = true;
            this.lblUserHint.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Italic);
            this.lblUserHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblUserHint.Location = new System.Drawing.Point(321, 101);
            this.lblUserHint.Name = "lblUserHint";
            this.lblUserHint.Size = new System.Drawing.Size(433, 13);
            this.lblUserHint.TabIndex = 5;
            this.lblUserHint.Text = "اسم مستخدم يملك صلاحية الدخول على الراوتر (يُفضّل حساب بصلاحيات قراءة فقط إن أمكن).";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(510, 75);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(150, 23);
            this.txtUsername.TabIndex = 4;
            this.txtUsername.Text = "admin";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(662, 78);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(108, 16);
            this.lblUser.TabIndex = 3;
            this.lblUser.Text = "اسم المستخدم:";
            // 
            // lblIPHint
            // 
            this.lblIPHint.AutoSize = true;
            this.lblIPHint.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Italic);
            this.lblIPHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblIPHint.Location = new System.Drawing.Point(401, 53);
            this.lblIPHint.Name = "lblIPHint";
            this.lblIPHint.Size = new System.Drawing.Size(353, 13);
            this.lblIPHint.TabIndex = 2;
            this.lblIPHint.Text = "عنوان IP الخاص بجهاز MikroTik داخل شبكتك المحلية (مثال: 192.168.88.1).";
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(510, 25);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(150, 23);
            this.txtIP.TabIndex = 1;
            this.txtIP.Text = "192.168.88.1";
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(662, 28);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(107, 16);
            this.lblIP.TabIndex = 0;
            this.lblIP.Text = "عنوان IP للراوتر:";
            // 
            // grpScan
            // 
            this.grpScan.Controls.Add(this.lblScanHint);
            this.grpScan.Controls.Add(this.lblScanStatus);
            this.grpScan.Controls.Add(this.progressBar1);
            this.grpScan.Controls.Add(this.btnStartScan);
            this.grpScan.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpScan.Location = new System.Drawing.Point(12, 280);
            this.grpScan.Name = "grpScan";
            this.grpScan.Size = new System.Drawing.Size(776, 82);
            this.grpScan.TabIndex = 2;
            this.grpScan.TabStop = false;
            this.grpScan.Text = "(٢) تنفيذ الفحص";
            // 
            // lblScanHint
            // 
            this.lblScanHint.AutoSize = true;
            this.lblScanHint.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Italic);
            this.lblScanHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblScanHint.Location = new System.Drawing.Point(47, 59);
            this.lblScanHint.Name = "lblScanHint";
            this.lblScanHint.Size = new System.Drawing.Size(683, 13);
            this.lblScanHint.TabIndex = 3;
            this.lblScanHint.Text = "يفحص: نسخة نظام RouterOS، حسابات المستخدمين، تعرّض SSH، السجلات، والمهام المجدولة - كل ذلك بأوامر قراءة فقط دون أي تعديل على الراوتر.";
            // 
            // lblScanStatus
            // 
            this.lblScanStatus.AutoSize = true;
            this.lblScanStatus.Location = new System.Drawing.Point(600, 30);
            this.lblScanStatus.Name = "lblScanStatus";
            this.lblScanStatus.Size = new System.Drawing.Size(0, 16);
            this.lblScanStatus.TabIndex = 2;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(29, 28);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(320, 22);
            this.progressBar1.TabIndex = 1;
            // 
            // btnStartScan
            // 
            this.btnStartScan.BackColor = System.Drawing.Color.MintCream;
            this.btnStartScan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartScan.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnStartScan.Location = new System.Drawing.Point(358, 21);
            this.btnStartScan.Name = "btnStartScan";
            this.btnStartScan.Size = new System.Drawing.Size(389, 34);
            this.btnStartScan.TabIndex = 0;
            this.btnStartScan.Text = "▶ بدء الفحص الأمني الشامل";
            this.btnStartScan.UseVisualStyleBackColor = false;
            this.btnStartScan.Click += new System.EventHandler(this.btnStartScan_Click);
            // 
            // rtbResults
            // 
            this.rtbResults.BackColor = System.Drawing.Color.White;
            this.rtbResults.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.rtbResults.Location = new System.Drawing.Point(12, 370);
            this.rtbResults.Name = "rtbResults";
            this.rtbResults.ReadOnly = true;
            this.rtbResults.Size = new System.Drawing.Size(776, 210);
            this.rtbResults.TabIndex = 3;
            this.rtbResults.Text = "";
            // 
            // btnSaveReport
            // 
            this.btnSaveReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveReport.Location = new System.Drawing.Point(12, 590);
            this.btnSaveReport.Name = "btnSaveReport";
            this.btnSaveReport.Size = new System.Drawing.Size(180, 32);
            this.btnSaveReport.TabIndex = 4;
            this.btnSaveReport.Text = "💾 حفظ التقرير كملف نصي";
            this.btnSaveReport.UseVisualStyleBackColor = true;
            this.btnSaveReport.Click += new System.EventHandler(this.btnSaveReport_Click);
            // 
            // btnClearResults
            // 
            this.btnClearResults.BackColor = System.Drawing.Color.LavenderBlush;
            this.btnClearResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearResults.Location = new System.Drawing.Point(197, 590);
            this.btnClearResults.Name = "btnClearResults";
            this.btnClearResults.Size = new System.Drawing.Size(150, 32);
            this.btnClearResults.TabIndex = 5;
            this.btnClearResults.Text = "🗑 مسح النتائج";
            this.btnClearResults.UseVisualStyleBackColor = false;
            this.btnClearResults.Click += new System.EventHandler(this.btnClearResults_Click);
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblFooter.Location = new System.Drawing.Point(389, 589);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(365, 16);
            this.lblFooter.TabIndex = 6;
            this.lblFooter.Text = "أداة فحص للقراءة فقط - لا تقوم بتعديل أي إعداد في الراوتر";
            // 
            // llMoreApps
            // 
            this.llMoreApps.AutoSize = true;
            this.llMoreApps.Cursor = System.Windows.Forms.Cursors.Hand;
            this.llMoreApps.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.llMoreApps.Location = new System.Drawing.Point(404, 608);
            this.llMoreApps.Name = "llMoreApps";
            this.llMoreApps.Size = new System.Drawing.Size(334, 14);
            this.llMoreApps.TabIndex = 19;
            this.llMoreApps.TabStop = true;
            this.llMoreApps.Text = "اكتشف المزيد من أدوات وبرامج المايكروتيك عبر موقعنا ...";
            this.llMoreApps.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llMoreApps_LinkClicked);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 631);
            this.Controls.Add(this.llMoreApps);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.btnClearResults);
            this.Controls.Add(this.btnSaveReport);
            this.Controls.Add(this.rtbResults);
            this.Controls.Add(this.grpScan);
            this.Controls.Add(this.grpConnection);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Main";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "أداة الفحص الأمني لأجهزة MikroTik - MikroTrick Scanner";
            this.Load += new System.EventHandler(this.Main_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpScan.ResumeLayout(false);
            this.grpScan.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip tt1;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.Label lblConnStatus;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblPassHint;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblSslHint;
        private System.Windows.Forms.CheckBox chkUseSSL;
        private System.Windows.Forms.Label lblUserHint;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblIPHint;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.GroupBox grpScan;
        private System.Windows.Forms.Label lblScanHint;
        private System.Windows.Forms.Label lblScanStatus;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnStartScan;
        private System.Windows.Forms.RichTextBox rtbResults;
        private System.Windows.Forms.Button btnSaveReport;
        private System.Windows.Forms.Button btnClearResults;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.PictureBox PictureBox1;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.PictureBox PictureBox2;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.LinkLabel llMoreApps;
    }
}
