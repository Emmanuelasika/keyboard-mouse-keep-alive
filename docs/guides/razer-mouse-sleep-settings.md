# How to change Razer mouse sleep settings in Synapse

Open Razer Synapse, select your wireless mouse on the dashboard and go to **Power → Wireless Power Saving**. Increase the idle time in minutes to delay sleep. If you also see **Low Power Mode**, leave it alone for now. That slider sets the battery percentage at which the mouse starts conserving power.

## Which settings does your mouse have?

Check the full model name in Synapse. Razer’s guides show different controls even on mice with the same range of sleep times.

| Mouse and guide | Wireless Power Saving | Low Power Mode |
| --- | --- | --- |
| [Cobra HyperSpeed, Synapse 4](https://dl.razerzone.com/master-guides/RazerSynapse4/COBRAHYPERSPEED-00000218-en.pdf#page=24) | 1–15 minutes | 5–100% |
| [Viper V3 Pro, Synapse 3](https://dl.razerzone.com/master-guides/RazerSynapse3/VIPERV3PRO-00000192-en.pdf#page=21) | 1–15 minutes | 0–100% |
| [Basilisk V3 X HyperSpeed, Synapse 3](https://dl.razerzone.com/master-guides/RazerSynapse3/BASILISKV3XHYPERSPEED-00000185-en.pdf#page=25) | 1–15 minutes | No percentage slider shown |

These ranges come from the Power screens in the linked manuals. Your installed version may look different. On the Basilisk screen pictured, seeing just one slider is expected.

**Can you turn sleep off completely?** None of these three screens shows a Never option. If your slider ends at 15 minutes, moving it all the way to the right still allows the mouse to sleep after that interval. The zero on the Viper V3 Pro’s other slider means zero percent battery. It has no effect on the idle timer.

## Choose a timeout for the pauses you actually take

Suppose you type for eight minutes at a stretch and feel a delay when you reach for the mouse. If the current timeout is five minutes, try ten. That covers your typical typing break while still letting the mouse save power over lunch.

If the lights simply go out while you read, check whether the pointer responds immediately when you move the mouse. The Cobra HyperSpeed has a separate [Switch Off Lighting setting](https://dl.razerzone.com/master-guides/RazerSynapse4/COBRAHYPERSPEED-00000218-en.pdf#page=23) with its own idle interval. The lights alone can’t tell you whether the mouse has gone to sleep.

## Test whether the timeout explains a slow first movement

Use the same wireless connection for both trials. Start with a charged or fresh battery and keep the computer awake with the screen visible. Write down your original settings so you can restore them.

1. Set **Wireless Power Saving** to one minute. Place the pointer near the middle of the screen and take your hand off the mouse.
2. Wait two minutes by a separate clock. Make one short sideways movement and stop. Watch whether the pointer follows immediately, arrives late or stays put until a second movement.
3. Set the timeout to five minutes. Repeat the same two-minute pause and the same short movement. Keep the battery threshold unchanged.
4. Repeat both trials if the difference is subtle. For a final check, leave the five-minute setting in place and try a six-minute pause.

If the delay appears only when the pause exceeds the selected timeout, idle sleep is a likely explanation. If the pointer also stalls during continuous movement, increasing the timeout is unlikely to help. On a mouse that supports both Bluetooth and a USB receiver, repeat the test on the other connection to see whether the problem follows one of them.

If the whole PC falls asleep during the test, repeat it while typing in a blank document. On Windows, an active WakePair keyboard timer can also request that the PC stay awake. Leave pointer nudging and battery checks off during the comparison. WakePair cannot change the mouse’s Synapse settings or guarantee that the first movement registers.
