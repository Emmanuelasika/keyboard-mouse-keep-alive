import AppKit
import Combine

private let epoch = ContinuousClock.now
private func seconds() -> Double {
    let parts = epoch.duration(to: .now).components
    return Double(parts.seconds) + Double(parts.attoseconds) / 1e18
}

final class Channel: ObservableObject {
    let title: String
    let icon: String
    let isMouse: Bool
    @Published var hours: String
    @Published var minutes: String
    @Published var secondsField: String
    @Published var selection: UUID?
    @Published var enabled = false
    @Published var remaining = 0
    @Published private(set) var appliedLimit: Int
    private let preview: Bool
    private var timer = IdleTimer()
    private var lastPoll = -Double.infinity
    private var recorded: UUID?
    var limit: Int? { IdleTimer.parse(hours, minutes, secondsField) }
    var canApply: Bool { enabled && limit != nil && limit != appliedLimit }

    init(mouse: Bool, preview: Bool = false) {
        self.preview = preview
        isMouse = mouse
        title = mouse ? "Mouse" : "Keyboard"
        icon = mouse ? "computermouse.fill" : "keyboard.fill"
        let saved = preview ? 0 : UserDefaults.standard.integer(forKey: title)
        let duration = (1...359999).contains(saved) ? saved : 18_000
        appliedLimit = duration
        hours = String(format: "%02d", duration / 3600)
        minutes = String(format: "%02d", duration / 60 % 60)
        secondsField = String(format: "%02d", duration % 60)
    }

    private func count() -> UInt64 {
        if preview { return 0 }
        let events: [CGEventType] = isMouse
          ? [.mouseMoved, .leftMouseDown, .rightMouseDown, .otherMouseDown,
             .leftMouseDragged, .rightMouseDragged, .otherMouseDragged, .scrollWheel]
          : [.keyDown, .flagsChanged]
        return events.reduce(UInt64(0)) { $0 &+ UInt64(CGEventSource.counterForEventType(.hidSystemState, eventType: $1)) }
    }

    func toggle() {
        if enabled {
            timer.stop()
            enabled = false
            remaining = 0
            recorded = nil
        } else {
            startFromFields()
        }
    }

    func apply() {
        guard canApply else { return }
        startFromFields()
    }

    private func startFromFields() {
        guard let limit else { return }
        appliedLimit = limit
        hours = String(format: "%02d", limit / 3600)
        minutes = String(format: "%02d", limit / 60 % 60)
        secondsField = String(format: "%02d", limit % 60)
        if !preview { UserDefaults.standard.set(limit, forKey: title) }
        timer.start(at: seconds(), count: count())
        enabled = true
        remaining = limit
    }

    func tick(_ now: Double, radio: Radio) -> UUID? {
        guard enabled else { return nil }
        timer.update(at: now, count: count())
        let value = timer.remaining(at: now, limit: appliedLimit)
        if remaining != value { remaining = value }
        guard value > 0, let id = selection else {
            recorded = nil
            return nil
        }
        if recorded != id || now - lastPoll >= 30 {
            recorded = id
            lastPoll = now
            radio.check(id)
        }
        return id
    }
}

func testChannelEditing() {
    let keyboard = Channel(mouse: false, preview: true)
    let mouse = Channel(mouse: true, preview: true)
    let radio = Radio()
    precondition(!keyboard.enabled && !mouse.enabled && keyboard.limit == 18_000)
    keyboard.toggle()
    mouse.toggle()
    keyboard.minutes = "60"
    keyboard.apply()
    _ = keyboard.tick(seconds() + 10, radio: radio)
    precondition(!keyboard.canApply && keyboard.enabled && keyboard.appliedLimit == 18_000)
    precondition(keyboard.remaining > 0 && keyboard.remaining <= 17_990)
    keyboard.minutes = "2"
    keyboard.hours = "1"
    keyboard.secondsField = "3"
    precondition(keyboard.canApply && keyboard.appliedLimit == 18_000)
    keyboard.apply()
    precondition(keyboard.enabled && !keyboard.canApply && keyboard.remaining == 3_723)
    precondition(keyboard.hours == "01" && keyboard.minutes == "02" && keyboard.secondsField == "03")
    precondition(mouse.enabled && mouse.appliedLimit == 18_000 && mouse.remaining == 18_000)
    _ = keyboard.tick(seconds() + 4_000, radio: radio)
    precondition(keyboard.remaining == 0)
    keyboard.hours = "0"
    keyboard.apply()
    precondition(keyboard.remaining == 123)
    keyboard.secondsField = "x"
    keyboard.toggle()
    precondition(!keyboard.enabled && keyboard.remaining == 0)
    print("Running timer edit tests passed")
}

final class Session: ObservableObject {
    let keyboard: Channel
    let mouse: Channel
    let radio = Radio()
    @Published var nudge = false
    @Published var holding = false
    private var activity: NSObjectProtocol?
    private var nextNudge: Double?
    private var pulse: Timer?

    init(preview: Bool = false) {
        keyboard = Channel(mouse: false, preview: preview)
        mouse = Channel(mouse: true, preview: preview)
        if preview {
            keyboard.enabled = true
            keyboard.remaining = 16791
            holding = true
        } else {
            let timer = Timer(timeInterval: 0.5, repeats: true) { [weak self] _ in self?.tick() }
            pulse = timer
            RunLoop.main.add(timer, forMode: .common)
        }
    }

    func tick() {
        let now = seconds()
        let ids = [keyboard, mouse].compactMap { $0.tick(now, radio: radio) }
        radio.retainOnly(Set(ids))
        let active = keyboard.remaining > 0 || mouse.remaining > 0
        if active && activity == nil {
            activity = ProcessInfo.processInfo.beginActivity(options: [.idleSystemSleepDisabled],
                                                            reason: "WakePair timer running")
            holding = true
        } else if !active && activity != nil {
            endActivity()
        }
        guard nudge && mouse.remaining > 0 else { nextNudge = nil; return }
        guard let due = nextNudge else { nextNudge = now + 30; return }
        guard now >= due else { return }
        nextNudge = now + 30
        guard NSEvent.pressedMouseButtons == 0,
              CGEventSource.secondsSinceLastEventType(.hidSystemState, eventType: .mouseMoved) >= 5,
              let original = CGEvent(source: nil)?.location else { return }
        // Warping the pointer produces no click or synthetic input event.
        let alternate = CGPoint(x: original.x + 1, y: original.y)
        if CGWarpMouseCursorPosition(alternate) == .success {
            _ = CGWarpMouseCursorPosition(original)
        }
    }

    private func endActivity() {
        if let activity { ProcessInfo.processInfo.endActivity(activity) }
        activity = nil
        holding = false
    }

    func finish() {
        pulse?.invalidate()
        radio.retainOnly([])
        endActivity()
    }
}
