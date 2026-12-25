# How to use WakePair in the Mac menu bar

Set the keyboard and mouse timers independently, then click **Start** on either card. While a timer counts down, WakePair asks macOS to prevent automatic system sleep. Closing the control window leaves WakePair running in the menu bar.

![Mac controls with the keyboard timer running and the mouse timer stopped](../../site/macos.png)

## Install WakePair from the disk image

Download **WakePair.dmg** from [GitHub Releases](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest). The same disk image supports Intel and Apple silicon Macs on macOS 13 or later. Open the image, drag WakePair to **Applications**, eject the image and open the copy in Applications.

The build has an ad hoc signature and no Apple notarization. macOS may block it. Read [Apple’s explanation of downloaded app warnings](https://support.apple.com/en-us/102445) before deciding whether to proceed. If the file’s source is unclear, stop. The menu bar controls use Liquid Glass on macOS 26 with a frosted material style on earlier supported versions.

## Use one timer or both

For a long reading session, enter **00 h 45 m 00 s** on the keyboard card and click **Start**. Leave the mouse stopped if you want to scroll without extending your session. Typing resets the keyboard countdown. Moving the pointer alone does not reset that card.

For a second session, start the mouse card with **00 h 10 m 00 s**. A trackpad movement near the end of the reading period can now extend the time your Mac stays awake. The two countdowns run together. Their durations do not add up.

When a countdown reaches zero, the card shows **Waiting for input**. The next matching input restarts it. To edit a running timer, change its fields and click **Apply**. Use **Stop** to disable it. If the window is closed, click the keyboard icon in the menu bar and select **Open WakePair**.

## Check a Bluetooth battery

1. Connect the accessory in macOS Bluetooth settings.
2. Click **Find batteries** in WakePair. Bluetooth access is optional and is used for this feature.
3. Select the corresponding battery source on the relevant card, then start the timer. A supported device can report a percentage about every 30 seconds.

An empty list can simply mean the accessory does not expose a compatible battery service to the app. On Mac, the battery selector controls which device receives the request. The keyboard timer still includes the built-in keyboard, and the mouse timer includes trackpad input.

## Finish the session

Use **Quit WakePair** in the menu bar when you finish. If the display went dark during a session, review your Mac’s Lock Screen settings. The sleep request concerns the system. It does not force the screen to remain lit or override closing the laptop lid.
