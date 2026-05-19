namespace FlyingToaster;

/// <summary>
/// Modelliert einen Toaster mit den Prinzipien der objektorientierten Programmierung.
/// Attribute: Farbe, Schaechte, AnzahlToasts, ToastZustand, Toastzeit
/// Methoden:  ToastReintun, Toasten, ToastAuswerfen, ToastZeitEinstellen
/// </summary>
public class Toaster
{
    // Nur-Lese-Attribute (werden ausschliesslich im Konstruktor gesetzt)
    private readonly string _farbe;
    private readonly int _schaechte;

    // Zustandsattribute (intern veraenderbar durch Methoden)
    private int _anzahlToasts;
    private int _toastZustand;
    private int _toastzeit;

    /// <summary>Farbe des Toasters (nur lesbar).</summary>
    public string Farbe => _farbe;

    /// <summary>Anzahl der Toastschaechte (nur lesbar).</summary>
    public int Schaechte => _schaechte;

    /// <summary>Aktuelle Anzahl der eingelegten Toasts (nur lesbar).</summary>
    public int AnzahlToasts => _anzahlToasts;

    /// <summary>
    /// Toast-Zustand: 0 = ungetoastet, 1 = leicht getoastet,
    ///                2 = stark getoastet, 3 = verbrannt (nur lesbar).
    /// </summary>
    public int ToastZustand => _toastZustand;

    /// <summary>Toastdauer in Sekunden (les- und schreibbar).</summary>
    public int Toastzeit
    {
        get => _toastzeit;
        set => _toastzeit = value;
    }

    /// <summary>
    /// Konstruktor: Erstellt einen neuen Toaster.
    /// </summary>
    /// <param name="schaechte">Anzahl der Toastschaechte.</param>
    /// <param name="farbe">Farbe des Toasters.</param>
    public Toaster(int schaechte, string farbe)
    {
        _schaechte    = schaechte;
        _farbe        = farbe;
        _anzahlToasts = 0;
        _toastZustand = 0;
        _toastzeit    = 0;
    }

    /// <summary>
    /// Legt die angegebene Anzahl Toasts in den Toaster ein.
    /// Gibt eine Fehlermeldung zurueck, falls nicht genug Platz vorhanden ist.
    /// </summary>
    /// <param name="anzahl">Anzahl der einzulegenden Toasts.</param>
    public virtual string ToastReintun(int anzahl)
    {
        if (anzahl <= 0)
            return "Fehler: Die Anzahl muss groesser als 0 sein.";

        int freiePlaetze = _schaechte - _anzahlToasts;
        if (anzahl > freiePlaetze)
            return $"Nicht genug Platz! Nur noch {freiePlaetze} Schacht/Schaechte frei.";

        _anzahlToasts += anzahl;
        _toastZustand  = 0;   // neu eingelegte Toasts sind ungetoastet
        return $"OK! {anzahl} Toast(s) eingelegt. Aktuell {_anzahlToasts} Toast(s) im Toaster.";
    }

    /// <summary>
    /// Startet den Toastvorgang. Der Toast-Zustand wird aus der eingestellten Zeit berechnet:
    /// Zeit &lt;= 0 s: ungetoastet | &lt;= 15 s: leicht | &lt;= 30 s: stark | &gt; 30 s: verbrannt.
    /// </summary>
    public virtual string Toasten()
    {
        if (_anzahlToasts == 0)
            return "Geht nicht – kein Toast im Toaster!";

        if (_toastzeit <= 0)
            _toastZustand = 0;
        else if (_toastzeit <= 15)
            _toastZustand = 1;
        else if (_toastzeit <= 30)
            _toastZustand = 2;
        else
            _toastZustand = 3;

        return $"Fertig! {_anzahlToasts} Toast(s) sind {GetZustandText()}.";
    }

    /// <summary>
    /// Wirft alle Toasts aus dem Toaster aus.
    /// </summary>
    public virtual string ToastAuswerfen()
    {
        if (_anzahlToasts == 0)
            return "Toaster ist bereits leer.";

        int ausgeworfen  = _anzahlToasts;
        _anzahlToasts    = 0;
        _toastZustand    = 0;
        return $"{ausgeworfen} Toast(s) ausgeworfen – Toaster ist jetzt leer.";
    }

    /// <summary>
    /// Stellt die Toastdauer in Sekunden ein.
    /// </summary>
    /// <param name="sekunden">Toastdauer in Sekunden.</param>
    public void ToastZeitEinstellen(int sekunden)
    {
        _toastzeit = sekunden;
    }

    /// <summary>Gibt den Text fuer den aktuellen Toast-Zustand zurueck.</summary>
    protected string GetZustandText() => _toastZustand switch
    {
        0 => "ungetoastet",
        1 => "leicht getoastet",
        2 => "stark getoastet",
        3 => "verbrannt",
        _ => "unbekannt"
    };

    /// <summary>Gibt eine lesbare Zusammenfassung des Toaster-Zustands zurueck.</summary>
    public override string ToString() =>
        $"Toaster [Farbe: {_farbe}, Schaechte: {_schaechte}, " +
        $"Toasts: {_anzahlToasts}, Zustand: {GetZustandText()}, Zeit: {_toastzeit} s]";
}

/// <summary>
/// Erbt von Toaster und erweitert ihn um einen Temperatursensor.
/// Bei einer Temperatur ueber 500 °C wird der Toastvorgang mit Fehlermeldung abgebrochen.
/// </summary>
public class SuperToaster : Toaster
{
    private double _temperatur;

    /// <summary>Aktuelle Temperatur des SuperToasters in °C (les- und schreibbar).</summary>
    public double Temperatur
    {
        get => _temperatur;
        set => _temperatur = value;
    }

    /// <summary>
    /// Konstruktor: Erstellt einen neuen SuperToaster.
    /// </summary>
    /// <param name="schaechte">Anzahl der Toastschaechte.</param>
    /// <param name="farbe">Farbe des SuperToasters.</param>
    public SuperToaster(int schaechte, string farbe) : base(schaechte, farbe)
    {
        _temperatur = 20.0;   // Raumtemperatur als Startwert
    }

    /// <summary>
    /// Ueberschreibt Toasten() – bricht bei mehr als 500 °C den Vorgang ab.
    /// </summary>
    public override string Toasten()
    {
        if (_temperatur > 500)
            return $"FEHLER: Temperatur ({_temperatur:F1} °C) ueberschreitet 500 °C! " +
                   "Toastvorgang aus Sicherheitsgruenden abgebrochen.";

        return base.Toasten();
    }

    /// <summary>Gibt eine lesbare Zusammenfassung des SuperToaster-Zustands zurueck.</summary>
    public override string ToString() =>
        $"Super{base.ToString().Replace("Toaster", "Toaster")} | Temperatur: {_temperatur:F1} °C";
}
