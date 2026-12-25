import SwiftUI
import AppKit

private struct GlassPanel: ViewModifier {
    @Environment(\.colorScheme) var scheme
    private var shape: RoundedRectangle { RoundedRectangle(cornerRadius: 22, style: .continuous) }

    @ViewBuilder func surface(_ content: Content) -> some View {
        #if HAS_LIQUID_GLASS
        if #available(macOS 26.0, *) {
            content.glassEffect(.regular, in: shape)
        } else {
            content.background(.ultraThinMaterial, in: shape)
        }
        #else
        content.background(.ultraThinMaterial, in: shape)
        #endif
    }

    func body(content: Content) -> some View {
        let edge = LinearGradient(
            colors: [.white.opacity(scheme == .dark ? 0.4 : 0.96), .white.opacity(0.06),
                     .black.opacity(0.10), .white.opacity(0.56)],
            startPoint: .topLeading, endPoint: .bottomTrailing)
        return surface(content)
            .overlay(shape.strokeBorder(edge, lineWidth: 1).allowsHitTesting(false))
            .shadow(color: .black.opacity(0.07), radius: 8, y: 4)
    }
}

private extension View {
    @ViewBuilder func glassAction() -> some View {
        #if HAS_LIQUID_GLASS
        if #available(macOS 26.0, *) {
            self.buttonStyle(.glass)
        } else {
            self.buttonStyle(.bordered)
        }
        #else
        self.buttonStyle(.bordered)
        #endif
    }
}

private struct Alloy: View {
    @Environment(\.colorScheme) var appearance

    var body: some View {
        let tones: [Double] = appearance == .dark
            ? [0.26, 0.12, 0.20, 0.075, 0.14]
            : [0.83, 0.98, 0.81, 0.94, 0.76]
        LinearGradient(colors: tones.map { Color(white: $0) },
                       startPoint: .topLeading, endPoint: .bottomTrailing)
            .ignoresSafeArea()
    }
}

private struct TimeField: View {
    @Binding var text: String
    let unit: String
    let label: String
    var body: some View {
        HStack(spacing: 3) {
            TextField("00", text: $text)
                .textFieldStyle(.plain)
                .font(.system(size: 17, weight: .medium, design: .rounded).monospacedDigit())
                .multilineTextAlignment(.center)
                .frame(width: 27)
                .accessibilityLabel(label)
            Text(unit).font(.callout).foregroundStyle(.secondary)
        }
        .padding(.horizontal, 9).frame(height: 34)
        .background(Color.primary.opacity(0.064), in: RoundedRectangle(cornerRadius: 11))
        .overlay(RoundedRectangle(cornerRadius: 11).strokeBorder(
            LinearGradient(colors: [.black.opacity(0.12), .white.opacity(0.24)],
                           startPoint: .top, endPoint: .bottom)).allowsHitTesting(false))
    }
}

private struct ChannelCard: View {
    @ObservedObject var channel: Channel
    @ObservedObject var radio: Radio
    let refresh: () -> Void

    private var countdown: String {
        let n = channel.remaining
        return String(format: "%02d:%02d:%02d", n / 3600, n / 60 % 60, n % 60)
    }

    private var state: String {
        if channel.enabled { return channel.remaining == 0 ? "Waiting for input" : "\(countdown) left" }
        return channel.limit == nil ? "Enter a valid duration" : "Idle limit"
    }

