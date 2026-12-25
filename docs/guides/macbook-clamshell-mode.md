# How to use a MacBook with the lid closed in clamshell mode

Connect your MacBook to power, an external monitor, a keyboard, and a mouse or trackpad. Get the desktop working on the monitor with the lid open, then close it. If the screen stays dark, press a key on the external keyboard. A USB-C monitor that supplies power to the Mac can take the place of a separate charger.

## Set up one monitor first

1. **Open the lid and unlock the Mac.** Connect the external keyboard and mouse. If they use Bluetooth, pair them in **System Settings > Bluetooth**. Open a blank document, type a few letters, then select them with the mouse. This checks both devices before you lose access to the built-in controls.
2. **Connect power.** For the first test, use the MacBook’s usual power adapter if you’re unsure how much power your monitor or dock supplies. A monitor plugged into a wall outlet can still leave the MacBook running on battery.
3. **Connect one monitor.** Select the matching input on the monitor, such as HDMI 1 or USB-C. Check **System Settings > Displays** on the Mac and confirm you can see your desktop on the external screen.
4. **Close the lid.** If the desktop doesn’t appear, try [Apple’s wake controls](https://support.apple.com/guide/mac-help/put-your-mac-to-sleep-or-wake-it-mh10330/mac). Press a key or click the mouse or trackpad. Once the picture returns, repeat the typing and selection test using only the external devices.

On Mac laptops with Apple silicon, watch for prompts while you connect the equipment. [Apple’s accessory approval guide](https://support.apple.com/en-us/102282) explains why a dock can charge your Mac even if macOS hasn’t allowed its USB accessories to connect. If you missed a prompt, unlock the Mac with the lid open, reconnect the accessory and approve it if you recognize it.

## If the monitor goes black when you close the lid

**Start with power.** Leave the video connection alone and plug in the MacBook’s charger. Close the lid again. If that fixes it, check what the monitor supplies on its own. Disconnect the separate charger, hold Option while opening the Apple menu, then select **System Information > Power**. Look for the wattage under **AC Charger Information** and compare it with [Apple’s recommendation for your model](https://support.apple.com/en-us/109509).

**Next, test the video connection.** Keep the charger attached and connect the monitor directly to the Mac, leaving the dock out of the video path. If the monitor is missing even with the lid open, go to **System Settings > Displays**, hold Option and click **Detect Displays**. [Apple’s display troubleshooting guide](https://support.apple.com/en-us/102501) also covers cables and adapters that can’t carry your chosen resolution and refresh rate.

**If the picture works but the keyboard doesn’t**, check where the receiver is plugged in. For example, a receiver in the monitor’s USB hub needs a USB data connection back to the Mac. An HDMI cable alone won’t carry those keystrokes. Try the receiver directly on the Mac with a suitable adapter.

## If only the second monitor goes dark

Check the chip name and macOS version in **Apple menu > About This Mac**. The word “Pro” in the laptop name doesn’t tell you which chip it has.

- **MacBook Air or MacBook Pro with the standard M3 chip.** Two external displays require macOS Sonoma 14.3 or later on the Air and 14.6 or later on the Pro. [Apple’s M3 setup sequence](https://support.apple.com/en-us/117373) puts the primary monitor first. Close the lid before connecting the second. Opening the lid again switches off the secondary external display.
- **MacBook Air with M4 or M5.** [Apple lists support for two external displays](https://support.apple.com/en-us/122212) alongside the built-in screen, subject to resolution and refresh rate limits. Closing the lid doesn’t add a third external display.

## If the screen goes dark only after a break

Check the plugged-in display timeout in [System Settings > Lock Screen](https://support.apple.com/guide/mac-help/set-sleep-and-wake-settings-mchle41a6ccd/mac). A dark monitor alone doesn’t tell you whether the Mac went to sleep. WakePair can request that macOS prevent automatic system sleep while either input timer has time left. Display sleep and the MacBook’s lid behavior still apply.
