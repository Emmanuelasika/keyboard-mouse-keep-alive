import Foundation
import Combine
import CoreBluetooth

// Requests are limited to the public GATT battery service. The manager
// is created only after the user asks for connected Bluetooth devices.
final class Radio: NSObject, ObservableObject, CBCentralManagerDelegate, CBPeripheralDelegate {
    private let battery = CBUUID(string: "180F")
    private let level = CBUUID(string: "2A19")
    private var central: CBCentralManager?
    private var peripherals: [UUID: CBPeripheral] = [:]
    private var requested = Set<UUID>()
    @Published var names: [UUID: String] = [:]
    @Published var results: [UUID: String] = [:]
    @Published var message = "Optional Bluetooth battery checks every 30 seconds."

    func refresh() {
        guard let central else {
            self.central = CBCentralManager(delegate: self, queue: .main)
            return
        }
        centralManagerDidUpdateState(central)
    }

    func centralManagerDidUpdateState(_ central: CBCentralManager) {
        guard central.state == .poweredOn else {
            names.removeAll()
            peripherals.removeAll()
            requested.removeAll()
            results.removeAll()
            switch central.state {
            case .unauthorized: message = "Allow Bluetooth access in System Settings."
            case .poweredOff: message = "Turn on Bluetooth to find devices."
            case .unsupported: message = "Bluetooth LE is unavailable."
            default: message = "Checking Bluetooth…"
            }
            return
        }
        let devices = central.retrieveConnectedPeripherals(withServices: [battery])
        var found: [UUID: String] = [:]
        for device in devices {
            let id = device.identifier
            peripherals[id] = device
            found[id] = device.name ?? "Device \(id.uuidString.prefix(4))"
        }
        names = found
        message = found.isEmpty ? "No connected BLE battery service found." : "Choose a device to check its battery every 30 seconds."
    }

    func check(_ id: UUID) {
        guard let central, central.state == .poweredOn, let device = peripherals[id] else { return }
        requested.insert(id)
        device.delegate = self
        results[id] = "Checking…"
        switch device.state {
        case .connected: device.discoverServices([battery])
        case .disconnected: central.connect(device, options: nil)
        case .connecting: break
        default: results[id] = "Retrying"
        }
    }

    func retainOnly(_ ids: Set<UUID>) {
        for id in requested.subtracting(ids) {
            requested.remove(id)
            results[id] = nil
            if let device = peripherals[id] { central?.cancelPeripheralConnection(device) }
        }
    }

    func centralManager(_ central: CBCentralManager, didConnect peripheral: CBPeripheral) {
        guard requested.contains(peripheral.identifier) else {
            central.cancelPeripheralConnection(peripheral)
            return
        }
        peripheral.discoverServices([battery])
    }

    func centralManager(_ central: CBCentralManager, didFailToConnect peripheral: CBPeripheral, error: Error?) {
        if requested.contains(peripheral.identifier) { results[peripheral.identifier] = "Unavailable" }
    }

    func centralManager(_ central: CBCentralManager, didDisconnectPeripheral peripheral: CBPeripheral, error: Error?) {
        if requested.contains(peripheral.identifier) { results[peripheral.identifier] = "Disconnected" }
    }

    func peripheral(_ peripheral: CBPeripheral, didDiscoverServices error: Error?) {
        let id = peripheral.identifier
        guard requested.contains(id) else { return }
        guard error == nil, let service = peripheral.services?.first(where: { $0.uuid == battery }) else {
            results[id] = "Unavailable"
            return
        }
        peripheral.discoverCharacteristics([level], for: service)
    }

    func peripheral(_ peripheral: CBPeripheral, didDiscoverCharacteristicsFor service: CBService, error: Error?) {
        let id = peripheral.identifier
        guard requested.contains(id) else { return }
        guard error == nil, let c = service.characteristics?.first(where: {
            $0.uuid == level && $0.properties.contains(.read)
        }) else {
            results[id] = "Unavailable"
            return
        }
        peripheral.readValue(for: c)
    }

    func peripheral(_ peripheral: CBPeripheral, didUpdateValueFor c: CBCharacteristic, error: Error?) {
        let id = peripheral.identifier
        guard requested.contains(id), c.uuid == level else { return }
        guard error == nil, let value = c.value?.first, value <= 100 else {
            results[id] = "No reply"
            return
        }
        results[id] = "\(value)%"
    }
}
