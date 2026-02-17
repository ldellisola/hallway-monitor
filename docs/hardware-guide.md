# LED Matrix Display Hardware Guide

This guide covers the hardware needed to build a physical LED matrix display client for the Hallway Monitor project.

## Overview

The display client consists of:
1. **ESP32-S3 microcontroller** - Connects to WiFi and drives the LED panel
2. **HUB75 LED matrix panel(s)** - The actual display (128x32 pixels minimum)
3. **5V power supply** - Powers the LED panel

**No separate display controller is needed** - the ESP32 drives the panel directly using the ESP32-HUB75-MatrixPanel-DMA library.

## Why ESP32-S3?

| Feature | Arduino Uno R3 | ESP32-S3 | Raspberry Pi |
|---------|---------------|----------|--------------|
| WiFi | No | Built-in | Yes |
| RAM | 2 KB | 512 KB + 8MB PSRAM | 1-8 GB |
| Speed | 16 MHz | 240 MHz dual-core | 1.5 GHz |
| HUB75 support | No | Excellent (DMA) | Yes but complex |
| Price | ~NOK 200 | ~NOK 30 | ~NOK 400+ |
| Power draw | Low | Low | High |

The ESP32-S3 is the best choice because:
- Built-in WiFi for HTTP requests
- DMA-based HUB75 library handles all timing automatically
- Very affordable
- Low power consumption (can run 24/7)

## Shopping List

### 1. ESP32-S3 Development Board

**Recommended: ESP32-S3-DevKitC-1 N16R8**
- 16MB Flash, 8MB PSRAM (PSRAM useful for larger displays)
- Built-in WiFi and Bluetooth
- USB-C for programming

