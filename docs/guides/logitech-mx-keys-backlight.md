# How to change the Logitech MX Keys backlight timeout and check for keyboard sleep

On the **MX Keys S**, open Logi Options+, select your keyboard, and adjust **Backlighting → Backlighting Duration**. Logitech’s guides for the original **MX Keys** and **MX Keys Mini** don’t document that slider. On all three, the lights can go out while the keyboard still accepts input. Check whether the first letter appears before you troubleshoot a wireless connection.

## What happens when you start typing again?

Try this with the computer awake, the screen on, and a blank document open in Notepad or TextEdit. Use the same connection you normally use.

1. Type `abc` and press Enter. Leave the cursor on the new line.
2. Move your hands away until the keys go dark. Bring a hand close without pressing anything. Note whether the lights come back.
3. Move away again. This time, wait as long as the break that usually causes trouble. Reach straight for the keyboard and type `xyz` once at normal speed.
4. Wait a few seconds before typing anything else. Repeat on a fresh line to see if the result is consistent.

| What you see | What to check next |
| --- | --- |
| All of `xyz` appears immediately, even in the dark | The first press registered. Focus on the lighting controls below. |
| All three letters arrive together after a pause | The input was delayed. Repeat in another app to see if the delay follows the keyboard. |
| Only `yz` appears repeatedly | The first letter went missing. Test the connection separately from the lighting. |
| The computer slept or the lock screen appeared | Repeat with a shorter break while the document remains visible. |

This test tells you what reached the document. It can’t establish whether the keyboard entered a particular power state.

## Make the MX Keys S stay lit longer

Open Logi Options+ on Windows or Mac and select **MX Keys S**. Follow [Logitech’s guide to the backlighting menu](https://www.logitech.com/en-us/discover/a/guide-to-keyboard-backlight) to select **Backlighting** on the left and turn it on. Move **Backlighting Duration** to a longer interval. Leave **Automatic Brightness** unchanged for the first test so you can judge the timing on its own.

Take your hands away and time how long the keys stay lit. If the light lasts long enough but feels too dim, switch to manual brightness and adjust the level. [Logitech’s MX Keys S instructions](https://support.logi.com/hc/en-us/articles/14191787673879-How-do-I-customize-keyboard-backlighting-on-my-MX-Keys-S) also show how to reset the settings. A longer interval doesn’t guarantee continuous lighting.

## Why the keys stay dark even when you type

Charge the keyboard above 10%, unplug it, and try the backlight increase key in a dim room. All three models can disable illumination at 10% battery. A desk lamp can also make the room bright enough for the keyboard to switch the lights off.

Logitech lists different ambient light thresholds, even between two colors of the same model.

| Model | When automatic backlighting switches off in bright light |
| --- | --- |
| [Original MX Keys](https://support.logi.com/hc/en-us/articles/360034762774-Getting-Started-MX-Keys) | Above 200 lux |
| [MX Keys Mini](https://support.logi.com/hc/en-us/articles/4409084730775-Getting-Started-MX-Keys-Mini) | Above 100 lux |
| [MX Keys S](https://support.logi.com/hc/en-us/articles/13750828691991-Getting-Started-MX-Keys-S) | Above 200 lux on dark models or 55 lux on pale gray |

You don’t need a light meter. Aim the lamp away from the keyboard and try again. On the original and Mini, if Options+ shows no duration control, use the backlight keys to adjust brightness. Raising brightness won’t set a longer timeout.

## If the first letter still goes missing

If you already have both Bluetooth and a compatible USB receiver set up, repeat the same pause and typing test on each connection. Keep the computer, app and keyboard position the same. A failure confined to one connection gives you a useful detail to report to support.

If the computer itself keeps sleeping during the test, WakePair can request that Windows or macOS stay awake while a timer is active. Display and lock settings still apply. WakePair can’t set the MX backlight duration or guarantee that the keyboard stays awake.
