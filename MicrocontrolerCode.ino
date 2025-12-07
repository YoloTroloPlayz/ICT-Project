#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SSD1306.h>

#define SCREEN_WIDTH 128
#define SCREEN_HEIGHT 64

Adafruit_SSD1306 display(SCREEN_WIDTH, SCREEN_HEIGHT, &Wire, -1);
String buffer = "";

void setup() {
  Serial.begin(115200);      // moet overeenkomen met C# baud
  Wire.begin(21,22);       // SDA, SCL

  if (!display.begin(SSD1306_SWITCHCAPVCC, 0x3C)) {
    Serial.println("OLED niet gevonden!");
    while(true);
  }

  display.clearDisplay();
  display.setTextSize(2);
  display.setTextColor(SSD1306_WHITE);
  display.setCursor(0,0);
  display.println("Wachten...");
  display.display();
}

void loop() {
  while(Serial.available()) {
    char c = Serial.read();

    if(c == ';') {          // einde van de string
      Toon(buffer);         // toon op OLED
      buffer = "";          // reset buffer
    } else {
      buffer += c;          // voeg byte toe aan buffer
    }
  }
}

void Toon(const String &s) {
  display.clearDisplay();
  display.setTextSize(2);
  display.setTextColor(SSD1306_WHITE);
  display.setCursor(0,0);
  display.println(s);
  display.display();
}
