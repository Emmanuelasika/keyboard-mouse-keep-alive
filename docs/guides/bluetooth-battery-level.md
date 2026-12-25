# How to check Bluetooth keyboard and mouse battery levels on Windows 11 and Mac

On Windows 11, open **Settings → Bluetooth & devices → Devices**. On a Mac, open **Control Center → Bluetooth**. Look for a battery indicator beside the keyboard or mouse. A blank entry means the system has no reading to show. It tells you nothing about how much charge is left.

## Find the right device on Windows 11

1. Move the mouse or type a few letters in an empty document to wake the accessory.
2. Press **Windows + I** and select **Bluetooth & devices**. Recently connected devices may already show a battery level here.
3. Select **Devices** for the [full list of Bluetooth accessories](https://pureinfotech.com/check-bluetooth-battery-level-windows-11/). Find your keyboard or mouse by name and check its connection status.

On a supported device, the charge appears alongside the name, as shown in [Microsoft’s Bluetooth Mouse instructions](https://support.microsoft.com/en-us/surface/accessories/mouse-keyboard/use-microsoft-bluetooth-mouse). Check each accessory separately. Even if you bought the keyboard and mouse together, one can be connected over Bluetooth while the other uses a USB receiver.

## Check the battery on a Mac

Click **Control Center** in the menu bar and open **Bluetooth**. If you already have the Bluetooth icon in the menu bar, click it directly. [Apple’s charging guide](https://support.apple.com/en-us/102292) explains both ways to check the charge of Magic accessories.

If a Magic Mouse is low, plan a pause or have a trackpad handy. Its charging port is underneath, so you need to unplug it to use it. You can keep using a rechargeable Magic Keyboard or Magic Trackpad while it charges.

## Why is the percentage missing when the device works?

A saved Bluetooth pairing can stay on the computer after you switch the accessory to another connection. Check the switch underneath the mouse or along the keyboard edge. **BT** usually means Bluetooth. **2.4G** or a receiver symbol often indicates the included USB dongle. Numbered buttons can select different computers, so check the manual for your model.

If the mode is unclear, try this test before removing a pairing.

1. Make sure you have another way to control the computer, such as a built-in keyboard and trackpad. One receiver may handle both accessories.
2. Unplug only the accessory’s own USB receiver. Leave any general-purpose USB Bluetooth adapter connected.
3. Try typing and moving the pointer separately, then plug the receiver back in.

If only the mouse stopped working, it was using the receiver. Look for its battery light or the manufacturer’s app. For example, [Logitech’s MX Keys Combo guide](https://support.logi.com/hc/en-hk/articles/32255012239127-Getting-Started-MX-Keys-Combo) explains the mouse’s low-battery light and how to enable battery notifications in Logi Options+. If both accessories kept working, check which ones show as connected in Bluetooth settings and whether either has a USB cable attached.

## What a Bluetooth battery check can tell you

A Bluetooth Low Energy (BLE) accessory can share its charge through the [Bluetooth Battery Service](https://www.bluetooth.com/wp-content/uploads/Files/Specification/HTML/BAS_v1.1/out/en/index-en.html). Its **Battery Level** value runs from 0% to 100%. A keyboard can send keystrokes without providing an app with a readable battery value. A proprietary USB receiver generally does not expose this service to the computer.

If you use WakePair, you can request a reading about every 30 seconds while the corresponding timer has time left.

- **Windows** — Open the menu under the keyboard or mouse heading. If needed, choose **Refresh devices** and reopen the menu. Select the entry marked **BLE** and start the timer. Only that device’s input will reset the timer. Choose **Any keyboard** or **Any mouse or trackpad** to restore the wider input selection and stop battery checks.
- **Mac** — Choose **Find batteries**, allow Bluetooth access, then select the accessory in the card’s **Bluetooth battery** menu and start the timer. The menu appears when WakePair finds a compatible connected device. The timer still responds to all inputs of that type. Choose **Off** to stop checks.

**No battery reply** on Windows or **No reply** on Mac means the request returned no usable percentage. If the system still shows a level, use that reading. A battery reading alone can’t tell you whether the next keystroke or mouse movement will register.
