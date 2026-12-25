# WakePair for Mac

WakePair lives in the menu bar on macOS 13 or later. A single app runs on both Apple silicon and Intel Macs.

## Install

Open the WakePair disk image, drag **WakePair** into **Applications**, and eject the image. Launch the app from Applications. This build carries an ad hoc signature and has no Apple notarization. macOS may block it. See [Apple’s guide to opening downloaded apps safely](https://support.apple.com/en-us/102445).

## Set independent idle limits

1. Set the hours, minutes and seconds for **Keyboard** and **Mouse**. Both default to five hours. Valid limits range from one second to 99 hours, 59 minutes and 59 seconds.
2. Select **Start** on either or both cards. WakePair asks macOS to prevent automatic system sleep while either countdown has time left. Display sleep and manual sleep remain available.
3. Edit any field while the timer runs. Select **Apply** or press Return in that field to restart that timer with its new limit. The current countdown continues until you apply a valid change. **Stop** remains available even during an invalid edit.
4. Closing the window keeps the timers running. Use the keyboard icon in the menu bar to reopen the window or quit.

Keyboard activity resets the keyboard timer. Pointer, scrolling and button activity reset the mouse timer. Once a timer reaches zero it waits for the next input. Built-in, USB and Bluetooth devices share these input counters. WakePair reads event counts without recording individual keys. It saves the limits on Start and Apply. Both timers start off when you launch the app.

## Optional features

**Find batteries** asks macOS for Bluetooth access and lists connected peripherals exposing the standard Bluetooth Low Energy battery service. Selecting an accessory only affects battery checks. During that timer’s active period, WakePair requests its battery level every 30 seconds. A percentage confirms a reply. Firmware can still put the device to sleep. A receiver-only mouse can reset the mouse timer even if it never appears in this list.

**Nudge the pointer** moves the cursor one point and back every 30 seconds while the mouse timer runs. It skips nudges during recent movement or while a mouse button is down. The cursor moves on the Mac without posting a click or sending movement to the physical accessory.

Both features are off at launch. Longer sessions and Bluetooth requests can increase battery use.

## Build locally

From the repository root on a Mac with Xcode installed, run `bash mac/build.sh`. The script compiles both architectures, verifies the app’s signature, runs timer tests and packages `mac/dist/WakePair.dmg`. On a graphical runner it also renders the app’s sample state to `mac/dist/WakePair-macOS.png`. The preview uses no personal device data.
