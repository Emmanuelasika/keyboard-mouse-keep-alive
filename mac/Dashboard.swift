import SwiftUI

private let sea = Color(red: 0.02, green: 0.53, blue: 0.49)
private let ocean = Color(red: 0.18, green: 0.41, blue: 0.81)

private struct TimeField: View {
    @Binding var text: String
    let unit: String
    let label: String
    var body: some View {
        HStack(spacing: 2) {
            TextField("00", text: $text)
                .textFieldStyle(.plain)
                .font(.system(size: 17, weight: .medium, design: .rounded).monospacedDigit())
                .multilineTextAlignment(.center)
                .frame(width: 27)
                .accessibilityLabel(label)
            Text(unit).font(.callout).foregroundStyle(.secondary)
        }
        .padding(.horizontal, 7).frame(height: 32)
        .background(Color.primary.opacity(0.055), in: RoundedRectangle(cornerRadius: 8))
    }
}

private struct ChannelCard: View {
    @ObservedObject var channel: Channel
    @ObservedObject var radio: Radio
    let color: Color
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
                    .font(.system(size: 18, weight: .medium))
                    .foregroundStyle(.white)
                    .frame(width: 37, height: 37)
                    .background(color.gradient, in: RoundedRectangle(cornerRadius: 10))
                VStack(alignment: .leading, spacing: 2) {
                    Text(channel.title).font(.system(size: 16, weight: .semibold))
                    Text(state).font(.callout).monospacedDigit().foregroundStyle(.secondary)
                }
                Spacer()
                Button(channel.enabled ? "Stop" : "Start") {
                    channel.toggle()
                    refresh()
                }
                .buttonStyle(.borderedProminent)
                .controlSize(.large)
                .tint(channel.enabled ? Color.secondary : color)
                .disabled(channel.limit == nil && !channel.enabled)
                .accessibilityLabel(channel.enabled ? "Stop \(channel.title)" : "Start \(channel.title)")
            }
            HStack(spacing: 7) {
                Group {
                    TimeField(text: $channel.hours, unit: "h", label: "\(channel.title) hours")
                    TimeField(text: $channel.minutes, unit: "m", label: "\(channel.title) minutes")
                    TimeField(text: $channel.secondsField, unit: "s", label: "\(channel.title) seconds")
                }.disabled(channel.enabled)
                Spacer()
                if channel.enabled && channel.remaining > 0 {
                    ProgressView(value: Double(channel.remaining), total: Double(channel.limit ?? 1))
                        .frame(width: 115).tint(color)
                        .accessibilityLabel("Time left")
                } else {
                    Text("Hours, min, sec").font(.caption).foregroundStyle(.secondary)
                }
            }
            if !radio.names.isEmpty || channel.selection != nil {
                Divider()
                HStack {
                    Picker("Battery", selection: $channel.selection) {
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
        .padding(17)
        .background(Color(nsColor: .controlBackgroundColor), in: RoundedRectangle(cornerRadius: 17))
        .overlay(RoundedRectangle(cornerRadius: 17).strokeBorder(Color.primary.opacity(0.08)))
    }
}

struct Dashboard: View {
    @ObservedObject var session: Session
    @ObservedObject var radio: Radio
    @Environment(\.colorScheme) var appearance

    var body: some View {
        VStack(alignment: .leading, spacing: 13) {
            HStack {
                Text("WakePair").font(.system(size: 27, weight: .bold, design: .rounded))
                Spacer()
                Label(session.holding ? "Mac awake" : "Ready", systemImage: session.holding ? "sun.max.fill" : "moon")
                    .font(.callout.weight(.medium))
                    .foregroundStyle(session.holding ? (appearance == .dark ? Color.mint : sea) : Color.secondary)
            }
            Text("Each input type resets its own timer, including built-in devices.")
                .font(.callout).foregroundStyle(.secondary).fixedSize(horizontal: false, vertical: true)
            ChannelCard(channel: session.keyboard, radio: radio, color: ocean, refresh: session.tick)
            ChannelCard(channel: session.mouse, radio: radio, color: sea, refresh: session.tick)
            VStack(alignment: .leading, spacing: 6) {
                Toggle("Nudge the pointer while the mouse timer runs", isOn: $session.nudge)
                    .toggleStyle(.switch).controlSize(.small).tint(sea)
                Text("Moves the pointer one point and back every 30 seconds when idle.")
                    .foregroundStyle(.secondary).font(.caption)
                Divider().padding(.vertical, 3)
                HStack(spacing: 12) {
                    Text(radio.message).foregroundStyle(.secondary).font(.callout)
                        .fixedSize(horizontal: false, vertical: true)
                    Spacer()
                    Button("Find devices") { radio.refresh() }
                }
            }.padding(.horizontal, 3)
            Text("Timers prevent Mac idle sleep. Accessories may still sleep.")
                .font(.caption).foregroundStyle(.secondary)
        }
        .padding(.horizontal, 23).padding(.bottom, 20).padding(.top, 29)
        .frame(width: 462)
        .background(Color(nsColor: .windowBackgroundColor))
    }
}
