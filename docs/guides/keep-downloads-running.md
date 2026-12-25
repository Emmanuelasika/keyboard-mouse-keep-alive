# How to keep downloads running overnight with the screen off

Plug in your Windows PC or Mac, leave the laptop lid open and let the display turn off normally. Keep the computer awake long enough to finish the transfer. Ordinary browser downloads and file copies can pause when the computer goes to sleep, even if Wi-Fi stays connected.

## Estimate how long the transfer needs

Start the transfer and watch the amount copied for five minutes. This gives you a useful estimate even when the time remaining jumps around. For a queue, include all the files still waiting.

Suppose the counter moves from 6 GB to 8 GB in five minutes and you have 72 GB left. At that pace, each 2 GB takes five minutes. The remaining 36 batches would take 180 minutes, or three hours. A four-hour timer gives you an extra hour for slower periods. If the speed drops by half, allow at least six hours. Include extra time if the app also unpacks or verifies the files.

## Let the screen go dark

Choose one method below. Note your current settings so you can restore them later.

### Windows 11

1. Open **Settings > System > Power & battery > Screen, sleep & hibernate timeouts**.
2. Under **Plugged in**, let the screen turn off after a few minutes.
3. Set the sleep delay longer than your estimate. If the longest available delay is too short, choose **Never** temporarily. Check for a separate hibernation timeout that could interrupt the job.

[Microsoft’s Windows 11 power settings guide](https://support.microsoft.com/en-us/windows/experience/power-battery/power-settings-in-windows-11) explains the separate controls for battery and plugged-in use. You can leave the battery settings alone.

### Mac

Set a short display timeout in **System Settings > Lock Screen**. Then follow [Apple’s sleep and wake instructions](https://support.apple.com/en-us/guide/mac-help/mchle41a6ccd/mac) for your Mac.

- **MacBook** — Open **Battery > Options** and enable **Prevent automatic sleeping on power adapter when the display is off**.
- **Desktop Mac** — Open **Energy** and enable **Prevent automatic sleeping when the display is off**, if available.

### Use a timer for a single night

To keep your usual sleep settings, start only the **Keyboard** timer in WakePair. For the four-hour example, enter `04:00:00` and select **Start**. Leave the app running in the tray or menu bar. You can leave the mouse timer off.

WakePair requests protection from automatic system sleep while time remains. Typing can restart the countdown. File activity cannot extend it, and finishing early won't stop it. Once the timer reaches zero, normal sleep settings apply again. Closing the lid or choosing Sleep can still interrupt the transfer.

## Test the transfer before bed

1. Check free space on the destination drive. For a copy between two computers, make sure both will stay awake.
2. Leave the transfer app open, note the amount copied and lock the computer. Let the display go dark. Wait past the usual sleep delay if practical.
3. Unlock and immediately compare the counter with your estimate. In the example above, ten minutes should add roughly 4 GB. A stalled counter that starts moving only after you unlock deserves another test.

If progress stopped, check the app for a sign-in prompt, a disconnected drive or a network error. In Chrome, [check the download error and try Resume](https://support.google.com/chrome/answer/2898334?hl=en) if offered.

## Verify the result in the morning

Check the entire queue for failed or skipped items. For a folder copy, compare file counts and total sizes, then open a few familiar files **from the destination**. Keep the originals until you've verified the copy.

If a publisher provides a SHA-256 checksum, replace the example path with your downloaded file’s path and run the appropriate command.

- [Windows PowerShell](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/get-filehash?view=powershell-5.1) — `(Get-FileHash -LiteralPath "$HOME\Downloads\archive.zip" -Algorithm SHA256).Hash`
- [Mac Terminal](https://docs.aws.amazon.com/serverless-application-model/latest/developerguide/reference-sam-cli-install-verify.html) — `shasum -a 256 "$HOME/Downloads/archive.zip"`

Compare all 64 characters with the publisher’s value for that exact file, ignoring letter case. If they differ, leave the file unopened and check the version and source before downloading again.

Finally, restore any power settings you changed or select **Stop** in WakePair so your next keystroke won't start another countdown.
