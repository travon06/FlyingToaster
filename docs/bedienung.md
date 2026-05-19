# Bedienungsanleitung – Flying Toaster

## Starten der Anwendung

```bash
cd FlyingToaster\FlyingToaster
dotnet run
```

Oder die kompilierte `.exe` direkt aus `bin\Release\net8.0-windows\` starten.

---

## Fensterübersicht

Das Hauptfenster ist in vier Bereiche unterteilt:

| Bereich | Position | Inhalt |
|---|---|---|
| **Toaster** | Oben links | Steuerung des normalen Toasters |
| **SuperToaster** | Oben rechts | Steuerung des SuperToasters |
| **Toaster – Ansicht** | Mitte links | Grafische Darstellung des Toasters |
| **SuperToaster – Ansicht** | Mitte rechts | Grafische Darstellung des SuperToasters |
| **Ausgabe** | Unten | Zeitgestempeltes Log aller Aktionen |

---

## Schritt-für-Schritt: Toaster benutzen

### 1. Toaster erstellen

1. **Farbe** eingeben (z. B. `Silber`, `Rot`, `#FF6600`) oder leer lassen
2. Optional: `🎨 Farbe` klicken → Windows-ColorDialog öffnet sich → Farbe auswählen → **OK**
3. **Schächte** eingeben (ganzzahlig, > 0)
4. `Erstellen` klicken

> ✅ Die grafische Anzeige zeigt jetzt einen leeren Toaster in der gewählten Farbe.

---

### 2. Toasts einlegen

1. **Toasts** Anzahl eingeben (max. = freie Schächte)
2. `Reintun` klicken

> ✅ Die grafische Anzeige zeigt Toastscheiben in den Schächten (Farbe: Weizen = ungetoastet).

---

### 3. Toastzeit einstellen

1. **Zeit (s)** Sekunden eingeben:
   - `0` → sofort (kein Warten, ungetoastet)
   - `1–15` → leicht getoastet
   - `16–30` → stark getoastet
   - `> 30` → verbrannt
2. `Einstellen` klicken

---

### 4. Toasten

1. `Toasten` klicken
2. **Alle Buttons werden deaktiviert** – der Toaster ist in Betrieb
3. Die grafische Anzeige zeigt:
   - Fortschrittsbalken (füllt sich von links nach rechts)
   - Toast-Farbe verändert sich schrittweise von hell zu dunkel
   - Statustext „🔥 Toasten... noch X s"
4. Nach Ablauf der Zeit: Buttons werden reaktiviert, Endergebnis im Log

> ⚠️ Bei `Toastzeit = 0 s` ist das Toasten sofort abgeschlossen (kein Timer).

---

### 5. Toasts auswerfen

1. `Auswerfen` klicken
2. Alle Toasts werden entfernt, Toaster ist wieder leer

---

### 6. Info anzeigen

`Info` klicken → gibt `ToString()` des Toasters in die Ausgabe aus:

```
[12:34:56] [Toaster] Toaster [Farbe: Silber, Schaechte: 2, Toasts: 1, Zustand: leicht getoastet, Zeit: 15 s]
```

---

## SuperToaster – Zusatzfunktion: Temperatur

Der SuperToaster hat eine Temperatursicherung:

| Feld | Standardwert | Beschreibung |
|---|---|---|
| **Temp (°C)** | `200` | Innentemperatur des SuperToasters |

### Temperatur setzen

1. **Temp (°C)** Wert eingeben
2. `Setzen` klicken

### Temperatursicherung

Wenn `Temperatur > 500 °C` und `Toasten` geklickt wird:
- **Kein Timer** startet
- Fehlermeldung im Log: `FEHLER: Temperatur (520,0 °C) überschreitet 500 °C! Toastvorgang abgebrochen.`
- Zustand des Toasters bleibt unverändert

---

## Farbe des Toasters ändern

Die Toasterfarbe kann jederzeit geändert werden – auch nach dem Erstellen:

1. `🎨 Farbe` klicken
2. Windows-ColorDialog erscheint (vollständiger Farbwähler)
3. Farbe wählen → **OK**
4. Toasterkörper in der Grafik aktualisiert sich sofort
5. Farb-Hex-Code wird ins Textfeld geschrieben (z. B. `#FF4500`)

> 💡 Der Buttonhintergrund zeigt die gewählte Farbe an. Die Schriftfarbe (schwarz/weiß) kontrastiert automatisch.

---

## Grafische Anzeige – Legende

| Element | Bedeutung |
|---|---|
| Silberner/farbiger Quader | Toasterkörper |
| Dunkle Rechtecke oben | Toastschächte (Anzahl = Schächte) |
| Helle Rechtecke oben | Eingelegte Toasts |
| Toastfarbe | Röstgrad (siehe unten) |
| Fortschrittsbalken | Verbleibende Toastzeit |
| Statuszeile (oben) | Aktuelle Zusammenfassung |
| Farblegende (unten) | Alle vier Röstgrade |

### Röstgrad-Farben

| Farbe | Stufe | Zustand |
|---|---|---|
| 🟡 Weizen `#F5DEB3` | 0 | Ungetoastet |
| 🟠 Golden `#D29B4B` | 1 | Leicht getoastet |
| 🟤 Braun `#91552A` | 2 | Stark getoastet |
| ⬛ Fast-Schwarz `#1C0C00` | 3 | Verbrannt (+ Rußflecken) |

---

## Häufige Fehlermeldungen

| Meldung | Ursache | Lösung |
|---|---|---|
| `Nicht genug Platz! Nur noch N Schacht/Schächte frei.` | Mehr Toasts als freie Schächte | Weniger Toasts eingeben oder Toaster auswerfen |
| `Geht nicht – kein Toast im Toaster!` | Toasten ohne eingelegten Toast | Zuerst Toasts einlegen |
| `Toaster ist bereits leer.` | Auswerfen bei leerem Toaster | Kein Handlungsbedarf |
| `FEHLER: Temperatur ... überschreitet 500 °C!` | SuperToaster überhitzt | Temperatur unter 500 °C setzen |
| `Fehler: Die Anzahl muss größer als 0 sein.` | Ungültige Eingabe | Positive ganze Zahl eingeben |

---

## Beide Toaster gleichzeitig betreiben

Toaster und SuperToaster sind vollständig unabhängig voneinander. Beide können gleichzeitig toasten – jeder hat seinen eigenen Timer und seine eigene grafische Anzeige.
