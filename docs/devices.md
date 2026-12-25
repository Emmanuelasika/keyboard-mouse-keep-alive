# Wireless keyboard and mouse connection guide

[WakePair](../README.md) · [First-input test](#first-input-test) · [Report a result](#report-a-result)

Use **Ctrl+F** or **⌘F** to find your model number. Check the switch on the device and the logo on its receiver. A single model can use different wireless connections, and the connection you select changes what the computer can do.

## Freewolf T96 test results

| Device | Connection tested | Observed on Windows | First input after deep sleep |
| --- | --- | --- | --- |
| Freewolf T96 keyboard | Bluetooth LE | Battery reads succeeded. Typing reset the app’s keyboard timer. | Unverified |
| Freewolf T96 mouse | Bluetooth LE | Battery reads succeeded. Mouse activity reset the app’s mouse timer. | Unverified |

The original T96 utility recorded the input resets. WakePair 1.2 also returned both battery readings and listed T96-BT2 under Keyboard and T96Mouse1 under Mouse on Windows. The devices were used before the full idle test could finish. The [T96 manual](https://device.report/manual/21430030) distinguishes backlight standby from deeper sleep, when the keyboard can consume the first keypress. The 2.4 GHz receiver was outside this test.

## Which connection should I try?

| Current connection | What to expect |
| --- | --- |
| Direct Bluetooth Low Energy (BLE) | A device exposing a readable [Bluetooth Battery Service](https://www.bluetooth.com/wp-content/uploads/Files/Specification/HTML/BAS_v1.1/out/en/index-en.html) may answer a charge request. That reply alone cannot tell you whether the next physical keypress or movement will work. |
| Bluetooth, version or mode unknown | Check the device manual. Bluetooth branding alone does not establish support for BLE battery reads. |
| 2.4 GHz USB receiver | A receiver may present a keyboard and mouse as USB input devices. A direct BLE battery check cannot reach a peripheral through that USB input interface. If the device offers Bluetooth as well, pair it directly and test again. |
| Computer wake timer | The timer asks the operating system to keep the computer awake. This works independently of the peripheral’s radio connection. |

**What about simulated pointer motion?** Software can move the on-screen pointer without using the physical mouse sensor or keyboard switches. Each peripheral can still enter its own sleep mode.

## Model index

**Every entry below is untested with WakePair.** The links document product names and connection options. An entry here does not guarantee a battery reply or delay hardware sleep. An absent model may still work. The index covers selected models, sets and hardware revisions. A plus sign means the device offers a choice of connections.

- [Office keyboards, mice and sets](#office-keyboards-mice-and-sets)
- [Logitech and Logitech G](#logitech-and-logitech-g)
- [Mechanical, compact and ergonomic devices](#mechanical-compact-and-ergonomic-devices)
- [Gaming keyboards and mice](#gaming-keyboards-and-mice)

### Office keyboards, mice and sets

| Brand | Device | Models | Connection and source |
| --- | --- | --- | --- |
| Adesso | Set | WKB-1330CB | [2.4 GHz](https://usa.adesso.com/product.php?id=2-4-ghz-wireless-desktop-keyboard-and-mouse-combo%2F) |
| Anker | Mouse | 2.4G Wireless Vertical Ergonomic Optical Mouse | [2.4 GHz](https://www.anker.com/products/a7582) |
| Apple | Keyboard & mouse | Magic Keyboard, Magic Mouse | [Bluetooth](https://support.apple.com/guide/mac-help/connect-a-wireless-accessory-blth1004/mac) |
| Apple | Keyboard | Magic Keyboard with Numeric Keypad | [Bluetooth](https://support.apple.com/en-us/112037) |
| Apple | Keyboard | Magic Keyboard with Touch ID and Numeric Keypad | [Bluetooth](https://support.apple.com/en-ie/121953) |
| Arteck | Keyboard | HB030B | [Bluetooth](https://www.arteck.com/keyboard/show-1.html) |
| Arteck | Keyboard | HW192 | [2.4 GHz](https://www.arteck.com/keyboard/) |
| ASUS | Keyboard | Marshmallow KW100 | [Bluetooth LE](https://www.asus.com/accessories/keyboards/asus-keyboard/asus-marshmallow-keyboard-kw100/) |
| ASUS | Mouse | Marshmallow MD100 | [Bluetooth](https://www.asus.com/us/accessories/mice-and-mouse-pads/asus-mouse-and-mouse-pad/asus-marshmallow-mouse-md100/techspec/) |
| CHERRY | Set | DW 9000 SLIM | [Bluetooth + 2.4 GHz](https://www.cherry.de/en-us/product/dw-9000-slim) |
| Dell | Keyboard | KB500, KB700, KB740 | [WR221 receiver](https://www.dell.com/en-ie/shop/keyboards-mice/apd/dell-universal-pairing-receiver-wr221/5gxk4/5gxk4) |
| Dell | Mouse | MS300, MS3320W, MS5120W, MS5320W, MS7421W | [WR221 receiver](https://www.dell.com/en-ie/shop/keyboards-mice/apd/dell-universal-pairing-receiver-wr221/5gxk4/5gxk4) |
| Dell | Set | KM5221W, KM7120W, KM7321W | [WR221 receiver](https://www.dell.com/en-ie/shop/keyboards-mice/apd/dell-universal-pairing-receiver-wr221/5gxk4/5gxk4) |
| Dell | Set | KM636, KM714, KM717 | [WR221 receiver](https://www.dell.com/en-ie/shop/keyboards-mice/apd/dell-universal-pairing-receiver-wr221/5gxk4/5gxk4) |
| Dell | Keyboard | WK717 | [WR221 receiver](https://www.dell.com/en-ie/shop/keyboards-mice/apd/dell-universal-pairing-receiver-wr221/5gxk4/5gxk4) |
| Dell | Mouse | WM126, WM326, WM514, WM527 | [WR221 receiver](https://www.dell.com/en-ie/shop/keyboards-mice/apd/dell-universal-pairing-receiver-wr221/5gxk4/5gxk4) |
| HP | Set | 655 Wireless Keyboard and Mouse Combo | [2.4 GHz](https://h20195.www2.hp.com/v2/GetDocument.aspx?docname=c08798025#page=3) |
| HP | Keyboard | 975 Dual-Mode | [Bluetooth + 2.4 GHz](https://www.hp.com/us-en/shop/pdp/hp-975-dual-mode-wireless-keyboard-p-3z726aa-aba-1) |
| HP | Mouse | 935 Creator | [Bluetooth + 2.4 GHz](https://h20195.www2.hp.com/v2/GetDocument.aspx?docname=4AA7-9760ENW#page=2) |
| JLab | Keyboard | GO Wireless | [Bluetooth + USB receiver](https://www.jlab.com/products/jlab-go-keyboard-black) |
| Lenovo | Set | Essential Wireless Combo Gen 2 | [2.4 GHz](https://support.lenovo.com/se/sv/accessories/acc500323-essential_wireless_combo_gen2) |
| Lenovo | Mouse | Go Wireless Multi-Device Mouse | [Bluetooth](https://support.lenovo.com/in/en/accessories/lenovogo_multi_device_mouse) |
| Microsoft | Keyboard | Bluetooth Keyboard | [Bluetooth](https://support.microsoft.com/en-us/surface/accessories/mouse-keyboard/use-microsoft-bluetooth-keyboard) |
| Microsoft | Mouse | Bluetooth Mouse | [Bluetooth](https://support.microsoft.com/en-us/surface/accessories/mouse-keyboard/use-microsoft-bluetooth-mouse) |
| Microsoft | Keyboard | Surface Keyboard 2nd Edition | [Bluetooth](https://support.microsoft.com/en-us/surface/accessories/mouse-keyboard/use-surface-keyboard) |
| Microsoft | Mouse | Surface Mouse | [Bluetooth](https://support.microsoft.com/en-us/surface/accessories/mouse-keyboard/use-surface-mouse) |
| oraimo | Set | NimbleType OF-KK500N | [2.4 GHz](https://ug.oraimo.com/product/oraimo-nimbletype-keyboard-kit--of-kk500n) |
| Rapoo | Set | 9300M | [Bluetooth + 2.4 GHz](https://www.rapoo-eu.com/product/9300m/) |
| Rapoo | Set | 9900M | [Bluetooth + 2.4 GHz](https://www.rapoo-eu.com/product/9900m/) |
| Samsung | Keyboard | Smart Keyboard Trio 500 | [Bluetooth](https://www.samsung.com/us/support/answer/ANS10005110/) |
| Xiaomi | Set | Wireless Keyboard and Mouse Combo WXJS01YM | [2.4 GHz](https://www.mi.com/global/product/xiaomi-wireless-keyboard-and-mouse-combo/specs/) |
| Xiaomi | Mouse | Wireless Mouse 3 | [Bluetooth + 2.4 GHz](https://www.mi.com/global/product/xiaomi-wireless-mouse-3/) |

### Logitech and Logitech G

For [Logi Bolt devices with Bluetooth](https://hub.sync.logitech.com/mx-anywhere-3/post/how-to-pair-and-unpair-a-logi-bolt-device-to-bluetooth-on-windows-0DODRYwrm30C0fV), test direct Bluetooth separately from the receiver. A model name can span several revisions. The [Solaar historical device list](https://pwr-solaar.github.io/Solaar/devices/) identifies variants by their wireless product IDs. It documents receiver families, independent of WakePair.

| Brand | Device | Models | Connection and source |
| --- | --- | --- | --- |
| Logitech | Keyboard | Pebble Keys 2 K380s | [Bluetooth](https://www.logitech.com/en-us/shop/p/pebble-2-keyboard-mouse-combo.920-012198) · [Models](https://www.logitech.com/blog/2023/09/06/make-your-statement-with-logitechs-pebble-2-collection/) |
| Logitech | Mouse | Pebble Mouse 2 M350s | [Bluetooth](https://www.logitech.com/en-us/shop/p/pebble-2-keyboard-mouse-combo.920-012198) · [Models](https://www.logitech.com/blog/2023/09/06/make-your-statement-with-logitechs-pebble-2-collection/) |
| Logitech | Set | MX Keys S Combo (MX Keys S and MX Master 3S) | [Wireless combo](https://www.logitech.com/en-us/shop/p/mx-keys-s-combo.920-012274) |
| Logitech | Business keyboards | MX Keys for Business, MX Keys Mini for Business, Wave Keys for Business, ERGO K860 for Business, Signature Slim Solar+ K980 for Business | [Logi Bolt](https://hub.sync.logitech.com/receivers/post/logi-products-that-include-a-logi-bolt-usb-receiver-362XPvUASljzoJX) |
| Logitech | Business mice | M240 for Business, Signature M650 for Business, MX Anywhere 3S for Business, MX Master 3S for Business, MX Master 4 for Business, Lift for Business, ERGO M575 for Business | [Logi Bolt](https://hub.sync.logitech.com/receivers/post/logi-products-that-include-a-logi-bolt-usb-receiver-362XPvUASljzoJX) |
| Logitech | Business sets | MK370 for Business, MK650 for Business, MK950 for Business, MK955 for Business, MX Keys Combo for Business Gen 2, MX Keys Mini Combo for Business | [Logi Bolt](https://hub.sync.logitech.com/receivers/post/logi-products-that-include-a-logi-bolt-usb-receiver-362XPvUASljzoJX) |
| Logitech | Keyboard | K340, K350 | [Unifying](https://news.logitech.com/press-releases/news-details/2009/Logitech-Unifying-Receiver-Eliminates-Need-for-Multiple-Wireless-Receivers-for-Keyboards-and-Mice/default.aspx/1000/) |
| Logitech | Keyboard | K230, K270, K360, K375s, K400 Touch, K400 Plus, K520, K600 TV, K750 Solar, K780, K800, K830, TK820, Craft, MX Keys | [Unifying variants](https://pwr-solaar.github.io/Solaar/devices/) |
| Logitech | Mouse | M505, M705 Marathon | [Unifying](https://news.logitech.com/press-releases/news-details/2009/Logitech-Unifying-Receiver-Eliminates-Need-for-Multiple-Wireless-Receivers-for-Keyboards-and-Mice/default.aspx/1000/) |
| Logitech | Mouse | M150, M185, M310, M317, M325, M330, M345, M350, M510, M515 Couch, M525, M560, M585, M590, M600 Touch, M720 Triathlon, T400, T620 | [Unifying variants](https://pwr-solaar.github.io/Solaar/devices/) |
| Logitech | Mouse | Performance MX, Anywhere MX, MX Anywhere 2, MX Master, MX Master 2S, MX Vertical | [Unifying variants](https://pwr-solaar.github.io/Solaar/devices/) |
| Logitech | Mouse | M175, M187, M215, M235, M305, M315, G7, G700, G700s, V450 Nano, V550 Nano, VX Nano | [Nano variants](https://pwr-solaar.github.io/Solaar/devices/) |
| Logitech | Set | MK220, MK270, MK320, MK330, MK345, MK520, MK550, MK700, MK710 | [Check revision](https://pwr-solaar.github.io/Solaar/devices/) |
| Logitech G | Keyboard | G915 TKL | [LIGHTSPEED](https://www.logitechg.com/en-us/shop/p/g915-tkl-wireless) |
| Logitech G | Mouse | G305 LIGHTSPEED | [LIGHTSPEED](https://www.logitechg.com/en-us/shop/p/g305-lightspeed-wireless-gaming-mouse) |
| Logitech G | Mouse | G502 LIGHTSPEED | [LIGHTSPEED](https://www.logitechg.com/en-us/shop/p/g502-lightspeed-wireless-gaming-mouse.910-005568) |
| Logitech G | Mouse | PRO X SUPERLIGHT 2 | [LIGHTSPEED](https://www.logitechg.com/en-us/shop/p/pro-x2-superlight-wireless-mouse.910-006795) |

### Mechanical, compact and ergonomic devices

| Brand | Device | Models | Connection and source |
| --- | --- | --- | --- |
| AJAZZ | Keyboard | AK820 Pro | [Bluetooth + 2.4 GHz](https://ajazzstore.com/collections/for-office/products/ajazz-ak820-pro) |
| Akko | Keyboard | 3068B Plus | [Bluetooth + 2.4 GHz](https://en.akkogear.com/product/prunus-lannesiana-3068b-plus-mechanical-keyboard/) |
| AULA | Keyboard | F75 | [Bluetooth + 2.4 GHz](https://aulagear.com/products/aula-f75) |
| Ducky | Keyboard | One X Mini Wireless | [Bluetooth + 2.4 GHz](https://ducky.global/products/one-x-mini-wireless) |
| EPOMAKER | Keyboard | TH66 | [Bluetooth + 2.4 GHz](https://orders.epomaker.com/manuals/TH66-manual%20updated-v2.pdf#page=1) |
| Evoluent | Mouse | VerticalMouse D Right Large (VMDLW) | [USB receiver](https://evoluent.com/products/vmdlw/) |
| Evoluent | Mouse | VerticalMouse D Right Medium (VMDMW) | [USB receiver](https://evoluent.com/products/vmdmw/) |
| HHKB | Keyboard | Professional HYBRID Type-S | [Bluetooth](https://hhkeyboard.us/hhkb/pro-hybrid-type-S) |
| HHKB | Keyboard | Studio | [Bluetooth](https://hhkeyboard.us/hhkb-studio/product) |
| IQUNIX | Keyboard | Magi65 | [Bluetooth + 2.4 GHz](https://iqunix.com/products/magi65) |
| Kensington | Trackball | SlimBlade Pro | [Bluetooth + 2.4 GHz](https://www.kensington.com/p/products/electronic-control-solutions/trackballs/slimblade-pro-trackball/) |
| Keychron | Keyboard | K1 Max, K2 Max, K3 Max, K4 Max, K5 Max, K7 Max, K8 Max, K9 Max, K10 Max, K11 Max, K13 Max, K15 Max, K17 Max | [Bluetooth](https://www.keychron.com/pages/keychron-v-max-q-max-k-max-series-bluetooth-firmware) |
| Keychron | Keyboard | Q1 Max, Q2 Max, Q3 Max, Q5 Max, Q6 Max, Q8 Max, Q10 Max, Q12 Max, Q13 Max, Q14 Max, Q15 Max | [Bluetooth + 2.4 GHz](https://www.keychron.com/blogs/archived/keyboard-buying-guide) · [Models](https://www.keychron.com/pages/keychron-v-max-q-max-k-max-series-bluetooth-firmware) |
| Keychron | Keyboard | V1 Max, V2 Max, V3 Max, V4 Max, V5 Max, V6 Max, V8 Max, V10 Max | [Bluetooth + 2.4 GHz](https://www.keychron.com/blogs/archived/keyboard-buying-guide) · [Models](https://www.keychron.com/pages/keychron-v-max-q-max-k-max-series-bluetooth-firmware) |
| Keychron | Keyboard | K2 HE, K3 HE, K4 HE, K8 HE, K10 HE, Q1 HE, Q3 HE, Q5 HE, Q6 HE | [Bluetooth](https://www.keychron.com/pages/keychron-v-max-q-max-k-max-series-bluetooth-firmware) |
| Keychron | Mouse | M2, M2 mini, M3, M3 mini, M4, M5, M6, M7 | [Wireless variants](https://www.keychron.com/pages/keychron-wireless-bluetooth-and-wired-mice) |
| Kinesis | Keyboard | Advantage360 Pro | [Bluetooth LE](https://kinesis-ergo.com/wp-content/uploads/Advantage360-ZMK-KB360-PRO-Users-Manual-v12-11-23.pdf#page=10) |
| Lofree | Keyboard | Flow Lite84 | [Bluetooth + 2.4 GHz](https://www.lofree.co/products/flow-lite84-mechanical-keyboard) |
| Matias | Keyboard | Wireless Aluminum Tenkeyless FK408BTB | [Bluetooth](https://matias.ca/sku/FK408BTB/) |
| NuPhy | Keyboard | Air60 V2 | [Bluetooth + 2.4 GHz](https://nuphy.com/products/air60-v2) |
| NuPhy | Keyboard | Air75 V2 | [Bluetooth + 2.4 GHz](https://nuphy.com/products/air75-v2) |
| NuPhy | Keyboard | Air96 V2 | [Bluetooth + 2.4 GHz](https://nuphy.com/products/air96-v2) |
| Perixx | Keyboard | PERIBOARD-612 | [Bluetooth + 2.4 GHz](https://perixx.com/collections/all-product/products/periboard-612) |
| ProtoArc | Trackball | EM04 | [Bluetooth + 2.4 GHz](https://www.protoarc.com/products/em04-wireless-trackball-mouse) |
| ProtoArc | Mouse | EM18 | [Bluetooth](https://www.protoarc.com/collections/em-series) |
| REALFORCE | Keyboard | R3 Hybrid | [Bluetooth](https://www.realforce.co.jp/en/features/) |
| Royal Kludge | Keyboard | RK61 tri-mode | [Bluetooth + 2.4 GHz](https://rkgamingstore.com/products/rk61-60-percent-keyboard) |
| Royal Kludge | Keyboard | RK84 Wireless, RK84 Pro Wireless | [Bluetooth + 2.4 GHz](https://rkgamingstore.com/collections/rk84) |
| Royal Kludge | Keyboard | RK96 tri-mode | [Bluetooth + 2.4 GHz](https://rkgamingstore.com/collections/rk96) |
| Varmilo | Keyboard | Minilo75 Pro | [Bluetooth + 2.4 GHz](https://varmilo.com/collections/minilo/products/minilo75-pro) |
| Womier | Keyboard | SK75 | [Bluetooth + 2.4 GHz](https://womierkeyboard.com/collections/75-layout-keyboards/products/womier-sk75-ansi-iso-via-wireless-aluminum-keyboard) |

### Gaming keyboards and mice

Receiver names refer to specific product families. Check the linked manufacturer guide for the exact revision and any pairing requirements before switching receivers.

| Brand | Device | Models | Connection and source |
| --- | --- | --- | --- |
| Alienware | Mouse | AW720M | [Bluetooth + 2.4 GHz](https://www.dell.com/en-us/shop/gaming/apd/alienware-tri-mode-wireless-gaming-mouse-aw720m-lunar-light/ddpjk/-) |
| ASUS ROG | Keyboard | Azoth, Azoth Extreme, Azoth X, Falchion RX Low Profile, Strix Scope II 96 Wireless, Strix Scope II 96 RX Wireless | [Omni receiver](https://rog.asus.com/us/support/faq/1050878/) |
| ASUS ROG | Mouse | Gladius III Wireless AimPoint, Harpe Ace Aim Lab Edition, Harpe Ace Extreme, Harpe Ace Mini, Keris II Ace, Keris II Origin, Keris Wireless AimPoint, Strix Impact III Wireless | [Omni receiver](https://rog.asus.com/us/support/faq/1050878/) |
| BenQ ZOWIE | Mouse | EC1-CW, EC2-CW, EC3-CW | [Enhanced receiver](https://zowie.benq.com/en-us/news/2023/ec-cw-wireless-gaming-mice.html) |
| Corsair | Keyboard | K57 RGB Wireless | [SLIPSTREAM](https://help.corsair.com/hc/en-us/articles/4403176744717-SLIPSTREAM-Multipoint-FAQ) |
| Corsair | Mouse | Ironclaw RGB Wireless, Harpoon RGB Wireless, Sabre RGB Pro Wireless, M65 Ultra Wireless, Katar Elite Wireless, M75 Air Wireless | [SLIPSTREAM](https://help.corsair.com/hc/en-us/articles/4403176744717-SLIPSTREAM-Multipoint-FAQ) |
| DAREU | Mouse | A950 | [Bluetooth + 2.4 GHz](https://dareu.com/products/dareu-a950-wireless-gaming-mouse/) |
| DAREU | Mouse | A950 GM | [Bluetooth + 2.4 GHz](https://dareu.com/products/dareu-a950-gm-triple-mode-wireless-gaming-mouse-with-charging-dock/) |
| Endgame Gear | Mouse | OP1we | [2.4 GHz](https://img.endgamegear.com/assets/1/8/c/c/18cc20f7b59c873dad8e8cb2f8e93f91ded3411c_OP1we_Compliance_and_Safety_all_lang_170x660_160623_4.pdf#page=1) |
| Fantech | Mouse | Aria XD7 Kailh | [Bluetooth + 2.4 GHz](https://fantechworld.com/products/aria-xd7) |
| Fnatic | Mouse | BOLT Wireless | [Bluetooth + 2.4 GHz](https://fnatic.com/gear/bolt-wireless-gaming-mouse) |
| Glorious | Mouse | Model D 2 Wireless | [Bluetooth + 2.4 GHz](https://www.gloriousgaming.com/en-de/pages/model-d-2-wireless-product-guide) |
| Glorious | Mouse | Model O 2 Wireless | [Bluetooth + 2.4 GHz](https://www.gloriousgaming.com/en-eu/pages/guide-model-o-2-wireless) |
| HyperX | Mouse | Pulsefire Haste Wireless | [2.4 GHz](https://hyperx.com/products/hyperx-pulsefire-haste-wireless) |
| LAMZU | Mouse | MAYA (4K compatible), ATLANTIS MINI, ATLANTIS MINI Champion Edition, THORN, ATLANTIS OG V2 | [8K II receiver](https://lamzu.com/collections/accessories/products/lamzu-8k-ii-dongle) |
| Mad Catz | Mouse | R.A.T. DWS | [Bluetooth + 2.4 GHz](https://www.madcatz.com/en/Product/Detail/rat-dws) |
| MCHOSE | Mouse | A5 V3 | [2.4 GHz](https://support.mchose.store/hc/en-us/articles/51146327706900-A5-V3-Mouse-FAQ-Troubleshooting-Guide) |
| Ninjutso | Mouse | Sora V2 8K | [SnappyFire 8K receiver](https://ninjutso.com/products/ninjutso-sora-v2) |
| Pulsar | Mouse | X2 v2, X2H, X2A, Xlite v3 | [4K receiver (3395 versions)](https://support.pulsar.gg/hc/en-us/articles/58413468467353-4k-and-8k-Dongle-Compatibility) |
| Pulsar | Mouse | X2 v3, X2 v3 eS, X2H v3, X2H v3 eS, X2A v3, X2A v3 eS, Xlite v4, Xlite v4 eS, X3, Feinmann F01 | [8K receiver](https://support.pulsar.gg/hc/en-us/articles/58413468467353-4k-and-8k-Dongle-Compatibility) |
| Razer | Keyboard | BlackWidow V3 Mini HyperSpeed | [Bluetooth + HyperSpeed](https://www.razer.com/gaming-keyboards/razer-blackwidow-v3-mini-hyperspeed) |
| Razer | Mouse | Basilisk V3 X HyperSpeed | [Bluetooth + HyperSpeed](https://www.razer.com/gaming-mice/razer-basilisk-v3-x-hyperspeed?page=tech-specs) |
| Redragon | Keyboard | K621 Horus TKL | [Bluetooth + 2.4 GHz](https://redragonshop.com/products/k621-tkl-wireless-keyboard) |
| Redragon | Mouse | Impact Elite M913, Taipan Pro M810 Pro, K1NG M916 Pro | [Wireless variants](https://redragonshop.com/collections/wireless-mice) |
| SteelSeries | Mouse | Aerox 3 Wireless (2022), Aerox 5 Wireless, Aerox 9 Wireless | [Bluetooth + 2.4 GHz](https://steelseries.com/aerox) |
| Turtle Beach | Mouse | Kone II Air | [Bluetooth + 2.4 GHz](https://eu.turtlebeach.com/products/kone-ii-air-mouse) |
| VAXEE | Mouse | XE Wireless, ZYGEN NP-01S Wireless, OUTSET AX Wireless | [VXD02 receiver](https://vaxee.co/en/product.php?act=view&id=213) |

## First-input test

1. Keep the computer awake for both trials. Open an empty text field. Pause the relevant WakePair checks and leave the external device untouched for longer than its usual sleep interval.
2. For a keyboard, type one letter once. For a mouse, move it once without clicking. Record whether the first action registered. Ignore pointer movement generated by software.
3. Repeat with the relevant checks enabled for longer than the same idle interval. Keep the connection, device, battery state and computer settings the same.
4. Repeat each trial. If the device also responds immediately with checks paused, the test has not established any improvement. Report the keyboard and mouse separately, even for a set.

## Report a result

Open a [GitHub issue](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/issues/new) with this information. Leave out serial numbers, Bluetooth addresses, computer names and personal screenshots.

- Brand, model and hardware revision if known
- Operating system and WakePair version
- Direct Bluetooth or receiver, including the receiver model
- Selected settings and actual idle duration
- Battery reply, unavailable or untested
- First physical input with checks paused and with checks active
- Number of trials and any observed delay
