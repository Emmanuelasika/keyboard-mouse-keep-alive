#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p dist
stage=$(mktemp -d)
trap 'rm -rf "$stage"' EXIT
app="$stage/volume/WakePair.app"
exe="$app/Contents/MacOS/WakePair"
icons="$stage/WakePair.iconset"
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources" "$icons"
cp Info.plist "$app/Contents/Info.plist"
plutil -lint "$app/Contents/Info.plist"

for px in 16 32 128 256 512; do
    sips -z "$px" "$px" ../docs/icon.png --out "$icons/icon_${px}x${px}.png" >/dev/null
    sips -z "$((px * 2))" "$((px * 2))" ../docs/icon.png --out "$icons/icon_${px}x${px}@2x.png" >/dev/null
done
iconutil -c icns "$icons" -o "$app/Contents/Resources/WakePair.icns"

# Pick an SDK with native Liquid Glass when installed on the build host.
sdk_major=$(xcrun --sdk macosx --show-sdk-version | cut -d. -f1)
if (( sdk_major < 26 )); then
    for toolchain in /Applications/Xcode_26*.app; do
        if [[ -d "$toolchain/Contents/Developer" ]]; then
            export DEVELOPER_DIR="$toolchain/Contents/Developer"
        fi
    done
fi
sdk=$(xcrun --sdk macosx --show-sdk-path)
version=$(xcrun --sdk macosx --show-sdk-version)
ui=USE_MATERIAL
if (( ${version%%.*} >= 26 )); then ui=HAS_LIQUID_GLASS; fi
echo "macOS SDK $version · $ui"
for arch in arm64 x86_64; do
    xcrun swiftc -D "$ui" -parse-as-library -whole-module-optimization -swift-version 5 -sdk "$sdk" -target "$arch-apple-macosx13.0" -O \
        main.swift Dashboard.swift Session.swift Timers.swift Radio.swift \
        -o "$stage/WakePair-$arch"
done
lipo -create "$stage/WakePair-arm64" "$stage/WakePair-x86_64" -output "$exe"
lipo "$exe" -verify_arch arm64 x86_64
codesign --force --sign - --timestamp=none "$app"
codesign --verify --strict --verbose=2 "$app"
"$exe" --test
if ! "$exe" --screenshot "$PWD/dist/WakePair-macOS.png"; then
    echo "The runner could not render the optional preview." >&2
fi
ln -s /Applications "$stage/volume/Applications"
hdiutil create -quiet -ov -format UDZO -volname WakePair -srcfolder "$stage/volume" dist/WakePair.dmg
hdiutil verify dist/WakePair.dmg
ditto "$app" dist/WakePair.app
