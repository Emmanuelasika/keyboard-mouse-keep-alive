# Why your wireless mouse or keyboard lags when you plug in a USB 3.0 drive

A USB 3.0 hard drive, hub or cable can interfere with a nearby 2.4 GHz wireless receiver. If your mouse stutters or your keyboard drops letters, move the receiver away from the USB equipment and closer to your keyboard and mouse. Then put it back in the original spot to see whether the lag returns.

## Why an idle drive can still cause trouble

Noise from a USB 3.0 connection can make it harder for the receiver to pick out a weak radio signal. The noise can come from the connector at either end of the cable or from the cable itself. That explains why a receiver plugged into a separate USB 2.0 port can still have trouble if the drive cable runs right past it.

It’s worth testing even when the file transfer has finished. In [Intel’s USB 3.0 interference study](https://cdrdv2-public.intel.com/841692/usb30radiofrequencyinterference.pdf#page=12), one mouse showed the same lag with the hard drive connected and idle as it did while the computer was writing to the drive. The result depends on the equipment and its placement.

## Test two receiver positions at your desk

First, check how the affected device connects. If you use a small USB receiver, follow the steps below. For a direct Bluetooth connection, move the USB equipment as described in the next section.

1. **Pick a repeatable task.** Open a blank document on the computer. Type `12345 67890` a few times at a steady pace. Move the pointer in slow circles. Look for missing digits, text appearing in bursts or a pointer that freezes and jumps. Keep the keyboard and mouse in their usual places.
2. **Check the drive’s effect.** Before disconnecting a drive, wait for any transfer to finish and safely eject it. Try the task with the drive disconnected, then connect it and repeat. If the problem usually happens during a backup, try the same task while copying a large file from the drive to the computer. Leave the drive connected for the next steps.
3. **Keep the USB port fixed.** If you have a USB extension cable, plug it into the receiver’s usual port and attach the receiver. Lay the receiver beside the hub or drive cable. Check that you can still reproduce the problem.
4. **Move only the receiver.** Leave the drive connected. Put the receiver on the desk near the keyboard and mouse, clear of the hub and drive cable. Repeat the same task under the same conditions. If you were copying a file, make sure the copy is still running.
5. **Move it back.** If the lag disappears on the desk and returns beside the hub, you have a good reason to keep the receiver on the desk.

Without an extension cable, try a port on the opposite side of the laptop. This changes both the port and the distance, so it’s a useful quick fix even if it leaves the exact cause uncertain. [Logitech’s receiver placement advice](https://support.logi.com/hc/en-hk/articles/360023414273-Wireless-product-not-working-properly-when-also-using-a-USB-3-0-device) covers both options.

## What if you use Bluetooth?

Built-in Bluetooth also uses the 2.4 GHz band. [MSI’s troubleshooting guide](https://www.msi.com/faq/2813) explains how nearby USB equipment can affect the computer’s antenna. Leave the computer and input devices where they are. Route the USB cable away from the computer and place the hub farther away, then repeat the typing and pointer test. Keep a spinning hard drive stationary during use.

## If moving the receiver makes no difference

| What you notice | What to check next |
| --- | --- |
| The built-in trackpad or a wired mouse also stutters during a transfer. | Check whether the whole computer slows down. Compare the same task once the transfer finishes. |
| The receiver works directly in the computer but fails through the hub, even at the same desk position. | Try another hub port or keep the receiver connected directly. The hub connection deserves a separate check. |
| Only the first keypress after a long pause goes missing, even with the drive unplugged. | Repeat with a short pause and a long one. A consistent delay after inactivity points toward device wake behavior. |

WakePair can request that the computer stay awake during an active timer. It can’t improve radio reception or recover a keypress that never reached the computer.
