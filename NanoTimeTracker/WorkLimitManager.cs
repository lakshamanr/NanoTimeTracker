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
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace NanoTimeTracker
{
    public class WorkLimitManager
    {
        private bool _warningThresholdShownToday = false;
        private bool _limitReachedShownToday = false;
        private DateTime _lastCheckDate = DateTime.Today;

        public event EventHandler WarningThresholdReached;
        public event EventHandler WorkLimitReached;
        public event EventHandler SessionLocked;
        public event EventHandler SessionUnlocked;

        public WorkLimitManager()
        {
            ResetDailyFlags();
            SystemEvents.SessionSwitch += OnSessionSwitch;
        }

        private void OnSessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionLock)
            {
                if (SessionLocked != null)
                    SessionLocked(this, EventArgs.Empty);
            }
            else if (e.Reason == SessionSwitchReason.SessionUnlock)
            {
                if (SessionUnlocked != null)
                    SessionUnlocked(this, EventArgs.Empty);
            }
        }

        public void CheckWorkLimit(double hoursWorkedToday)
        {
            if (DateTime.Today != _lastCheckDate)
            {
                ResetDailyFlags();
            }

            if (!Properties.Settings.Default.EnableWorkLimitNotifications)
                return;

            double dailyLimit = Properties.Settings.Default.DailyWorkLimitHours;
            double warningThreshold = Properties.Settings.Default.WorkLimitWarningThreshold;

            if (!_warningThresholdShownToday && hoursWorkedToday >= (dailyLimit * warningThreshold))
            {
                _warningThresholdShownToday = true;
                if (WarningThresholdReached != null)
                    WarningThresholdReached(this, EventArgs.Empty);
            }

            if (!_limitReachedShownToday && hoursWorkedToday >= dailyLimit)
            {
                _limitReachedShownToday = true;
                if (WorkLimitReached != null)
                    WorkLimitReached(this, EventArgs.Empty);
            }
        }

        public double GetWorkLimitProgress(double hoursWorkedToday)
        {
            double dailyLimit = Properties.Settings.Default.DailyWorkLimitHours;
            if (dailyLimit <= 0)
                return 0;
            return (hoursWorkedToday / dailyLimit) * 100.0;
        }

        public TimeSpan GetRemainingTime(double hoursWorkedToday)
        {
            double dailyLimit = Properties.Settings.Default.DailyWorkLimitHours;
            double remainingHours = dailyLimit - hoursWorkedToday;
            if (remainingHours < 0)
                remainingHours = 0;
            return TimeSpan.FromHours(remainingHours);
        }

        public TimeSpan GetOvertimeHours(double hoursWorkedToday)
        {
            double dailyLimit = Properties.Settings.Default.DailyWorkLimitHours;
            double overtime = hoursWorkedToday - dailyLimit;
            if (overtime < 0)
                overtime = 0;
            return TimeSpan.FromHours(overtime);
        }

        public WorkLimitStatus GetWorkLimitStatus(double hoursWorkedToday)
        {
            double dailyLimit = Properties.Settings.Default.DailyWorkLimitHours;
            double warningThreshold = Properties.Settings.Default.WorkLimitWarningThreshold;

            if (hoursWorkedToday >= dailyLimit)
                return WorkLimitStatus.OverLimit;
            else if (hoursWorkedToday >= (dailyLimit * warningThreshold))
                return WorkLimitStatus.Warning;
            else
                return WorkLimitStatus.Normal;
        }

        private void ResetDailyFlags()
        {
            _warningThresholdShownToday = false;
            _limitReachedShownToday = false;
            _lastCheckDate = DateTime.Today;
        }

        public void Dispose()
        {
            SystemEvents.SessionSwitch -= OnSessionSwitch;
        }
    }

    public enum WorkLimitStatus
    {
        Normal,
        Warning,
        OverLimit
    }
}
