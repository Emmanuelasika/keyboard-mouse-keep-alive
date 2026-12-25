# How to keep a Mac awake with the screen off

On a plugged-in MacBook, go to **System Settings > Battery > Options** and turn on **Prevent automatic sleeping on power adapter when the display is off**. On a desktop Mac, use **System Settings > Energy**. You can still let the screen go dark after a few minutes and require a password when you return.

## Set up a MacBook for a long task

Suppose you're exporting a video at your desk. You want the export to continue while you're away, but there's no reason to leave the preview lit the whole time.

1. Connect the MacBook to power and leave the lid open.
2. Open the **Apple menu > System Settings > Battery > Options**. Enable the automatic sleep prevention switch described above, then click **Done** if prompted.
3. Go back to **Lock Screen** in the sidebar. Find the display timeout for **power adapter** and choose a short interval, such as five minutes.
4. Leave the **battery** timeout at your usual setting. If you unplug the MacBook, the power adapter switch no longer protects the export from idle sleep.

If you're reading a long document and want the page to stay visible, increase the display timeout for your current power source instead. The sleep prevention switch alone still lets the panel go dark. [Apple's sleep and wake guide](https://support.apple.com/guide/mac-help/mchle41a6ccd/mac) lists both controls and notes that available options vary by Mac.

## Find the desktop setting on an iMac, Mac mini or Mac Studio

Open **System Settings > Energy** and turn on **Prevent automatic sleeping when the display is off**. If your sidebar says **Energy Saver**, use that pane. That's the name in [Apple's macOS Sonoma instructions](https://support.apple.com/guide/mac-help/mchle41a6ccd/14.0/mac/14.0).

Set the display timeout separately under **Lock Screen**. You can leave **Wake for network access** alone for a local export. That option lets a sleeping Mac wake to respond to certain network requests.

## Can you lock the Mac while it works?

Yes. Choose **Apple menu > Lock Screen** before walking away. [Locking your Mac](https://support.apple.com/guide/mac-help/mchl8e8b6a34/mac) protects access to your session. Choosing **Sleep** from the same menu deliberately puts the computer to sleep, even if you've prevented automatic sleep.

A password prompt on your return tells you the session locked. It can't tell you whether the Mac slept. You can keep your usual [password requirement in Lock Screen settings](https://support.apple.com/guide/mac-help/mh11784/mac) throughout the following test.

## Check what happened while the screen was dark

Before relying on the setting overnight, try a short test. Open **Terminal**, paste this block and press Return. It prints the current time every ten seconds until you stop it. It makes no changes to your power settings.

```sh
while true
do
  date '+%H:%M:%S'
  sleep 10
done
```

Here, `sleep 10` pauses just the command loop. Wait for two time readings, lock the screen and leave the Mac alone for several minutes beyond the display timeout. Unlock it and press **Control-C** in Terminal.

- **Times continue roughly ten seconds apart.** The loop kept running through the interval. If the export still stalled, check the app for an error or a prompt waiting for input.
- **Several minutes are missing.** The loop paused. System sleep is one possible cause. Check that the MacBook stayed on external power, confirm the switch is on and repeat the test. A small timing variation is normal.

For a one-off job, restore your previous settings when it finishes to save power. If you prefer a time limit tied to your last input, WakePair requests protection from automatic system sleep while either its keyboard or mouse timer has time left. Display and password settings still apply.
