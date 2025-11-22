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
    public class DaySummaryDialog : Form
    {
        private Label lblTitle;
        private Label lblTotalTime;
        private Label lblOvertime;
        private Label lblStatus;
        private Button btnOK;
        private Button btnDontShowAgain;

        public DaySummaryDialog(double totalHours, double limitHours)
        {
            InitializeComponent();
            SetSummaryData(totalHours, limitHours);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblTotalTime = new Label();
            this.lblOvertime = new Label();
            this.lblStatus = new Label();
            this.btnOK = new Button();
            this.btnDontShowAgain = new Button();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(360, 30);
            this.lblTitle.Text = "End of Day Summary";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblTotalTime
            this.lblTotalTime.AutoSize = false;
            this.lblTotalTime.Font = new Font("Segoe UI", 10F);
            this.lblTotalTime.Location = new Point(20, 60);
            this.lblTotalTime.Size = new Size(360, 25);
            this.lblTotalTime.TextAlign = ContentAlignment.MiddleLeft;

            // lblOvertime
            this.lblOvertime.AutoSize = false;
            this.lblOvertime.Font = new Font("Segoe UI", 10F);
            this.lblOvertime.Location = new Point(20, 90);
            this.lblOvertime.Size = new Size(360, 25);
            this.lblOvertime.TextAlign = ContentAlignment.MiddleLeft;

            // lblStatus
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new Font("Segoe UI", 9F);
            this.lblStatus.Location = new Point(20, 125);
            this.lblStatus.Size = new Size(360, 40);
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            // btnOK
            this.btnOK.DialogResult = DialogResult.OK;
            this.btnOK.Location = new Point(225, 180);
            this.btnOK.Size = new Size(75, 25);
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;

            // btnDontShowAgain
            this.btnDontShowAgain.Location = new Point(305, 180);
            this.btnDontShowAgain.Size = new Size(75, 25);
            this.btnDontShowAgain.Text = "Don't Show";
            this.btnDontShowAgain.UseVisualStyleBackColor = true;
            this.btnDontShowAgain.Click += new EventHandler(btnDontShowAgain_Click);

            // DaySummaryDialog
            this.AcceptButton = this.btnOK;
            this.ClientSize = new Size(400, 220);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTotalTime);
            this.Controls.Add(this.lblOvertime);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnDontShowAgain);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Day Summary";
            this.TopMost = true;

            this.ResumeLayout(false);
        }

        private void SetSummaryData(double totalHours, double limitHours)
        {
            TimeSpan totalTime = TimeSpan.FromHours(totalHours);
            TimeSpan limitTime = TimeSpan.FromHours(limitHours);
            TimeSpan overtime = totalHours > limitHours ? TimeSpan.FromHours(totalHours - limitHours) : TimeSpan.Zero;

            this.lblTotalTime.Text = string.Format("Total time worked today: {0}", Utils.FormatTimeSpan(totalTime));

            if (overtime > TimeSpan.Zero)
            {
                this.lblOvertime.Text = string.Format("Overtime: {0}", Utils.FormatTimeSpan(overtime));
                this.lblOvertime.ForeColor = Color.Red;
                this.lblStatus.Text = string.Format("You exceeded your daily limit of {0} by {1}.",
                    Utils.FormatTimeSpan(limitTime), Utils.FormatTimeSpan(overtime));
                this.lblStatus.ForeColor = Color.Red;
            }
            else
            {
                TimeSpan remaining = TimeSpan.FromHours(limitHours - totalHours);
                this.lblOvertime.Text = string.Format("Within limit (saved {0})", Utils.FormatTimeSpan(remaining));
                this.lblOvertime.ForeColor = Color.Green;
                this.lblStatus.Text = string.Format("Great job! You stayed within your {0} daily limit.",
                    Utils.FormatTimeSpan(limitTime));
                this.lblStatus.ForeColor = Color.Green;
            }
        }

        private void btnDontShowAgain_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ShowEndOfDaySummary = false;
            Properties.Settings.Default.Save();
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
