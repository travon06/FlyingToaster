# Flying Toaster – Projektdokumentation

> **Aufgabe:** LS-AE-5.8 OOP – The Flying Toaster  
> **Technologie:** C# · .NET 8 · Windows Forms  
> **Thema:** Objektorientierte Programmierung (Klassen, Vererbung, Polymorphismus, Kapselung)

---

## Inhaltsverzeichnis

1. [Projektübersicht](#1-projektübersicht)
2. [Projektstruktur](#2-projektstruktur)
3. [Klassenmodell](#3-klassenmodell)
4. [API-Referenz](#4-api-referenz)
5. [Benutzeroberfläche](#5-benutzeroberfläche)
6. [Grafische Toaster-Anzeige](#6-grafische-toaster-anzeige)
7. [OOP-Konzepte im Projekt](#7-oop-konzepte-im-projekt)
8. [Abhängigkeiten & Build](#8-abhängigkeiten--build)
9. [Bedienungsanleitung](#9-bedienungsanleitung)

---

## 1. Projektübersicht

Das Projekt simuliert zwei Toaster-Typen mit einer grafischen Windows-Forms-Oberfläche. Ziel ist die praktische Anwendung der vier Säulen der objektorientierten Programmierung:

| OOP-Prinzip | Umsetzung im Projekt |
|---|---|
| **Kapselung** | Private Felder, öffentliche Properties und Methoden |
| **Vererbung** | `SuperToaster` erbt von `Toaster` |
| **Polymorphismus** | `Toasten()` und `ToastAuswerfen()` werden überschrieben |
| **Abstraktion** | Nur relevante Operationen nach außen sichtbar |

---

## 2. Projektstruktur

```
FlyingToaster/
├── docs/                          ← Diese Dokumentation
│   ├── README.md                  ← Hauptdokumentation
│   ├── klassendiagramm.md         ← UML-Klassendiagramm
│   └── bedienung.md               ← Ausführliche Bedienungsanleitung
│
└── FlyingToaster/                 ← C#-Projektverzeichnis
    ├── FlyingToaster.csproj       ← .NET 8 Projektdatei
    ├── Program.cs                 ← Einstiegspunkt
    ├── ToasterKlassen.cs          ← Domänenklassen: Toaster, SuperToaster
    ├── ToasterVisualControl.cs    ← Benutzerdefiniertes Zeichenpanel
    ├── Form1.cs                   ← Hauptfenster-Logik (Event-Handler, Timer)
    └── Form1.Designer.cs          ← Layoutdefinition (Controls, Positionen)
```

---

## 3. Klassenmodell

### Übersicht

```
┌──────────────────────────────────────────┐
│                 Toaster                  │
├──────────────────────────────────────────┤
│ - _farbe        : string  (readonly)     │
│ - _schaechte    : int     (readonly)     │
│ - _anzahlToasts : int                    │
│ - _toastZustand : int                    │
│ - _toastzeit    : int                    │
├──────────────────────────────────────────┤
│ + Farbe         : string  { get }        │
│ + Schaechte     : int     { get }        │
│ + AnzahlToasts  : int     { get }        │
│ + ToastZustand  : int     { get }        │
│ + Toastzeit     : int     { get; set }   │
├──────────────────────────────────────────┤
│ + Toaster(schaechte, farbe)              │
│ + ToastReintun(anzahl) : string  virtual │
│ + Toasten()            : string  virtual │
│ + ToastAuswerfen()     : string  virtual │
│ + ToastZeitEinstellen(sekunden)          │
│ # GetZustandText()     : string          │
│ + ToString()           : string  override│
└───────────────────┬──────────────────────┘
                    │ erbt
                    ▼
┌──────────────────────────────────────────┐
│              SuperToaster                │
├──────────────────────────────────────────┤
│ - _temperatur   : double                 │
├──────────────────────────────────────────┤
│ + Temperatur    : double  { get; set }   │
├──────────────────────────────────────────┤
│ + SuperToaster(schaechte, farbe)         │
│ + Toasten()     : string  override       │
│ + ToString()    : string  override       │
└──────────────────────────────────────────┘
```

### Toastzustand-Logik

| Zustand | Wert | Toastzeit-Bedingung | Farbe (visuell) |
|---|---|---|---|
| Ungetoastet | `0` | `<= 0 s` | 🟡 Weizen `#F5DEB3` |
| Leicht getoastet | `1` | `1–15 s` | 🟠 Golden `#D29B4B` |
| Stark getoastet | `2` | `16–30 s` | 🟤 Braun `#91552A` |
| Verbrannt | `3` | `> 30 s` | ⬛ Fast-Schwarz `#1C0C00` |

---

## 4. API-Referenz

### `Toaster`

#### Konstruktor

```csharp
public Toaster(int schaechte, string farbe)
```

| Parameter | Typ | Beschreibung |
|---|---|---|
| `schaechte` | `int` | Anzahl der Toastschächte (muss > 0 sein) |
| `farbe` | `string` | Farbe des Toasters (z. B. `"Silber"`, `"#C0C0C0"`) |

**Startzustand:** 0 Toasts, Zustand 0, Toastzeit 0 s.

#### Properties

| Property | Typ | Zugriff | Beschreibung |
|---|---|---|---|
| `Farbe` | `string` | get | Farbe des Toasters (unveränderlich nach Erstellung) |
| `Schaechte` | `int` | get | Anzahl der Schächte (unveränderlich) |
| `AnzahlToasts` | `int` | get | Aktuell eingelegte Toasts |
| `ToastZustand` | `int` | get | Aktueller Röstgrad (0–3) |
| `Toastzeit` | `int` | get / set | Toastdauer in Sekunden |

#### Methoden

```csharp
public virtual string ToastReintun(int anzahl)
```
Legt `anzahl` Toasts ein. Gibt Fehlermeldung zurück, wenn nicht genug freie Schächte vorhanden sind.

```csharp
public virtual string Toasten()
```
Berechnet `ToastZustand` aus `Toastzeit` und gibt Statusmeldung zurück. Schlägt fehl, wenn kein Toast eingelegt ist.

```csharp
public virtual string ToastAuswerfen()
```
Entfernt alle Toasts und setzt den Zustand auf 0 zurück.

```csharp
public void ToastZeitEinstellen(int sekunden)
```
Setzt `Toastzeit` auf den angegebenen Wert in Sekunden.

---

### `SuperToaster : Toaster`

Erbt alle Funktionen von `Toaster` und fügt einen **Temperatursensor** hinzu.

#### Zusätzliche Property

| Property | Typ | Zugriff | Beschreibung |
|---|---|---|---|
| `Temperatur` | `double` | get / set | Aktuelle Innentemperatur in °C (Startwert: 20,0 °C) |

#### Überschriebene Methoden

```csharp
public override string Toasten()
```
**Neu:** Bricht den Toastvorgang ab und gibt eine Fehlermeldung zurück, wenn `Temperatur > 500 °C`. Andernfalls delegiert an `base.Toasten()`.

---

### `ToasterVisualControl : Panel`

Benutzerdefiniertes Zeichenpanel (doppelt gepuffert) für die grafische Darstellung.

#### Methoden

```csharp
public void UpdateState(int schaechte, int anzahlToasts, int toastZustand, Color bodyColor)
```
Setzt den Anzeigestatus nach einem abgeschlossenen Vorgang (Erstellen, Reintun, Auswerfen, Toasten fertig).

```csharp
public void BeginToasting(float progress, int finalState, int remainingSecs)
```
Wird vom Timer jede 50 ms aufgerufen. `progress` (0,0–1,0) steuert die Farbinterpolation und den Fortschrittsbalken.

```csharp
public void Clear()
```
Setzt die Anzeige auf „Noch kein Toaster erstellt" zurück.

---

## 5. Benutzeroberfläche

Das Hauptfenster (`Form1`) ist in vier Bereiche gegliedert:

```
┌─────────────────────────┬──────────────────────────┐
│   Toaster (Steuerung)   │  SuperToaster (Steuerung) │
│  ─────────────────────  │  ──────────────────────── │
│  Farbe  [________] [🎨] │  Farbe  [________] [🎨]  │
│  Schächte [__] [Erstell]│  Schächte [__] [Erstellen]│
│  Toasts  [__] [Reintun] │  Toasts  [__] [Reintun]   │
│  Zeit(s) [__] [Einstell]│  Zeit(s) [__] [Einstellen]│
│                         │  Temp°C  [__] [Setzen]    │
│  [Toasten] [Auswerfen]  │  [Toasten] [Auswerfen]    │
│  [Info]                 │  [Info]                   │
├─────────────────────────┼──────────────────────────┤
│  Toaster – Ansicht      │  SuperToaster – Ansicht   │
│  (grafische Darstellung)│  (grafische Darstellung)  │
├─────────────────────────┴──────────────────────────┤
│                    Ausgabe (Log)                    │
└─────────────────────────────────────────────────────┘
```

### Steuerelemente

| Element | Funktion |
|---|---|
| **Farbe** + `🎨 Farbe` | Textfeld für den Farbnamen; Button öffnet Windows-ColorDialog |
| **Schächte** + `Erstellen` | Anzahl der Slots; erstellt ein neues Toaster-Objekt |
| **Toasts** + `Reintun` | Anzahl; ruft `ToastReintun()` auf |
| **Zeit (s)** + `Einstellen` | Sekunden; ruft `ToastZeitEinstellen()` auf |
| **Temp °C** + `Setzen` | Nur SuperToaster; setzt `Temperatur` |
| **Toasten** | Startet den Timer; Buttons werden bis Ablauf deaktiviert |
| **Auswerfen** | Ruft `ToastAuswerfen()` auf |
| **Info** | Gibt `ToString()` in die Ausgabe aus |
| **Ausgabe** (ListBox) | Zeitgestempeltes Log aller Aktionen |

---

## 6. Grafische Toaster-Anzeige

`ToasterVisualControl` zeichnet per `OnPaint` folgende Elemente (in Render-Reihenfolge):

1. **Toasts** – Rechtecke mit Brot-Texturlinien, ragen aus den Schächten heraus
2. **Toasterkörper** – Farbiger Gradient (aus gewählter Farbe berechnet), überlagert den in-Slot-Teil der Toasts
3. **Schächte** – Dunkle Rechtecke auf dem Körper, zeigen Anzahl und Tiefe
4. **Fortschrittsbalken** – Nur während des Toastens: füllt sich von links nach rechts mit der aktuellen Toast-Farbe
5. **Statuszeile** – Textzusammenfassung oben links
6. **Farblegende** – Vier Farbkästchen unten links

### Farbinterpolation während des Toastens

Die Toastfarbe interpoliert glatt durch die Stufen bis zum Zielzustand:

```
progress  0%  ────────────►  100%
Farbe:  Weizen ──► Golden ──► Braun ──► Fast-Schwarz
Stufe:    0          1          2            3
```

Welche Endfarbe erreicht wird, hängt von `Toastzeit` ab:
- ≤ 15 s → stoppt bei **Golden** (Stufe 1)
- ≤ 30 s → stoppt bei **Braun** (Stufe 2)
- \> 30 s → stoppt bei **Fast-Schwarz** + Rußflecken ab 80% (Stufe 3)

---

## 7. OOP-Konzepte im Projekt

### Kapselung
Alle Zustandsfelder sind `private`. Externe Klassen können nur über Properties lesen und über Methoden schreiben:

```csharp
// Feld: nur intern sichtbar
private int _anzahlToasts;

// Property: nach außen nur lesbar
public int AnzahlToasts => _anzahlToasts;

// Änderung nur über definierte Methode möglich
public virtual string ToastReintun(int anzahl) { ... }
```

### Vererbung
`SuperToaster` erbt alle Attribute und Methoden von `Toaster` und erweitert sie:

```csharp
public class SuperToaster : Toaster
{
    private double _temperatur;

    public SuperToaster(int schaechte, string farbe) : base(schaechte, farbe)
    {
        _temperatur = 20.0;
    }
}
```

### Polymorphismus
`Toasten()` ist in `Toaster` als `virtual` deklariert und wird in `SuperToaster` mit `override` überschrieben. Zur Laufzeit wird automatisch die richtige Version aufgerufen:

```csharp
// Aufruf über Basisklassen-Referenz → korrekte Methode wird gewählt
Toaster t = new SuperToaster(4, "Schwarz");
t.Toasten(); // ruft SuperToaster.Toasten() auf
```

### `ToString()` Überschreibung
Beide Klassen überschreiben `Object.ToString()` für eine lesbare Ausgabe:

```
Toaster [Farbe: Silber, Schaechte: 2, Toasts: 1, Zustand: leicht getoastet, Zeit: 15 s]
SuperToaster [Farbe: Schwarz, Schaechte: 4, ...] | Temperatur: 200,0 °C
```

---

## 8. Abhängigkeiten & Build

| Eigenschaft | Wert |
|---|---|
| Framework | .NET 8 (`net8.0-windows`) |
| UI-Technologie | Windows Forms |
| Nullable Reference Types | aktiviert |
| Implicit Usings | aktiviert |
| Externe Pakete | keine |

### Build-Befehle

```bash
# Projekt bauen (Debug)
dotnet build

# Projekt bauen (Release)
dotnet build -c Release

# Anwendung starten
dotnet run
```

### Voraussetzungen

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## 9. Bedienungsanleitung

Eine ausführliche Schritt-für-Schritt-Anleitung befindet sich in [`bedienung.md`](bedienung.md).

**Kurzanleitung:**

1. Anwendung starten: `dotnet run` im Verzeichnis `FlyingToaster/FlyingToaster/`
2. **Toaster erstellen:** Schachtanzahl eingeben → `Erstellen` klicken
3. **Farbe wählen:** `🎨 Farbe` klicken → Farbe im Dialog wählen → bestätigen
4. **Toasts einlegen:** Anzahl eingeben → `Reintun` klicken
5. **Zeit einstellen:** Sekunden eingeben → `Einstellen` klicken
6. **Toasten:** `Toasten` klicken → Toast färbt sich visuell ein, Countdown läuft
7. **Auswerfen:** `Auswerfen` klicken
8. Alle Aktionen erscheinen zeitgestempelt im **Ausgabe**-Log
