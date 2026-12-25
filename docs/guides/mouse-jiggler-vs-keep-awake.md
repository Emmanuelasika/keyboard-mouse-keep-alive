# Do you need a mouse jiggler or a keep-awake app?

Use a keep-awake app for a long download, backup or video export. It can ask the computer to keep running while the pointer stays still. A mouse jiggler creates movement, which can affect idle timers. If your wireless mouse misses the first movement after a break, neither approach guarantees a fix.

## Choose by what stops working

| What you notice | What to try first |
| --- | --- |
| Your computer goes to sleep partway through an export. | Request a period of awake time long enough for the job. |
| A recipe disappears from view while you cook. | Extend the display timeout or use a keep-screen-on option. |
| You need to check how a slideshow responds to pointer motion. | Move the mouse by hand first. A jiggler can help repeat the test if the slideshow responds to its movements. |
| A trackpad responds immediately but your wireless mouse hesitates. | Check the mouse battery and its own power settings. |

## What a mouse jiggler actually moves

A software jiggler can reposition the cursor on your desktop while the mouse sits untouched. Some USB jigglers act as a second mouse. For example, the [MJ-3 quick start guide](https://cdfs.com.au/wp-content/uploads/2021/08/Mouse_Jiggler_MJ-3_QSG_A9-000-0019-3_Rev3.pdf#page=2) explains that the computer sees the plug-in device as a USB mouse. Your regular mouse can stay completely idle while that second device supplies movement.

A mechanical pad works differently. It moves a surface under your mouse so its own sensor can pick up motion. Whether that works depends on the sensor and the surface. Any method that moves the pointer risks revealing playback controls or triggering a hover menu during a presentation.

Some utilities combine pointer movement and a separate request to prevent sleep. The [Mouse Jiggler release notes](https://github.com/arkane-systems/mousejiggler/releases) describe adding a Windows power request. If your computer stays awake with a combined tool running, that result alone tells you little about which feature did the job.

## Keep a task running with the screen off

On Windows, choose a timed interval in [Microsoft PowerToys Awake](https://learn.microsoft.com/en-us/windows/powertoys/awake) and leave **Keep screen on** off. For a live demonstration where the audience needs to see a static slide, turn that option on.

On a plugged-in Mac laptop, check **System Settings → Battery → Options** for the setting that prevents automatic sleep while the display is off. Mac desktops have a similar option under **Energy**. [Apple’s sleep settings guide](https://support.apple.com/guide/mac-help/set-sleep-and-wake-settings-mchle41a6ccd/mac) lists the separate display timeouts under **Lock Screen**. Restore any settings you changed when you finish.

In WakePair, start either timer and leave **Nudge the pointer** off. While either countdown has time left, WakePair requests protection from automatic system sleep. The screen may still go dark. A 20-minute mouse timer gives you 20 minutes from the last recognized mouse input, so it can extend beyond the original end time.

With nudging enabled, WakePair checks about every 30 seconds during an active mouse countdown. It skips recent movement and checks for dragging. Otherwise it tries to move the pointer one pixel on Windows or one point on Mac and back, without clicking or typing. A keyboard timer alone never triggers nudges.

## Test a wireless mouse that hesitates after a break

1. Keep the computer awake and the display visible. Disable nudging and unplug any separate jiggler.
2. Place the pointer near the middle of a blank desktop. Leave the mouse untouched for the interval that usually causes trouble. Use a phone to time it.
3. Move the mouse a short distance once, then stop. See whether the pointer follows that first stroke or only responds on the second.
4. Repeat with a fresh or fully charged battery. Keep the connection type, surface and wait time the same.

If the delay persists while the screen stays on, check the manufacturer’s guide for a device sleep timer. For example, [Corsair’s KATAR PRO WIRELESS](https://help.corsair.com/hc/en-us/articles/360050645731-How-to-Enable-power-saving-mode-on-your-KATAR-PRO-WIRELESS-gaming-mouse) automatically enters power-saving mode below 15% battery, shortening its sleep timer to 10 seconds. Those numbers apply to that model. A missed first stroke can also reflect a connection problem, so the test alone cannot establish that firmware caused it.
