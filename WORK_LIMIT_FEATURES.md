# Work Time Limit Features

This document describes the new work time limit features added to NanoTimeTracker to help users limit their working time and avoid overworking.

## Overview

The enhanced NanoTimeTracker now helps users:
- Track daily work time against a configurable limit (default: 8 hours)
- Get warnings as they approach their daily limit
- Automatically pause/resume tracking on screen lock/unlock
- View end-of-day summaries
- Customize all settings through a comprehensive settings dialog

## New Features

### 1. Daily Work Limit Tracking

The application now tracks your total work time for each day and compares it against your configured daily limit.

**Visual Indicators:**
- **Green** - Normal (under 75% of limit)
- **Orange** - Warning (75%-100% of limit)
- **Red** - Over limit (exceeded daily limit)

The "Total Time Today" label changes color based on your progress toward the limit.

### 2. Notifications and Warnings

**Warning Threshold (Default: 75%)**
- When you reach 75% of your daily limit (e.g., 6 hours of an 8-hour limit), you'll receive a balloon notification
- The notification shows your current work time and remaining time

**Limit Reached (100%)**
- When you hit your daily work limit, a prominent dialog appears
- Optional sound alert (can be disabled in settings)
- The notification reminds you to consider stopping work for the day

### 3. Screen Lock Auto-Pause/Resume

**Auto-Pause on Screen Lock:**
- When you lock your screen or the system goes to sleep, the timer automatically pauses
- Your current task is saved with the time you locked the screen

**Auto-Resume on Screen Unlock:**
- **Manual mode (default):** When you unlock, a dialog asks if you want to resume the task
- **Automatic mode:** Timer automatically resumes when you unlock

This ensures accurate time tracking and prevents inflated work hours from lunch breaks, meetings, etc.

### 4. End-of-Day Summary

When you stop your last task of the day, a summary dialog appears showing:
- Total time worked today
- Overtime (if you exceeded your limit) in red
- Time saved (if you stayed under limit) in green
- Motivational message based on your performance

The summary shows once per day and can be disabled in settings.

### 5. Settings Dialog

Access via **Tools > Options...**

**Daily Work Limit Settings:**
- Set your daily work limit (1-16 hours, default: 8 hours)
- Set warning threshold percentage (50%-100%, default: 75%)

**Notification Settings:**
- Enable/disable work limit notifications
- Enable/disable sound when limit is reached
- Enable/disable end-of-day summary

**Auto-Pause Settings:**
- Enable/disable automatic pause on screen lock
- Enable/disable automatic resume on screen unlock

All settings are saved automatically and persist between sessions.

## Technical Implementation

### New Files

1. **WorkLimitManager.cs**
   - Manages work limit calculations and state
   - Monitors for threshold breaches
   - Detects screen lock/unlock events using Windows API
   - Raises events for UI updates

2. **Dialogs/SettingsDialog.cs**
   - Comprehensive settings UI
   - All work limit preferences
   - Real-time validation

3. **Dialogs/DaySummaryDialog.cs**
   - End-of-day summary display
   - Color-coded feedback
   - Option to disable future summaries

### Modified Files

1. **Properties/Settings.settings** & **Settings.Designer.cs**
   - Added 8 new settings for work limit features
   - All settings are user-scoped and persist

2. **LogWindow.cs**
   - Integrated WorkLimitManager
   - Added event handlers for warnings and screen lock events
   - Enhanced UpdateStatusDisplay with color coding
   - Added end-of-day summary logic

3. **NanoTimeTracker.csproj**
   - Added new source files to project

## Usage Guide

### First Time Setup

1. Launch NanoTimeTracker
2. Go to **Tools > Options...**
3. Set your daily work limit (default is 8 hours)
4. Configure notification and auto-pause preferences
5. Click OK to save

### Daily Use

1. **Start work:** Click "Start / Add..." and enter your task details
2. **Work normally:** The app tracks time in the background
3. **Monitor progress:** Watch the "Total Time Today" label:
   - Green = safe zone
   - Orange = approaching limit
   - Red = over limit
4. **Receive warnings:**
   - At 75% (6h of 8h): balloon notification
   - At 100% (8h): dialog warning
5. **Screen lock behavior:**
   - Lock screen → timer pauses automatically
   - Unlock → prompted to resume (or auto-resumes if configured)
6. **End of day:** Stop your task to see daily summary

### Tips for Best Results

- Set a realistic daily limit based on your target work hours
- Enable auto-pause to ensure accurate tracking during breaks
- Use the warning threshold to give yourself time to wrap up
- Review your end-of-day summary to track your work-life balance
- Adjust settings as needed to match your work style

## Technical Details

### Screen Lock Detection

Uses Windows Session Switch events via `Microsoft.Win32.SystemEvents`:
- `SessionSwitchReason.SessionLock` - screen locked
- `SessionSwitchReason.SessionUnlock` - screen unlocked

### Work Limit Calculation

```
Progress % = (Total Hours Today / Daily Limit) × 100

Status:
- Normal: < Warning Threshold %
- Warning: >= Warning Threshold % and < 100%
- Over Limit: >= 100%
```

### Data Persistence

All settings are stored in user settings (typically in AppData):
- Uses .NET ApplicationSettingsBase
- Automatic upgrade between versions
- No manual configuration required

## Platform Support

- **Windows 7 and later**
- Requires .NET Framework 2.0 or later
- Uses Windows Session Switch API for screen lock detection

## Known Limitations

1. Screen lock detection requires active Windows session
2. Summary shows once per calendar day (midnight reset)
3. Warning notifications show once per day per threshold

## Future Enhancements (Ideas)

- Weekly/monthly work hour reports
- Configurable hotkeys for quick actions
- Break reminders (e.g., take a break every 2 hours)
- Integration with calendar for automatic time blocking
- Export work limit compliance reports
- Multiple work limit profiles (weekday vs weekend)
- Pomodoro-style focus sessions

## License

These features are part of NanoTimeTracker and licensed under GPLv3.
