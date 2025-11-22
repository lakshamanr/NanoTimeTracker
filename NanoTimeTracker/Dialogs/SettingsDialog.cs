/*
Nano TimeTracker - a small free windows time-tracking utility
Copyright (C) 2011 Tao Klerks

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <http://www.gnu.org/licenses/>.

 */

using System;
using System.Drawing;
using System.Windows.Forms;

namespace NanoTimeTracker.Dialogs
{
    public class SettingsDialog : Form
    {
        private Label lblDailyLimit;
        private NumericUpDown numDailyLimit;
        private Label lblHours;
        private CheckBox chkEnableNotifications;
        private CheckBox chkPlaySound;
        private CheckBox chkAutoPause;
        private CheckBox chkAutoResume;
        private CheckBox chkShowDaySummary;
        private Label lblWarningThreshold;
        private NumericUpDown numWarningThreshold;
        private Label lblPercent;
        private Button btnOK;
        private Button btnCancel;
        private GroupBox grpWorkLimit;
        private GroupBox grpNotifications;
        private GroupBox grpAutoPause;

        public SettingsDialog()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.lblDailyLimit = new Label();
            this.numDailyLimit = new NumericUpDown();
            this.lblHours = new Label();
            this.chkEnableNotifications = new CheckBox();
            this.chkPlaySound = new CheckBox();
            this.chkAutoPause = new CheckBox();
            this.chkAutoResume = new CheckBox();
            this.chkShowDaySummary = new CheckBox();
            this.lblWarningThreshold = new Label();
            this.numWarningThreshold = new NumericUpDown();
            this.lblPercent = new Label();
            this.btnOK = new Button();
            this.btnCancel = new Button();
            this.grpWorkLimit = new GroupBox();
            this.grpNotifications = new GroupBox();
            this.grpAutoPause = new GroupBox();

            ((System.ComponentModel.ISupportInitialize)(this.numDailyLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWarningThreshold)).BeginInit();
            this.grpWorkLimit.SuspendLayout();
            this.grpNotifications.SuspendLayout();
            this.grpAutoPause.SuspendLayout();
            this.SuspendLayout();

            // grpWorkLimit
            this.grpWorkLimit.Location = new Point(10, 10);
            this.grpWorkLimit.Size = new Size(380, 80);
            this.grpWorkLimit.Text = "Daily Work Limit";
            this.grpWorkLimit.Controls.Add(this.lblDailyLimit);
            this.grpWorkLimit.Controls.Add(this.numDailyLimit);
            this.grpWorkLimit.Controls.Add(this.lblHours);
            this.grpWorkLimit.Controls.Add(this.lblWarningThreshold);
            this.grpWorkLimit.Controls.Add(this.numWarningThreshold);
            this.grpWorkLimit.Controls.Add(this.lblPercent);

            // lblDailyLimit
            this.lblDailyLimit.AutoSize = true;
            this.lblDailyLimit.Location = new Point(10, 25);
            this.lblDailyLimit.Text = "Daily work limit:";

            // numDailyLimit
            this.numDailyLimit.DecimalPlaces = 1;
            this.numDailyLimit.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numDailyLimit.Location = new Point(110, 23);
            this.numDailyLimit.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            this.numDailyLimit.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDailyLimit.Size = new Size(60, 20);
            this.numDailyLimit.Value = new decimal(new int[] { 8, 0, 0, 0 });

            // lblHours
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new Point(175, 25);
            this.lblHours.Text = "hours";

            // lblWarningThreshold
            this.lblWarningThreshold.AutoSize = true;
            this.lblWarningThreshold.Location = new Point(10, 50);
            this.lblWarningThreshold.Text = "Warning threshold:";

            // numWarningThreshold
            this.numWarningThreshold.DecimalPlaces = 0;
            this.numWarningThreshold.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.numWarningThreshold.Location = new Point(110, 48);
            this.numWarningThreshold.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numWarningThreshold.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numWarningThreshold.Size = new Size(60, 20);
            this.numWarningThreshold.Value = new decimal(new int[] { 75, 0, 0, 0 });

            // lblPercent
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new Point(175, 50);
            this.lblPercent.Text = "% of limit";

            // grpNotifications
            this.grpNotifications.Location = new Point(10, 95);
            this.grpNotifications.Size = new Size(380, 95);
            this.grpNotifications.Text = "Notifications";
            this.grpNotifications.Controls.Add(this.chkEnableNotifications);
            this.grpNotifications.Controls.Add(this.chkPlaySound);
            this.grpNotifications.Controls.Add(this.chkShowDaySummary);

