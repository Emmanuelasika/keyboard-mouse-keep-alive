import Foundation

/// A running channel becomes idle after the limit. The next physical event
/// restarts it. Stopping a channel is different and requires a manual start.
struct IdleTimer {
    var anchor: TimeInterval?
    private var lastCount: UInt64 = 0

    mutating func start(at now: TimeInterval, count: UInt64) {
        anchor = now
        lastCount = count
    }

    mutating func update(at now: TimeInterval, count: UInt64) {
        if anchor != nil && lastCount != count {
            start(at: now, count: count)
        }
    }

    mutating func stop() { anchor = nil }

    func remaining(at now: TimeInterval, limit: Int) -> Int {
        guard let anchor else { return 0 }
        return max(0, limit - Int(max(0, now - anchor)))
    }

    static func parse(_ h: String, _ m: String, _ s: String) -> Int? {
        let parts = [h,m,s]
        guard parts.allSatisfy({ (1...2).contains($0.count) && $0.allSatisfy { $0.isASCII && $0.isNumber } }),
              let hours = Int(h), let mins = Int(m), let secs = Int(s),
              mins < 60, secs < 60 else { return nil }
        let limit = hours * 3600 + mins * 60 + secs
        return limit > 0 ? limit : nil
    }
}

func testTimers() {
    precondition(IdleTimer.parse("05", "00", "00") == 18_000)
    precondition(IdleTimer.parse("00", "00", "01") == 1)
    precondition(IdleTimer.parse("00", "60", "00") == nil)
    precondition(IdleTimer.parse("00", "00", "60") == nil)
    precondition(IdleTimer.parse("100", "00", "00") == nil)
    precondition(IdleTimer.parse("1", "x", "0") == nil)
    precondition(IdleTimer.parse("0", "1", "0") == 60)
    precondition(IdleTimer.parse("1", "0", "0") == 3600)
    precondition(IdleTimer.parse("00", "00", "00") == nil)
    precondition(IdleTimer.parse("99", "59", "59") == 359_999)
    var keyboard = IdleTimer()
    var mouse = IdleTimer()
    keyboard.start(at: 0, count: 8)
    mouse.start(at: 0, count: 3)
    keyboard.update(at: 17_999, count: 8)
    precondition(keyboard.remaining(at: 17_999, limit: 18_000) == 1)
    mouse.update(at: 17_999, count: 4)
    precondition(keyboard.remaining(at: 18_000, limit: 18_000) == 0)
    precondition(mouse.remaining(at: 18_000, limit: 60) == 59)
    keyboard.update(at: 18_100, count: 9)
    precondition(keyboard.remaining(at: 18_100, limit: 18_000) == 18_000)
    keyboard.stop()
    keyboard.update(at: 19_000, count: 10)
    precondition(keyboard.remaining(at: 19_000, limit: 18_000) == 0)
    print("Timer tests passed")
}
