# Why does my Bluetooth keyboard miss the first keystroke after a pause?

If you type `hello` after a break and get `ello`, the first key may be waking the keyboard while its Bluetooth connection resumes. To see whether that letter is lost or just late, tap it once in a blank document and wait before pressing anything else. Keep the computer awake throughout the test.

## What the backlight can tell you

A dark keyboard can still be ready to type. For example, [ZMK’s guide to keyboard power states](https://zmk.dev/docs/features/low-power-states) describes an idle mode that turns off lighting while keeping Bluetooth connected. Its optional deep sleep mode disconnects Bluetooth, and reconnecting can take a few seconds. Other keyboards have their own rules. Look for **sleep**, **standby** or **auto power off** in your model’s manual.

## Try the two-letter test

1. Open a blank document in Notepad or TextEdit. Tap `a` and then `b` to check that both letters appear immediately. Start a fresh line and leave the cursor there.
2. Leave the keyboard untouched for as long as it usually takes for the problem to appear. Use a phone to time the pause. If the screen locks, the computer sleeps or another window takes focus, discard that trial.
3. Tap `a` once. Wait five seconds without touching anything. Watch for the letter and note roughly when it appears.
4. Tap `b` once, wait another five seconds, then type `abc` at your normal speed. Record the whole line and any delay. The five-second pauses simply separate the taps so you can watch each one.
5. Repeat after the same idle interval, swapping the first two letters. Then try again after a much shorter pause. If you normally see the problem after lunch, a quick check between sentences may miss it.

## Read the result

| What you see | What to check next |
| --- | --- |
| Only `babc` appears. With the taps reversed, you get `aabc`. | Whichever key came first went missing. If this happens only after the long pause, check the keyboard’s sleep options and compare connections. |
| You get the full `ababc`, but the first letter arrives late or alongside the second. | The text survived the delay. Try the same pause in a second app to see if the wait follows the keyboard. |
| The same letter fails even in the final `abc`. | Try that key repeatedly while the keyboard is active. A single unreliable key deserves a separate check. |
| No letters appear until you reconnect the keyboard. | Check the selected device channel, battery and Bluetooth connection status. Try [Logitech’s connection checks](https://support.logi.com/hc/en-hk/articles/360023204414-Device-disconnects-or-keeps-losing-Bluetooth-connection) for distance and interference. |

If quick taps also disappear mid-sentence but longer presses work, review [Filter Keys on Windows](https://support.microsoft.com/en-gb/accessibility/windows/make-your-mouse-keyboard-and-other-input-devices-easier-to-use) or [Slow Keys on Mac](https://support.apple.com/guide/mac-help/mchlp2264/mac). Both can affect which short presses the computer accepts.

## Compare Bluetooth with the USB receiver

If your keyboard supports both, plug its matching receiver directly into the computer and select receiver mode on the keyboard. Confirm you can type before starting the timer. [Logitech recommends trying a front USB port](https://support.logi.com/hc/en-us/articles/360023370933-Delay-when-typing) if the computer case blocks the signal.

Keep the keyboard in the same spot and repeat the long pause several times in each mode. If the receiver consistently captures the first letter and Bluetooth misses it, use the receiver for typing sessions. If both lose the first letter, check whether the manufacturer offers a longer sleep timeout. An easy workaround is to tap and release Shift once, wait a moment, then start typing in the document.

WakePair can request that the computer stay awake during these trials. It cannot change the keyboard’s sleep settings. Its optional Bluetooth LE battery check can read a compatible keyboard’s charge, but a successful reading doesn’t confirm that the first letter reached your document. To test the effect of battery checks, repeat the same Bluetooth trials with them off and on, keeping the computer awake both times.
