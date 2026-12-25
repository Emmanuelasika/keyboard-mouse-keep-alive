<p align="center"><a href="https://wakepair.pages.dev/"><img src="docs/wakepair.png" alt="WakePair — keyboard and mouse keep-alive timers for Windows and Mac" width="100%"></a></p>

# WakePair · Keyboard & Mouse Keep Alive

Keep your computer awake while you read, present, or step away from your desk. Give your keyboard and mouse different idle limits, down to the second. WakePair runs in the Windows system tray or the Mac menu bar. Version 1.1 brings a silver and graphite finish, with native Liquid Glass controls on macOS 26 and frosted panels on earlier supported Macs.

**[Download for Windows](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest/download/WakePair.exe)** &nbsp; · &nbsp; **[Download for Mac](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest/download/WakePair.dmg)** &nbsp; · &nbsp; [Website](https://wakepair.pages.dev/) &nbsp; · &nbsp; [Device guide](docs/devices.md) &nbsp; · &nbsp; [Releases & checksums](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest)

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="site/windows-dark.png">
    <img src="site/windows.png" width="47%" alt="Windows app with separate hour, minute and second fields for each input">
  </picture>
  &nbsp;
  <img src="site/macos.png" width="47%" alt="WakePair on macOS with the keyboard timer running and the mouse timer stopped">
</p>

## Get started

| Platform | Installation |
| --- | --- |
| [Windows 11 x64](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest/download/WakePair.exe) | Save the portable EXE in a permanent folder and open it. No installer is needed. The executable is unsigned, so SmartScreen may warn you. |
| [macOS 13 or later](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest/download/WakePair.dmg) | Open the DMG, drag WakePair into Applications, eject the disk image, then launch it. The app supports Apple silicon and Intel. It has an ad hoc signature and no Apple notarization. macOS may block it. See [Apple’s guidance](https://support.apple.com/en-us/102445). |

1. Enter a duration for each timer, from **00:00:01** to **99:59:59**. Both default to five hours.
2. Select **Start** on either card or both. Use **Stop** to edit a running timer.
3. Close the window to keep WakePair running. Reopen or quit from the tray or menu bar.

For example, set the keyboard to five hours and the mouse to twenty minutes. Typing resets the keyboard countdown. Moving the mouse resets the mouse countdown. When both reach zero, your regular power settings take over. The next input restarts its enabled timer.

## Wired, wireless and Bluetooth devices

The timers use keyboard and pointer activity recognized by the operating system. This covers common wired USB devices, wireless USB receivers including 2.4 GHz dongles, Bluetooth devices, and built-in keyboards and trackpads. Special input drivers and remote desktops may report activity differently.

| Feature | What it does |
| --- | --- |
| Computer keep awake | Requests protection from automatic system sleep while either timer has time left. Display sleep, security policies, manual sleep and lid behavior may still apply. |
| Optional mouse jiggler | Nudges the on-screen pointer one pixel on Windows or one point on Mac, then returns it. Runs every 30 seconds during an active mouse timer, with checks for recent movement and dragging. Sends no clicks or keystrokes. |
| Optional Bluetooth LE battery check | Requests a battery reading from a selected compatible device about every 30 seconds during its active timer. USB receivers generally do not expose this service. |

**Will it keep a wireless keyboard or mouse from going to sleep?** That depends on the device firmware. Simulated pointer movement happens on the computer. Even a successful Bluetooth battery reading cannot guarantee that the next physical keypress or movement will register. WakePair does not flash firmware or write settings to your accessories.

On Windows, use the menu under the device heading to select a recognized Bluetooth LE input. This also limits timer resets to that device. On Mac, use **Find devices** to select a battery source. The Mac timers continue to use all keyboard or pointer activity of the corresponding type.

[Browse 280 model and set entries across 58 brands and product lines](docs/devices.md) for connection details, the Freewolf T96 test results and a repeatable first-input test. These are reference entries, not certifications.

## Privacy and power

No account, cloud service or analytics SDK is required. WakePair uses Windows input headers or macOS activity counters. It does not record what you type. Pointer nudging checks the cursor position locally and may affect idle status. Settings are saved locally. Longer awake periods and Bluetooth checks can consume more battery.

## Build and test

- **Windows** — From a 64-bit PowerShell session on Windows 11, run `.\windows\Build.ps1 -Test`. The built-in .NET Framework compiler and Windows metadata produce `windows\WakePair.exe`. The tests cover time limits, input routing, timer controls and interface rendering.
- **Mac** — With Xcode installed, run `bash mac/build.sh`. The script builds both CPU architectures, tests the timers, verifies the signature and creates `mac/dist/WakePair.dmg`. See [Mac build notes](mac/README.md).
- **Website** — Serve the static `site` directory. No build step is needed.

[Report a device result](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/issues/new) with your model, operating system, connection type, idle interval and whether the first input registered. Please leave out serial numbers and Bluetooth addresses.
