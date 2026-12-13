//-----------------------------------------------------------------------
// <copyright file="FreeMikroTikSecurityScan" company="MusaleM">
//     Author: Mustafa Shaheen 
//     Copyright (c) 2025 All rights reserved.
//               ::: EasyVouch :::
//       ::: MADE WITH LOVE FROM EGYPT :::
//        :::  m.shaheenx@gmail.com  :::
//          :::  002 01223084810  :::
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FreeMikroTikSecurityScan
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        // Plain-text copy of the latest report (no colours), kept so it can be saved to a file on request
        private readonly List<string> currentReportLines = new List<string>();

        // Versions known to contain the fix for the MikroTrick vulnerability (update this list when newer builds are released)
        private readonly string[] safeVersions = { "7.24.2", "7.23.4", "6.49.21", "7.25beta3" };

        // Patterns that indicate exploitation of the vulnerability inside the logs
        private readonly string[] iocPatterns = { "-2@", "user -2", "ssh:-2" };

        // IP addresses reported publicly as sources of attacks related to the vulnerability (for guidance only, may change over time)
        private readonly string[] knownBadIps = { "82.192.72.4", "103.102.31.18" };

        private void Main_Load(object sender, EventArgs e)
        {
            rtbResults.Text = "";
            lblScanStatus.Text = "";
        }

        #region Connection test only

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            SetControlsEnabled(false);
            lblConnStatus.Text = "جارِ الاتصال...";
            lblConnStatus.ForeColor = Color.DimGray;

            string host = txtIP.Text.Trim();
            int port = GetSelectedPort();
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;
            bool useSsl = chkUseSSL.Checked;

            try
            {
                bool ok = await Task.Run(() =>
                {
                    var api = new MikroTikApiClient();
                    try
                    {
                        api.Connect(host, port, useSsl);
                        return api.Login(user, pass);
                    }
                    finally
                    {
                        api.Disconnect();
                    }
                });

                if (ok)
                {
                    lblConnStatus.Text = "✔ تم الاتصال وتسجيل الدخول بنجاح.";
                    lblConnStatus.ForeColor = Color.Green;
                }
                else
                {
                    lblConnStatus.Text = "✘ فشل تسجيل الدخول - تحقق من اسم المستخدم وكلمة المرور.";
                    lblConnStatus.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblConnStatus.Text = "✘ فشل الاتصال: " + ex.Message;
                lblConnStatus.ForeColor = Color.Red;
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        #endregion

        #region Full scan

        private async void btnStartScan_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            SetControlsEnabled(false);
            rtbResults.Clear();
            currentReportLines.Clear();
            progressBar1.Style = ProgressBarStyle.Marquee;
            lblScanStatus.Text = "جارِ الفحص...";
            lblScanStatus.ForeColor = Color.Black;

            string host = txtIP.Text.Trim();
            int port = GetSelectedPort();
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;
            bool useSsl = chkUseSSL.Checked;

            // Created on the UI thread, so Report() callbacks are marshalled back to the UI thread automatically
            var progress = new Progress<ScanMessage>(msg => AppendLine(msg.Text, msg.Level));

            try
            {
                await Task.Run(() => RunFullScan(host, port, user, pass, useSsl, progress));
                lblScanStatus.Text = "✔ اكتمل الفحص";
                lblScanStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                AppendLine("حدث خطأ عام أثناء الفحص: " + ex.Message, MessageLevel.Danger);
                lblScanStatus.Text = "✘ توقف الفحص بسبب خطأ";
                lblScanStatus.ForeColor = Color.Red;
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Blocks;
                progressBar1.Value = 0;
                SetControlsEnabled(true);
            }
        }

        /// <summary>
        /// Runs all scan steps in order. Executes on a background thread.
        /// Every command used here is a "Print" (read-only) command and modifies nothing on the router.
        /// </summary>
        private void RunFullScan(string host, int port, string user, string pass, bool useSsl, IProgress<ScanMessage> progress)
        {
            var api = new MikroTikApiClient();
            try
            {
                progress.Report(new ScanMessage("جارِ الاتصال بالراوتر على " + host + ":" + port + " ...", MessageLevel.Info));
                api.Connect(host, port, useSsl);
                progress.Report(new ScanMessage("تم الاتصال، جارِ تسجيل الدخول...", MessageLevel.Info));

                if (!api.Login(user, pass))
                {
                    progress.Report(new ScanMessage("✘ فشل تسجيل الدخول. تأكد من اسم المستخدم وكلمة المرور ثم أعد المحاولة.", MessageLevel.Danger));
                    return;
                }
                progress.Report(new ScanMessage("✔ تم تسجيل الدخول بنجاح." + Environment.NewLine, MessageLevel.Success));

                CheckVersion(api, progress);
                CheckUsers(api, progress);
                CheckSshExposure(api, progress);
                CheckLogs(api, progress);
                CheckSchedulerAndScripts(api, progress);

                progress.Report(new ScanMessage(Environment.NewLine + "=== انتهى الفحص ===", MessageLevel.Info));
            }
            finally
            {
                api.Disconnect();
            }
        }

        private void CheckVersion(MikroTikApiClient api, IProgress<ScanMessage> progress)
        {
            try
            {
                progress.Report(new ScanMessage("--- ١) فحص نسخة نظام RouterOS ---", MessageLevel.Info));
                List<Dictionary<string, string>> res = api.Query("/system/resource/print");
                if (res.Count > 0 && res[0].ContainsKey("version"))
                {
                    string ver = res[0]["version"];
                    progress.Report(new ScanMessage("النسخة الحالية المثبّتة: " + ver, MessageLevel.Info));

                    bool isSafe = safeVersions.Any(v => ver.Contains(v));
                    if (isSafe)
                    {
                        progress.Report(new ScanMessage("✔ النسخة محدّثة وتحتوي على إصلاح ثغرة MikroTrick.", MessageLevel.Success));
                    }
                    else
                    {
                        progress.Report(new ScanMessage("⚠ لم يتم التأكد من أن هذه النسخة تحتوي على الإصلاح. يُنصح بمراجعة موقع MikroTik الرسمي والتحديث فوراً.", MessageLevel.Warning));
                    }
                }
                else
                {
                    progress.Report(new ScanMessage("⚠ تعذّر تحديد رقم النسخة من رد الراوتر.", MessageLevel.Warning));
                }
            }
            catch (Exception ex)
            {
                progress.Report(new ScanMessage("⚠ تعذّر قراءة نسخة النظام: " + ex.Message, MessageLevel.Warning));
            }
        }

        private void CheckUsers(MikroTikApiClient api, IProgress<ScanMessage> progress)
        {
            try
            {
                progress.Report(new ScanMessage(Environment.NewLine + "--- ٢) فحص حسابات المستخدمين ---", MessageLevel.Info));
                List<Dictionary<string, string>> users = api.Query("/user/print");
                bool foundSuspicious = false;

                foreach (Dictionary<string, string> u in users)
                {
                    string name = u.ContainsKey("name") ? u["name"] : "";
                    string group = u.ContainsKey("group") ? u["group"] : "؟";
                    progress.Report(new ScanMessage("مستخدم: " + name + "  |  الصلاحية: " + group, MessageLevel.Info));

                    if (name.ToLowerInvariant() == "ops" || name.StartsWith("-", StringComparison.Ordinal))
                    {
                        foundSuspicious = true;
                        progress.Report(new ScanMessage("🚨 هذا الاسم يطابق نمط الحسابات التي يزرعها المهاجم بعد الاختراق! راجعه فوراً واحذفه إن لم تكن أنت من أنشأه.", MessageLevel.Danger));
                    }
                }

                if (!foundSuspicious)
                {
                    progress.Report(new ScanMessage("✔ لم يتم العثور على حسابات مستخدمين مشبوهة.", MessageLevel.Success));
                }
            }
            catch (Exception ex)
            {
                progress.Report(new ScanMessage("⚠ تعذّر قراءة قائمة المستخدمين: " + ex.Message, MessageLevel.Warning));
            }
        }

        private void CheckSshExposure(MikroTikApiClient api, IProgress<ScanMessage> progress)
        {
            try
            {
                progress.Report(new ScanMessage(Environment.NewLine + "--- ٣) فحص إعدادات خدمة SSH ---", MessageLevel.Info));
                List<Dictionary<string, string>> services = api.Query("/ip/service/print");
                bool sshFound = false;

                foreach (Dictionary<string, string> s in services)
                {
                    if (s.ContainsKey("name") && s["name"] == "ssh")
                    {
                        sshFound = true;
                        string disabled = s.ContainsKey("disabled") ? s["disabled"] : "false";
                        string address = s.ContainsKey("address") ? s["address"] : "";

                        if (disabled == "true")
                        {
                            progress.Report(new ScanMessage("✔ خدمة SSH معطّلة بالكامل - آمن.", MessageLevel.Success));
                        }
                        else if (address == "")
                        {
                            progress.Report(new ScanMessage("⚠ خدمة SSH مفعّلة ومفتوحة لأي عنوان IP على الإنترنت! يُنصح بتقييدها بعناوين معينة فقط من خلال حقل Address في /ip service.", MessageLevel.Warning));
                        }
                        else
                        {
                            progress.Report(new ScanMessage("✔ خدمة SSH مقيّدة بالعناوين التالية فقط: " + address, MessageLevel.Success));
                        }
                    }
                }

                if (!sshFound)
                {
                    progress.Report(new ScanMessage("⚠ تعذّر العثور على إعدادات خدمة SSH ضمن الرد.", MessageLevel.Warning));
                }
            }
            catch (Exception ex)
            {
                progress.Report(new ScanMessage("⚠ تعذّر قراءة إعدادات الخدمات: " + ex.Message, MessageLevel.Warning));
            }
        }

        private void CheckLogs(MikroTikApiClient api, IProgress<ScanMessage> progress)
        {
            try
            {
                progress.Report(new ScanMessage(Environment.NewLine + "--- ٤) فحص السجلات (Logs) بحثاً عن مؤشرات اختراق ---", MessageLevel.Info));
                List<Dictionary<string, string>> logs = api.Query("/log/print");
                bool foundIoc = false;

                foreach (Dictionary<string, string> l in logs)
                {
                    string msg = l.ContainsKey("message") ? l["message"] : "";

                    foreach (string pat in iocPatterns)
                    {
                        if (msg.Contains(pat))
                        {
                            progress.Report(new ScanMessage("🚨 أثر اختراق محتمل في السجلات: " + msg, MessageLevel.Danger));
                            foundIoc = true;
                            break;
                        }
                    }

                    foreach (string ip in knownBadIps)
                    {
                        if (msg.Contains(ip))
                        {
                            progress.Report(new ScanMessage("🚨 اتصال من عنوان IP معروف بارتباطه بهجمات مشابهة: " + msg, MessageLevel.Danger));
                            foundIoc = true;
                            break;
                        }
                    }
                }

                if (!foundIoc)
                {
                    progress.Report(new ScanMessage("✔ لم يتم العثور على مؤشرات اختراق معروفة ضمن السجلات الحالية والمتاحة.", MessageLevel.Success));
                }
            }
            catch (Exception ex)
            {
                progress.Report(new ScanMessage("⚠ تعذّر قراءة السجلات: " + ex.Message, MessageLevel.Warning));
            }
        }

        private void CheckSchedulerAndScripts(MikroTikApiClient api, IProgress<ScanMessage> progress)
        {
            try
            {
                progress.Report(new ScanMessage(Environment.NewLine + "--- ٥) فحص المهام المجدولة (Scheduler) والسكربتات ---", MessageLevel.Info));

                List<Dictionary<string, string>> schedulers = api.Query("/system/scheduler/print");
                if (schedulers.Count == 0)
                {
                    progress.Report(new ScanMessage("✔ لا توجد مهام مجدولة على الراوتر.", MessageLevel.Success));
                }
                else
                {
                    foreach (Dictionary<string, string> sch in schedulers)
                    {
                        string name = sch.ContainsKey("name") ? sch["name"] : "؟";
                        progress.Report(new ScanMessage("⚠ مهمة مجدولة موجودة: " + name + " - تأكد من أنك من قام بإنشائها.", MessageLevel.Warning));
                    }
                }

                List<Dictionary<string, string>> scripts = api.Query("/system/script/print");
                if (scripts.Count == 0)
                {
                    progress.Report(new ScanMessage("✔ لا توجد سكربتات محفوظة على الراوتر.", MessageLevel.Success));
                }
                else
                {
                    foreach (Dictionary<string, string> sc in scripts)
                    {
                        string name = sc.ContainsKey("name") ? sc["name"] : "؟";
                        progress.Report(new ScanMessage("⚠ سكربت موجود: " + name + " - راجع محتواه يدوياً للتأكد من عدم وجود أوامر ضارة.", MessageLevel.Warning));
                    }
                }
            }
            catch (Exception ex)
            {
                progress.Report(new ScanMessage("⚠ تعذّر قراءة المهام المجدولة والسكربتات: " + ex.Message, MessageLevel.Warning));
            }
        }

        #endregion

        #region UI helpers

        private bool ValidateInputs()
        {
            if (txtIP.Text.Trim() == "")
            {
                MessageBox.Show("من فضلك أدخل عنوان IP الخاص بالراوتر أولاً.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIP.Focus();
                return false;
            }
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("من فضلك أدخل اسم المستخدم.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }
            return true;
        }

        private int GetSelectedPort()
        {
            return chkUseSSL.Checked ? 8729 : 8728;
        }

        private void SetControlsEnabled(bool enabled)
        {
            btnConnect.Enabled = enabled;
            btnStartScan.Enabled = enabled;
            txtIP.Enabled = enabled;
            txtUsername.Enabled = enabled;
            txtPassword.Enabled = enabled;
            chkUseSSL.Enabled = enabled;
        }

        /// <summary>Appends a coloured line to the results box, keeping a plain-text copy for saving the report later.</summary>
        private void AppendLine(string text, MessageLevel level)
        {
            currentReportLines.Add(text);

            rtbResults.SelectionStart = rtbResults.TextLength;
            rtbResults.SelectionLength = 0;

            switch (level)
            {
                case MessageLevel.Success:
                    rtbResults.SelectionColor = Color.Green;
                    break;
                case MessageLevel.Warning:
                    rtbResults.SelectionColor = Color.DarkOrange;
                    break;
                case MessageLevel.Danger:
                    rtbResults.SelectionColor = Color.Red;
                    break;
                default:
                    rtbResults.SelectionColor = Color.Black;
                    break;
            }

            rtbResults.AppendText(text + Environment.NewLine);
            rtbResults.ScrollToCaret();
        }

        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            if (currentReportLines.Count == 0)
            {
                MessageBox.Show("لا توجد نتائج لحفظها بعد. قم بتشغيل الفحص أولاً.", "لا توجد بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف نصي (*.txt)|*.txt";
                sfd.FileName = "تقرير_فحص_ميكروتك_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllLines(sfd.FileName, currentReportLines, System.Text.Encoding.UTF8);
                        MessageBox.Show("تم حفظ التقرير بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("تعذّر حفظ الملف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnClearResults_Click(object sender, EventArgs e)
        {
            rtbResults.Clear();
            currentReportLines.Clear();
            lblScanStatus.Text = "";
            progressBar1.Value = 0;
        }

        private void llMoreApps_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://musalem.github.io/easyvouch/",
                    UseShellExecute = true
                });

                // minimise the main form to the taskbar
                this.WindowState = FormWindowState.Minimized;
            }
            catch
            {
                // silently ignore any error
            }
        }

        #endregion
    }
}
