# Keyboard and mouse idle timer calculator

For each enabled timer, count the time since you started it or last used that input, whichever happened more recently. Subtract that time from the limit. Count an expired or stopped timer as zero. The longer remaining time tells you when WakePair will release its sleep request if you leave both devices untouched.

## Try a five-hour keyboard limit

Suppose you set a keyboard limit of **05:00:00** and a mouse limit of **00:20:00**. You last typed four hours and fifty minutes ago and moved the pointer three minutes ago.

| Input | Limit | Time idle | Remaining |
| --- | --- | --- | --- |
| Keyboard | 05:00:00 | 04:50:00 | 00:10:00 |
| Mouse | 00:20:00 | 00:03:00 | 00:17:00 |

If you leave the desk now, the mouse timer will run seven minutes longer than the keyboard timer. The request ends in **17 minutes**. You can [try different limits in the calculator](https://wakepair.pages.dev/guides/idle-timer-calculator/).

## What if I come back early?

If you return after eight minutes and type, the keyboard timer starts again at five hours. The mouse still has nine minutes left. If you only move the mouse instead, its countdown restarts at twenty minutes and the keyboard has two minutes left.

A timer that has reached zero can restart on new input while it is enabled. A stopped timer stays off. To model a stopped timer in the calculator, set its limit to zero. In the actual app, use **Stop**.

## Convert minutes to hours, minutes and seconds

| Desired duration | Enter in WakePair |
| --- | --- |
| 90 seconds | 00:01:30 |
| 15 minutes | 00:15:00 |
| 45 minutes | 00:45:00 |
| 90 minutes | 01:30:00 |
| 150 minutes | 02:30:00 |
| 300 minutes | 05:00:00 |
| 8 hours | 08:00:00 |

These figures predict when WakePair releases its request if no more inputs arrive. Your actual sleep time can differ because of other apps, operating system settings or a manual sleep command. A keyboard’s own firmware may put it to sleep much sooner. Its internal timer is outside this calculation.