**AliExpress Search:** [ESP32-S3 N16R8 development board](https://www.aliexpress.com/w/wholesale-ESP32-S3-N16R8.html)

| Variant | Price (NOK) | Notes |
|---------|-------------|-------|
| ESP32-S3 N16R8 | 27-55 | Best value, 5000+ sold |
| ESP32-S3 N8R2 | 26-30 | Less memory, still works |
| With expansion board | 55-96 | Easier prototyping |

**Shipping:** Usually NOK 0-30 (AliExpress Choice items often have free shipping)

### 2. LED Matrix Panel (HUB75)

For 128x32 pixels, you need **two 64x32 panels** chained together.

**AliExpress Search:** [P3 64x32 LED matrix HUB75 indoor](https://www.aliexpress.com/w/wholesale-P3-64x32-LED-matrix-HUB75.html)

| Option | Resolution | Physical Size | Price (NOK) | Notes |
|--------|------------|---------------|-------------|-------|
| P3 64x32 (x2) | 128x32 total | 384mm x 96mm | 150-200 total | Recommended |
| P2.5 64x32 (x2) | 128x32 total | 320mm x 80mm | 200-250 total | Sharper, smaller |
| P3 64x64 (x1) | 64x64 | 192mm x 192mm | 75-115 | Use top 32 rows |

**Pixel Pitch Guide:**
- **P2** = 2mm between pixels (small, sharp)
- **P2.5** = 2.5mm (good balance)
- **P3** = 3mm (most common, recommended)
- **P4** = 4mm (larger, cheaper)

**Shipping:** NOK 50-150 per panel (they're heavy/bulky)

### 3. Power Supply

HUB75 panels need 5V DC. Current draw depends on brightness:
- One 64x32 panel: up to 2A at full white
- Two panels: up to 4A at full white

**AliExpress Search:** [5V 10A power supply](https://www.aliexpress.com/w/wholesale-5V-10A-power-supply.html)

| Capacity | Price (NOK) | Notes |
|----------|-------------|-------|
| 5V 4A (20W) | 30-50 | Minimum for one panel |
| 5V 10A (50W) | 50-80 | Recommended for two panels |
| 5V 20A (100W) | 80-120 | Overkill but safe |

**Shipping:** NOK 20-50

### 4. Cables and Accessories

| Item | Price (NOK) | Notes |
|------|-------------|-------|
| Dupont jumper wires (F-F) | 15-30 | For ESP32 to panel connection |
| HUB75 ribbon cable | 10-20 | Usually included with panel |
| USB-C cable | 20-40 | For programming ESP32 |

**Shipping:** Often combined with other items

## Total Estimated Cost

| Item | Price (NOK) | Shipping (NOK) |
|------|-------------|----------------|
| ESP32-S3 N16R8 | 30-55 | 0-30 |
| 2x P3 64x32 panels | 150-200 | 100-200 |
| 5V 10A PSU | 50-80 | 20-50 |
| Cables/misc | 25-50 | 0-30 |
| **Total** | **255-385** | **120-310** |

**Grand Total: NOK 375-695** (approximately $35-65 USD)

> **Tip:** Look for "AliExpress Choice" items - they often have free or reduced shipping and faster delivery (7-15 days vs 20-40 days).

## Wiring Diagram

The ESP32-S3 connects directly to the HUB75 input connector on the panel:

```
ESP32-S3 GPIO        HUB75 Panel Pin
─────────────        ───────────────
GPIO 42  ──────────  R1  (Red upper half)
GPIO 41  ──────────  G1  (Green upper half)
GPIO 40  ──────────  B1  (Blue upper half)
GPIO 38  ──────────  R2  (Red lower half)
GPIO 39  ──────────  G2  (Green lower half)
GPIO 37  ──────────  B2  (Blue lower half)
GPIO 45  ──────────  A   (Row address)
GPIO 36  ──────────  B   (Row address)
GPIO 48  ──────────  C   (Row address)
GPIO 35  ──────────  D   (Row address)
GPIO 21  ──────────  E   (Row address, for 1/32 scan)
GPIO 47  ──────────  LAT (Latch)
GPIO 14  ──────────  OE  (Output Enable)
GPIO 2   ──────────  CLK (Clock)
GND      ──────────  GND (Ground)
```

### HUB75 Connector Pinout

Looking at the panel's input connector (top view):

```
        ┌─────────────────┐
        │  1  2  3  4  5  │  Pin 1: R1    Pin 2: G1
        │  6  7  8  9  10 │  Pin 3: B1    Pin 4: GND
        │ 11 12 13 14 15  │  Pin 5: R2    Pin 6: G2
        │ 16              │  Pin 7: B2    Pin 8: E (or GND)
        └─────────────────┘  Pin 9: A     Pin 10: B
                             Pin 11: C    Pin 12: D
                             Pin 13: CLK  Pin 14: LAT
                             Pin 15: OE   Pin 16: GND
```

### Chaining Multiple Panels

To chain two 64x32 panels for 128x32 total:

1. Connect ESP32 to the **input** of the first panel
2. Connect a ribbon cable from the **output** of panel 1 to the **input** of panel 2
3. Both panels share the same 5V power supply

```
                    Ribbon Cable
ESP32 ───► [Panel 1] ─────────────► [Panel 2]
             64x32                    64x32
           (input)  (output)  (input)  (output)
              │                         │
              └────────┬────────────────┘
                       │
                   5V Power
                    Supply
```

## Power Wiring

**IMPORTANT:** Do not power the LED panels from the ESP32's 5V pin - it cannot supply enough current.

```
5V Power Supply
    │
    ├──────► Panel 1 (5V, GND terminals)
    │
    ├──────► Panel 2 (5V, GND terminals)
    │
    └──────► ESP32 VIN pin (optional, or use USB power)
```

Most panels have screw terminals or JST connectors for power. Connect:
- Red wire to 5V/VCC
- Black wire to GND

## Software

The ESP32 client will use the [ESP32-HUB75-MatrixPanel-DMA](https://github.com/mrcodetastic/ESP32-HUB75-MatrixPanel-DMA) library.

### Required Libraries (Arduino IDE)

1. ESP32-HUB75-MatrixPanel-DMA
2. Adafruit GFX Library (dependency)
3. WiFi (built into ESP32 Arduino core)
4. HTTPClient (built into ESP32 Arduino core)

### Basic Code Structure

```cpp
#include <ESP32-HUB75-MatrixPanel-I2S-DMA.h>
#include <WiFi.h>
#include <HTTPClient.h>

// Panel configuration
#define PANEL_RES_X 64
#define PANEL_RES_Y 32
#define PANEL_CHAIN 2  // Two panels chained

MatrixPanel_I2S_DMA *display = nullptr;

void setup() {
    // Configure panel
    HUB75_I2S_CFG mxconfig(PANEL_RES_X, PANEL_RES_Y, PANEL_CHAIN);
    display = new MatrixPanel_I2S_DMA(mxconfig);
    display->begin();
    display->setBrightness8(128);  // 0-255
    
    // Connect to WiFi
    WiFi.begin("your-ssid", "your-password");
    while (WiFi.status() != WL_CONNECTED) {
        delay(500);
    }
}

void loop() {
    // Fetch bitmap from server
    HTTPClient http;
    http.begin("http://192.168.1.x:5170/monitor");
    
    int httpCode = http.GET();
    if (httpCode == 200) {
        // Get binary data
        int len = http.getSize();
        uint8_t buffer[512];  // 128*32/8 = 512 bytes
        WiFiClient* stream = http.getStreamPtr();
        stream->readBytes(buffer, len);
        
        // Draw pixels
        display->clearScreen();
        for (int y = 0; y < 32; y++) {
            for (int x = 0; x < 128; x++) {
                int bitIndex = y * 128 + x;
                int byteIndex = bitIndex / 8;
                int bitOffset = 7 - (bitIndex % 8);
                
                if ((buffer[byteIndex] >> bitOffset) & 1) {
                    // Amber color (RGB)
                    display->drawPixel(x, y, display->color565(255, 191, 0));
                }
            }
        }
    }
    
    http.end();
    delay(1000);  // Refresh every second
}
```

## Troubleshooting

### Panel doesn't light up
1. Check 5V power connections
2. Verify GND is connected between ESP32 and panel
3. Ensure `display->begin()` is called before drawing

### Flickering or incorrect colors
1. Reduce color depth in library config
2. Ensure you're using the correct scan type (1/16 or 1/32)
3. Check if E pin is needed (64-row panels require it)

### WiFi connection issues
1. Check SSID and password
2. Ensure ESP32 is within WiFi range
3. Try a 2.4GHz network (ESP32 doesn't support 5GHz)

### Image is scrambled or offset
1. Verify panel chain length in config
2. Check ribbon cable orientation
3. Try swapping panel order

## Alternative: Adafruit MatrixPortal S3

If you prefer a ready-made solution, the [Adafruit MatrixPortal S3](https://www.adafruit.com/product/5778) (~$25 USD) is an ESP32-S3 board designed specifically for HUB75 panels. It plugs directly into the panel's connector without any wiring.

Pros:
- No wiring needed
- Well documented
- Quality hardware

Cons:
- More expensive than generic ESP32
- Harder to find in Europe
- Shipping from Adafruit can be costly

## Resources

- [ESP32-HUB75-MatrixPanel-DMA GitHub](https://github.com/mrcodetastic/ESP32-HUB75-MatrixPanel-DMA)
- [HUB75 Panel Buying Guide](https://github.com/mrcodetastic/ESP32-HUB75-MatrixPanel-DMA/blob/master/doc/Buying-Guide.md)
- [ESP32-S3 Datasheet](https://www.espressif.com/en/products/socs/esp32-s3)
