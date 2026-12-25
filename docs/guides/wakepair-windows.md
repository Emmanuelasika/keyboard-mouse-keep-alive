# How to keep Windows awake with separate keyboard and mouse timers

Open WakePair, set the three fields on each card and click **Start** for the devices you want to use. You can leave pointer movement off. Windows receives a system sleep request while either countdown has time remaining.

![WakePair on Windows with both idle limits set to five hours](../../site/windows.png)

## Install the portable app

1. Open the [official GitHub release](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest). For Windows 11 x64, choose **WakePair.exe**. The source archive is for developers.
2. Save the EXE in a folder you intend to keep. This app runs from that location. It has no installation wizard. The Windows build is unsigned. If Windows shows a warning, check the source and verify the download before deciding whether to run it.
3. If you want to check the file, open PowerShell in its folder and run `Get-FileHash .\WakePair.exe -Algorithm SHA256`. Compare the complete hash to the WakePair.exe line in the same release’s **SHA256SUMS.txt**. Stop if it differs.
4. Open the app. A **Ready** label means you can configure a session. Click the tray icon to bring the window back if it is hidden.

## Choose which input counts

Open the menu below **Keyboard**. Choose **Any keyboard** if you switch between your laptop and desk, or choose the entry marked **Built-in** to count only the laptop keyboard. Then open the **Mouse** menu and choose a mouse, touchpad or **Any mouse or trackpad**. A separate keypad can appear as a keyboard if Windows reports it as a separate input.

- **Bluetooth** entries show the Bluetooth symbol when selected. For the Freewolf combo, choose **T96-BT2** under Keyboard and **T96Mouse1** under Mouse. Compatible Bluetooth Low Energy devices may also return battery readings.
- **USB** can mean a wired device or a wireless receiver. Some receivers use a generic name. Unplug the receiver, choose **Refresh devices** and check which entry disappeared. Reconnect and refresh again. Keep another input available for this test.
- **Built-in** covers inputs Windows identifies as internal, such as a laptop keyboard or touchpad. If a device is missing, try the general input option and test whether the timer resets.

## Maintain a Bluetooth connection

Windows version 1.2.1 adds an experimental switch. It starts off and can use extra battery when enabled.

1. Select the named Bluetooth Low Energy keyboard or mouse in its menu. An **Any** selection covers all inputs and does not request a specific Bluetooth connection.
2. Start the timer and turn on **Maintain Bluetooth connection**. Windows will try to reconnect when that device is available. Stopping or expiring its timer releases that request.
3. Look for **Linked**. Hover over the status for the number of disconnects WakePair observed during this session. A link can stay active while the accessory sleeps.
4. Leave the device alone past its usual sleep interval with time still on the timer. In a blank document, type one letter, or move the mouse once without clicking. Compare with the switch off, keeping the same device selected.

The switch cannot change the accessory’s firmware timeout. You can turn it off without stopping the computer’s keep-awake timer.

## Change hours while a timer is running

Click the number next to **hr**, type a value from 0 to 99 and press **Enter** or select **Apply**. The chosen timer restarts with the new duration. The other card keeps its own limit. Use the up and down arrow keys to adjust a number or **Esc** to discard changes. Minutes and seconds each accept 0 to 59. An unchanged value or an all-zero duration leaves Apply disabled.

## Try a short rehearsal

Set the keyboard to **00:02:00** and the mouse to **00:00:30**. Start both. Keep your hands off the pointer and type one letter in a blank document after 20 seconds. The keyboard timer should reset to two minutes. The mouse timer should reach zero about ten seconds later. Windows should still have an active sleep request from the keyboard.

Move the mouse to start its enabled countdown again. To switch to a five-hour session, enter **05:00:00** and select **Apply** on each card. Use **Hide to tray** to leave the app running. Right-click the tray icon to stop both timers or quit.

## What happens at sign-in?

In version 1.2, **Open at sign-in** launches the tray app and restarts the timers you left enabled. Stop a timer before quitting to leave it off next time. A **Start** button means that card is stopped. Turn off the sign-in option before moving or deleting the EXE.

Windows may still turn off the screen, and a wireless accessory can enter its own sleep mode. For a quick check, watch the countdown reset when you type on the selected keyboard.