    var body: some View {
        VStack(spacing: 14) {
            HStack(spacing: 12) {
                Image(systemName: channel.icon)
                    .font(.system(size: 19, weight: .medium))
                    .foregroundStyle(.white)
                    .frame(width: 40, height: 40)
                    .background(LinearGradient(colors: [Color(white: 0.38), Color(white: 0.09)],
                                               startPoint: .topLeading, endPoint: .bottomTrailing),
                                in: RoundedRectangle(cornerRadius: 12))
                    .overlay(RoundedRectangle(cornerRadius: 12).strokeBorder(.white.opacity(0.32)))
                    .shadow(color: .black.opacity(0.15), radius: 1.5, y: 1.5)
                VStack(alignment: .leading, spacing: 2) {
                    Text(channel.title).font(.system(size: 16, weight: .semibold))
                    Text(state).font(.callout).monospacedDigit().foregroundStyle(.secondary)
                }
                Spacer()
                Button {
                    channel.toggle()
                    refresh()
                } label: {
                    Text(channel.enabled ? "Stop" : "Start")
                        .font(.system(size: 14, weight: .medium))
                        .frame(minWidth: 48)
                }
                .glassAction().controlSize(.large)
                .disabled(channel.limit == nil && !channel.enabled)
                .accessibilityLabel(channel.enabled ? "Stop \(channel.title)" : "Start \(channel.title)")
            }
            HStack(spacing: 7) {
                Group {
                    TimeField(text: $channel.hours, unit: "h", label: "\(channel.title) hours")
                    TimeField(text: $channel.minutes, unit: "m", label: "\(channel.title) minutes")
                    TimeField(text: $channel.secondsField, unit: "s", label: "\(channel.title) seconds")
                }
                .onSubmit {
                    if channel.canApply {
                        channel.apply()
                        refresh()
                    }
                }
                Spacer()
                if channel.enabled {
                    Button("Apply") {
                        channel.apply()
                        refresh()
                    }
                    .glassAction().controlSize(.large)
                    .disabled(!channel.canApply)
                    .accessibilityLabel("Apply \(channel.title) duration")
                    .help("Restart this timer with the new duration")
                } else {
                    Text("Hours, min, sec").font(.caption).foregroundStyle(.secondary)
                }
            }
            if channel.limit == nil {
                Text("Use 0–99 hours and 0–59 minutes and seconds. Minimum 1s.")
                    .font(.caption).foregroundStyle(.red)
                    .fixedSize(horizontal: false, vertical: true)
            } else if channel.enabled {
                ProgressView(value: Double(channel.remaining), total: Double(channel.appliedLimit))
                    .tint(Color.primary)
                    .accessibilityLabel("Time left")
            }
            if !radio.names.isEmpty || channel.selection != nil {
                Divider()
                HStack {
                    Picker("Bluetooth battery", selection: $channel.selection) {
                        Text("Off").tag(Optional<UUID>.none)
                        if let id = channel.selection, radio.names[id] == nil {
                            Text("Unavailable").tag(Optional(id))
                        }
                        ForEach(radio.names.keys.sorted(by: { $0.uuidString < $1.uuidString }), id: \.self) { id in
                            Text(radio.names[id] ?? "Accessory").tag(Optional(id))
                        }
                    }
                    .onChange(of: channel.selection) { _ in refresh() }
                    if let id = channel.selection, let response = radio.results[id] {
                        Text(response).foregroundStyle(.secondary).font(.caption)
                    }
                }
            }
        }
        .padding(18)
        .modifier(GlassPanel())
    }
}

struct Dashboard: View {
    @ObservedObject var session: Session
    @ObservedObject var radio: Radio
    @Environment(\.colorScheme) var appearance

    var body: some View {
        VStack(alignment: .leading, spacing: 13) {
            HStack(spacing: 10) {
                if let path = Bundle.main.path(forResource: "WakePair", ofType: "icns"),
                   let mark = NSImage(contentsOfFile: path) {
                    Image(nsImage: mark).resizable().frame(width: 42, height: 42)
                }
                VStack(alignment: .leading, spacing: 0) {
                    Text("WakePair").font(.system(size: 25, weight: .bold))
                    Text("Keyboard & Mouse Keep Alive").font(.callout).foregroundStyle(.secondary)
                }
                Spacer()
                Label(session.holding ? "Mac awake" : "Ready", systemImage: session.holding ? "sun.max.fill" : "moon")
                    .font(.callout.weight(.medium))
                    .padding(.horizontal, 11).padding(.vertical, 7)
                    .background(.thinMaterial, in: Capsule())
            }
            .padding(.bottom, 3)
            ChannelCard(channel: session.keyboard, radio: radio, refresh: session.tick)
            ChannelCard(channel: session.mouse, radio: radio, refresh: session.tick)
            VStack(alignment: .leading, spacing: 6) {
                HStack {
                    Text("Nudge the pointer").font(.body.weight(.medium))
                    Spacer()
                    Toggle("Nudge the pointer", isOn: $session.nudge)
                        .labelsHidden().toggleStyle(.switch).controlSize(.small)
                }
                Text("Moves one point and back every 30s during the mouse timer.")
                    .foregroundStyle(.secondary).font(.callout)
                Divider().padding(.vertical, 4)
                HStack(spacing: 12) {
                    Text(radio.message).foregroundStyle(.secondary).font(.callout)
                        .fixedSize(horizontal: false, vertical: true)
                    Spacer()
                    Button("Find batteries") { radio.refresh() }.glassAction()
                }
            }
            .padding(.horizontal, 18).padding(.vertical, 14)
            .modifier(GlassPanel())
            Text("Built-in, USB and Bluetooth input resets the matching timer. Bluetooth selection is only for battery checks.")
                .font(.caption).foregroundStyle(.secondary)
                .multilineTextAlignment(.center)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity)
        }
        .padding(.horizontal, 21).padding(.bottom, 16).padding(.top, 32)
        .frame(width: 466)
        .tint(Color(white: appearance == .dark ? 0.74 : 0.24))
        .background(Alloy())
    }
}
