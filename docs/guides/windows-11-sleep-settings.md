# How to change the sleep timeout in Windows 11

Open **Settings > System > Power & battery > Screen, sleep, & hibernate timeouts**. Change **Make my device sleep after** for the power source you use. If you want the screen to stay lit longer while you read, change **Turn my screen off after** too.

## Set the timers for battery and plugged-in use

1. Press **Windows key + I** to open Settings, then select **System**.
2. Select **Power & battery**. On a desktop without a battery, look for **Power**. You'll usually see just one set of timers.
3. Expand **Screen, sleep, & hibernate timeouts**. Some versions call this section **Screen and sleep**, as shown in [this illustrated Windows 11 walkthrough](https://pureinfotech.com/change-sleep-times-windows-11/).
4. Note the current times so you can put them back later. Under **Plugged in**, choose how long Windows should wait before sleeping. If you see **Put my device to sleep after**, that's the sleep control.
5. Choose the screen-off time for the same power source. On a laptop, repeat both choices under **On battery**. You can set both sets of times while the charger is connected.

[Microsoft's Windows 11 power settings guide](https://support.microsoft.com/en-us/windows/experience/power-battery/power-settings-in-windows-11) describes both menus. You can leave the hibernate setting alone when adjusting these two timers.

## Which timer should you change?

Windows can switch off the display while the computer continues working. Sleep puts the computer into a low-power state and can pause applications. [Microsoft explains how the two idle timers work](https://learn.microsoft.com/en-us/windows-hardware/design/device-experiences/display--sleep--and-hibernate-idle-timers).

Try these example settings for a laptop you use at home and on the go.

| Power source | Screen off | Sleep | What to expect |
| --- | --- | --- | --- |
| On battery | 3 minutes | 5 minutes | Short breaks use less battery. |
| Plugged in | 5 minutes | 30 minutes | A file copy has time to continue with the screen dark. |

Both times count from inactivity. In the plugged-in example, if you last touched the keyboard at 2:00, the screen should go dark around 2:05 and the PC can sleep around 2:30. That leaves roughly 25 minutes between the two events, assuming nothing keeps the PC awake.

For reading a recipe across the kitchen, try a 15-minute screen timeout and a 30-minute sleep timeout. Check both values. A five-minute sleep timer can still cut your reading short even if the screen timer says 15 minutes.

To disable automatic idle sleep at your desk, choose **Never** for the plugged-in sleep timer if available. You can keep a short screen timeout and leave the battery settings unchanged.

## Check what happens when you step away

1. Save your work, pause video playback and stop any keep-awake timers. Leave the laptop lid open.
2. Plug in the charger. Set the plugged-in screen timeout to **1 minute** and sleep to **5 minutes**. Start a timer on your phone and stay seated without touching the PC.
3. Watch for the screen to go dark after about a minute. Move the mouse to bring it back. Change only the plugged-in screen timeout to **3 minutes** and repeat.
4. If the screen now stays lit past the first minute and goes dark around the third, you've identified the screen timer. A dark screen alone can't confirm sleep. Put back your preferred times.

If the screen goes dark early only when you walk away, check for **Automatically turn off my screen when I leave** on PCs with [presence sensing](https://support.microsoft.com/en-gb/windows/privacy/managing-presence-sensing-settings-in-windows-11). If closing the lid triggers sleep, Windows has a [separate lid setting](https://support.microsoft.com/en-us/windows/experience/power-battery/shut-down-sleep-or-hibernate-your-pc).

If you use WakePair, either active timer with time remaining asks Windows to stay awake. The screen can still turn off. Stop both timers when testing your usual sleep settings.
