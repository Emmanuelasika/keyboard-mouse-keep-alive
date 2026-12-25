import SwiftUI
import AppKit

func saveImage(_ image: NSBitmapImageRep, path: String) throws {
    guard let png = image.representation(using: .png, properties: [:]) else { throw CocoaError(.fileWriteUnknown) }
    try png.write(to: URL(fileURLWithPath: path))
}

final class Delegate: NSObject, NSApplicationDelegate {
    private var item: NSStatusItem?
    private var window: NSWindow?
    private var session: Session?

    func applicationDidFinishLaunching(_ notification: Notification) {
        let session = Session()
        self.session = session
        let host = NSHostingController(rootView: Dashboard(session: session, radio: session.radio))
        let window = NSWindow(contentViewController: host)
        window.title = "WakePair"
        window.titleVisibility = .hidden
        window.titlebarAppearsTransparent = true
        window.styleMask = [.titled, .closable, .fullSizeContentView]
        window.isMovableByWindowBackground = true
        window.isReleasedWhenClosed = false
        window.setContentSize(host.view.fittingSize)
        window.center()
        self.window = window
        let item = NSStatusBar.system.statusItem(withLength: NSStatusItem.squareLength)
        item.button?.image = NSImage(systemSymbolName: "keyboard", accessibilityDescription: "WakePair")
        item.button?.toolTip = "WakePair"
        let menu = NSMenu()
        let show = NSMenuItem(title: "Open WakePair", action: #selector(reopen), keyEquivalent: "")
        show.target = self
        menu.addItem(show)
        menu.addItem(.separator())
        menu.addItem(withTitle: "Quit WakePair", action: #selector(NSApplication.terminate(_:)), keyEquivalent: "q")
        item.menu = menu
        self.item = item
        reopen()
    }

    @objc func reopen() {
        NSApp.activate(ignoringOtherApps: true)
        window?.makeKeyAndOrderFront(nil)
    }

    func applicationShouldHandleReopen(_ sender: NSApplication, hasVisibleWindows flag: Bool) -> Bool {
        reopen()
        return true
    }

    func applicationWillTerminate(_ notification: Notification) { session?.finish() }
}

@MainActor func render(_ path: String) throws {
    let session = Session(preview: true)
    NSApp.appearance = NSAppearance(named: .aqua)
    let view = NSHostingView(rootView: Dashboard(session: session, radio: session.radio))
    let size = view.fittingSize
    let frame = NSRect(origin: .zero, size: size)
    let window = NSWindow(contentRect: frame, styleMask: [.borderless], backing: .buffered, defer: false)
    window.contentView = view
    window.orderFrontRegardless()
    RunLoop.main.run(until: Date(timeIntervalSinceNow: 0.4))
    view.layoutSubtreeIfNeeded()
    guard size.width > 350, size.height > 300,
          let bitmap = view.bitmapImageRepForCachingDisplay(in: view.bounds) else { throw CocoaError(.fileWriteUnknown) }
    view.cacheDisplay(in: view.bounds, to: bitmap)
    try saveImage(bitmap, path: path)
    window.orderOut(nil)
}

@main struct WakePairApp {
    @MainActor static func main() throws {
        if CommandLine.arguments.contains("--test") {
            testTimers()
            testChannelEditing()
        } else {
            let application = NSApplication.shared
            application.setActivationPolicy(.accessory)
            if CommandLine.arguments.count == 3 && CommandLine.arguments[1] == "--screenshot" {
                try render(CommandLine.arguments[2])
            } else {
                let delegate = Delegate()
                application.delegate = delegate
                withExtendedLifetime(delegate) { application.run() }
            }
        }
    }
}
