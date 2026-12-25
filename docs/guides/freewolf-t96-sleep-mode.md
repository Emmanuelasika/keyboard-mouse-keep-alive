# Freewolf T96 sleep mode and how to test a missed first key

A Freewolf T96 keyboard can turn off its backlight and still type the first letter. After a longer break, the first press may only wake the keyboard. The [T96 wireless combo manual](https://device.report/manual/21430030) lists lighting controls but gives no setting to disable automatic sleep. Test the mouse separately because the keyboard timings don't tell you when the mouse wakes.

## What happens after three minutes?

The manual describes two stages for the wireless keyboard.

| Stage | What you may notice | What to check |
| --- | --- | --- |
| Standby after about three minutes | The backlight goes dark. | The next key should light the keyboard and register in your app. |
| Deeper sleep after a longer pause | The keyboard lights up but you lose the first letter. | A second press should register. |

The manual mentions ten minutes in standby. [Another T96 setup guide](https://manuals.plus/ae/1005011932955414) counts ten minutes from the last input. A **15-minute test** gives you room for either interpretation. Your set may behave differently.

If the lights stay off while you type normally, check the brightness. On the version described in the manual, the knob defaults to volume. Hold it for five seconds to enter lighting mode, then turn it clockwise to brighten the keys. A single press changes the effect. If the volume changes, stop turning and check the instructions supplied with your keyboard.

## Which Bluetooth name should you choose?

The manual has T96 in its title but lists an M96 keyboard in the box and calls its Bluetooth channels `M96BT1` and `M96BT2`. If you see `T96-BT2` and `T96Mouse1` on your computer, check which entry belongs to each device before changing pairings.

1. Open Bluetooth settings. Switch off just the keyboard and watch which entry disconnects. A paired device can stay listed.
2. Switch it back on, check the selected channel and type a few letters. Repeat with the mouse, checking for pointer movement.
3. If you're using the supplied USB receiver, check that each device you want to test through it is set to **2.4G**. The manual describes the keyboard's USB-C port as charging only. Plugging in that cable doesn't establish a wired typing test.

## Catch the missing letter

Keep the computer and display awake for the whole test. Turn off any automatic pointer movement and start with Bluetooth battery checks off. Use a blank document and a separate clock so you won't need to touch the set to check the time.

1. Type `ab` to confirm that the document has focus. Leave the set untouched for four minutes.
2. Tap `x` once. Wait a few seconds, then tap `y`. Record whether the line reads `abxy` or `aby` and whether the light returned.
3. Start a fresh line with `ab` and repeat after 15 minutes. If only the longer trial produces `aby`, try tapping and releasing Shift before typing after a break. That gives the keyboard a chance to wake without adding a character.
4. For the mouse, park the pointer near the middle of the screen and start a fresh idle period. Move the mouse a short distance once without clicking. Pause, then move it again. Record whether the pointer followed the first movement, followed late or moved only on the second attempt.

If both letters go missing or the mouse stays unresponsive, check the charge, active channel and connection. If you have both Bluetooth and the receiver, repeat the same test on the other connection.

## What the Windows test established

In a Windows Bluetooth LE test with WakePair's predecessor, both T96 devices returned battery levels. Typing reset the keyboard timer and mouse activity reset the mouse timer. The devices were used before the long idle test finished, so **first input after deep sleep remains unverified** for both. The receiver wasn't tested.

To compare battery checks yourself, select the matching Bluetooth LE device under its heading in WakePair on Windows. On Mac, use **Find batteries** and choose the battery source. Start a 20-minute timer and repeat the 15-minute trial several times with checks on and off. Keep the computer awake in both cases. A battery reply tells you the device answered a charge request. Only the letter or physical movement tells you whether that first input got through.
