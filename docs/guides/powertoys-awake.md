# How to set a PowerToys Awake timer on Windows 11

Open **PowerToys Settings → Awake**, turn on **Enable Awake**, and choose **Keep awake for a time interval**. Enter the hours and minutes you need. Leave **Keep screen on** off for a background download, or turn it on to keep a presentation visible while Windows is unlocked.

## Set up a 90-minute session

1. If you need PowerToys, follow [Microsoft’s installation guide](https://learn.microsoft.com/en-us/windows/powertoys/install). You can install it from the Microsoft Store.
2. In Awake’s interval mode, enter **1 hour** and **30 minutes**. Changing either field restarts the countdown, so finish both edits before you start timing your task.
3. Hover over the Awake icon in the system tray near the clock. Check that the tooltip indicates a timed session. A passive icon means your usual Windows power settings are in charge.
4. To finish early, right-click the Awake icon and select **Keep using the selected power plan**. You can also disable Awake in Settings.

When the interval ends, Windows resumes its usual power behavior. There’s no scheduled sleep command. A video playing in another app, for instance, may still keep the PC awake. You can also put the PC to sleep manually during a session.

If your presentation ends at 4 p.m. regardless of when you start, choose **Keep awake until expiration** and set today’s date and the end time. That saves you recalculating the interval if the start slips. [Microsoft’s Awake guide](https://learn.microsoft.com/en-us/windows/powertoys/awake#settings) explains the modes and tray indicators.

## What happens when you press Windows + L?

According to [Microsoft’s lock screen guidance](https://learn.microsoft.com/en-us/windows/powertoys/awake#lock-screen-behavior), the active mode continues to keep the computer awake while you’re signed in and locked. By default, Windows can switch off the display. Lock your PC when you step away, even if a job is still running.

[PowerToys v0.103.3551](https://github.com/microsoft/PowerToys/releases/tag/v0.103.3551) added a choice for the locked display. If you see **Allow screen to turn off while locked**, leave it enabled to save power. To keep the lock screen visible, enable **Keep screen on** and turn **Allow screen to turn off while locked** off. [The setting’s description](https://github.com/microsoft/PowerToys/pull/51880) explains the two switches. Your desktop stays locked either way.

## Test whether work continues with the screen off

A dark monitor tells you very little about a running task. You can check for pauses with a clock in PowerShell.

1. Look up your [Windows 11 sleep timeout](https://support.microsoft.com/en-us/windows/experience/power-battery/power-settings-in-windows-11) under **Settings → System → Power & battery**. Check the sleep value for your current power source separately from the screen timeout.
2. Suppose the PC normally sleeps after five minutes. Set Awake for 15 minutes, leave the laptop lid open and run this in PowerShell.

   ```powershell
   1..60 | ForEach-Object {
       Get-Date -Format 'HH:mm:ss'
       Start-Sleep -Seconds 10
   }
   ```

3. Lock Windows, wait eight minutes and unlock it. The command prints a timestamp every ten seconds for about ten minutes. For a longer sleep timeout, wait a few minutes past that limit. Increase the repeat count by six per extra minute and extend the Awake interval to match.

Evenly spaced timestamps show that PowerShell kept running. A gap of several minutes means the loop stalled. Repeat with the same power source and check the tray mode. If the timestamps continued but a download stopped, check the browser’s download history for an error.

## When an idle timer fits better

PowerToys suits a fixed window. A 90-minute session started at 2 p.m. ends at 3:30 p.m., even if you type at 3:29.

For repeated breaks while writing, WakePair on Windows 11 x64 lets you start a 20-minute keyboard timer and a five-minute mouse timer. Typing at 3:29 extends the keyboard timer to 3:49. Moving the mouse at 3:30 extends only its timer to 3:35. WakePair requests protection from automatic system sleep while either timer has time left. The display can still turn off. Once both expire, the next matching input restarts its enabled timer.
