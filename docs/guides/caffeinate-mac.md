# How to keep your Mac awake with the caffeinate command

Open Terminal, type `caffeinate -i -t 3600`, and press Return to keep your Mac awake for one hour. The display can still turn off. To keep the screen on too, use `caffeinate -di -t 3600`. Press **Control-C** in that same tab to end either timer early.

## Set a timer for a download or presentation

Press Command-Space, type **Terminal**, and press Return. Pick one command from the table and leave its tab open. A blank line with no countdown is normal. The command prompt returns when the session ends.

| What you need | Command |
| --- | --- |
| Read a recipe on screen for 20 minutes | `caffeinate -di -t 1200` |
| Give a browser download 45 minutes to finish | `caffeinate -i -t 2700` |
| Show slides for 90 minutes | `caffeinate -di -t 5400` |
| Keep the Mac awake until you stop the session yourself | `caffeinate -i` |

The `-i` option prevents idle system sleep. Adding `-d` also prevents idle display sleep. The `-t` option takes **seconds**, so multiply minutes by 60. Typing or moving the pointer won’t restart the clock. [Apple’s caffeinate manual](https://github.com/apple-oss-distributions/PowerManagement/blob/main/caffeinate/caffeinate.8) describes each option.

For a long download, plug the MacBook in and leave the lid open. [Apple’s notes on idle sleep](https://developer.apple.com/documentation/iokit/kiopmassertiontypepreventuseridlesystemsleep) explain why closing the lid, choosing Sleep, or running low on battery can still put the Mac to sleep.

## Have the session end when a command finishes

If you’re starting a task in Terminal and don’t know how long it will take, put `caffeinate -i` before the command. Here’s a harmless practice run.

```sh
caffeinate -i sleep 30
```

The `sleep` command just waits 30 seconds. Your Mac stays awake while it waits. When the command exits, macOS releases the sleep request.

For a practical example, this checks a ZIP archive for errors without extracting its contents. Substitute the name of a ZIP file you have in Downloads.

```sh
caffeinate -i unzip -t "$HOME/Downloads/Photos.zip"
```

Here, `-t` comes **after** `unzip`, so it tells that program to test the archive. Leave the timer off `caffeinate` when you want the whole job covered. Read the result before assuming the test passed. Even a failed command releases the request when it exits.

**Control-C can interrupt the task itself** when you start it this way. [Apple’s Terminal guide](https://support.apple.com/guide/terminal/apdb66b5242-0d18-49fc-9c47-a2498b7c91d5/mac) explains how the shortcut affects the running command.

## Watch a job that’s already running

To leave a job alone while controlling its sleep request separately, open another Terminal tab. Find the job in Activity Monitor and read its process ID (PID). If the PID is `4567`, run this in the new tab, replacing the number with yours.

```sh
caffeinate -i -w 4567
```

The `-w` option waits for that process to exit. You can press Control-C in the **watching tab** to stop waiting while the original job continues. Choose a process that ends with the task. A browser can stay open for days after a download finishes, so a timer usually makes more sense there.

## Check that the request went away

1. In one Terminal tab, run `caffeinate -i -t 120`.
2. In a second tab, run `pmset -g assertions`. Look for a line containing `caffeinate` and `PreventUserIdleSystemSleep`. Note the PID on that line.
3. Press Control-C in the first tab or wait two minutes. Run the check again in the second tab. The entry for that PID should be gone.

[Apple’s pmset manual](https://github.com/apple-oss-distributions/PowerManagement/blob/main/pmset/pmset.1) explains how to see which processes are requesting power changes. Other apps may still have requests, so the Mac can stay awake after your timer ends.

If you want a countdown that restarts with each keystroke or pointer movement, WakePair offers separate keyboard and mouse idle timers. On Mac, either timer with time remaining requests protection from idle system sleep. The display can still turn off.
