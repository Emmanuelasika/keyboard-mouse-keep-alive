# Bluetooth mouse and keyboard keep disconnecting during use on Windows 11

If your pointer freezes while you’re moving it or keys drop out mid-sentence, check whether **both devices stop at the same time**. If they do and a wired device still works, start with the Bluetooth connection they share. If only one drops out, check that accessory’s battery and position first. Extending the PC’s sleep timer won’t explain a freeze while Windows is still responding.

## Catch the next dropout

First, check the connection switch on each accessory. A keyboard set to a dedicated USB receiver and a mouse set to Bluetooth use different connections, even if both appear in Windows Settings. The shared Bluetooth checks below assume both are in Bluetooth mode.

1. Make sure a laptop touchpad or wired USB mouse works before changing Bluetooth settings. Keep it handy so you can undo a change even if both wireless devices go offline.
2. Open a blank document in Notepad. With one hand, type a repeating sequence such as `1234 1234`. With the other, move the pointer in circles without clicking. Try this at the desk where the problem usually happens.
3. If one input stops, keep the other going. Check the touchpad or wired mouse immediately. Notice whether the missing characters arrive all at once when the pointer starts moving again.

| What you observe | What to try next |
| --- | --- |
| The pointer stops, but each digit still appears on time. | Check the mouse first. Try a plain mouse pad and a charged battery in separate tests. |
| Digits go missing while the pointer keeps moving. | Check the keyboard’s charge and repeat the test in another text editor. |
| Both stop together, but the touchpad still moves the pointer. | Check the PC’s Bluetooth adapter and nearby sources of interference. |
| The wired pointer also freezes and text catches up later. | Check whether other apps stall too. A wider PC slowdown could explain the delay. |

These observations help narrow the search. A frozen pointer alone doesn’t prove the Bluetooth link disconnected.

## Test one change at a time

Start with the **Bluetooth troubleshooter** in Get Help. You can launch it from [Microsoft’s guide to repeated Bluetooth disconnections](https://support.microsoft.com/en-us/windows/hardware/bluetooth/bluetooth-keeps-disconnecting-in-windows). Note any fixes it reports, then repeat the same task for at least as long as it usually takes for a dropout to occur.

If the problem persists, try moving the accessories closer to the PC. Then return them to their original positions and test with a nearby USB 3.0 hub or drive farther away. Finish transfers and safely eject any connected storage before unplugging it. Reconnect it in the new position. [Microsoft’s Bluetooth troubleshooting guide](https://support.microsoft.com/en-us/windows/hardware/bluetooth/fix-bluetooth-problems-in-windows) notes that some unshielded USB devices can interfere with Bluetooth.

## Check power management without losing the original setting

If the problem happens mainly on battery, check whether **Energy saver** is on. If so, turn it off for one test, then restore it. If both accessories still drop together, try [Microsoft’s adapter power check](https://support.microsoft.com/en-us/windows/hardware/bluetooth/bluetooth-keeps-disconnecting-in-windows).

1. Right-click **Start**, open **Device Manager** and expand **Bluetooth**.
2. Right-click the PC’s Bluetooth adapter and choose **Properties > Power Management**. If you can’t identify the adapter or the tab is missing, skip this test.
3. If **Allow the computer to turn off this device to save power** is checked, clear it and select **OK**. Retest. If it makes no difference, reopen the same tab and check the box again.

## If it started after a driver update

Open the adapter’s **Properties > Driver** tab and record the driver version. If the dropouts began immediately after an update, an administrator can select **Roll Back Driver** when available and follow [Microsoft’s driver rollback instructions](https://support.microsoft.com/en-us/windows/hardware/drivers/update-drivers-through-device-manager-in-windows). Save your work before restarting and repeat the test afterward.

If rollback is unavailable or there was no recent update, check Windows Update for a Bluetooth driver. For a built-in adapter, also check the PC manufacturer’s support page for your exact model. If the problem continues, give support the driver version and tell them which inputs still worked during the freeze.

WakePair can request that Windows stay awake and optionally check a compatible Bluetooth LE device’s battery. Neither feature guarantees a stable radio connection during use.