            // chkEnableNotifications
            this.chkEnableNotifications.AutoSize = true;
            this.chkEnableNotifications.Location = new Point(10, 20);
            this.chkEnableNotifications.Text = "Enable work limit notifications";
            this.chkEnableNotifications.Size = new Size(300, 17);

            // chkPlaySound
            this.chkPlaySound.AutoSize = true;
            this.chkPlaySound.Location = new Point(10, 43);
            this.chkPlaySound.Text = "Play sound when limit is reached";
            this.chkPlaySound.Size = new Size(300, 17);

            // chkShowDaySummary
            this.chkShowDaySummary.AutoSize = true;
            this.chkShowDaySummary.Location = new Point(10, 66);
            this.chkShowDaySummary.Text = "Show end-of-day summary";
            this.chkShowDaySummary.Size = new Size(300, 17);

            // grpAutoPause
            this.grpAutoPause.Location = new Point(10, 195);
            this.grpAutoPause.Size = new Size(380, 70);
            this.grpAutoPause.Text = "Auto-Pause on Screen Lock";
            this.grpAutoPause.Controls.Add(this.chkAutoPause);
            this.grpAutoPause.Controls.Add(this.chkAutoResume);

            // chkAutoPause
            this.chkAutoPause.AutoSize = true;
            this.chkAutoPause.Location = new Point(10, 20);
            this.chkAutoPause.Text = "Automatically pause timer when screen locks";
            this.chkAutoPause.Size = new Size(300, 17);

            // chkAutoResume
            this.chkAutoResume.AutoSize = true;
            this.chkAutoResume.Location = new Point(10, 43);
            this.chkAutoResume.Text = "Automatically resume timer when screen unlocks";
            this.chkAutoResume.Size = new Size(300, 17);

            // btnOK
            this.btnOK.DialogResult = DialogResult.OK;
            this.btnOK.Location = new Point(230, 280);
            this.btnOK.Size = new Size(75, 25);
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new EventHandler(btnOK_Click);

            // btnCancel
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new Point(310, 280);
            this.btnCancel.Size = new Size(75, 25);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;

            // SettingsDialog
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(400, 320);
            this.Controls.Add(this.grpWorkLimit);
            this.Controls.Add(this.grpNotifications);
            this.Controls.Add(this.grpAutoPause);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Settings";

            ((System.ComponentModel.ISupportInitialize)(this.numDailyLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWarningThreshold)).EndInit();
            this.grpWorkLimit.ResumeLayout(false);
            this.grpWorkLimit.PerformLayout();
            this.grpNotifications.ResumeLayout(false);
            this.grpNotifications.PerformLayout();
            this.grpAutoPause.ResumeLayout(false);
            this.grpAutoPause.PerformLayout();
            this.ResumeLayout(false);
        }

        private void LoadSettings()
        {
            numDailyLimit.Value = (decimal)Properties.Settings.Default.DailyWorkLimitHours;
            numWarningThreshold.Value = (decimal)(Properties.Settings.Default.WorkLimitWarningThreshold * 100);
            chkEnableNotifications.Checked = Properties.Settings.Default.EnableWorkLimitNotifications;
            chkPlaySound.Checked = Properties.Settings.Default.PlaySoundOnLimitReached;
            chkAutoPause.Checked = Properties.Settings.Default.AutoPauseOnScreenLock;
            chkAutoResume.Checked = Properties.Settings.Default.AutoResumeOnScreenUnlock;
            chkShowDaySummary.Checked = Properties.Settings.Default.ShowEndOfDaySummary;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.DailyWorkLimitHours = (double)numDailyLimit.Value;
            Properties.Settings.Default.WorkLimitWarningThreshold = (double)numWarningThreshold.Value / 100.0;
            Properties.Settings.Default.EnableWorkLimitNotifications = chkEnableNotifications.Checked;
            Properties.Settings.Default.PlaySoundOnLimitReached = chkPlaySound.Checked;
            Properties.Settings.Default.AutoPauseOnScreenLock = chkAutoPause.Checked;
            Properties.Settings.Default.AutoResumeOnScreenUnlock = chkAutoResume.Checked;
            Properties.Settings.Default.ShowEndOfDaySummary = chkShowDaySummary.Checked;
            Properties.Settings.Default.Save();
        }
    }
}
