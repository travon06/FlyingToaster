# UML-Klassendiagramm – Flying Toaster

## Vollständiges Diagramm (PlantUML-Notation)

```plantuml
@startuml FlyingToaster

skinparam classAttributeIconSize 0
skinparam monochrome false
skinparam shadowing false
skinparam class {
    BackgroundColor White
    BorderColor Black
    ArrowColor Black
}

class Toaster {
    - _farbe        : string  <<readonly>>
    - _schaechte    : int     <<readonly>>
    - _anzahlToasts : int
    - _toastZustand : int
    - _toastzeit    : int
    --
    + Farbe         : string  <<get>>
    + Schaechte     : int     <<get>>
    + AnzahlToasts  : int     <<get>>
    + ToastZustand  : int     <<get>>
    + Toastzeit     : int     <<get; set>>
    --
    + Toaster(schaechte : int, farbe : string)
    + ToastReintun(anzahl : int) : string  <<virtual>>
    + Toasten()                  : string  <<virtual>>
    + ToastAuswerfen()           : string  <<virtual>>
    + ToastZeitEinstellen(sek : int)
    # GetZustandText()           : string
    + ToString()                 : string  <<override>>
}

class SuperToaster {
    - _temperatur : double
    --
    + Temperatur  : double  <<get; set>>
    --
    + SuperToaster(schaechte : int, farbe : string)
    + Toasten()   : string  <<override>>
    + ToString()  : string  <<override>>
}

Toaster <|-- SuperToaster : erbt

note right of SuperToaster
  Toasten() bricht ab,
  wenn Temperatur > 500 °C
end note

note right of Toaster::ToastZustand
  0 = ungetoastet  (Zeit <= 0 s)
  1 = leicht       (Zeit <= 15 s)
  2 = stark        (Zeit <= 30 s)
  3 = verbrannt    (Zeit  > 30 s)
end note

@enduml
```

---

## Beziehungen im Überblick

```
Toaster
  │
  │  Vererbung (is-a)
  │  Alle Attribute und Methoden werden geerbt.
  │  Toasten() wird mit override angepasst.
  │
  ▼
SuperToaster
  + Temperatur : double   ← neues Attribut
  + Toasten()             ← überschrieben: Temperaturprüfung vorgeschaltet
```

---

## Zugriffsmodifikatoren

| Symbol | Bedeutung |
|--------|-----------|
| `+` | `public` |
| `-` | `private` |
| `#` | `protected` |
| `~` | `internal` |

---

## Zustandsdiagramm eines Toasters

```
         ┌──────────────────────────────────────────────────────┐
         │                    Toaster                           │
         │                                                      │
  ─────► │  [Leer]  ──ToastReintun()──►  [Belegt]              │
         │               ▲                   │                  │
         │               │                   │ Toasten()        │
         │    ToastAuswerfen()                ▼                  │
         │               │              [Getoastet]             │
         │               └──────────────────┘                   │
         └──────────────────────────────────────────────────────┘

Zustände von ToastZustand nach Toasten():
  Zeit  0 s  →  Zustand 0 (ungetoastet)
  Zeit ≤ 15 s →  Zustand 1 (leicht)
  Zeit ≤ 30 s →  Zustand 2 (stark)
  Zeit  > 30 s →  Zustand 3 (verbrannt)
```

---

## Sequenzdiagramm: Normaler Toastvorgang

```
  :Form1          :Toaster        :ToasterVisualControl
     │                │                    │
     │──Erstellen()──►│                    │
     │                │                    │
     │──ToastReintun(1)──►                 │
     │◄─ "OK! 1 Toast..."│                 │
     │──────────────────────UpdateState()─►│
     │                │                    │ (zeigt Toast roh)
     │──Toastzeit(20)─►│                   │
     │──Toasten()──────►                   │
     │   [Timer läuft 20 s]                │
     │──────────────BeginToasting(t)──────►│  (20 Ticks/s)
     │                │                    │  (Farbe verändert sich)
     │   [Timer fertig]                    │
     │──────────────────────UpdateState()─►│
     │◄─ "Fertig! stark getoastet"         │ (zeigt Toast braun)
     │──ToastAuswerfen()──►                │
     │◄─ "1 Toast ausgeworfen"             │
     │──────────────────────UpdateState()─►│
     │                │                    │ (zeigt Toaster leer)
```
