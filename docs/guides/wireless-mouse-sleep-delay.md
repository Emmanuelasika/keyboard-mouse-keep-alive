# Why your wireless mouse misses the first move or click after sitting idle

If your wireless mouse stops responding after a pause, keep the computer awake and test the first movement and first click separately. If the delay starts after a predictable interval, look for a sleep timer in the mouse maker’s software. Increasing that timer may help, at the cost of some battery life.

## Test the first input without waking the mouse early

Use a charged mouse or a fresh battery. Pick a pause long enough to reproduce the problem while the screen stays on and the computer stays awake. Time it with a phone. Keep the mouse on the same surface throughout.

1. **Check movement.** Put the pointer in the middle of the screen and take your hand off the mouse. After the pause, slide it a short distance once and stop. Watch for a few seconds. Did the pointer move immediately, catch up late or stay still until you moved again?
2. **Check a click.** Open a text editor and type a few words. Park the pointer over a word, then select all the text with Ctrl+A on Windows or Command+A on Mac. Click once without moving the mouse. Confirm that this clears the selection.
3. **Repeat the click after a pause.** Select the text again using the keyboard. Leave the editor active and wait the same interval. Click once in place. If the highlight stays, wait a few seconds before clicking again. Moving the mouse to aim first would spoil the test.

Try both tests again with a shorter pause. For example, if the problem appears after five minutes, compare four minutes with six. A repeatable difference gives you a useful interval to test after changing a setting.

## Where to find the mouse sleep timer

Check the model number underneath the mouse. Search its manual for *sleep*, *inactivity* and *power saving*. Even mice from the same brand can have different controls.

- **Razer Viper V3 Pro SE.** In Synapse, select the mouse and open **Power**. The [Razer master guide](https://dl.razerzone.com/master-guides/RazerSynapse4/VIPERV3PROSE-00000222-en.pdf#page=20) shows a **Wireless Power Saving** slider ranging from 1 to 15 minutes. The separate **Low Power Mode** percentage sets a battery threshold. If your timer is at five minutes, try ten and repeat the six-minute test.
- **Corsair KATAR PRO WIRELESS.** In iCUE 5.14 or newer, select the mouse and open the **Device Settings** gear. Check **Power Saving Mode**. [Corsair’s instructions](https://help.corsair.com/hc/en-us/articles/360050645731-How-to-Enable-power-saving-mode-on-your-KATAR-PRO-WIRELESS-gaming-mouse) explain that this mode sets a ten-second sleep timer and kicks in automatically below 15% battery. If the DPI light pulses red, try a fresh battery before changing settings.
- **Dell WM514 with Dell Universal Receiver.** The [Dell user’s guide](https://dl.dell.com/manuals/all-products/esuprt_electronics/esuprt_mice_keyboards/dell-wir-lasr-mouse-wm514_User%27s%20Guide_en-us.pdf#page=11) lists several stages. Scrolling can wake it after five seconds of inactivity. After five minutes, use movement or a click. After four hours idle, press the power button. This explains why the same gesture can work during a short break and fail overnight.

## What if changing the timer makes no difference?

If the mouse supports Bluetooth and a USB receiver, repeat the same pause on each connection. If only the receiver has trouble, plug it directly into the computer and test again. [SteelSeries recommends](https://support.steelseries.com/hc/en-us/articles/50669875427213-My-Wireless-Mouse-Disconnects-When-My-Computer-Goes-to-Sleep) bypassing a hub or dock and moving the receiver closer.

If the problem happens only after the computer sleeps, focus on how the connection resumes. To check this, you can run a WakePair timer longer than your test interval with pointer nudging and Bluetooth battery checks off. WakePair requests that the computer stay awake. The display can still turn off, and the mouse keeps its own sleep settings.
