# Why Windows 11 won't sleep or wakes up by itself

If your PC stays awake past its sleep deadline, run `powercfg /requests` while the problem is happening. If it sleeps and then wakes unexpectedly, run `powercfg /lastwake` as soon as you notice. For a PC that wakes at the same time most nights, check `powercfg /waketimers` **before** bed. A timer that already fired may be gone by morning.

## Check which timer you're watching

Open **Settings > System > Power & battery > Screen, sleep & hibernate timeouts**. Find the sleep interval for the power source you're using. A laptop may have different values on battery and when plugged in. If the applicable sleep interval says **Never**, there's no automatic sleep deadline to miss.

Windows has [separate settings for the screen and system sleep](https://support.microsoft.com/en-us/windows/experience/power-battery/power-settings-in-windows-11). If the screen turns off after five minutes and sleep is set for thirty, a dark screen at minute six tells you little about whether the PC will sleep.

Search Start for **Command Prompt** and choose **Run as administrator** on your own PC. The following commands only read information. [Microsoft's powercfg reference](https://learn.microsoft.com/en-us/windows-hardware/design/device-experiences/powercfg-command-line-options) describes what each can report.

## If Windows stays awake past the deadline

Leave your usual apps running and enter this command.

```cmd
powercfg /requests
```

Look under `SYSTEM` for an app, service or driver asking Windows to stay awake. A `DISPLAY` entry concerns the screen. Check whether the same name also appears under `SYSTEM`. Microsoft explains how [the two idle timers work](https://learn.microsoft.com/en-us/windows/win32/power/system-sleep-criteria).

Try to make one entry disappear and reappear.

1. Note the name and any reason shown. If an audio driver mentions a stream, start with the app playing sound.
2. Pause playback and run the command again. If the entry disappears, resume playback and check whether it returns.
3. Pause again and leave the PC untouched for the full sleep interval. Count from your last input, including pressing Enter. Keep the charger and other apps as they were.

If the entry follows playback and the PC sleeps with playback paused, you've connected the symptom to a specific activity. If every category says `None`, you know only that Windows showed no active request at that moment. Input can still restart the idle countdown.

**Using WakePair?** While either timer has time left, WakePair asks Windows to keep the system awake. The screen can still turn off. Stop both timers for the comparison or quit from the tray. Closing the window leaves the app running, and typing the command can restart an expired keyboard timer that's still enabled.

## If the PC wakes on its own

Run this before another sleep and wake cycle replaces the event you're investigating.

```cmd
powercfg /lastwake
```

If Windows names a device, record its name. If the result is blank or ambiguous, leave the cause open. These two checks give you candidates for the next test.

| Command | What it shows | How to use it |
| --- | --- | --- |
| `powercfg /devicequery wake_armed` | Devices currently allowed to wake the PC | Compare the names with the last wake source. A device can appear here every night without causing a wake. |
| `powercfg /waketimers` | Active timers that can wake the PC when timer wakes are enabled | Note the scheduled time and any task name before putting the PC to sleep. |

For example, suppose the PC regularly wakes around 2 a.m. Check for a timer due around then before bed. If you see the PC wake, check `/lastwake` immediately and compare the result with your notes. If you wake the PC yourself at breakfast, Windows may report your own keypress instead.

If the last wake points to an external mouse, try one sleep cycle with that mouse switched off and another with it on, keeping the rest of the setup the same. A repeatable difference gives you a reason to investigate that mouse without disabling wake for every USB device.
